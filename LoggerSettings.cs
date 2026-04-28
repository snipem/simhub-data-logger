namespace SimhubDataLogger
{
    public class LoggerSettings
    {
        public string OutputDirectory { get; set; } = @"..\SimhubDataLog";
        public bool LogOnLap { get; set; } = true;
        public int LogIntervalMs { get; set; } = 0;   // 0 = disabled
    }
}
