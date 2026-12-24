namespace Exceptionless.Queue
{
	public class EventsPostedEventArgs : EventArgs
	{
		public SubmissionResponse Response { get; set; }

		public ICollection<Event> Events { get; set; }
	}
}
