namespace GCloud
{
	public class LogManager
	{
		private List<ILogger> pluginCollection = new List<ILogger>();

		private bool enableLogFile;

		public static LogManager Instance = new LogManager();

		public bool EnableLogFile
		{
			get
			{
				return enableLogFile;
			}
			set
			{
				enableLogFile = value;
			}
		}

		private LogManager()
		{
		}

		public void Register(ILogger plugin)
		{
			if (plugin == null)
			{
				throw new Exception("plugin instance could not be null");
			}
			if (!pluginCollection.Contains(plugin))
			{
				pluginCollection.Add(plugin);
			}
		}

		public void Log(object message)
		{
			foreach (ILogger item in pluginCollection)
			{
				item.Log(message);
			}
		}

		public void LogError(object message)
		{
			foreach (ILogger item in pluginCollection)
			{
				item.LogError(message);
			}
		}

		public void LogException(Exception message)
		{
			foreach (ILogger item in pluginCollection)
			{
				item.LogException(message);
			}
		}
	}
}
