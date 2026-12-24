namespace GCloud
{
	public class ADebug
	{
		public enum LogPriority
		{
			Info,
			Event,
			Error,
			None
		}

		public class LogPluginGCloud : ApolloObject, ILogger
		{
			public LogPluginGCloud()
				: base(reflectible: false, acceptMonoBehaviour: true)
			{
				LogManager.Instance.Register(this);
			}

			private void writeToFile(string log)
			{
			}

			private string formatMessage(object message)
			{
				return DateTime.Now.ToString("[yyyy-MM-dd HH:mm:ss:fff] ") + message;
			}

			public override void OnDisable()
			{
			}

			public void Log(object message)
			{
				string log = formatMessage(message);
				UnityEngine.Debug.Log(message);
				writeToFile(log);
			}

			public void LogError(object message)
			{
				string log = formatMessage(message);
				UnityEngine.Debug.LogError(message);
				writeToFile(log);
			}

			public void LogException(Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
				writeToFile(exception.ToString());
			}
		}

		private class LogPluginSample : ILogger
		{
			public LogPluginSample()
			{
				LogManager.Instance.Register(this);
			}

			public void Log(object message)
			{
				Console.WriteLine("you need to implement this log Func");
			}

			public void LogError(object message)
			{
				Console.WriteLine("you need to implement this LogError Func");
			}

			public void LogException(Exception exception)
			{
				Console.WriteLine("you need to implement this LogException Func");
			}
		}

		public static LogPriority Level = LogPriority.Info;

		private static LogPluginGCloud gcloudDefaultLogger = new LogPluginGCloud();

		[Conditional("DEBUG")]
		public static void SetLogFile(bool enableLogFile)
		{
			LogManager.Instance.EnableLogFile = enableLogFile;
		}

		[Conditional("DEBUG")]
		public static void Log(object message)
		{
			if (Level <= LogPriority.Info)
			{
				LogManager.Instance.Log(message);
			}
		}

		[Conditional("DEBUG")]
		public static void LogEvent(object message)
		{
			if (Level <= LogPriority.Event)
			{
				LogManager.Instance.Log(message);
			}
		}

		[Conditional("DEBUG")]
		public static void LogError(object message)
		{
			if (Level <= LogPriority.Error)
			{
				LogManager.Instance.LogError(message);
			}
		}

		[Conditional("DEBUG")]
		public static void LogException(Exception exception)
		{
			if (Level <= LogPriority.Error)
			{
				LogManager.Instance.LogException(exception);
			}
		}

		[Conditional("DEBUG")]
		public static void LogHex(string prefix, byte[] data, int len = -1)
		{
			if (Level <= LogPriority.Info && data != null)
			{
				if (len == -1)
				{
					len = data.Length;
				}
				string text = "";
				for (int i = 0; i < len; i++)
				{
					text = text + "0x" + data[i].ToString("X") + " ";
				}
			}
		}
	}
}
