namespace GCloud.MSDK
{
	public class MSDKGroupRet : MSDKBaseRet
	{
		private int status;

		private string groupID;

		private string groupName;

		private string groupOpenID;

		private List<MSDKGroupInfo> groupInfo;

		[JsonProp("status")]
		public int Status
		{
			get
			{
				return status;
			}
			set
			{
				status = value;
			}
		}

		[JsonProp("groupID")]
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

		[JsonProp("groupName")]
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

		[JsonProp("groupOpenID")]
		public string GroupOpenID
		{
			get
			{
				return groupOpenID;
			}
			set
			{
				groupOpenID = value;
			}
		}

		[JsonProp("group_list")]
		[JsonListProp(typeof(MSDKGroupInfo))]
		public List<MSDKGroupInfo> GroupInfo
		{
			get
			{
				return groupInfo;
			}
			set
			{
				groupInfo = value;
			}
		}

		public MSDKGroupRet()
		{
		}

		public MSDKGroupRet(string param)
			: base(param)
		{
		}

		public MSDKGroupRet(object json)
			: base(json)
		{
		}
	}
}
