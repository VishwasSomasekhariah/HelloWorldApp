namespace HelloWorldApp
{
    public class WorkerA : IWorker
    {
        private readonly INotifier _notifier;

        public WorkerA(INotifier notifier)
        {
            _notifier = notifier;
        }

        public void Process()
        {
            string msg = Utilities.Helper.FormatMessage("WorkerA", "Hello from A");
            System.Console.WriteLine(msg);
            _notifier.Notify("WorkerA has finished processing.");
        }
    }
}
