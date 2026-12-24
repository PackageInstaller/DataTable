namespace GUA
{
	public class GUAToolsResult : GUABaseResult
	{
		private string link;

		private string url;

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

		public string Url
		{
			get
			{
				return url;
			}
			set
			{
				url = value;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" GUAToolsResult:").Append("{\n");
			stringBuilder.Append(" link:").Append(Link).Append(",\n");
			stringBuilder.Append(" url:").Append(Url).Append(",\n");
			stringBuilder.Append("}\n");
			stringBuilder.Append(base.ToString()).Append("\n");
			return stringBuilder.ToString();
		}
	}
}
