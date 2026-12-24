namespace GCloud.MSDK
{
	public class MSDKBaseRet : JsonSerializable
	{
		private int methodNameID;

		private int retCode;

		private string retMsg;

		private int thirdCode;

		private string thirdMsg;

		private string extraJson;

		[JsonProp("methodNameID")]
		public int MethodNameId
		{
			get
			{
				return methodNameID;
			}
			set
			{
				methodNameID = value;
			}
		}

		[JsonProp("retCode")]
		public int RetCode
		{
			get
			{
				return retCode;
			}
			set
			{
				retCode = value;
			}
		}

		[JsonProp("retMsg")]
		public string RetMsg
		{
			get
			{
				return retMsg;
			}
			set
			{
				retMsg = value;
			}
		}

		[JsonProp("ret")]
		public int ThirdCode
		{
			get
			{
				return thirdCode;
			}
			set
			{
				thirdCode = value;
			}
		}

		[JsonProp("msg")]
		public string ThirdMsg
		{
			get
			{
				return thirdMsg;
			}
			set
			{
				thirdMsg = value;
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

		public MSDKBaseRet()
		{
		}

		public MSDKBaseRet(string param)
			: base(param)
		{
		}

		public MSDKBaseRet(object json)
			: base(json)
		{
		}
	}
}
