namespace COSXML.Log
{
	public sealed class QLog
	{
		private static string timeFormat = "yyyy-MM-dd HH:mm:ss.fff";

		private static Process currentProcess = Process.GetCurrentProcess();

		private static List<ILog> logImplList = new List<ILog>();

		private static Level level = Level.V;

		public static void SetLogLevel(Level level)
		{
			QLog.level = level;
		}

		public static void AddLogAdapter(ILog log)
		{
			foreach (ILog logImpl in logImplList)
			{
				if (logImpl.GetType().Name == log.GetType().Name)
				{
					return;
				}
			}
			logImplList.Add(log);
		}

		public static void Verbose(string tag, string message)
		{
			Verbose(tag, message, null);
		}

		public static void Verbose(string tag, string message, Exception exception)
		{
			if (Level.V >= level)
			{
				Print(Level.V, tag, message, exception);
			}
		}

		public static void Debug(string tag, string message)
		{
			Debug(tag, message, null);
		}

		public static void Debug(string tag, string message, Exception exception)
		{
			if (Level.D >= level)
			{
				Print(Level.D, tag, message, exception);
			}
		}

		public static void Info(string tag, string message)
		{
			Info(tag, message, null);
		}

		public static void Info(string tag, string message, Exception exception)
		{
			if (Level.I >= level)
			{
				Print(Level.I, tag, message, exception);
			}
		}

		public static void Warn(string tag, string message)
		{
			Warn(tag, message, null);
		}

		public static void Warn(string tag, string message, Exception exception)
		{
			if (Level.W >= level)
			{
				Print(Level.W, tag, message, exception);
			}
		}

		public static void Error(string tag, string message)
		{
			Error(tag, message, null);
		}

		public static void Error(string tag, string message, Exception exception)
		{
			if (Level.E >= level)
			{
				Print(Level.E, tag, message, exception);
			}
		}

		private static void Print(Level level, string tag, string message, Exception exception)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(DateTime.Now.ToString(timeFormat)).Append(" ").Append(Thread.CurrentThread.ManagedThreadId)
				.Append("-")
				.Append(currentProcess.Id)
				.Append(" ")
				.Append(level.ToString())
				.Append("/")
				.Append(tag)
				.Append(": ")
				.Append(message);
			if (exception != null)
			{
				stringBuilder.Append("\n Exception:\n").Append(exception.ToString());
			}
			stringBuilder.Append("\r\n");
			foreach (ILog logImpl in logImplList)
			{
				logImpl.PrintLog(stringBuilder.ToString());
			}
		}
	}
}
