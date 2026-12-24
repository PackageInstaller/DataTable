namespace COSXML.Model.Tag
{
	[XmlRoot("RestoreRequest")]
	public sealed class RestoreConfigure
	{
		public sealed class CASJobParameters
		{
			[XmlElement("Tier")]
			public Tier tier = Tier.Standard;
		}

		public enum Tier
		{
			[CosValue("Expedited")]
			Expedited,
			[CosValue("Standard")]
			Standard,
			[CosValue("Bulk")]
			Bulk
		}

		[XmlElement("Days")]
		public int days;

		[XmlElement("CASJobParameters")]
		public CASJobParameters casJobParameters;
	}
}
