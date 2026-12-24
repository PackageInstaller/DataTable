namespace GCloud.MSDK
{
	public class MSDKTools
	{
		public static event OnMSDKRetEventHandler<MSDKToolsRet> ToolsRetEvent;

		public static event OnMSDKRetEventHandler<MSDKToolsFreeFlowRet> ToolsFreeFlowRetEvent;

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool isAppInstalledAdapter([MarshalAs(UnmanagedType.LPStr)] string channels, [MarshalAs(UnmanagedType.LPStr)] string extra);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void openDeepLinkAdapter([MarshalAs(UnmanagedType.LPStr)] string link);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool convertShortUrlAdapter([MarshalAs(UnmanagedType.LPStr)] string url, [MarshalAs(UnmanagedType.LPStr)] string typeMark);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool getFreeFlowInfoAdapter([MarshalAs(UnmanagedType.LPStr)] string key, [MarshalAs(UnmanagedType.LPStr)] string extra);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void openPrajnaWebViewAdapter([MarshalAs(UnmanagedType.LPStr)] string jsonStr);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void reportPrajnaAdapter([MarshalAs(UnmanagedType.LPStr)] string serialNumber);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void showRatingAlertAdapter();

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern string getConfigChannelAdapter();

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern string getConfigAdapter([MarshalAs(UnmanagedType.LPStr)] string key);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool updateConfigAdapter([MarshalAs(UnmanagedType.LPStr)] string configs);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void setLanguageAdapter([MarshalAs(UnmanagedType.LPStr)] string lang);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void setRegionAdapter([MarshalAs(UnmanagedType.LPStr)] string country, [MarshalAs(UnmanagedType.LPStr)] string province, [MarshalAs(UnmanagedType.LPStr)] string city);

		public static bool IsAppInstalled(string channel, string extra = "")
		{
			try
			{
				MSDKLog.Log("IsAppInstalled channel=" + channel);
				return isAppInstalledAdapter(channel, extra);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("IsAppInstalled with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return false;
		}

		public static void OpenDeepLink(string link)
		{
			try
			{
				MSDKLog.Log("OpenDeepLink link=" + link);
				openDeepLinkAdapter(link);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("OpenDeepLink with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static bool ConvertShortUrl(string url, string typeMark = "A")
		{
			try
			{
				MSDKLog.Log("ConvertShortUrl url=" + url + " typeMark=" + typeMark);
				return convertShortUrlAdapter(url, typeMark);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("ConvertShortUrl with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return false;
		}

		public static bool GetFreeFlowInfo(string key, string extra = "")
		{
			try
			{
				MSDKLog.Log("getFreeFlowInfo key=" + key);
				return getFreeFlowInfoAdapter(key, extra);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("getFreeFlowInfo with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return false;
		}

		public static void OpenPrajnaWebView(string jsonStr)
		{
			try
			{
				MSDKLog.Log("OpenPrajnaWebView");
				openPrajnaWebViewAdapter(jsonStr);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("OpenPrajnaWebView with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ReportPrajna(string serialNumber)
		{
			try
			{
				MSDKLog.Log("ReportPrajna");
				reportPrajnaAdapter(serialNumber);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("OpenPrajna with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ShowRatingAlert()
		{
			try
			{
				MSDKLog.Log("ShowRatingAlert");
				showRatingAlertAdapter();
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("OpenPrajna with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static string GetConfigChannel()
		{
			try
			{
				string configChannelAdapter = getConfigChannelAdapter();
				MSDKLog.Log("GetConfigChannel =" + configChannelAdapter);
				return configChannelAdapter;
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("GetConfigChannel with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return "";
		}

		public static T GetConfig<T>(string key, T defValue)
		{
			string[] array = new string[6] { "GetConfig key=", key, " defValue=", null, null, null };
			T val = defValue;
			array[3] = val?.ToString();
			array[4] = " typeof(T)=";
			array[5] = typeof(T)?.ToString();
			UnityEngine.Debug.Log(string.Concat(array));
			string empty = string.Empty;
			empty = getConfigAdapter(key);
			UnityEngine.Debug.Log("GetConfig string val=" + empty);
			if (string.IsNullOrEmpty(empty))
			{
				return defValue;
			}
			if (typeof(T) == typeof(bool))
			{
				return (T)Convert.ChangeType(empty.Equals("1"), typeof(bool));
			}
			return (T)Convert.ChangeType(empty, typeof(T));
		}

		public static bool UpdateConfig(Dictionary<string, string> configsDic)
		{
			try
			{
				string text = global::GCloud.MSDK.MiniJSON.Json.Serialize(configsDic);
				MSDKLog.Log("UpdateConfig config = " + text);
				return updateConfigAdapter(text);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("UpdateConfig with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
				return false;
			}
		}

		public static void SetLanguage(string lang)
		{
			try
			{
				MSDKLog.Log("Set language, lang = " + lang);
				setLanguageAdapter(lang);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("Set language with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetRegion(string country, string province = "", string city = "")
		{
			try
			{
				MSDKLog.Log("Set region, country = " + country + ", province = " + province + ", city = " + city);
				setRegionAdapter(country, province, city);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("Set region with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		internal static void OnToolsRet(string json)
		{
			MSDKLog.Log("OnToolsRet  json= " + json);
			if (ToolsRetEvent != null)
			{
				MSDKToolsRet ret = new MSDKToolsRet(json);
				try
				{
					ToolsRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for OnToolsRet !");
		}

		internal static void OnToolsFreeFlowRet(string json)
		{
			MSDKLog.Log("OnToolsFreeFlowRet  json= " + json);
			if (ToolsFreeFlowRetEvent != null)
			{
				MSDKToolsFreeFlowRet ret = new MSDKToolsFreeFlowRet(json);
				try
				{
					ToolsFreeFlowRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for OnToolsFreeFlowRet !");
		}
	}
}
