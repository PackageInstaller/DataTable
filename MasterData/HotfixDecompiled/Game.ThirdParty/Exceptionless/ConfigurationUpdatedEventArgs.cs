namespace Exceptionless
{
	public class ConfigurationUpdatedEventArgs : EventArgs
	{
		public ClientConfiguration Configuration { get; private set; }

		public ConfigurationUpdatedEventArgs(ClientConfiguration configuration)
		{
			Configuration = configuration;
		}
	}
}
