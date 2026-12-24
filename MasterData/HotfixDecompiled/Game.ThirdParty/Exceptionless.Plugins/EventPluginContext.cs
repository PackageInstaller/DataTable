namespace Exceptionless.Plugins
{
	public class EventPluginContext
	{
		public ExceptionlessClient Client { get; private set; }

		public Event Event { get; private set; }

		public IDependencyResolver Resolver => Client.Configuration.Resolver;

		public ContextData ContextData { get; private set; }

		public IExceptionlessLog Log => Resolver.GetLog();

		public bool Cancel { get; set; }

		public EventPluginContext(ExceptionlessClient client, Event ev, ContextData contextData = null)
		{
			Client = client;
			Event = ev;
			ContextData = contextData ?? new ContextData();
		}
	}
}
