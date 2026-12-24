namespace VGame.Model.SDK
{
	public struct Evt_LoadNoticeFinish
	{
		public List<MSDKNoticeInfo> RawNoticeInfoList;

		public List<NoticeData> NoticeDataList;

		[Obsolete("Use RawNoticeInfoList instead.")]
		public List<MSDKNoticeInfo> NoticeInfoList => RawNoticeInfoList;
	}
}
