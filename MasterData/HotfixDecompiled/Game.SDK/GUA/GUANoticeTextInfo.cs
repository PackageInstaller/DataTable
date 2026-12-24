namespace GUA
{
	public class GUANoticeTextInfo
	{
		private int contentId;

		private string appContentId;

		private string noticeTitle;

		private string noticeContent;

		private string noticeRedirectUrl;

		private string language;

		private int updateTime;

		private string extraData;

		private List<GUANoticePictureInfo> pictureList;

		public int ContentId
		{
			get
			{
				return contentId;
			}
			set
			{
				contentId = value;
			}
		}

		public string AppContentId
		{
			get
			{
				return appContentId;
			}
			set
			{
				appContentId = value;
			}
		}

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

		public string ExtraData
		{
			get
			{
				return extraData;
			}
			set
			{
				extraData = value;
			}
		}

		public List<GUANoticePictureInfo> PictureList
		{
			get
			{
				return pictureList;
			}
			set
			{
				pictureList = value;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" contentId:").Append(contentId).Append(",\n");
			stringBuilder.Append(" appContentId:").Append(appContentId).Append(",\n");
			stringBuilder.Append(" noticeTitle:").Append(noticeTitle).Append(",\n");
			stringBuilder.Append(" noticeContent:").Append(noticeContent).Append(",\n");
			stringBuilder.Append(" noticeRedirectUrl:").Append(noticeRedirectUrl).Append(",\n");
			stringBuilder.Append(" language:").Append(language).Append(",\n");
			stringBuilder.Append(" updateTime:").Append(updateTime).Append(",\n");
			stringBuilder.Append(" extraData:").Append(extraData).Append(",\n");
			stringBuilder.Append(" pictureList:").Append(",\n");
			if (pictureList != null)
			{
				for (int i = 0; i < pictureList.Count; i++)
				{
					stringBuilder.Append("[\n").Append(pictureList[i].ToString()).Append("\n],\n");
				}
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
