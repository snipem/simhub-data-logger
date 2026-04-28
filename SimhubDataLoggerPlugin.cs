using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GameReaderCommon;
using SimHub.Plugins;

namespace SimhubDataLogger
{
    [PluginDescription("Logs all available SimHub data per lap to a CSV file")]
    [PluginAuthor("snipem")]
    [PluginName("SimhubDataLogger")]
    public class SimhubDataLoggerPlugin : IPlugin, IDataPlugin, IWPFSettingsV2
    {
        public LoggerSettings Settings { get; private set; }
        public PluginManager PluginManager { get; set; }

        public ImageSource PictureIcon => FloppyDiskIcon.Create();
        public string LeftMenuTitle => "Data Logger";

        private volatile SettingsPanel _settingsPanel;
        private StreamWriter _writer;
        private string _currentLogFile;
        private List<string> _headers;
        private List<string> _pluginProps;
        private bool _headerWritten;
        private int _sessionId;
        private string _lastGameName;
        private DateTime _lastIntervalLog = DateTime.MinValue;
        private readonly object _entriesLock = new object();
        private readonly List<LogEntry> _recentEntries = new List<LogEntry>(50);

        // StatusDataBase scalar properties — collected once at startup
        private static readonly PropertyInfo[] StatusProps = typeof(StatusDataBase)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead
                && p.GetIndexParameters().Length == 0
                && IsSimpleType(p.PropertyType))
            .OrderBy(p => p.Name)
            .ToArray();

        public void Init(PluginManager pluginManager)
        {
            Settings = this.ReadCommonSettings("SimhubDataLogger", () => new LoggerSettings());
            // SimHub fires NewLap once per completed lap, already debounced and
            // game-aware — no need to watch CompletedLaps manually.
            pluginManager.NewLap += OnNewLap;
            pluginManager.SessionRestart += OnSessionRestart;
        }

        public void End(PluginManager pluginManager)
        {
            pluginManager.NewLap -= OnNewLap;
            pluginManager.SessionRestart -= OnSessionRestart;
            CloseWriter();
            this.SaveCommonSettings("SimhubDataLogger", Settings);
        }

        // ── Lap mode: triggered by SimHub's own lap detection ───────────────

        private void OnNewLap(int completedLapNumber, bool testLap,
                               PluginManager pluginManager, ref GameData data)
        {
            if (!Settings.LogOnLap) return;
            if (data.NewData == null) return;

            string gameName = data.GameName ?? "";

            EnsureWriter(pluginManager, data);
            if (_writer == null)
            {
                PushEntry(LogEntry.Error(gameName, "Failed to open log file"));
                return;
            }

            if (!_headerWritten)
            {
                _writer.WriteLine(CsvLine(_headers));
                _headerWritten = true;
            }

            _writer.WriteLine(CsvLine(BuildRow(pluginManager, data)));
            _writer.Flush();

            PushEntry(LogEntry.Lap(_sessionId, completedLapNumber, gameName));
        }

        private void OnSessionRestart(PluginManager pluginManager)
        {
            PushEntry(LogEntry.Reset("", "SessionRestart event"));
            CloseWriter();
            _headers = null;
            _lastIntervalLog = DateTime.MinValue;
        }

        // ── Interval mode: driven by DataUpdate ─────────────────────────────

        public void DataUpdate(PluginManager pluginManager, ref GameData data)
        {
            if (data?.NewData == null) return;

            string gameName = "";
            try { gameName = data.GameName ?? ""; } catch { }

            if (gameName != _lastGameName)
            {
                if (_lastGameName != null)
                    PushEntry(LogEntry.GameChange(gameName, _lastGameName));
                _lastGameName = gameName;
            }

            int intervalMs = Settings.LogIntervalMs;
            if (intervalMs <= 0) return;

            if ((DateTime.Now - _lastIntervalLog).TotalMilliseconds < intervalMs) return;
            _lastIntervalLog = DateTime.Now;

            EnsureWriter(pluginManager, data);
            if (_writer == null)
            {
                PushEntry(LogEntry.Error(gameName, "Failed to open log file"));
                return;
            }

            if (!_headerWritten)
            {
                _writer.WriteLine(CsvLine(_headers));
                _headerWritten = true;
            }

            _writer.WriteLine(CsvLine(BuildRow(pluginManager, data)));
            _writer.Flush();

            PushEntry(LogEntry.Lap(_sessionId, data.NewData.CompletedLaps, gameName));
        }

