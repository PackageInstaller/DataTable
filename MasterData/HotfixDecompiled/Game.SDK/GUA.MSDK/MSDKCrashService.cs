namespace GUA.MSDK
{
	public class MSDKCrashService : ICrashService
	{
		public static readonly MSDKCrashService Instance = new MSDKCrashService();

		public event OnStringRetEventHandler<GUABaseResult> CrashBaseRetEvents;

		private MSDKCrashService()
		{
			MSDKCrash.CrashBaseRetEvent += OnGUACrashCallbackMessage;
			MSDKCrash.CrashBaseRetEvent += OnGUACrashCallbackData;
		}

		public void LogInfo(int level, string tag, string log)
		{
			MSDKCrash.LogInfo(DataConverter.getLevel(level), tag, log);
		}

		public void SetUserValue(string k, string v)
		{
			MSDKCrash.SetUserValue(k, v);
		}

		public void SetUserId(string userId)
		{
			MSDKCrash.SetUserId(userId);
		}

		public void SetCrashCallback()
		{
			MSDKCrash.SetCrashCallback();
		}

		public void InitCrash()
		{
			MSDKCrash.InitCrash();
		}

		public void SetAutoReportLogLevel(int level)
		{
			MSDKCrash.SetAutoReportLogLevel(level);
		}

		public void ReportException(int type, string exceptionName, string exceptionMsg, string exceptionStack, Dictionary<string, string> extInfo)
		{
			MSDKCrash.ReportException(type, exceptionName, exceptionMsg, exceptionStack, extInfo);
		}

		public void CloseCrashReport()
		{
			MSDKCrash.CloseCrashReport();
		}

		private string OnGUACrashCallbackMessage(MSDKBaseRet msdkRet)
		{
			GUABaseResult gUABaseResult = DataConverter.ConvertToGUA(msdkRet);
			MSDKLog.Log("OnGUACrashCallbackMessage  json= " + gUABaseResult);
			if (CrashBaseRetEvents != null)
			{
				try
				{
					return CrashBaseRetEvents(gUABaseResult);
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
				}
			}
			else
			{
				MSDKLog.LogError("No callback for OnGUACrashCallbackMessage !");
			}
			return "";
		}

		private string OnGUACrashCallbackData(MSDKBaseRet msdkRet)
		{
			GUABaseResult gUABaseResult = DataConverter.ConvertToGUA(msdkRet);
			MSDKLog.Log("OnGUACrashCallbackData  json= " + gUABaseResult);
			if (CrashBaseRetEvents != null)
			{
				try
				{
					return CrashBaseRetEvents(gUABaseResult);
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
				}
			}
			else
			{
				MSDKLog.LogError("No callback for OnGUACrashCallbackData !");
			}
			return "";
		}
	}
}
