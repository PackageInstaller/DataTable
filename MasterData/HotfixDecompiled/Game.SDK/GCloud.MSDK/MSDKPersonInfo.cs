namespace GCloud.MSDK
{
	public class MSDKPersonInfo : JsonSerializable
	{
		private string openid;

		private string userName;

		private int gender;

		private string pictureUrl;

		private string country;

		private string province;

		private string city;

		private string language;

		[JsonProp("openid")]
		public string Openid
		{
			get
			{
				return openid;
			}
			set
			{
				openid = value;
			}
		}

		[JsonProp("user_name")]
		public string UserName
		{
			get
			{
				return userName;
			}
			set
			{
				userName = value;
			}
		}

		[JsonProp("gender")]
		public int Gender
		{
			get
			{
				return gender;
			}
			set
			{
				gender = value;
			}
		}

		[JsonProp("picture_url")]
		public string PictureUrl
		{
			get
			{
				return pictureUrl;
			}
			set
			{
				pictureUrl = value;
			}
		}

		[JsonProp("country")]
		public string Country
		{
			get
			{
				return country;
			}
			set
			{
				country = value;
			}
		}

		[JsonProp("province")]
		public string Province
		{
			get
			{
				return province;
			}
			set
			{
				province = value;
			}
		}

		[JsonProp("city")]
		public string City
		{
			get
			{
				return city;
			}
			set
			{
				city = value;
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

		public MSDKPersonInfo()
		{
		}

		public MSDKPersonInfo(string param)
			: base(param)
		{
		}

		public MSDKPersonInfo(object json)
			: base(json)
		{
		}
	}
}
