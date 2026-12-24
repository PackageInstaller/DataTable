namespace COSXML.Model.Tag
{
	[XmlRoot("RefererConfiguration")]
	public sealed class RefererConfiguration
	{
		[XmlElement("Status")]
		public string Status;

		[XmlElement("RefererType")]
		public string RefererType;

		[XmlElement("DomainList")]
		public DomainList domainList;

		[XmlElement("EmptyReferConfiguration")]
		public string EmptyReferConfiguration;

		public string GetInfo()
		{
			StringBuilder stringBuilder = new StringBuilder("{RefererConfiguration:\n");
			stringBuilder.Append("Status:").Append(Status).Append("\n");
			stringBuilder.Append("RefererType:").Append(RefererType).Append("\n");
			if (domainList != null)
			{
				stringBuilder.Append(domainList.GetInfo());
			}
			if (EmptyReferConfiguration == null)
			{
				stringBuilder.Append("EmptyReferConfiguration:").Append(EmptyReferConfiguration).Append("\n");
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
