namespace HelloWorldApp
{
    public class WorkerB : IWorker
    {
        private readonly INotifier _notifier;

        public WorkerB(INotifier notifier)
        {
            _notifier = notifier;
        }

        public void Process()
        {
            string msg = Utilities.Helper.FormatMessage("WorkerB", "Greetings from B");
            System.Console.WriteLine(msg);
            _notifier.Notify("WorkerB has finished processing.");
        }
    }
}
// WATCHER PING: Tue May 20 19:03:01 UTC 2025
// WATCHER PING: Tue May 20 19:35:47 UTC 2025
// WATCHER PING: Tue May 20 19:36:24 UTC 2025
// WATCHER PING: Tue May 20 19:37:29 UTC 2025
# Redis checksum verification started
# Redis checksum verification started
# Redis checksum verification started
