namespace VGame.Framework
{
	public static class LogManager
	{
		private static Microsoft.Extensions.Logging.ILogger globalLogger;

		private static string logFileName;

		private static string cachedLogPathRoot;

		private static ILoggerFactory loggerFactory;

		private static ILoggerFactory rndLoggerFactory;

		private static string[] levelShort;

		private static string LogPathRoot
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(109))
				{
					return WrappersManagerImpl.GetPatch(109).__Gen_Wrap_9();
				}
				if (string.IsNullOrEmpty(cachedLogPathRoot))
				{
					cachedLogPathRoot = Application.persistentDataPath;
				}
				return cachedLogPathRoot;
			}
		}

		public static Microsoft.Extensions.Logging.ILogger Logger
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(121))
				{
					return WrappersManagerImpl.GetPatch(121).__Gen_Wrap_63();
				}
				return globalLogger;
			}
		}

		static LogManager()
		{
			levelShort = new string[6] { "T", "D", "I", "W", "E", "C" };
			CreateLogger(LogLevel.Warning);
		}

		private static void CreateLogger(LogLevel level)
		{
			if (WrappersManagerImpl.IsPatched(110))
			{
				WrappersManagerImpl.GetPatch(110).__Gen_Wrap_27(level);
				return;
			}
			LogLevel level2 = level;
			loggerFactory = UnityLoggerFactory.Create((ILoggingBuilder builder) =>
			{
				builder.SetMinimumLevel(level2).AddZLoggerUnityDebug().AddZLoggerRollingFile((DateTimeOffset dt, int x) => $"{LogPathRoot}/game_{dt.ToLocalTime():yyyy-MM-dd_HH-mm-ss}_{x:000}.log", (DateTimeOffset x) => x.ToLocalTime().Date, 4096, (ZLoggerOptions x) =>
				{
					x.PrefixFormatter = (IBufferWriter<byte> writer, LogInfo info) =>
					{
						string arg = levelShort[(int)info.LogLevel];
						DateTimeOffset timestamp = info.Timestamp;
						ZString.Utf8Format(writer, "[{0}][{1}]", arg, timestamp.ToLocalTime().DateTime);
					};
				});
			});
			globalLogger = loggerFactory.CreateLogger("Global");
			globalLogger.ZLogInformation("-------------------- [Init] --------------------");
		}

		public static void ChangeLogLevel(LogLevel level)
		{
			if (WrappersManagerImpl.IsPatched(43))
			{
				WrappersManagerImpl.GetPatch(43).__Gen_Wrap_27(level);
				return;
			}
			Microsoft.Extensions.Logging.ILogger logger = globalLogger;
			Array array = (Array)(logger.GetType().GetProperty("MessageLoggers", BindingFlags.Instance | BindingFlags.Public)?.GetValue(logger));
			if (array == null)
			{
				return;
			}
			for (int i = 0; i < array.Length; i++)
			{
				object value = array.GetValue(i);
				PropertyInfo propertyInfo = value?.GetType().GetProperty("MinLevel");
				if (propertyInfo == null)
				{
					break;
				}
				propertyInfo.GetBackingField().SetValue(value, level);
				array.SetValue(value, i);
			}
		}

		private static FieldInfo GetBackingField(this PropertyInfo property)
		{
			if (WrappersManagerImpl.IsPatched(44))
			{
				return WrappersManagerImpl.GetPatch(44).__Gen_Wrap_26(property);
			}
			string name = "<" + property.Name + ">k__BackingField";
			return property.DeclaringType?.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
		}

		public static string CreateExceptionLessError(string message, StackTrace st)
		{
			if (WrappersManagerImpl.IsPatched(119))
			{
				return WrappersManagerImpl.GetPatch(119).__Gen_Wrap_16(message, st);
			}
			new Dictionary<string, string>
			{
				{ "message", message },
				{ "type", "System.Exception" },
				{ "stack_trace", "" }
			};
			new Dictionary<string, string>
			{
				{
					"date",
					DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss.fffK")
				},
				{ "type", "error" },
				{ "@user", "" }
			};
			return "";
		}

		public static string CreateExceptionLessLog()
		{
			if (WrappersManagerImpl.IsPatched(120))
			{
				return WrappersManagerImpl.GetPatch(120).__Gen_Wrap_9();
			}
			return "";
		}

		public static void ForwardUnityLog(string message)
		{
			if (WrappersManagerImpl.IsPatched(122))
			{
				WrappersManagerImpl.GetPatch(122).__Gen_Wrap_4(message);
			}
			else if (!UnityDebugLogProcessor.IsPosting)
			{
				UnityDebugLogProcessor.Suppress = true;
				try
				{
					Log.Info(message);
				}
				finally
				{
					UnityDebugLogProcessor.Suppress = false;
				}
			}
		}
	}
}
