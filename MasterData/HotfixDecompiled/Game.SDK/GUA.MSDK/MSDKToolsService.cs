namespace GUA.MSDK
{
	public class MSDKToolsService : IToolsService
	{
		public static readonly MSDKToolsService Instance = new MSDKToolsService();

		public event OnResultHandler<GUAToolsResult> ToolsResultEvents;

		public event OnResultHandler<GUAToolsFreeFlowResult> ToolsFreeFlowResultEvents;

		public event OnResultHandler<GUADetectNetworkResult> DetectNetWortResultEvents;

		public event OnResultHandler<GUACutoutInfo> CutoutResultEvents;

		public event OnResultHandler<GUADNSResult> DNSResultEvents;

		public event OnResultHandler<GUABaseResult> DeepLinkResultEvent;

		private MSDKToolsService()
		{
			MSDKTools.ToolsRetEvent += OnGUAToolsRet;
			MSDKTools.ToolsFreeFlowRetEvent += OnGUAToolsFreeFlowRet;
		}

		public bool IsAppInstalled(string channel, string extra = "")
		{
			return MSDKTools.IsAppInstalled(channel, extra);
		}

		public void OpenDeepLink(string link)
		{
			MSDKTools.OpenDeepLink(link);
		}

		public bool ConvertShortUrl(string url, string typeMark = "A")
		{
			return MSDKTools.ConvertShortUrl(url, typeMark);
		}

		public T GetConfig<T>(string key, T defValue, string project)
		{
			return MSDKTools.GetConfig(key, defValue);
		}

		public bool UpdateConfig(Dictionary<string, string> configsDic, string project)
		{
			return MSDKTools.UpdateConfig(configsDic);
		}

		public bool GetFreeFlowInfo(string key, string extra = "")
		{
			return MSDKTools.GetFreeFlowInfo(key, extra);
		}

		public void OpenPrajnaWebView(string jsonStr)
		{
			MSDKTools.OpenPrajnaWebView(jsonStr);
		}

		public void ReportPrajna(string serialNumber)
		{
			MSDKTools.ReportPrajna(serialNumber);
		}

		public void ShowRatingAlert()
		{
			MSDKTools.ShowRatingAlert();
		}

		public string GetConfigChannel()
		{
			return MSDKTools.GetConfigChannel();
		}

		public string GetIpByHost(string host)
		{
			MSDKLog.Log("Waring : function not support");
			return "";
		}

		public void QueryIpByHost(string host)
		{
			MSDKLog.Log("Waring : function not support");
			if (DNSResultEvents != null)
			{
				GUADNSResult gUADNSResult = new GUADNSResult();
				gUADNSResult.MethodId = 10607;
				gUADNSResult.RetCode = 7;
				gUADNSResult.RetMsg = "IToolsService.QueryIpByHost is not support";
				DNSResultEvents(gUADNSResult);
			}
		}

		public string GetSDKVersion()
		{
			MSDKLog.Log("Waring : function not support");
			return "";
		}

		public void RemoveHostCache(string host)
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void LoadCutoutData()
		{
			MSDKLog.Log("Waring : function not support");
			if (CutoutResultEvents != null)
			{
				GUACutoutInfo gUACutoutInfo = new GUACutoutInfo();
				gUACutoutInfo.MethodId = 10603;
				gUACutoutInfo.RetCode = 7;
				gUACutoutInfo.RetMsg = "IToolsService.LoadCutoutData is not support";
				CutoutResultEvents(gUACutoutInfo);
			}
		}

		public void StartDetectNetwork(string id)
		{
			MSDKLog.Log("Waring : function not support");
			if (DetectNetWortResultEvents != null)
			{
				GUADetectNetworkResult gUADetectNetworkResult = new GUADetectNetworkResult();
				gUADetectNetworkResult.MethodId = 10606;
				gUADetectNetworkResult.RetCode = 7;
				gUADetectNetworkResult.RetMsg = "IToolsService.StartDetectNetwork is not support";
				DetectNetWortResultEvents(gUADetectNetworkResult);
			}
		}

		public void SetDNSRegion(string region)
		{
			MSDKLog.Log("Waring : function not support");
		}

		private void OnGUAToolsRet(MSDKToolsRet msdkRet)
		{
			GUAToolsResult gUAToolsResult = DataConverter.ConvertToGUA(msdkRet);
			MSDKLog.Log("OnGUAToolsRet  json= " + gUAToolsResult);
			if (ToolsResultEvents != null)
			{
				try
				{
					ToolsResultEvents(gUAToolsResult);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for OnGUAToolsRet !");
		}

		private void OnGUAToolsFreeFlowRet(MSDKToolsFreeFlowRet msdkRet)
		{
			GUAToolsFreeFlowResult gUAToolsFreeFlowResult = DataConverter.ConvertToGUA(msdkRet);
			MSDKLog.Log("OnGUAToolsFreeFlowRet  json= " + gUAToolsFreeFlowResult);
			if (ToolsFreeFlowResultEvents != null)
			{
				try
				{
					ToolsFreeFlowResultEvents(gUAToolsFreeFlowResult);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for OnGUAToolsFreeFlowRet !");
		}
	}
}
