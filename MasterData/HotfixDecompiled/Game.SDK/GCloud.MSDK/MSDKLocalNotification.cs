namespace GCloud.MSDK
{
	public class MSDKLocalNotification : JsonSerializable
	{
		public static readonly string CATEGORY_MSG = "msg";

		public static readonly int IMPORTANCE_DEFAULT = 3;

		private int type;

		private int actionType;

		private int iconType;

		private int lights;

		private int ring;

		private int vibrate;

		private int styleID;

		private long builderID;

		private string content;

		private string customContent;

		private string activity;

		private string packageDownloadUrl;

		private string packageName;

		private string iconRes;

		private string date;

		private string hour;

		private string intent;

		private string min;

		private string title;

		private string url;

		private string ringRaw;

		private string smallIcon;

		private string category;

		private int importance;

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

		[JsonProp("actionType")]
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

		[JsonProp("iconType")]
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

		[JsonProp("lights")]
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

		[JsonProp("ring")]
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

		[JsonProp("vibrate")]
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

		[JsonProp("styleID")]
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

		[JsonProp("builderID")]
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

		[JsonProp("content")]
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

		[JsonProp("customContent")]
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

		[JsonProp("activity")]
		public string Activity
		{
			get
			{
				return activity;
			}
			set
			{
				activity = value;
			}
		}

		[JsonProp("packageDownloadUrl")]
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

		[JsonProp("packageName")]
		public string PackageName
		{
			get
			{
				return packageName;
			}
			set
			{
				packageName = value;
			}
		}

		[JsonProp("iconRes")]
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

		[JsonProp("date")]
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

		[JsonProp("hour")]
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

		[JsonProp("intent")]
		public string Intent
		{
			get
			{
				return intent;
			}
			set
			{
				intent = value;
			}
		}

		[JsonProp("min")]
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

		[JsonProp("url")]
		public string Url
		{
			get
			{
				return url;
			}
			set
			{
				url = value;
			}
		}

		[JsonProp("ringRaw")]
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

		[JsonProp("smallIcon")]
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

		[JsonProp("category")]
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

		[JsonProp("importance")]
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

		public MSDKLocalNotification()
		{
			category = CATEGORY_MSG;
			importance = IMPORTANCE_DEFAULT;
		}

		public MSDKLocalNotification(string param)
			: base(param)
		{
		}

		public MSDKLocalNotification(object json)
			: base(json)
		{
		}
	}
}
