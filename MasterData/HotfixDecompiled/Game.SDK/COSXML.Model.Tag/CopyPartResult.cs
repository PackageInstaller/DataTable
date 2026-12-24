namespace COSXML.Model.Tag
{
	[XmlRoot("CopyPartResult")]
	public sealed class CopyPartResult
	{
		[XmlElement("ETag")]
		public string eTag;

		[XmlElement("LastModified")]
		public string lastModified;
	}
}
