namespace GUA
{
	public class GUAExtendResult : GUABaseResult
	{
		private string channel;

		private string extendMethodName;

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

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" base:").Append(base.ToString()).Append("\n");
			stringBuilder.Append(" channel:").Append(channel).Append(",\n");
			stringBuilder.Append(" extendMethodName:").Append(extendMethodName).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
