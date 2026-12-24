namespace GCloud.MSDK
{
	public class MSDKReport
	{
		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool reportInitAdapter([MarshalAs(UnmanagedType.LPStr)] string channels);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void reportEventAdapter([MarshalAs(UnmanagedType.LPStr)] string eventName, [MarshalAs(UnmanagedType.LPStr)] string paramsJson, [MarshalAs(UnmanagedType.LPStr)] string eventNspChannelsame, bool isRealTime);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void reportSetPushTokenAdapter([MarshalAs(UnmanagedType.LPStr)] string pushToken);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern string getInstanceIDAdapter([MarshalAs(UnmanagedType.LPStr)] string channel);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void enablePluginReportAdapter([MarshalAs(UnmanagedType.LPStr)] string channels, bool enable);

		public static bool Init(string channel)
		{
			try
			{
				MSDKLog.Log("Init channel=" + channel);
				return reportInitAdapter(channel);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("Init with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return false;
		}

		public static void ReportEvent(string eventName, Dictionary<string, string> paramsDic, string spChannels = "", bool isRealTime = true)
		{
			try
			{
				string text = global::GCloud.MSDK.MiniJSON.Json.Serialize(paramsDic);
				MSDKLog.Log("ReportEvent eventName=" + eventName + " paramsJson=" + text + " spChannels=" + spChannels + " isRealTime=" + isRealTime);
				reportEventAdapter(eventName, text, spChannels, isRealTime);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("ReportEvent with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetPushToken(string pushToken)
		{
			try
			{
				MSDKLog.Log("SetPushToken pushToken=" + pushToken);
				reportSetPushTokenAdapter(pushToken);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("SetPushToken with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		[Obsolete("此接口已废弃，请使用 Extend 模块调用 MSDKFirebase 的 getInstanceIDAsync 接口获取 instanceID")]
		public static string GetInstanceID(string channel)
		{
			try
			{
				MSDKLog.Log("GetInstanceID channel = " + channel);
				return getInstanceIDAdapter(channel);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("GetInstanceID with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return "";
		}

		public static void EnablePluginReport(string channels, bool enable)
		{
			try
			{
				MSDKLog.Log("Enable channel report with channels: " + channels + " enable: " + enable);
				enablePluginReportAdapter(channels, enable);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("EnablePluginReport with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}
	}
}
