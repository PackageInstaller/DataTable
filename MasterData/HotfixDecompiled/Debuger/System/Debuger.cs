namespace System
{
	public static class Debuger
	{
		public static bool EnableLog = true;

		public static bool EnableLogVerbose = false;

		public static bool EnableTime = true;

		public static bool EnableDate = false;

		public static bool EnableSave = false;

		public static bool EnableStack = false;

		public static bool EnableErrorStack = true;

		public static string LogFileDir = "";

		public static string LogFileName = "";

		public static string Prefix = "> ";

		public static StreamWriter LogFileWriter = null;

		private static IDebugerConsole m_console;

		private static Assembly ms_Assembly;

		public static void Init(string logFileDir = null, IDebugerConsole console = null)
		{
			LogFileDir = logFileDir;
			m_console = console;
			if (string.IsNullOrEmpty(LogFileDir))
			{
				LogFileDir = AppDomain.CurrentDomain.BaseDirectory + "/DebugerLog/";
			}
		}

		public static void Internal_Log(string msg, object context = null)
		{
			if (m_console != null)
			{
				m_console.Log(msg, context);
			}
			else
			{
				Console.WriteLine(msg);
			}
		}

		public static void Internal_LogWarning(string msg, object context = null)
		{
			if (m_console != null)
			{
				m_console.LogWarning(msg, context);
			}
			else
			{
				Console.WriteLine(msg);
			}
		}

		public static void Internal_LogError(string msg, object context = null)
		{
			if (m_console != null)
			{
				m_console.LogError(msg, context);
			}
			else
			{
				Console.WriteLine(msg);
			}
		}

		public static void Log(string message = "")
		{
			if (EnableLog)
			{
				message = GetLogText(GetLogCaller(bIncludeClassName: true), message);
				Internal_Log(Prefix + message);
				LogToFile("[I]" + message);
			}
		}

		public static void Log(object message)
		{
			if (EnableLog)
			{
				message = GetLogText(GetLogCaller(bIncludeClassName: true), message.ToString());
				Internal_Log(Prefix + message);
				LogToFile("[I]" + message);
			}
		}

		public static void Log(string format, params object[] args)
		{
			if (EnableLog)
			{
				string logText = GetLogText(GetLogCaller(bIncludeClassName: true), string.Format(format, args));
				Internal_Log(Prefix + logText);
				LogToFile("[I]" + logText);
			}
		}

		public static void Log(this ILogTag obj, string message = "")
		{
			if (EnableLog)
			{
				message = GetLogText(GetLogTag(obj), GetLogCaller(), message);
				Internal_Log(Prefix + message);
				LogToFile("[I]" + message);
			}
		}

		public static void Log(this ILogTag obj, string format, params object[] args)
		{
			if (EnableLog)
			{
				string logText = GetLogText(GetLogTag(obj), GetLogCaller(), string.Format(format, args));
				Internal_Log(Prefix + logText);
				LogToFile("[I]" + logText);
			}
		}

		[Conditional("ENABLE_LOG")]
		public static void LogVerbose(string message = "")
		{
			if (EnableLog && EnableLogVerbose)
			{
				message = GetLogText(GetLogCaller(bIncludeClassName: true), message);
				Internal_Log(Prefix + message);
				LogToFile("[I]" + message);
			}
		}

		[Conditional("ENABLE_LOG")]
		public static void LogVerbose(object message)
		{
			if (EnableLog && EnableLogVerbose)
			{
				message = GetLogText(GetLogCaller(bIncludeClassName: true), message.ToString());
				Internal_Log(Prefix + message);
				LogToFile("[I]" + message);
			}
		}

		[Conditional("ENABLE_LOG")]
		public static void LogVerbose(string format, params object[] args)
		{
			if (EnableLog && EnableLogVerbose)
			{
				string logText = GetLogText(GetLogCaller(bIncludeClassName: true), string.Format(format, args));
				Internal_Log(Prefix + logText);
				LogToFile("[I]" + logText);
			}
		}

		[Conditional("ENABLE_LOG")]
		public static void LogVerbose(this ILogTag obj, string message = "")
		{
			if (EnableLog && EnableLogVerbose)
			{
				message = GetLogText(GetLogTag(obj), GetLogCaller(), message);
				Internal_Log(Prefix + message);
				LogToFile("[I]" + message);
			}
		}

		[Conditional("ENABLE_LOG")]
		public static void LogVerbose(this ILogTag obj, string format, params object[] args)
		{
			if (EnableLog && EnableLogVerbose)
			{
				string logText = GetLogText(GetLogTag(obj), GetLogCaller(), string.Format(format, args));
				Internal_Log(Prefix + logText);
				LogToFile("[I]" + logText);
			}
		}

		public static void LogWarning(string message)
		{
			message = GetLogText(GetLogCaller(bIncludeClassName: true), message);
			Internal_LogWarning(Prefix + message);
			LogToFile("[W]" + message);
		}

		public static void LogWarning(object message)
		{
			message = GetLogText(GetLogCaller(bIncludeClassName: true), message.ToString());
			Internal_LogWarning(Prefix + message);
			LogToFile("[W]" + message);
		}

		public static void LogWarning(string format, params object[] args)
		{
			string logText = GetLogText(GetLogCaller(bIncludeClassName: true), string.Format(format, args));
			Internal_LogWarning(Prefix + logText);
			LogToFile("[W]" + logText);
		}

		public static void LogWarning(this ILogTag obj, string message)
		{
			message = GetLogText(GetLogTag(obj), GetLogCaller(), message);
			Internal_LogWarning(Prefix + message);
			LogToFile("[W]" + message);
		}

		public static void LogWarning(this ILogTag obj, string format, params object[] args)
		{
			string logText = GetLogText(GetLogTag(obj), GetLogCaller(), string.Format(format, args));
			Internal_LogWarning(Prefix + logText);
			LogToFile("[W]" + logText);
		}

		public static void LogError(string message)
		{
			message = GetLogText(GetLogCaller(bIncludeClassName: true), message);
			Internal_LogError(Prefix + message);
			LogToFile("[E]" + message, EnableErrorStack);
		}

		public static void LogError(object message)
		{
			message = GetLogText(GetLogCaller(bIncludeClassName: true), message.ToString());
			Internal_LogError(Prefix + message);
			LogToFile("[E]" + message, EnableErrorStack);
		}

		public static void LogError(string format, params object[] args)
		{
			string logText = GetLogText(GetLogCaller(bIncludeClassName: true), string.Format(format, args));
			Internal_LogError(Prefix + logText);
			LogToFile("[E]" + logText, EnableErrorStack);
		}

		public static void LogError(this ILogTag obj, string message)
		{
			message = GetLogText(GetLogTag(obj), GetLogCaller(), message);
			Internal_LogError(Prefix + message);
			LogToFile("[E]" + message, EnableErrorStack);
		}

		public static void LogError(this ILogTag obj, string format, params object[] args)
		{
			string logText = GetLogText(GetLogTag(obj), GetLogCaller(), string.Format(format, args));
			Internal_LogError(Prefix + logText);
			LogToFile("[E]" + logText, EnableErrorStack);
		}

		private static string GetLogText(string tag, string methodName, string message)
		{
			string text = "";
			if (EnableDate)
			{
				text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " ";
			}
			else if (EnableTime)
			{
				text = DateTime.Now.ToString("HH:mm:ss.fff") + " ";
			}
			return text + tag + "::" + methodName + "() " + message;
		}

		private static string GetLogText(string caller, string message)
		{
			string text = "";
			if (EnableDate)
			{
				text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " ";
			}
			else if (EnableTime)
			{
				text = DateTime.Now.ToString("HH:mm:ss.fff") + " ";
			}
			return text + caller + "() " + message;
		}

		private static string GetLogTag(ILogTag obj)
		{
			return obj.LOG_TAG;
		}

		private static string GetLogCaller(bool bIncludeClassName = false)
		{
			StackTrace stackTrace = new StackTrace(2, fNeedFileInfo: false);
			if (stackTrace != null)
			{
				if (null == ms_Assembly)
				{
					ms_Assembly = typeof(Debuger).Assembly;
				}
				for (int i = 0; i < stackTrace.FrameCount; i++)
				{
					MethodBase method = stackTrace.GetFrame(i).GetMethod();
					if (method.Module.Assembly != ms_Assembly)
					{
						if (bIncludeClassName)
						{
							return method.DeclaringType.Name + "::" + method.Name;
						}
						return method.Name;
					}
				}
			}
			return "";
		}

		public static string CheckLogFileDir()
		{
			if (string.IsNullOrEmpty(LogFileDir))
			{
				Internal_LogError("Debuger::CheckLogFileDir() LogFileDir is NULL!");
				return "";
			}
			try
			{
				if (!Directory.Exists(LogFileDir))
				{
					Directory.CreateDirectory(LogFileDir);
				}
			}
			catch (Exception ex)
			{
				Internal_LogError("Debuger::CheckLogFileDir() " + ex.Message + ex.StackTrace);
				return "";
			}
			return LogFileDir;
		}

		public static string GenLogFileName()
		{
			return DateTime.Now.GetDateTimeFormats('s')[0].ToString().Replace("-", "_").Replace(":", "_")
				.Replace(" ", "") + ".log";
		}

		private static void LogToFile(string message, bool EnableStack = false)
		{
			if (!EnableSave)
			{
				return;
			}
			if (LogFileWriter == null)
			{
				LogFileName = GenLogFileName();
				LogFileDir = CheckLogFileDir();
				if (string.IsNullOrEmpty(LogFileDir))
				{
					return;
				}
				string path = LogFileDir + LogFileName;
				try
				{
					LogFileWriter = File.AppendText(path);
					LogFileWriter.AutoFlush = true;
				}
				catch (Exception ex)
				{
					LogFileWriter = null;
					Internal_LogError("Debuger::LogToFile() " + ex.Message + ex.StackTrace);
					return;
				}
			}
			if (LogFileWriter == null)
			{
				return;
			}
			try
			{
				LogFileWriter.WriteLine(message);
				if (EnableStack || Debuger.EnableStack)
				{
					StackTrace stackTrace = new StackTrace(2, fNeedFileInfo: false);
					LogFileWriter.WriteLine(stackTrace.ToString());
				}
			}
			catch (Exception)
			{
			}
		}
	}
}
