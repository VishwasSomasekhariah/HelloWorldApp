namespace HelloWorldApp
{
    public class WorkerC : IWorker
    {
        private readonly INotifier _notifier;

        public WorkerC(INotifier notifier)
        {
            _notifier = notifier;
        }

        public void Process()
        {
            string msg = Utilities.Helper.FormatMessage("WorkerC", "Hi there, C here");
            System.Console.WriteLine(msg);
            _notifier.Notify("WorkerC has finished processing.");
        }
    }
}
