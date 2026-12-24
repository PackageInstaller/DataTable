namespace GUA
{
	public class GUAFriendReqInfo
	{
		private int type;

		private string user;

		private string title;

		private string description;

		private string imagePath;

		private string thumbPath;

		private string mediaPath;

		private string link;

		private string extraJson;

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

		public string Description
		{
			get
			{
				return description;
			}
			set
			{
				description = value;
			}
		}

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
			stringBuilder.Append(" type:").Append(type).Append(",\n");
			stringBuilder.Append(" user:").Append(user).Append(",\n");
			stringBuilder.Append(" title:").Append(title).Append(",\n");
			stringBuilder.Append(" description:").Append(description).Append(",\n");
			stringBuilder.Append(" imagePath:").Append(imagePath).Append(",\n");
			stringBuilder.Append(" thumbPath:").Append(thumbPath).Append(",\n");
			stringBuilder.Append(" mediaPath:").Append(mediaPath).Append(",\n");
			stringBuilder.Append(" link:").Append(link).Append(",\n");
			stringBuilder.Append(" extraJson:").Append(extraJson).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
