using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using WinForms = System.Windows.Forms;

namespace SimhubDataLogger
{
    public partial class SettingsPanel : UserControl
    {
        private LoggerSettings _settings;
        private bool _suppress;
        private readonly ObservableCollection<LogEntry> _logEntries = new ObservableCollection<LogEntry>();

        public event Action SettingsChanged;

        public SettingsPanel()
        {
            InitializeComponent();
            dgLog.ItemsSource = _logEntries;
        }

        public void Bind(LoggerSettings settings)
        {
            _settings = settings;
            _suppress = true;
            txtOutputDir.Text = settings.OutputDirectory;
            chkLogOnLap.IsChecked = settings.LogOnLap;
            txtIntervalMs.Text = settings.LogIntervalMs > 0 ? settings.LogIntervalMs.ToString() : "";
            UpdateIntervalWarning(settings.LogIntervalMs);
            _suppress = false;
        }

        public void UpdateCurrentFile(string path)
        {
            txtCurrentFile.Text = string.IsNullOrEmpty(path)
                ? "(none yet — starts on first completed lap)"
                : path;
        }

        public void PopulateLog(IEnumerable<LogEntry> entries)
        {
            _logEntries.Clear();
            foreach (var e in entries)
                _logEntries.Add(e);
        }

        public void AddLogEntry(LogEntry entry)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                _logEntries.Add(entry);
                while (_logEntries.Count > 50)
                    _logEntries.RemoveAt(0);
                dgLog.ScrollIntoView(entry);
            }));
        }

        private void TxtOutputDir_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_suppress || _settings == null) return;
            _settings.OutputDirectory = txtOutputDir.Text;
            SettingsChanged?.Invoke();
        }

        private void ChkLogOnLap_Changed(object sender, RoutedEventArgs e)
        {
            if (_suppress || _settings == null) return;
            _settings.LogOnLap = chkLogOnLap.IsChecked == true;
            SettingsChanged?.Invoke();
        }

        private void TxtIntervalMs_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_suppress || _settings == null) return;

            int ms = 0;
            int.TryParse(txtIntervalMs.Text, out ms);
            if (ms < 0) ms = 0;

            _settings.LogIntervalMs = ms;

            if (ms > 0)
            {
                // Interval overrides lap mode — clear the checkbox
                _suppress = true;
                chkLogOnLap.IsChecked = false;
                _settings.LogOnLap = false;
                _suppress = false;
            }

            UpdateIntervalWarning(ms);
            SettingsChanged?.Invoke();
        }

        private void UpdateIntervalWarning(int ms)
        {
            if (ms > 0)
            {
                runIntervalMs.Text = ms.ToString();
                pnlIntervalWarning.Visibility = System.Windows.Visibility.Visible;
            }
            else
            {
                pnlIntervalWarning.Visibility = System.Windows.Visibility.Collapsed;
            }
        }

        private void BtnBrowse_Click(object sender, RoutedEventArgs e)
        {
            using (var dlg = new WinForms.FolderBrowserDialog())
            {
                dlg.Description = "Select output directory for SimHub data logs";
                dlg.SelectedPath = _settings?.OutputDirectory ?? "";
                dlg.ShowNewFolderButton = true;

                if (dlg.ShowDialog() == WinForms.DialogResult.OK)
                    txtOutputDir.Text = dlg.SelectedPath;
            }
        }
    }
}