        // ── UI ───────────────────────────────────────────────────────────────

        private void PushEntry(LogEntry entry)
        {
            lock (_entriesLock)
            {
                if (_recentEntries.Count >= 50) _recentEntries.RemoveAt(0);
                _recentEntries.Add(entry);
            }
            _settingsPanel?.AddLogEntry(entry);
        }

        public System.Windows.Controls.Control GetWPFSettingsControl(PluginManager pluginManager)
        {
            _settingsPanel = new SettingsPanel();
            _settingsPanel.Bind(Settings);
            _settingsPanel.UpdateCurrentFile(_currentLogFile);
            List<LogEntry> snapshot;
            lock (_entriesLock)
                snapshot = new List<LogEntry>(_recentEntries);
            _settingsPanel.PopulateLog(snapshot);
            _settingsPanel.SettingsChanged += () => this.SaveCommonSettings("SimhubDataLogger", Settings);
            return _settingsPanel;
        }

        // ── File management ──────────────────────────────────────────────────

        private void EnsureWriter(PluginManager pluginManager, GameData data)
        {
            if (_headers == null)
            {
                _pluginProps = pluginManager.GetAllPropertiesNames()
                    .OrderBy(n => n)
                    .ToList();

                _headers = new List<string>();
                _headers.AddRange(StatusProps.Select(p => "GameData." + p.Name));
                _headers.AddRange(_pluginProps);
            }

            if (_writer != null) return;

            try
            {
                string dir = Path.IsPathRooted(Settings.OutputDirectory)
                    ? Settings.OutputDirectory
                    : Path.GetFullPath(Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        Settings.OutputDirectory));

                Directory.CreateDirectory(dir);

                string file = Path.Combine(dir,
                    DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".csv");

                _sessionId++;
                _currentLogFile = file;
                _writer = new StreamWriter(file, append: false);
                _headerWritten = false;
                _settingsPanel?.UpdateCurrentFile(file);

                SimHub.Logging.Current.Info("SimhubDataLogger: logging to " + file);
            }
            catch (Exception ex)
            {
                SimHub.Logging.Current.Error("SimhubDataLogger: cannot open log file: " + ex.Message);
            }
        }

        private void CloseWriter()
        {
            _writer?.Dispose();
            _writer = null;
            _headerWritten = false;
        }

        // ── Data helpers ─────────────────────────────────────────────────────

        private List<string> BuildRow(PluginManager pluginManager, GameData data)
        {
            var row = new List<string>(_headers.Count);

            foreach (var prop in StatusProps)
            {
                try { row.Add(Convert.ToString(prop.GetValue(data.NewData)) ?? ""); }
                catch { row.Add(""); }
            }

            foreach (var name in _pluginProps)
            {
                try { row.Add(Convert.ToString(pluginManager.GetPropertyValue(name)) ?? ""); }
                catch { row.Add(""); }
            }

            return row;
        }

        private static string CsvLine(IEnumerable<string> fields)
            => string.Join(",", fields.Select(EscapeCsv));

        private static string EscapeCsv(string v)
        {
            if (string.IsNullOrEmpty(v)) return "";
            if (v.Contains(",") || v.Contains("\"") || v.Contains("\n"))
                return "\"" + v.Replace("\"", "\"\"") + "\"";
            return v;
        }

        private static bool IsSimpleType(Type t)
        {
            if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Nullable<>))
                t = Nullable.GetUnderlyingType(t);
            return t.IsPrimitive || t == typeof(string) || t == typeof(decimal)
                || t == typeof(DateTime) || t == typeof(TimeSpan) || t.IsEnum;
        }
    }
}
