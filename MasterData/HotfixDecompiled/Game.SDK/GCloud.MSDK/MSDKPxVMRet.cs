namespace GCloud.MSDK
{
	public class MSDKPxVMRet : MSDKBaseRet
	{
		private int requestId;

		private string message;

		[JsonProp("requestId")]
		public int RequestId
		{
			get
			{
				return requestId;
			}
			set
			{
				requestId = value;
			}
		}

		[JsonProp("message")]
		public string Message
		{
			get
			{
				return message;
			}
			set
			{
				message = value;
			}
		}

		public MSDKPxVMRet()
		{
		}

		public MSDKPxVMRet(string param)
			: base(param)
		{
		}

		public MSDKPxVMRet(object json)
			: base(json)
		{
		}
	}
}
