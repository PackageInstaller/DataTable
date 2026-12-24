namespace COSXML.Model.Tag
{
	[XmlRoot("CopyObjectResult")]
	public sealed class CopyObject
	{
		[XmlElement("ETag")]
		public string eTag;

		[XmlElement("LastModified")]
		public string lastModified;

		[XmlElement("VersionId")]
		public string versionId;

		[XmlElement("CRC64")]
		public string crc64;

		public string GetInfo()
		{
			StringBuilder stringBuilder = new StringBuilder("{CopyObject:\n");
			stringBuilder.Append("ETag:").Append(eTag).Append("\n");
			stringBuilder.Append("LastModified:").Append(lastModified).Append("\n");
			stringBuilder.Append("VersionId:").Append(versionId).Append("\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
