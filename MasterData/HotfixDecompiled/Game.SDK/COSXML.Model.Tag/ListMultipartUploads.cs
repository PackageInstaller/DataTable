namespace COSXML.Model.Tag
{
	[XmlRoot("ListMultipartUploadsResult")]
	public sealed class ListMultipartUploads
	{
		public sealed class Upload
		{
			[XmlElement("Key")]
			public string key;

			[XmlElement("UploadId")]
			public string uploadID;

			[XmlElement("StorageClass")]
			public string storageClass;

			[XmlElement("Initiator")]
			public Initiator initiator;

			[XmlElement("Owner")]
			public Owner owner;

			[XmlElement("Initiated")]
			public string initiated;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Upload:\n");
				stringBuilder.Append("Key:").Append(key).Append("\n");
				stringBuilder.Append("UploadID:").Append(uploadID).Append("\n");
				stringBuilder.Append("StorageClass:").Append(storageClass).Append("\n");
				if (initiator != null)
				{
					stringBuilder.Append(initiator.GetInfo()).Append("\n");
				}
				if (owner != null)
				{
					stringBuilder.Append(owner.GetInfo()).Append("\n");
				}
				stringBuilder.Append("Initiated:").Append(initiated).Append("\n");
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

		public sealed class Initiator
		{
			[XmlElement("UIN")]
			public string uin;

			[XmlElement("ID")]
			public string id;

			[XmlElement("DisplayName")]
			public string displayName;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Initiator:\n");
				stringBuilder.Append("Uin:").Append(uin).Append("\n");
				stringBuilder.Append("Id:").Append(id).Append("\n");
				stringBuilder.Append("DisplayName:").Append(displayName).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class Owner
		{
			public string uid;

			[XmlElement("ID")]
			public string id;

			[XmlElement("DisplayName")]
			public string displayName;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Owner:\n");
				stringBuilder.Append("Uid:").Append(uid).Append("\n");
				stringBuilder.Append("Id:").Append(id).Append("\n");
				stringBuilder.Append("DisplayName:").Append(displayName).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		[XmlElement("Bucket")]
		public string bucket;

		[XmlElement("Encoding-type")]
		public string encodingType;

		[XmlElement("KeyMarker")]
		public string keyMarker;

		[XmlElement("UploadIdMarker")]
		public string uploadIdMarker;

		[XmlElement("NextKeyMarker")]
		public string nextKeyMarker;

		[XmlElement("NextUploadIdMarker")]
		public string nextUploadIdMarker;

		[XmlElement("MaxUploads")]
		public string maxUploads;

		[XmlElement("IsTruncated")]
		public bool isTruncated;

		[XmlElement("Prefix")]
		public string prefix;

		[XmlElement("Delimiter")]
		public string delimiter;

		[XmlElement("Upload")]
		public List<Upload> uploads;

		[XmlElement("CommonPrefixes")]
		public List<CommonPrefixes> commonPrefixesList;

		public string GetInfo()
		{
			StringBuilder stringBuilder = new StringBuilder("{ListMultipartUploads:\n");
			stringBuilder.Append("Bucket:").Append(bucket).Append("\n");
			stringBuilder.Append("EncodingType:").Append(encodingType).Append("\n");
			stringBuilder.Append("KeyMarker:").Append(keyMarker).Append("\n");
			stringBuilder.Append("UploadIdMarker:").Append(uploadIdMarker).Append("\n");
			stringBuilder.Append("NextKeyMarker:").Append(nextKeyMarker).Append("\n");
			stringBuilder.Append("NextUploadIdMarker:").Append(nextUploadIdMarker).Append("\n");
			stringBuilder.Append("MaxUploads:").Append(maxUploads).Append("\n");
			stringBuilder.Append("IsTruncated:").Append(isTruncated).Append("\n");
			stringBuilder.Append("Prefix:").Append(prefix).Append("\n");
			stringBuilder.Append("Delimiter:").Append(delimiter).Append("\n");
			if (uploads != null)
			{
				foreach (Upload upload in uploads)
				{
					if (upload != null)
					{
						stringBuilder.Append(upload.GetInfo()).Append("\n");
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
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
