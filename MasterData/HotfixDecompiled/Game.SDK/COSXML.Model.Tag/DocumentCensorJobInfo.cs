namespace COSXML.Model.Tag
{
	[XmlRoot("Request")]
	public sealed class DocumentCensorJobInfo
	{
		public sealed class Input
		{
			[XmlElement("Url")]
			public string url;

			[XmlElement("Type")]
			public string type;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Input:\n");
				stringBuilder.Append("Url:" + url + "\n");
				if (type != null)
				{
					stringBuilder.Append("Type:" + type + "\n");
				}
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class Conf
		{
			[XmlElement("DetectType")]
			public string detectType;

			[XmlElement("Callback")]
			public string callback;

			[XmlElement("BizType")]
			public string bizType;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Conf:\n");
				stringBuilder.Append("DetectType:").Append(detectType).Append("\n");
				if (callback != null)
				{
					stringBuilder.Append("Callback:").Append(callback).Append("\n");
				}
				if (bizType != null)
				{
					stringBuilder.Append("BizType:").Append(bizType).Append("\n");
				}
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		[XmlElement("Input")]
		public Input input;

		[XmlElement("Conf")]
		public Conf conf;

		public string GetInfo()
		{
			StringBuilder stringBuilder = new StringBuilder("{Request:\n");
			stringBuilder.Append(input.GetInfo()).Append("\n");
			stringBuilder.Append(conf.GetInfo()).Append("\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
