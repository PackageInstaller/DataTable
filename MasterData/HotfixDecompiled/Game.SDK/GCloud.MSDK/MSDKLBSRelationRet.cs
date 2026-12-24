namespace GCloud.MSDK
{
	public class MSDKLBSRelationRet : MSDKBaseRet
	{
		private string isLost;

		private List<MSDKLBSPersonInfo> personList;

		[JsonProp("is_lost")]
		public string IsLost
		{
			get
			{
				return isLost;
			}
			set
			{
				isLost = value;
			}
		}

		[JsonListProp(typeof(MSDKLBSPersonInfo))]
		[JsonProp("personList")]
		public List<MSDKLBSPersonInfo> PersonInfoList
		{
			get
			{
				return personList;
			}
			set
			{
				personList = value;
			}
		}

		public MSDKLBSRelationRet()
		{
		}

		public MSDKLBSRelationRet(string param)
			: base(param)
		{
		}

		public MSDKLBSRelationRet(object json)
			: base(json)
		{
		}
	}
}
