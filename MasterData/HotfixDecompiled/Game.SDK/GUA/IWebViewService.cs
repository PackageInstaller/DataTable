namespace GUA
{
	public interface IWebViewService
	{
		event OnResultHandler<GUAWebViewRet> WebViewRetEvents;

		void OpenUrl(string url, int screenOrientation = 1, bool fullScreenEnable = false, bool encryptEnable = true, bool systemBrowserEnable = false, string extraJson = "{}");

		string GetEncodeUrl(string url);

		void CallJS(string jsonJsParam);

		void OpenAmsCenter(string gameName, string actChannelId, string zoneId, string platformId, string partitionId, string roleId, int screenType = 1, string extraJson = "");

		void OpenGameDataAuthCenter(string url, int screenType = 1, bool isFullScreen = false, string extraJson = "");

		void Close();

		void OpenDeleteAccountUrl(string url, int screenType = 1, bool isFullScreen = false, string extraJson = "");

		void SetPosition(int x, int y, int width, int height);
	}
}
