namespace GCloud.MSDK
{
	public class MSDKGroupMessage : JsonSerializable
	{
		private int type;

		private int actionReport;

		private string title;

		private string desc;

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

		[JsonProp("actionReport")]
		public int ActionReport
		{
			get
			{
				return actionReport;
			}
			set
			{
				actionReport = value;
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

		public MSDKGroupMessage()
		{
		}

		public MSDKGroupMessage(string param)
			: base(param)
		{
		}

		public MSDKGroupMessage(object json)
			: base(json)
		{
		}
	}
}
