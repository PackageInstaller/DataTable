namespace Exceptionless.Plugins
{
	public interface IEventPlugin
	{
		void Run(EventPluginContext context);
	}
}
