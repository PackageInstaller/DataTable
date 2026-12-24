namespace GCloud.MSDK
{
	public class MSDKFriendRet : MSDKBaseRet
	{
		private List<MSDKPersonInfo> friendInfoList;

		[JsonProp("lists")]
		[JsonListProp(typeof(MSDKPersonInfo))]
		public List<MSDKPersonInfo> FriendInfoList
		{
			get
			{
				return friendInfoList;
			}
			set
			{
				friendInfoList = value;
			}
		}

		public MSDKFriendRet()
		{
		}

		public MSDKFriendRet(string param)
			: base(param)
		{
		}

		public MSDKFriendRet(object json)
			: base(json)
		{
		}
	}
}
