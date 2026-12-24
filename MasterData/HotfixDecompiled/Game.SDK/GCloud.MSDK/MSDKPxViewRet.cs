namespace GCloud.MSDK
{
	public class MSDKPxViewRet : MSDKBaseRet
	{
		private int viewId;

		private string pageMessage;

		[JsonProp("viewId")]
		public int ViewId
		{
			get
			{
				return viewId;
			}
			set
			{
				viewId = value;
			}
		}

		[JsonProp("pageMessage")]
		public string PageMessage
		{
			get
			{
				return pageMessage;
			}
			set
			{
				pageMessage = value;
			}
		}

		public MSDKPxViewRet()
		{
		}

		public MSDKPxViewRet(string param)
			: base(param)
		{
		}

		public MSDKPxViewRet(object json)
			: base(json)
		{
		}
	}
}
