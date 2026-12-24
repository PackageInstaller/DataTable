namespace Exceptionless.Models
{
	public class ClientConfiguration
	{
		public int Version { get; set; }

		public SettingsDictionary Settings { get; private set; }

		public ClientConfiguration()
		{
			Settings = new SettingsDictionary();
		}

		public void IncrementVersion()
		{
			Version++;
		}
	}
}
