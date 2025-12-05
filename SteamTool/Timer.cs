namespace SteamTool
{
    internal class Timer
    {
        private static DateTime? startTime;

        public static void Start()
        {
            startTime = DateTime.Now;
        }

        public static string GetElapsedTime()
        {
            if (startTime == null)
            {
                return "[!] Timer has not started.";
            }

            TimeSpan elapsed = DateTime.Now - startTime.Value;
            int hours = (int)elapsed.TotalHours;
            int minutes = elapsed.Minutes;

            return $"Elapsed Time: {hours} hour(s) and {minutes} minute(s)";
        }
    }
}
