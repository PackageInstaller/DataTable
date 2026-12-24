namespace GUA
{
	public class GUAWebViewRet : GUABaseResult
	{
		private int msgType;

		private string msgJsonData;

		private float embedProgress;

		private string embedUrl;

		public int MsgType
		{
			get
			{
				return msgType;
			}
			set
			{
				msgType = value;
			}
		}

		public string MsgJsonData
		{
			get
			{
				return msgJsonData;
			}
			set
			{
				msgJsonData = value;
			}
		}

		public float EmbedProgress
		{
			get
			{
				return embedProgress;
			}
			set
			{
				embedProgress = value;
			}
		}

		public string EmbedUrl
		{
			get
			{
				return embedUrl;
			}
			set
			{
				embedUrl = value;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" base:").Append(base.ToString()).Append(",\n");
			stringBuilder.Append(" msgType:").Append(msgType).Append(",\n");
			stringBuilder.Append(" msgJsonData:").Append(msgJsonData).Append(",\n");
			stringBuilder.Append(" embedProgress:").Append(embedProgress).Append(",\n");
			stringBuilder.Append(" embedUrl:").Append(embedUrl).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
