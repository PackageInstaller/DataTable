namespace GCloud.MSDK
{
	public class MSDKExtendRet : MSDKBaseRet
	{
		private string channel;

		private string extendMethodName;

		[JsonProp("channel")]
		public string Channel
		{
			get
			{
				return channel;
			}
			set
			{
				channel = value;
			}
		}

		[JsonProp("extend_method_name")]
		public string ExtendMethodName
		{
			get
			{
				return extendMethodName;
			}
			set
			{
				extendMethodName = value;
			}
		}

		public MSDKExtendRet()
		{
		}

		public MSDKExtendRet(string param)
			: base(param)
		{
		}

		public MSDKExtendRet(object json)
			: base(json)
		{
		}
	}
}
