namespace COSXML.Model.Tag
{
	[XmlRoot("CompleteMultipartUploadResult")]
	public sealed class CompleteResult
	{
		[XmlElement("Location")]
		public string location;

		[XmlElement("Bucket")]
		public string bucket;

		[XmlElement("Key")]
		public string key;

		[XmlElement("ETag")]
		public string eTag;

		public string GetInfo()
		{
			StringBuilder stringBuilder = new StringBuilder("{CompleteMultipartUploadResult:\n");
			stringBuilder.Append("Location:").Append(location).Append("\n");
			stringBuilder.Append("Bucket:").Append(bucket).Append("\n");
			stringBuilder.Append("Key:").Append(key).Append("\n");
			stringBuilder.Append("ETag:").Append(eTag).Append("\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
