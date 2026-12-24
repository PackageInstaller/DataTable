namespace COSXML.Model.Tag
{
	[XmlRoot("InitiateMultipartUploadResult")]
	public sealed class InitiateMultipartUpload
	{
		[XmlElement("Bucket")]
		public string bucket;

		[XmlElement("Key")]
		public string key;

		[XmlElement("UploadId")]
		public string uploadId;
	}
}
