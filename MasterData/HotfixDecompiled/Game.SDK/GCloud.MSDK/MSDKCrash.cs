namespace GCloud.MSDK
{
	public class MSDKCrash
	{
		public static event OnMSDKStringRetEventHandler<MSDKBaseRet> CrashBaseRetEvent;

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void logInfoAdapter(int level, [MarshalAs(UnmanagedType.LPStr)] string tag, [MarshalAs(UnmanagedType.LPStr)] string log);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void setUserValueAdapter([MarshalAs(UnmanagedType.LPStr)] string k, [MarshalAs(UnmanagedType.LPStr)] string v);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void reportExceptionAdapter(int type, [MarshalAs(UnmanagedType.LPStr)] string exceptionName, [MarshalAs(UnmanagedType.LPStr)] string exceptionMsg, [MarshalAs(UnmanagedType.LPStr)] string exceptionStack, [MarshalAs(UnmanagedType.LPStr)] string paramsJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void unityCrashCallback();

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void setUserIdAdapter([MarshalAs(UnmanagedType.LPStr)] string userId);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void closeCrashReportAdapter();

		public static void LogInfo(MSDKCrashLevel level, string tag, string log)
		{
			try
			{
				int level2 = (int)level;
				MSDKLog.Log("LogInfo  level=" + level2 + " tag=" + tag + " log=" + log);
				logInfoAdapter(level2, tag, log);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("LogInfo with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetUserValue(string k, string v)
		{
			try
			{
				MSDKLog.Log("SetUserValue  key=" + k + " value=" + v);
				setUserValueAdapter(k, v);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("SetUserValue with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetUserId(string userId)
		{
			try
			{
				MSDKLog.Log("SetUserId userId = " + userId);
				setUserIdAdapter(userId);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("SetUserId with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void CloseCrashReport()
		{
			try
			{
				MSDKLog.Log("Close Crash Report = ");
				closeCrashReportAdapter();
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("Close Crash Report with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetCrashCallback()
		{
			unityCrashCallback();
		}

		public static void InitCrash()
		{
			if (!MSDKTools.GetConfig("CRASH_REPORT_ENABLE", defValue: false))
			{
				return;
			}
			string[] array = MSDKTools.GetConfig("CRASH_REPORT_CHANNEL", "Bugly").Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				if (string.IsNullOrEmpty(array[i]))
				{
					continue;
				}
				try
				{
					Assembly executingAssembly = Assembly.GetExecutingAssembly();
					string text = "GCloud.MSDK.MSDK" + array[i] + "Crash";
					string text2 = "Init";
					UnityEngine.Debug.Log("Init Crash, channel= " + text);
					Type type = executingAssembly.GetType(text, throwOnError: true, ignoreCase: true);
					if (type != null)
					{
						MethodInfo method = type.GetMethod(text2, BindingFlags.Static | BindingFlags.Public);
						if (method != null)
						{
							method.Invoke(null, new object[0]);
						}
						else
						{
							MSDKLog.LogError("cannot get this method, methodName=" + text2);
						}
					}
					else
					{
						MSDKLog.LogError("current className is wrong,className=" + text);
					}
				}
				catch (Exception ex)
				{
					MSDKLog.LogError("InitCrash failed " + ex.StackTrace);
				}
			}
		}

		public static void SetAutoReportLogLevel(int level)
		{
			MSDKLog.Log("SetAutoReportLogLevel, level= " + Convert.ToString(level));
			if (!MSDKTools.GetConfig("CRASH_REPORT_ENABLE", defValue: false))
			{
				return;
			}
			string[] array = MSDKTools.GetConfig("CRASH_REPORT_CHANNEL", "Bulgy").Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				if (string.IsNullOrEmpty(array[i]))
				{
					continue;
				}
				try
				{
					Assembly executingAssembly = Assembly.GetExecutingAssembly();
					string text = "GCloud.MSDK.MSDK" + array[i] + "Crash";
					string text2 = "SetAutoReportLogLevel";
					UnityEngine.Debug.Log("Set report level, channel= " + text);
					Type type = executingAssembly.GetType(text, throwOnError: true, ignoreCase: true);
					if (type != null)
					{
						MethodInfo method = type.GetMethod(text2, BindingFlags.Static | BindingFlags.Public);
						if (method != null)
						{
							method.Invoke(null, new object[1] { level });
						}
						else
						{
							MSDKLog.LogError("cannot get this method, methodName= " + text2);
						}
					}
					else
					{
						MSDKLog.LogError("cannot get type, className= " + text + " methodName= " + text2);
					}
				}
				catch (Exception ex)
				{
					MSDKLog.LogError("SetAutoReportLogLevel failed " + ex.StackTrace);
				}
			}
		}

		internal static string OnCrashCallbackMessage(string json)
		{
			MSDKLog.Log("OnCrashCallbackMessage  json= " + json);
			if (CrashBaseRetEvent != null)
			{
				MSDKBaseRet ret = new MSDKBaseRet(json);
				try
				{
					return CrashBaseRetEvent(ret);
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
				}
			}
			else
			{
				MSDKLog.LogError("No callback for OnCrashCallbackMessage !");
			}
			return "";
		}

		internal static string OnCrashCallbackData(string json)
		{
			MSDKLog.Log("OnCrashCallbackData  json= " + json);
			if (CrashBaseRetEvent != null)
			{
				MSDKBaseRet ret = new MSDKBaseRet(json);
				try
				{
					return CrashBaseRetEvent(ret);
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
				}
			}
			else
			{
				MSDKLog.LogError("No callback for OnCrashCallbackData !");
			}
			return "";
		}

		public static void ReportException(int type, string exceptionName, string exceptionMsg, string exceptionStack, Dictionary<string, string> extInfo)
		{
			try
			{
				string paramsJson = global::GCloud.MSDK.MiniJSON.Json.Serialize(extInfo);
				reportExceptionAdapter(type, exceptionName, exceptionMsg, exceptionStack, paramsJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("ReportException with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}
	}
}
