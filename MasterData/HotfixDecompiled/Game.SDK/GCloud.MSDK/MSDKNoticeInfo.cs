namespace GCloud.MSDK
{
	public class MSDKNoticeInfo : JsonSerializable
	{
		private int noticeID;

		private int noticeType;

		private string noticeGroup;

		private int beginTime;

		private int endTime;

		private int updateTime;

		private int order;

		private int contentType;

		private string language;

		private MSDKNoticeTextInfo textInfo;

		private List<MSDKNoticePictureInfo> picUrlList;

		private string webUrl;

		private string extraJson;

		[JsonProp("notice_id")]
		public int NoticeId
		{
			get
			{
				return noticeID;
			}
			set
			{
				noticeID = value;
			}
		}

		[JsonProp("notice_type")]
		public int NoticeType
		{
			get
			{
				return noticeType;
			}
			set
			{
				noticeType = value;
			}
		}

		[JsonProp("notice_group")]
		public string NoticeGroup
		{
			get
			{
				return noticeGroup;
			}
			set
			{
				noticeGroup = value;
			}
		}

		[JsonProp("start_time")]
		public int BeginTime
		{
			get
			{
				return beginTime;
			}
			set
			{
				beginTime = value;
			}
		}

		[JsonProp("end_time")]
		public int EndTime
		{
			get
			{
				return endTime;
			}
			set
			{
				endTime = value;
			}
		}

		[JsonProp("update_time")]
		public int UpdateTime
		{
			get
			{
				return updateTime;
			}
			set
			{
				updateTime = value;
			}
		}

		[JsonProp("order")]
		public int Order
		{
			get
			{
				return order;
			}
			set
			{
				order = value;
			}
		}

		[JsonProp("content_type")]
		public int ContentType
		{
			get
			{
				return contentType;
			}
			set
			{
				contentType = value;
			}
		}

		[JsonProp("language")]
		public string Language
		{
			get
			{
				return language;
			}
			set
			{
				language = value;
			}
		}

		[JsonProp("notice_text_obj")]
		public MSDKNoticeTextInfo TextInfo
		{
			get
			{
				return textInfo;
			}
			set
			{
				textInfo = value;
			}
		}

		[JsonProp("notice_pic_list")]
		[JsonListProp(typeof(MSDKNoticePictureInfo))]
		public List<MSDKNoticePictureInfo> PicUrlList
		{
			get
			{
				return picUrlList;
			}
			set
			{
				picUrlList = value;
			}
		}

		[JsonProp("notice_web_url")]
		public string WebUrl
		{
			get
			{
				return webUrl;
			}
			set
			{
				webUrl = value;
			}
		}

		[JsonProp("extra_data")]
		public string ExtraJson
		{
			get
			{
				return extraJson;
			}
			set
			{
				extraJson = value;
			}
		}

		public MSDKNoticeInfo()
		{
		}

		public MSDKNoticeInfo(string param)
			: base(param)
		{
		}

		public MSDKNoticeInfo(object json)
			: base(json)
		{
		}
	}
}
