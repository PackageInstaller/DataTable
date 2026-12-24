namespace GCloud.MSDK
{
	public class MSDKGroupInfo : JsonSerializable
	{
		private string groupID;

		private string groupName;

		private string extraJson;

		[JsonProp("gc")]
		public string GroupId
		{
			get
			{
				return groupID;
			}
			set
			{
				groupID = value;
			}
		}

		[JsonProp("group_name")]
		public string GroupName
		{
			get
			{
				return groupName;
			}
			set
			{
				groupName = value;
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

		public MSDKGroupInfo()
		{
		}

		public MSDKGroupInfo(string param)
			: base(param)
		{
		}

		public MSDKGroupInfo(object json)
			: base(json)
		{
		}
	}
}
