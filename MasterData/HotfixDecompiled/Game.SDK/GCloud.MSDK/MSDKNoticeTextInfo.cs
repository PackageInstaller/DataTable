namespace GCloud.MSDK
{
	public class MSDKNoticeTextInfo : JsonSerializable
	{
		private string noticeTitle;

		private string noticeContent;

		private string noticeRedirectUrl;

		[JsonProp("notice_title")]
		public string NoticeTitle
		{
			get
			{
				return noticeTitle;
			}
			set
			{
				noticeTitle = value;
			}
		}

		[JsonProp("notice_content")]
		public string NoticeContent
		{
			get
			{
				return noticeContent;
			}
			set
			{
				noticeContent = value;
			}
		}

		[JsonProp("notice_redirect_url")]
		public string NoticeRedirectUrl
		{
			get
			{
				return noticeRedirectUrl;
			}
			set
			{
				noticeRedirectUrl = value;
			}
		}

		public MSDKNoticeTextInfo()
		{
		}

		public MSDKNoticeTextInfo(string param)
			: base(param)
		{
		}

		public MSDKNoticeTextInfo(object json)
			: base(json)
		{
		}
	}
}
