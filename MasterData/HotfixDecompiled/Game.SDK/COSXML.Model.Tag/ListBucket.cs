namespace COSXML.Model.Tag
{
	[XmlRoot("ListBucketResult")]
	public sealed class ListBucket
	{
		public sealed class Contents
		{
			[XmlElement("Key")]
			public string key;

			[XmlElement("LastModified")]
			public string lastModified;

			[XmlElement("ETag")]
			public string eTag;

			[XmlElement("Size")]
			public long size;

			[XmlElement("Owner")]
			public Owner owner;

			[XmlElement("StorageClass")]
			public string storageClass;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Contents:\n");
				stringBuilder.Append("Key:").Append(key).Append("\n");
				stringBuilder.Append("LastModified:").Append(lastModified).Append("\n");
				stringBuilder.Append("ETag:").Append(eTag).Append("\n");
				stringBuilder.Append("Size:").Append(size).Append("\n");
				if (owner != null)
				{
					stringBuilder.Append(owner.GetInfo()).Append("\n");
				}
				stringBuilder.Append("StorageClass:").Append(storageClass).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class CommonPrefixes
		{
			[XmlElement("Prefix")]
			public string prefix;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{CommonPrefixes:\n");
				stringBuilder.Append("Prefix:").Append(prefix).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class Owner
		{
			[XmlElement("ID")]
			public string id;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Owner:\n");
				stringBuilder.Append("Id:").Append(id).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		[XmlElement("Name")]
		public string name;

		[XmlElement("EncodingType")]
		public string encodingType;

		[XmlElement("Prefix")]
		public string prefix;

		[XmlElement("Marker")]
		public string marker;

		[XmlElement("MaxKeys")]
		public int maxKeys;

		[XmlElement("IsTruncated")]
		public bool isTruncated;

		[XmlElement("NextMarker")]
		public string nextMarker;

		[XmlElement("Contents")]
		public List<Contents> contentsList;

		[XmlElement("CommonPrefixes")]
		public List<CommonPrefixes> commonPrefixesList;

		[XmlElement("Delimiter")]
		public string delimiter;

		public string GetInfo()
		{
			StringBuilder stringBuilder = new StringBuilder("{ListBucket:\n");
			stringBuilder.Append("Name:").Append(name).Append("\n");
			stringBuilder.Append("Encoding-Type:").Append(encodingType).Append("\n");
			stringBuilder.Append("Prefix:").Append(prefix).Append("\n");
			stringBuilder.Append("Marker:").Append(marker).Append("\n");
			stringBuilder.Append("MaxKeys:").Append(maxKeys).Append("\n");
			stringBuilder.Append("IsTruncated:").Append(isTruncated).Append("\n");
			stringBuilder.Append("NextMarker:").Append(nextMarker).Append("\n");
			if (contentsList != null)
			{
				foreach (Contents contents in contentsList)
				{
					if (contents != null)
					{
						stringBuilder.Append(contents.GetInfo()).Append("\n");
					}
				}
			}
			if (commonPrefixesList != null)
			{
				foreach (CommonPrefixes commonPrefixes in commonPrefixesList)
				{
					if (commonPrefixes != null)
					{
						stringBuilder.Append(commonPrefixes.GetInfo()).Append("\n");
					}
				}
			}
			stringBuilder.Append("Delimiter:").Append(delimiter).Append("\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
