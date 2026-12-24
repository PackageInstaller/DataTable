namespace GCloud.MSDK
{
	public class MSDKWebView
	{
		public static event OnMSDKRetEventHandler<MSDKWebViewRet> WebViewRetEvent;

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void openUrlAdapter([MarshalAs(UnmanagedType.LPStr)] string url, int screenType, bool isFullScreen, bool isUseURLEcode, [MarshalAs(UnmanagedType.LPStr)] string extraJson, bool isBrowser);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void setWebViewPositionAdapter([MarshalAs(UnmanagedType.LPStr)] int x, int y, int width, int height);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void setWebViewVisibilityAdapter([MarshalAs(UnmanagedType.LPStr)] bool visibility);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void openAmsCenterAdapter([MarshalAs(UnmanagedType.LPStr)] string gameName, [MarshalAs(UnmanagedType.LPStr)] string actChannelId, [MarshalAs(UnmanagedType.LPStr)] string zoneId, [MarshalAs(UnmanagedType.LPStr)] string platformId, [MarshalAs(UnmanagedType.LPStr)] string partitionId, [MarshalAs(UnmanagedType.LPStr)] string roleId, int screenType, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern string getEncodeUrlAdapter([MarshalAs(UnmanagedType.LPStr)] string url);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void callJSAdapter([MarshalAs(UnmanagedType.LPStr)] string jsonJsPara);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void closeAdapter();

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void openGameDataAuthCenterAdapter([MarshalAs(UnmanagedType.LPStr)] string url, int screenType, bool isFullScreen, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void openDeleteAccountUrlAdapter([MarshalAs(UnmanagedType.LPStr)] string url, int screenType, bool isFullScreen, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		public static void OpenUrl(string url, MSDKWebViewOrientation screenType = MSDKWebViewOrientation.Auto, bool isFullScreen = false, bool isUseURLEcode = true, string extraJson = "", bool isBrowser = false)
		{
			try
			{
				MSDKLog.Log("OpenUrl url=" + url + " screenType=" + screenType.ToString() + " isFullScreen=" + isFullScreen + " isUseURLEcode=" + isUseURLEcode + " extraJson=" + extraJson + " extraJson=" + extraJson + " isBrowser=" + isBrowser);
				openUrlAdapter(url, (int)screenType, isFullScreen, isUseURLEcode, extraJson, isBrowser);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("OpenUrl with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetPosition(int x, int y, int width, int height)
		{
			try
			{
				MSDKLog.Log("SetPosition x = " + x + ", y = " + y + ", width = " + width + ", height = " + height);
				setWebViewPositionAdapter(x, y, width, height);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("OpenUrl with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetVisibility(bool visibility)
		{
			try
			{
				MSDKLog.Log("SetVisibility visibility = " + visibility);
				setWebViewVisibilityAdapter(visibility);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("OpenUrl with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void OpenAmsCenter(string gameName, string actChannelId, string zoneId, string platformId, string partitionId, string roleId, MSDKWebViewOrientation screenType = MSDKWebViewOrientation.Auto, string extraJson = "")
		{
			try
			{
				MSDKLog.Log("OpenAmsCenter gameName=" + gameName + " actChannelId=" + actChannelId + " zoneId=" + zoneId + " platformId=" + platformId + " roleId=" + roleId + " screenType=" + screenType.ToString() + " extraJson=" + extraJson);
				openAmsCenterAdapter(gameName, actChannelId, zoneId, platformId, partitionId, roleId, (int)screenType, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("OpenAmsCenter with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void OpenGameDataAuthCenter(string url, MSDKWebViewOrientation screenType = MSDKWebViewOrientation.Auto, bool isFullScreen = false, string extraJson = "")
		{
			try
			{
				MSDKLog.Log("OpenGameDataAuthCenter url=" + url + " screenType=" + screenType.ToString() + " isFullScreen=" + isFullScreen + " extraJson=" + extraJson);
				openGameDataAuthCenterAdapter(url, (int)screenType, isFullScreen, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("OpenGameDataAuthCenter with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void OpenDeleteAccountUrl(string url, MSDKWebViewOrientation screenType = MSDKWebViewOrientation.Auto, bool isFullScreen = false, string extraJson = "")
		{
			try
			{
				MSDKLog.Log("OpenDeleteAccountUrl url=" + url + " screenType=" + screenType.ToString() + " isFullScreen=" + isFullScreen + " extraJson=" + extraJson);
				openDeleteAccountUrlAdapter(url, (int)screenType, isFullScreen, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("OpenDeleteAccountUrl with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static string GetEncodeUrl(string url)
		{
			try
			{
				MSDKLog.Log("GetEncodeUrl url=" + url);
				return getEncodeUrlAdapter(url);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("GetEncodeUrl with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return null;
		}

		public static void CallJS(string jsonJsParam)
		{
			try
			{
				MSDKLog.Log("CallJS jsonJsParam=" + jsonJsParam);
				callJSAdapter(jsonJsParam);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("CallJS with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void Close()
		{
			try
			{
				MSDKLog.Log("Close");
				closeAdapter();
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("CallJS with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		internal static void OnWebViewRet(string json)
		{
			MSDKLog.Log("OnWebViewRet  json= " + json);
			if (WebViewRetEvent != null)
			{
				MSDKWebViewRet ret = new MSDKWebViewRet(json);
				try
				{
					WebViewRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for WebViewRetEvent !");
		}
	}
}
