namespace GUA.MSDK
{
	public class MSDKReportService : IReportService
	{
		public static readonly MSDKReportService Instance = new MSDKReportService();

		public event OnResultHandler<GUADeviceLevelResult> DeviceLevelResultEvents;

		public bool InitReport(string channel)
		{
			return MSDKReport.Init(channel);
		}

		public void ReportEvent(string eventName, Dictionary<string, string> paramsDic, string spChannels = "", bool isRealTime = true)
		{
			MSDKReport.ReportEvent(eventName, paramsDic, spChannels, isRealTime);
		}

		public void SetPushToken(string pushToken)
		{
			MSDKReport.SetPushToken(pushToken);
		}

		public string GetInstanceID(string channel)
		{
			return MSDKReport.GetInstanceID(channel);
		}

		public void ReportRevenue(string eventName, Dictionary<string, string> paramsDic, string currency, string revenueValue, string specificChannel = "", string extraJson = "{}")
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void ReportBinary(string eventName, string data, int length, string specificChannel)
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void FlushINTLEvents()
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void StartTraceRoute(string id)
		{
			MSDKLog.Log("Waring : function not support");
		}

		public string StopTraceRoute()
		{
			MSDKLog.Log("Waring : function not support");
			return "";
		}

		public void MarkSessionLoad(string sessionName, string extra_json)
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void SetSessionExtraParam(string extra_json)
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void MarkSessionClosed()
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void PostNetworkLatencyInSession(int latencyMs)
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void ReportCustomEventStep(string eventName, uint step, string stepName, bool result, int errorCode = 0, string paramsJson = "{}")
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void ReportLoginStep(uint step, string stepName, bool result, int errorCode = 0, string paramsJson = "{}")
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void ReportPayStep(uint step, string stepName, bool result, int errorCode = 0, string paramsJson = "{}")
		{
			MSDKLog.Log("Waring : function not support");
		}

		public int GetDeviceLevel()
		{
			MSDKLog.Log("Waring : function not support");
			return 0;
		}

		public void QueryDeviceLevel()
		{
			MSDKLog.Log("Waring : function not support");
			if (DeviceLevelResultEvents != null)
			{
				GUADeviceLevelResult gUADeviceLevelResult = new GUADeviceLevelResult();
				gUADeviceLevelResult.MethodId = 10702;
				gUADeviceLevelResult.RetCode = 7;
				gUADeviceLevelResult.RetMsg = "IReportService.QueryDeviceLevel is not support";
				DeviceLevelResultEvents(gUADeviceLevelResult);
			}
		}

		public void SetDeviceLevel(int level)
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void RequestTrackingAuthorization()
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void CollectionStop()
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void CollectionResume()
		{
			MSDKLog.Log("Waring : function not support");
		}

		public string GetDeviceInfo(string extra_josn)
		{
			MSDKLog.Log("Waring : function not support");
			return "";
		}

		public void RestartAnalytics()
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void StopAnalytics()
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void ReportFunnel(GUAFunnelStep step_name, int error_code)
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void ReportFunnelCustomEvent(string l1_event_name, string l2_event_name, int error_code)
		{
			MSDKLog.Log("Waring : function not support");
		}
	}
}
