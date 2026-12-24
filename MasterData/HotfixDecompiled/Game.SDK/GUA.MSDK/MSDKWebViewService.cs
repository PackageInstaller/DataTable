namespace GUA.MSDK
{
	public class MSDKWebViewService : IWebViewService
	{
		public static readonly MSDKWebViewService Instance = new MSDKWebViewService();

		public event OnResultHandler<GUAWebViewRet> WebViewRetEvents;

		private MSDKWebViewService()
		{
			MSDKWebView.WebViewRetEvent += OnGUAWebViewRet;
		}

		private void OnGUAWebViewRet(MSDKWebViewRet msdkRet)
		{
			GUAWebViewRet gUAWebViewRet = DataConverter.ConvertToGUA(msdkRet);
			MSDKLog.Log("OnGUAWebViewRet json= " + gUAWebViewRet);
			if (WebViewRetEvents != null)
			{
				try
				{
					WebViewRetEvents(gUAWebViewRet);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for GUAWebViewRetEvent !");
		}

		public void OpenUrl(string url, int screenType = 1, bool fullScreenEnable = false, bool encryptEnable = true, bool systemBrowserEnable = false, string extraJson = "{}")
		{
			MSDKWebView.OpenUrl(url, DataConverter.ConvertToMSDK(screenType), fullScreenEnable, encryptEnable, extraJson, systemBrowserEnable);
		}

		public void SetPosition(int x, int y, int width, int height)
		{
			MSDKWebView.SetPosition(x, y, width, height);
		}

		public string GetEncodeUrl(string url)
		{
			return MSDKWebView.GetEncodeUrl(url);
		}

		public void CallJS(string jsonJsParam)
		{
			MSDKWebView.CallJS(jsonJsParam);
		}

		public void OpenAmsCenter(string gameName, string actChannelId, string zoneId, string platformId, string partitionId, string roleId, int screenType = 1, string extraJson = "")
		{
			MSDKWebView.OpenAmsCenter(gameName, actChannelId, zoneId, platformId, partitionId, roleId, DataConverter.ConvertToMSDK(screenType), extraJson);
		}

		public void OpenGameDataAuthCenter(string url, int screenType = 1, bool isFullScreen = false, string extraJson = "")
		{
			MSDKWebView.OpenGameDataAuthCenter(url, DataConverter.ConvertToMSDK(screenType), isFullScreen, extraJson);
		}

		public void Close()
		{
			MSDKWebView.Close();
		}

		public void OpenDeleteAccountUrl(string url, int screenType = 1, bool isFullScreen = false, string extraJson = "")
		{
			MSDKWebView.OpenDeleteAccountUrl(url, DataConverter.ConvertToMSDK(screenType), isFullScreen, extraJson);
		}
	}
}
