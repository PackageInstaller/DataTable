namespace COSXML.Model.Tag
{
	[XmlRoot("Response")]
	public sealed class CensorJobsResponse
	{
		public sealed class JobsDetailContent
		{
			[XmlElement]
			public string JobId;

			[XmlElement]
			public string State;

			[XmlElement]
			public string CreationTime;
		}

		[XmlElement]
		public JobsDetailContent JobsDetail;
	}
}
