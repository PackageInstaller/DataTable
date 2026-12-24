namespace GCloud.MSDK
{
	public class MSDKNoticePictureInfo : JsonSerializable
	{
		private string noticePicUrl;

		private string noticePicHashcode;

		private string noticePicTitle;

		private string noticePicSize;

		private int screenDir;

		[JsonProp("pic_url")]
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

		[JsonProp("pic_hash")]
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

		[JsonProp("pic_title")]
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

		[JsonProp("pic_size")]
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

		[JsonProp("pic_dir")]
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

		public MSDKNoticePictureInfo()
		{
		}

		public MSDKNoticePictureInfo(string param)
			: base(param)
		{
		}

		public MSDKNoticePictureInfo(object json)
			: base(json)
		{
		}
	}
}
