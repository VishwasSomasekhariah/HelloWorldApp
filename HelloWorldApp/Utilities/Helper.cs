namespace HelloWorldApp.Utilities
{
    public static class Helper
    {
        public static string FormatMessage(string workerName, string text)
        {
            return $"[{workerName}] {text}";
        }
    }
}
