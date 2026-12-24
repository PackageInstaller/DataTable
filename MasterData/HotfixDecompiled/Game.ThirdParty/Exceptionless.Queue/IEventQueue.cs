namespace Exceptionless.Queue
{
	public interface IEventQueue : IDisposable
	{
		event EventHandler<EventsPostedEventArgs> EventsPosted;

		void Enqueue(Event ev);

		Task ProcessAsync();

		void SuspendProcessing(TimeSpan? duration = null, bool discardFutureQueuedItems = false, bool clearQueue = false);
	}
}
