using System;

namespace SimhubDataLogger
{
    public class LogEntry
    {
        public string Kind { get; }        // "Lap" | "Reset" | "GameChange" | "Error"
        public string SessionDisplay { get; }
        public string LapDisplay { get; }
        public string Game { get; }
        public string Note { get; }
        public DateTime Timestamp { get; }

        public LogEntry(string kind, int? sessionId, int? lap, string game, string note, DateTime timestamp)
        {
            Kind = kind;
            SessionDisplay = sessionId?.ToString() ?? "—";
            LapDisplay = lap?.ToString() ?? "—";
            Game = game ?? "";
            Note = note ?? "";
            Timestamp = timestamp;
        }

        public static LogEntry Lap(int sessionId, int lap, string game)
            => new LogEntry("Lap", sessionId, lap, game, "", DateTime.Now);

        public static LogEntry Reset(string game, string reason)
            => new LogEntry("Reset", null, null, game, reason, DateTime.Now);

        public static LogEntry GameChange(string newGame, string oldGame)
            => new LogEntry("Game", null, null, newGame, $"was: {oldGame}", DateTime.Now);

        public static LogEntry Error(string game, string message)
            => new LogEntry("Error", null, null, game, message, DateTime.Now);
    }
}
