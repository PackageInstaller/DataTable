namespace GUA
{
	public class GUALocalNotification
	{
		public static readonly string CATEGORY_MSG = "msg";

		public static readonly int IMPORTANCE_DEFAULT = 3;

		private int actionType;

		private int lights;

		private int ring;

		private int vibrate;

		private long builderID;

		private string content;

		private string actionParameter;

		private long fireTime;

		private string title;

		private string tickerText;

		private string ringRaw;

		private string smallIcon;

		private int type;

		private int iconType;

		private int styleID;

		private string customContent;

		private string packageDownloadUrl;

		private string iconRes;

		private string date;

		private string hour;

		private string min;

		private string category;

		private int importance;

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

		public int ActionType
		{
			get
			{
				return actionType;
			}
			set
			{
				actionType = value;
			}
		}

		public int IconType
		{
			get
			{
				return iconType;
			}
			set
			{
				iconType = value;
			}
		}

		public int Lights
		{
			get
			{
				return lights;
			}
			set
			{
				lights = value;
			}
		}

		public int Ring
		{
			get
			{
				return ring;
			}
			set
			{
				ring = value;
			}
		}

		public int Vibrate
		{
			get
			{
				return vibrate;
			}
			set
			{
				vibrate = value;
			}
		}

		public int StyleId
		{
			get
			{
				return styleID;
			}
			set
			{
				styleID = value;
			}
		}

		public long BuilderId
		{
			get
			{
				return builderID;
			}
			set
			{
				builderID = value;
			}
		}

		public string Content
		{
			get
			{
				return content;
			}
			set
			{
				content = value;
			}
		}

		public string CustomContent
		{
			get
			{
				return customContent;
			}
			set
			{
				customContent = value;
			}
		}

		public string ActionParameter
		{
			get
			{
				return actionParameter;
			}
			set
			{
				actionParameter = value;
			}
		}

		public string PackageDownloadUrl
		{
			get
			{
				return packageDownloadUrl;
			}
			set
			{
				packageDownloadUrl = value;
			}
		}

		public string IconRes
		{
			get
			{
				return iconRes;
			}
			set
			{
				iconRes = value;
			}
		}

		public string Date
		{
			get
			{
				return date;
			}
			set
			{
				date = value;
			}
		}

		public string Hour
		{
			get
			{
				return hour;
			}
			set
			{
				hour = value;
			}
		}

		public string Min
		{
			get
			{
				return min;
			}
			set
			{
				min = value;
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

		public string RingRaw
		{
			get
			{
				return ringRaw;
			}
			set
			{
				ringRaw = value;
			}
		}

		public string SmallIcon
		{
			get
			{
				return smallIcon;
			}
			set
			{
				smallIcon = value;
			}
		}

		public long FireTime
		{
			get
			{
				return fireTime;
			}
			set
			{
				fireTime = value;
			}
		}

		public string TickerText
		{
			get
			{
				return tickerText;
			}
			set
			{
				tickerText = value;
			}
		}

		public string Category
		{
			get
			{
				return category;
			}
			set
			{
				category = value;
			}
		}

		public int Importance
		{
			get
			{
				return importance;
			}
			set
			{
				importance = value;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" type:").Append(type).Append(",\n");
			stringBuilder.Append(" actionType:").Append(actionType).Append(",\n");
			stringBuilder.Append(" iconType:").Append(iconType).Append(",\n");
			stringBuilder.Append(" lights:").Append(lights).Append(",\n");
			stringBuilder.Append(" ring:").Append(ring).Append(",\n");
			stringBuilder.Append(" vibrate:").Append(vibrate).Append(",\n");
			stringBuilder.Append(" styleID:").Append(styleID).Append(",\n");
			stringBuilder.Append(" builderID:").Append(builderID).Append(",\n");
			stringBuilder.Append(" content:").Append(content).Append(",\n");
			stringBuilder.Append(" customContent:").Append(customContent).Append(",\n");
			stringBuilder.Append(" actionParameter:").Append(actionParameter).Append(",\n");
			stringBuilder.Append(" packageDownloadUrl:").Append(packageDownloadUrl).Append(",\n");
			stringBuilder.Append(" iconRes:").Append(iconRes).Append(",\n");
			stringBuilder.Append(" fireTime:").Append(fireTime).Append(",\n");
			stringBuilder.Append(" date:").Append(date).Append(",\n");
			stringBuilder.Append(" hour:").Append(hour).Append(",\n");
			stringBuilder.Append(" min:").Append(min).Append(",\n");
			stringBuilder.Append(" title:").Append(title).Append(",\n");
			stringBuilder.Append(" tickerText:").Append(tickerText).Append(",\n");
			stringBuilder.Append(" ringRaw:").Append(ringRaw).Append(",\n");
			stringBuilder.Append(" smallIcon:").Append(smallIcon).Append(",\n");
			stringBuilder.Append(" category:").Append(category).Append(",\n");
			stringBuilder.Append(" importance:").Append(importance).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		public GUALocalNotification()
		{
			category = CATEGORY_MSG;
			importance = IMPORTANCE_DEFAULT;
		}
	}
}
