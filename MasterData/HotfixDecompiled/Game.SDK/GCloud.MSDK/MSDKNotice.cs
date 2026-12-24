namespace GCloud.MSDK
{
	public class MSDKNotice
	{
		public static event OnMSDKRetEventHandler<MSDKNoticeRet> NoticeRetEvent;

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern string loadNoticeDataAdapter([MarshalAs(UnmanagedType.LPStr)] string noticeGroup, [MarshalAs(UnmanagedType.LPStr)] string language, int region, [MarshalAs(UnmanagedType.LPStr)] string partition, [MarshalAs(UnmanagedType.LPStr)] string extra);

		public static string LoadNoticeData(string noticeGroup, string language, int region, string partition, string extraJson = "")
		{
			try
			{
				MSDKLog.Log("LoadNoticeData noticeGroup=" + noticeGroup + " language=" + language + " region=" + region + " partition=" + partition + " extraJson=" + extraJson);
				return loadNoticeDataAdapter(noticeGroup, language, region, partition, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("LoadNoticeData with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return null;
		}

		internal static void OnNoticeRet(string json)
		{
			MSDKLog.Log("OnNoticeRet  json= " + json);
			if (NoticeRetEvent != null)
			{
				MSDKNoticeRet ret = new MSDKNoticeRet(json);
				try
				{
					NoticeRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for NoticeRetEvent !");
		}
	}
}
