namespace COSXML.Model.Tag
{
	[XmlRoot("ListPartsResult")]
	public sealed class ListParts
	{
		public sealed class Owner
		{
			[XmlElement("ID")]
			public string id;

			[XmlElement("DisplayName")]
			public string disPlayName;
		}

		public sealed class Initiator
		{
			[XmlElement("ID")]
			public string id;

			[XmlElement("DisplayName")]
			public string disPlayName;
		}

		public sealed class Part
		{
			[XmlElement("PartNumber")]
			public string partNumber;

			[XmlElement("LastModified")]
			public string lastModified;

			[XmlElement("ETag")]
			public string eTag;

			[XmlElement("Size")]
			public string size;
		}

		[XmlElement("Bucket")]
		public string bucket;

		[XmlElement("Encoding-type")]
		public string encodingType;

		[XmlElement("Key")]
		public string key;

		[XmlElement("UploadId")]
		public string uploadId;

		[XmlElement("Owner")]
		public Owner owner;

		[XmlElement("PartNumberMarker")]
		public string partNumberMarker;

		[XmlElement("Initiator")]
		public Initiator initiator;

		[XmlElement("StorageClass")]
		public string storageClass;

		[XmlElement("NextPartNumberMarker")]
		public string nextPartNumberMarker;

		[XmlElement("MaxParts")]
		public string maxParts;

		[XmlElement("IsTruncated")]
		public bool isTruncated;

		[XmlElement("Part")]
		public List<Part> parts;
	}
}
