namespace Game.Core
{
	public static class MSDKBeaconUtil
	{
		public const string ChannelBeacon = "Beacon";

		private const string LogTag = "[MSDKBeacon]";

		public static bool EnableLog = true;

		private static bool s_inited;

		private static string s_channels = "Beacon";

		private static readonly Dictionary<string, string> s_emptyParams = new Dictionary<string, string>();

		public const string EventSplashStart = "game_splash_start";

		public const string EventHotUpdateStart = "game_hotupdate_start";

		public const string EventHotUpdateEnd = "game_hotupdate_end";

		public const string EventPlatformLogin = "game_platform_login";

		public const string KeyResult = "result";

		public const string KeyCostMs = "cost_ms";

		public const string KeyReason = "reason";

		public const string KeyChannel = "channel";

		public const string KeyRetCode = "ret_code";

		public const string ResultSuccess = "success";

		public const string ResultFail = "fail";

		private static float s_hotUpdateBeginTime = -1f;

		private static bool s_hotUpdateEndReported;

		public static bool IsSupported => true;

		public static bool IsInited => s_inited;

		public static bool Init(string channels = "Beacon")
		{
			if (s_inited)
			{
				return true;
			}
			s_channels = (string.IsNullOrEmpty(channels) ? "Beacon" : channels);
			bool result = (s_inited = MSDKReport.Init(s_channels));
			if (EnableLog)
			{
				UnityEngine.Debug.Log("[MSDKBeacon] Init channels=" + s_channels + " result=" + result);
			}
			return result;
		}

		public static void ReportEvent(string eventName, Dictionary<string, string> paramsDic = null, string spChannels = "", bool isRealTime = true)
		{
			if (string.IsNullOrEmpty(eventName))
			{
				UnityEngine.Debug.LogError("[MSDKBeacon] ReportEvent failed: eventName is null or empty");
				return;
			}
			if (!s_inited)
			{
				Init(s_channels);
			}
			Dictionary<string, string> dictionary = paramsDic ?? s_emptyParams;
			string text = spChannels ?? string.Empty;
			if (EnableLog)
			{
				UnityEngine.Debug.Log("[MSDKBeacon] ReportEvent event=" + eventName + " paramCount=" + dictionary.Count + " spChannels=" + text + " isRealTime=" + isRealTime);
			}
			MSDKReport.ReportEvent(eventName, dictionary, text, isRealTime);
		}

		public static void ReportEvent(string eventName, string key, string value, bool isRealTime = true)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(1);
			if (!string.IsNullOrEmpty(key))
			{
				dictionary[key] = value ?? string.Empty;
			}
			ReportEvent(eventName, dictionary, string.Empty, isRealTime);
		}

		public static void ReportEventKv(string eventName, params string[] keyValues)
		{
			Dictionary<string, string> dictionary = null;
			if (keyValues != null && keyValues.Length != 0)
			{
				if ((keyValues.Length & 1) != 0)
				{
					UnityEngine.Debug.LogError("[MSDKBeacon] ReportEventKv failed: keyValues count must be even, event=" + eventName);
					return;
				}
				dictionary = new Dictionary<string, string>(keyValues.Length / 2);
				for (int i = 0; i < keyValues.Length; i += 2)
				{
					string text = keyValues[i];
					if (!string.IsNullOrEmpty(text))
					{
						dictionary[text] = keyValues[i + 1] ?? string.Empty;
					}
				}
			}
			ReportEvent(eventName, dictionary, string.Empty);
		}

		public static void ReportSplashStart()
		{
			ReportEventKv("game_splash_start");
		}

		public static void ReportHotUpdateStart()
		{
			if (s_hotUpdateBeginTime < 0f)
			{
				s_hotUpdateBeginTime = Time.realtimeSinceStartup;
			}
			ReportEventKv("game_hotupdate_start");
		}

		public static void ReportHotUpdateEnd(bool success, string reason = null)
		{
			if (!s_hotUpdateEndReported)
			{
				s_hotUpdateEndReported = true;
				if (success)
				{
					ReportEventKv("game_hotupdate_end", "result", "success", "cost_ms", GetHotUpdateCostMs().ToString());
				}
				else
				{
					ReportEventKv("game_hotupdate_end", "result", "fail", "reason", string.IsNullOrEmpty(reason) ? "unknown" : reason);
				}
			}
		}

		public static void ReportPlatformLogin(bool success, string channel, int retCode, string reason = null)
		{
			if (success)
			{
				ReportEventKv("game_platform_login", "result", "success", "channel", channel ?? string.Empty, "ret_code", retCode.ToString());
			}
			else
			{
				ReportEventKv("game_platform_login", "result", "fail", "channel", channel ?? string.Empty, "ret_code", retCode.ToString(), "reason", string.IsNullOrEmpty(reason) ? "unknown" : reason);
			}
		}

		private static long GetHotUpdateCostMs()
		{
			if (s_hotUpdateBeginTime < 0f)
			{
				return 0L;
			}
			float num = Time.realtimeSinceStartup - s_hotUpdateBeginTime;
			if (!(num > 0f))
			{
				return 0L;
			}
			return (long)(num * 1000f);
		}
	}
}
