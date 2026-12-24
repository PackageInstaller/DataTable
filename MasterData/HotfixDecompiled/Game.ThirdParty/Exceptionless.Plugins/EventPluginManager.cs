namespace Exceptionless.Plugins
{
	public static class EventPluginManager
	{
		public static void Run(EventPluginContext context)
		{
			foreach (IEventPlugin item in context.Client.Configuration.Plugins.Select((ExceptionlessConfiguration.PluginRegistration e) => e.Plugin))
			{
				try
				{
					item.Run(context);
					if (context.Cancel)
					{
						context.Log.FormattedInfo(item.GetType(), "Event submission cancelled by plugin: refid={0} type={1} message={2}", context.Event.ReferenceId, context.Event.Type, context.Event.Message);
						break;
					}
				}
				catch (Exception ex)
				{
					context.Log.FormattedError(typeof(EventPluginManager), ex, "An error occurred while running {0}.Run(): {1}", item.GetType().FullName, ex.Message);
				}
			}
		}

		public static void AddDefaultPlugins(ExceptionlessConfiguration config)
		{
		}
	}
}
