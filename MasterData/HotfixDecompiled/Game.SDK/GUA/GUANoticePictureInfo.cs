namespace GUA
{
	public class GUANoticePictureInfo
	{
		private string noticePicUrl;

		private string noticePicHashcode;

		private string noticePicTitle;

		private string noticePicSize;

		private int screenDir;

		private string noticePicRedirectUrl;

		private string extraData;

		public string NoticePicUrl
		{
			get
			{
				return noticePicUrl;
			}
			set
			{
				noticePicUrl = value;
			}
		}

		public string NoticePicHashcode
		{
			get
			{
				return noticePicHashcode;
			}
			set
			{
				noticePicHashcode = value;
			}
		}

		public string NoticePicTitle
		{
			get
			{
				return noticePicTitle;
			}
			set
			{
				noticePicTitle = value;
			}
		}

		public string NoticePicSize
		{
			get
			{
				return noticePicSize;
			}
			set
			{
				noticePicSize = value;
			}
		}

		public int ScreenDir
		{
			get
			{
				return screenDir;
			}
			set
			{
				screenDir = value;
			}
		}

		public string NoticePicRedirectUrl
		{
			get
			{
				return noticePicRedirectUrl;
			}
			set
			{
				noticePicRedirectUrl = value;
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

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" noticePicUrl:").Append(noticePicUrl).Append("\n");
			stringBuilder.Append(" noticePicHashcode:").Append(noticePicHashcode).Append(",\n");
			stringBuilder.Append(" noticePicTitle:").Append(noticePicTitle).Append(",\n");
			stringBuilder.Append(" noticePicSize:").Append(noticePicSize).Append(",\n");
			stringBuilder.Append(" screenDir:").Append(screenDir).Append(",\n");
			stringBuilder.Append(" noticePicRedirectUrl:").Append(noticePicRedirectUrl).Append(",\n");
			stringBuilder.Append(" extraData:").Append(extraData).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
