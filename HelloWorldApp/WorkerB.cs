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
