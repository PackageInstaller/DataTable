namespace GCloud.MSDK
{
	public class MSDKGroupMemberRet : MSDKBaseRet
	{
		private int count;

		private string openIDs;

		[JsonProp("count")]
		public int Count
		{
			get
			{
				return count;
			}
			set
			{
				count = value;
			}
		}

		[JsonProp("openIDs")]
		public string OpenIDs
		{
			get
			{
				return openIDs;
			}
			set
			{
				openIDs = value;
			}
		}

		public MSDKGroupMemberRet()
		{
		}

		public MSDKGroupMemberRet(string param)
			: base(param)
		{
		}

		public MSDKGroupMemberRet(object json)
			: base(json)
		{
		}
	}
}
