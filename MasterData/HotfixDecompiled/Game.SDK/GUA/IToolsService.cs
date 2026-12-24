namespace GUA
{
	public interface IToolsService
	{
		event OnResultHandler<GUAToolsResult> ToolsResultEvents;

		event OnResultHandler<GUAToolsFreeFlowResult> ToolsFreeFlowResultEvents;

		event OnResultHandler<GUADetectNetworkResult> DetectNetWortResultEvents;

		event OnResultHandler<GUACutoutInfo> CutoutResultEvents;

		event OnResultHandler<GUADNSResult> DNSResultEvents;

		event OnResultHandler<GUABaseResult> DeepLinkResultEvent;

		bool IsAppInstalled(string channel, string extra = "");

		void OpenDeepLink(string link);

		bool ConvertShortUrl(string url, string typeMark = "A");

		T GetConfig<T>(string key, T defValue, string project = "");

		bool UpdateConfig(Dictionary<string, string> configsDic, string project = "");

		bool GetFreeFlowInfo(string key, string extra = "");

		void OpenPrajnaWebView(string jsonStr);

		void ReportPrajna(string serialNumber);

		void ShowRatingAlert();

		string GetConfigChannel();

		string GetIpByHost(string host);

		void QueryIpByHost(string host);

		string GetSDKVersion();

		void LoadCutoutData();

		void StartDetectNetwork(string id);

		void RemoveHostCache(string host);

		void SetDNSRegion(string region);
	}
}
