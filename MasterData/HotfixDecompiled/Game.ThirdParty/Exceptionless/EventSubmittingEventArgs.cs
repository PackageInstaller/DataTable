namespace Exceptionless
{
	public class EventSubmittingEventArgs : EventSubmissionEventArgsBase
	{
		public bool Cancel { get; set; }

		public EventSubmittingEventArgs(ExceptionlessClient client, Event data, ContextData pluginContextData)
			: base(client, data, pluginContextData)
		{
		}
	}
}
