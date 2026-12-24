namespace GUA
{
	public interface IReportService
	{
		event OnResultHandler<GUADeviceLevelResult> DeviceLevelResultEvents;

		bool InitReport(string channel);

		void ReportEvent(string eventName, Dictionary<string, string> paramsDic, string spChannels = "", bool isRealTime = true);

		void SetPushToken(string pushToken);

		string GetInstanceID(string channel);

		void ReportRevenue(string eventName, Dictionary<string, string> paramsDic, string currency, string revenueValue, string specificChannel = "", string extraJson = "{}");

		void ReportBinary(string eventName, string data, int length, string specificChannel);

		void FlushINTLEvents();

		void StartTraceRoute(string id);

		string StopTraceRoute();

		void MarkSessionLoad(string sessionName, string extra_json);

		void SetSessionExtraParam(string extra_json);

		void MarkSessionClosed();

		void PostNetworkLatencyInSession(int latencyMs);

		void ReportCustomEventStep(string eventName, uint step, string stepName, bool result, int errorCode = 0, string paramsJson = "{}");

		void ReportLoginStep(uint step, string stepName, bool result, int errorCode = 0, string paramsJson = "{}");

		void ReportPayStep(uint step, string stepName, bool result, int errorCode = 0, string paramsJson = "{}");

		int GetDeviceLevel();

		void QueryDeviceLevel();

		void SetDeviceLevel(int level);

		void RequestTrackingAuthorization();

		void CollectionStop();

		void CollectionResume();

		string GetDeviceInfo(string extra_josn);

		void RestartAnalytics();

		void StopAnalytics();

		void ReportFunnel(GUAFunnelStep step_name, int error_code = 0);

		void ReportFunnelCustomEvent(string l1_event_name, string l2_event_name, int error_code = 0);
	}
}
