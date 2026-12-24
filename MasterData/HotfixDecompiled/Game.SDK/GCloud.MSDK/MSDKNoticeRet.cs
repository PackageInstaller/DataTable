namespace GCloud.MSDK
{
	public class MSDKNoticeRet : MSDKBaseRet
	{
		private List<MSDKNoticeInfo> noticeInfoList;

		private string reqID;

		[JsonProp("notice_list")]
		[JsonListProp(typeof(MSDKNoticeInfo))]
		public List<MSDKNoticeInfo> NoticeInfoList
		{
			get
			{
				return noticeInfoList;
			}
			set
			{
				noticeInfoList = value;
			}
		}

		[JsonProp("reqID")]
		public string ReqID
		{
			get
			{
				return reqID;
			}
			set
			{
				reqID = value;
			}
		}

		public MSDKNoticeRet()
		{
		}

		public MSDKNoticeRet(string param)
			: base(param)
		{
		}

		public MSDKNoticeRet(object json)
			: base(json)
		{
		}
	}
}
