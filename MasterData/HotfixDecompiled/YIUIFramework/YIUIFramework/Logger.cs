namespace YIUIFramework
{
	public static class Logger
	{
		[IDTag(0)]
		public static void Log(object message)
		{
			if (WrappersManagerImpl.IsPatched(2410))
			{
				WrappersManagerImpl.GetPatch(2410).__Gen_Wrap_11(message);
			}
			else
			{
				ET.Log.LogInfo(message.ToString());
			}
		}

		[IDTag(1)]
		public static void Log(string format, params object[] args)
		{
			if (WrappersManagerImpl.IsPatched(2411))
			{
				WrappersManagerImpl.GetPatch(2411).__Gen_Wrap_12(format, args);
			}
			else
			{
				ET.Log.LogInfo(format, args);
			}
		}

		[IDTag(1)]
		public static void LogWarning(object message)
		{
			if (WrappersManagerImpl.IsPatched(2412))
			{
				WrappersManagerImpl.GetPatch(2412).__Gen_Wrap_11(message);
			}
			else
			{
				ET.Log.LogWarning(message.ToString());
			}
		}

		[IDTag(0)]
		public static void LogWarning(string format, params object[] args)
		{
			if (WrappersManagerImpl.IsPatched(878))
			{
				WrappersManagerImpl.GetPatch(878).__Gen_Wrap_12(format, args);
			}
			else
			{
				ET.Log.LogWarning(format, args);
			}
		}

		[IDTag(1)]
		public static void LogError(object message)
		{
			if (WrappersManagerImpl.IsPatched(1081))
			{
				WrappersManagerImpl.GetPatch(1081).__Gen_Wrap_11(message);
			}
			else
			{
				ET.Log.LogError(message);
			}
		}

		[IDTag(0)]
		public static void LogError(string format, params object[] args)
		{
			if (WrappersManagerImpl.IsPatched(868))
			{
				WrappersManagerImpl.GetPatch(868).__Gen_Wrap_12(format, args);
			}
			else
			{
				ET.Log.LogError(format, args);
			}
		}

		public static void LogErrorContext(UnityEngine.Object context, object message)
		{
			if (WrappersManagerImpl.IsPatched(880))
			{
				WrappersManagerImpl.GetPatch(880).__Gen_Wrap_12(context, message);
			}
			else
			{
				ET.Log.LogError(message);
			}
		}

		public static void LogWarningContext(UnityEngine.Object context, object message)
		{
			if (WrappersManagerImpl.IsPatched(2413))
			{
				WrappersManagerImpl.GetPatch(2413).__Gen_Wrap_12(context, message);
			}
			else
			{
				ET.Log.LogWarning(message.ToString());
			}
		}

		public static void LogErrorContextFormat(UnityEngine.Object context, string format, params object[] args)
		{
			if (WrappersManagerImpl.IsPatched(2414))
			{
				WrappersManagerImpl.GetPatch(2414).__Gen_Wrap_0(context, format, args);
			}
			else
			{
				ET.Log.LogError(format, args);
			}
		}

		[IDTag(2)]
		public static void LogError(UnityEngine.Object obj, object message)
		{
			if (WrappersManagerImpl.IsPatched(2415))
			{
				WrappersManagerImpl.GetPatch(2415).__Gen_Wrap_12(obj, message);
			}
			else
			{
				ET.Log.LogError(message);
			}
		}
	}
}
