namespace GUA
{
	public class GUANoticeInfo
	{
		private int noticeID;

		private int noticeType;

		private string noticeGroup;

		private string appId;

		private string appNoticeId;

		private int status;

		private int beginTime;

		private int endTime;

		private int updateTime;

		private string areaList;

		private int order;

		private int contentType;

		private string language;

		private GUANoticeTextInfo textInfo;

		private List<GUANoticePictureInfo> picUrlList;

		private List<GUANoticeTextInfo> contentList;

		private string webUrl;

		private string extraJson;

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

		public string AppId
		{
			get
			{
				return appId;
			}
			set
			{
				appId = value;
			}
		}

		public string AppNoticeId
		{
			get
			{
				return appNoticeId;
			}
			set
			{
				appNoticeId = value;
			}
		}

		public int Status
		{
			get
			{
				return status;
			}
			set
			{
				status = value;
			}
		}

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

		public string AreaList
		{
			get
			{
				return areaList;
			}
			set
			{
				areaList = value;
			}
		}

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

		public GUANoticeTextInfo TextInfo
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

		public List<GUANoticePictureInfo> PicUrlList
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

		public List<GUANoticeTextInfo> ContentList
		{
			get
			{
				return contentList;
			}
			set
			{
				contentList = value;
			}
		}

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

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" noticeID:").Append(noticeID).Append(",\n");
			stringBuilder.Append(" noticeType:").Append(noticeType).Append(",\n");
			stringBuilder.Append(" noticeGroup:").Append(noticeGroup).Append(",\n");
			stringBuilder.Append(" appId:").Append(appId).Append(",\n");
			stringBuilder.Append(" appNoticeId:").Append(appNoticeId).Append(",\n");
			stringBuilder.Append(" status:").Append(status).Append(",\n");
			stringBuilder.Append(" beginTime:").Append(beginTime).Append(",\n");
			stringBuilder.Append(" endTime:").Append(endTime).Append(",\n");
			stringBuilder.Append(" updateTime:").Append(updateTime).Append(",\n");
			stringBuilder.Append(" areaList:").Append(areaList).Append(",\n");
			stringBuilder.Append(" order:").Append(order).Append(",\n");
			stringBuilder.Append(" contentType:").Append(contentType).Append(",\n");
			stringBuilder.Append(" language:").Append(language).Append(",\n");
			stringBuilder.Append(" textInfo:").Append((textInfo == null) ? string.Empty : textInfo.ToString()).Append(",\n");
			stringBuilder.Append(" picUrlList:").Append(",\n");
			if (picUrlList != null)
			{
				for (int i = 0; i < picUrlList.Count; i++)
				{
					stringBuilder.Append("[\n").Append(picUrlList[i].ToString()).Append("\n],\n");
				}
			}
			stringBuilder.Append(" contentList:").Append(",\n");
			if (contentList != null)
			{
				for (int j = 0; j < contentList.Count; j++)
				{
					stringBuilder.Append("[\n").Append(contentList[j].ToString()).Append("\n],\n");
				}
			}
			stringBuilder.Append(" webUrl:").Append(webUrl.ToString()).Append(",\n");
			stringBuilder.Append(" extraJson:").Append(extraJson.ToString()).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
