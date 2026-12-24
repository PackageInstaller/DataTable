namespace COSXML.Model.Tag
{
	[XmlRoot]
	public sealed class IntelligentTieringConfiguration
	{
		public sealed class IntelligentTieringTransition
		{
			[XmlElement]
			public int Days;

			public int RequestFrequent;
		}

		[XmlElement]
		public string Status;

		[XmlElement]
		public IntelligentTieringTransition Transition;

		public bool IsEnabled()
		{
			return "Enabled".Equals(Status);
		}
	}
}
