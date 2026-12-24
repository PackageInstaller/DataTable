namespace GUA
{
	public class GUAPersonInfo
	{
		private string openid;

		private string userName;

		private int gender;

		private string pictureUrl;

		private string country;

		private string province;

		private string city;

		private string language;

		private string extraJson;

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
			stringBuilder.Append(" openid:").Append(openid).Append(",\n");
			stringBuilder.Append(" userName:").Append(userName).Append(",\n");
			stringBuilder.Append(" gender:").Append(gender).Append(",\n");
			stringBuilder.Append(" pictureUrl:").Append(pictureUrl).Append(",\n");
			stringBuilder.Append(" country:").Append(country).Append(",\n");
			stringBuilder.Append(" province:").Append(province).Append(",\n");
			stringBuilder.Append(" city:").Append(city).Append(",\n");
			stringBuilder.Append(" language:").Append(language).Append(",\n");
			stringBuilder.Append(" extraJson:").Append(extraJson).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
