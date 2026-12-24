namespace GCloud.MSDK
{
	public class MSDKToolsRet : MSDKBaseRet
	{
		private string link;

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

		public MSDKToolsRet()
		{
		}

		public MSDKToolsRet(string param)
			: base(param)
		{
		}

		public MSDKToolsRet(object json)
			: base(json)
		{
		}
	}
}
