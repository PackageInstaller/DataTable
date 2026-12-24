namespace Exceptionless
{
	public static class ExceptionExtensions
	{
		public static EventBuilder ToExceptionless(this Exception exception, ContextData pluginContextData = null, ExceptionlessClient client = null)
		{
			if (client == null)
			{
				client = ExceptionlessClient.Default;
			}
			if (pluginContextData == null)
			{
				pluginContextData = new ContextData();
			}
			pluginContextData.SetException(exception);
			return client.CreateEvent(pluginContextData).SetType("error");
		}

		public static EventBuilder ToExceptionless(this Exception exception, ExceptionlessClient client)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			ContextData contextData = new ContextData();
			contextData.SetException(exception);
			return client.CreateEvent(contextData).SetType("error");
		}
	}
}
