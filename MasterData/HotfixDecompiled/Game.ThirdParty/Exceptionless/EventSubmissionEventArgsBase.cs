namespace Exceptionless
{
	public abstract class EventSubmissionEventArgsBase : EventArgs
	{
		public ExceptionlessClient Client { get; private set; }

		public Event Event { get; private set; }

		public ContextData PluginContextData { get; private set; }

		public bool IsUnhandledError
		{
			get
			{
				if (PluginContextData != null)
				{
					return PluginContextData.IsUnhandledError;
				}
				return false;
			}
		}

		protected EventSubmissionEventArgsBase(ExceptionlessClient client, Event data, ContextData pluginContextData)
		{
			Client = client;
			Event = data;
			PluginContextData = pluginContextData;
		}
	}
}
