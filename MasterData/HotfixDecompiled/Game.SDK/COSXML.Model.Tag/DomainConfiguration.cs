namespace COSXML.Model.Tag
{
	[XmlRoot("DomainConfiguration")]
	public sealed class DomainConfiguration
	{
		public sealed class DomainRule
		{
			[XmlElement]
			public string Name;

			[XmlElement]
			public string Status;

			[XmlElement]
			public string Type;

			[XmlElement("ForcedReplacement")]
			public string Replace;
		}

		[XmlElement("DomainRule")]
		public DomainRule rule;
	}
}
