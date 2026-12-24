namespace GCloud.MSDK
{
	public class MSDKFriendReqInfo : JsonSerializable
	{
		private int type;

		private string user;

		private string title;

		private string desc;

		private string imagePath;

		private string thumbPath;

		private string mediaPath;

		private string link;

		private string extraJson;

		[JsonProp("type")]
		public int Type
		{
			get
			{
				return type;
			}
			set
			{
				type = value;
			}
		}

		[JsonProp("user")]
		public string User
		{
			get
			{
				return user;
			}
			set
			{
				user = value;
			}
		}

		[JsonProp("title")]
		public string Title
		{
			get
			{
				return title;
			}
			set
			{
				title = value;
			}
		}

		[JsonProp("desc")]
		public string Desc
		{
			get
			{
				return desc;
			}
			set
			{
				desc = value;
			}
		}

		[JsonProp("imagePath")]
		public string ImagePath
		{
			get
			{
				return imagePath;
			}
			set
			{
				imagePath = value;
			}
		}

		[JsonProp("thumbPath")]
		public string ThumbPath
		{
			get
			{
				return thumbPath;
			}
			set
			{
				thumbPath = value;
			}
		}

		[JsonProp("mediaPath")]
		public string MediaPath
		{
			get
			{
				return mediaPath;
			}
			set
			{
				mediaPath = value;
			}
		}

		[JsonProp("link")]
		public string Link
		{
			get
			{
				return link;
			}
			set
			{
				link = value;
			}
		}

		[JsonProp("extraJson")]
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

		public MSDKFriendReqInfo()
		{
		}

		public MSDKFriendReqInfo(string param)
			: base(param)
		{
		}

		public MSDKFriendReqInfo(object json)
			: base(json)
		{
		}
	}
}
