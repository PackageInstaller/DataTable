namespace COSXML.Model.Tag
{
	[XmlRoot]
	public sealed class CORSConfiguration
	{
		public sealed class CORSRule
		{
			[XmlElement("ID")]
			public string id;

			[XmlElement("AllowedOrigin")]
			public List<string> allowedOrigins;

			[XmlElement("AllowedMethod")]
			public List<string> allowedMethods;

			[XmlElement("AllowedHeader")]
			public List<string> allowedHeaders;

			[XmlElement("ExposeHeader")]
			public List<string> exposeHeaders;

			[XmlElement("MaxAgeSeconds")]
			public int maxAgeSeconds;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{CORSRule:\n");
				stringBuilder.Append("ID:").Append(id).Append("\n");
				if (allowedOrigins != null)
				{
					foreach (string allowedOrigin in allowedOrigins)
					{
						if (allowedOrigin != null)
						{
							stringBuilder.Append("AllowedOrigin:").Append(allowedOrigin).Append("\n");
						}
					}
				}
				if (allowedMethods != null)
				{
					foreach (string allowedMethod in allowedMethods)
					{
						if (allowedMethod != null)
						{
							stringBuilder.Append("AllowedMethod:").Append(allowedMethod).Append("\n");
						}
					}
				}
				if (allowedHeaders != null)
				{
					foreach (string allowedHeader in allowedHeaders)
					{
						if (allowedHeader != null)
						{
							stringBuilder.Append("AllowedHeader:").Append(allowedHeader).Append("\n");
						}
					}
				}
				if (exposeHeaders != null)
				{
					foreach (string exposeHeader in exposeHeaders)
					{
						if (exposeHeader != null)
						{
							stringBuilder.Append("ExposeHeader:").Append(exposeHeader).Append("\n");
						}
					}
				}
				stringBuilder.Append("MaxAgeSeconds:").Append(maxAgeSeconds).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		[XmlElement("CORSRule")]
		public List<CORSRule> corsRules;

		public string GetInfo()
		{
			StringBuilder stringBuilder = new StringBuilder("{CORSConfiguration:\n");
			if (corsRules != null)
			{
				foreach (CORSRule corsRule in corsRules)
				{
					if (corsRule != null)
					{
						stringBuilder.Append(corsRule.GetInfo()).Append("\n");
					}
				}
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
