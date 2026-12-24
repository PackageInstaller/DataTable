namespace COSXML.Model.Tag
{
	[XmlRoot]
	public sealed class CompleteMultipartUpload
	{
		public sealed class Part
		{
			[XmlElement("PartNumber")]
			public int partNumber;

			[XmlElement("ETag")]
			public string eTag;
		}

		[XmlElement("Part")]
		public List<Part> parts;
	}
}
