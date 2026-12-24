namespace GUA
{
	public class GUABaseResult
	{
		private int methodId;

		private int retCode;

		private string retMsg;

		private int thirdCode;

		private string thirdMsg;

		private string extraJson;

		public int MethodId
		{
			get
			{
				return methodId;
			}
			set
			{
				methodId = value;
			}
		}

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

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" methodId:").Append(methodId).Append(",\n");
			stringBuilder.Append(" retCode:").Append(retCode).Append(",\n");
			stringBuilder.Append(" retMsg:").Append(retMsg).Append(",\n");
			stringBuilder.Append(" thirdCode:").Append(thirdCode).Append(",\n");
			stringBuilder.Append(" thirdMsg:").Append(thirdMsg).Append(",\n");
			stringBuilder.Append(" extraJson:").Append(extraJson).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
