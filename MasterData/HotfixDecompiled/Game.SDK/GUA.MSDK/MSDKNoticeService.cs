namespace GUA.MSDK
{
	public class MSDKNoticeService : INoticeService
	{
		public static readonly MSDKNoticeService Instance = new MSDKNoticeService();

		public event OnResultHandler<GUANoticeRet> NoticeResultEvents;

		private MSDKNoticeService()
		{
			MSDKNotice.NoticeRetEvent += OnGUANoticeRet;
		}

		public string LoadNoticeData(string noticeGroup, string language, string region, string partition, string extraJson = "")
		{
			return MSDKNotice.LoadNoticeData(noticeGroup, language, int.Parse(region), partition, extraJson);
		}

		private void OnGUANoticeRet(MSDKNoticeRet msdkRet)
		{
			GUANoticeRet gUANoticeRet = DataConverter.ConvertToGUA(msdkRet);
			MSDKLog.Log("OnGUANoticeRet  json= " + gUANoticeRet);
			if (NoticeResultEvents != null)
			{
				try
				{
					NoticeResultEvents(gUANoticeRet);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for GUANoticeRetEvent !");
		}
	}
}
