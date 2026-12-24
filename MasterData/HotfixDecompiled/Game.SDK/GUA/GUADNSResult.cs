namespace GUA
{
	public class GUADNSResult : GUABaseResult
	{
		private string v4;

		private string v6;

		private string host;

		public string V4
		{
			get
			{
				return v4;
			}
			set
			{
				v4 = value;
			}
		}

		public string V6
		{
			get
			{
				return v6;
			}
			set
			{
				v6 = value;
			}
		}

		public string Host
		{
			get
			{
				return host;
			}
			set
			{
				host = value;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" base:").Append(base.ToString()).Append(",\n");
			stringBuilder.Append(" v4:").Append(v4).Append(",\n");
			stringBuilder.Append(" v6:").Append(v6).Append(",\n");
			stringBuilder.Append(" host:").Append(host).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
