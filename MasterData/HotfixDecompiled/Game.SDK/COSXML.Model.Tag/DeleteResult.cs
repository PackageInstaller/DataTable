namespace COSXML.Model.Tag
{
	[XmlRoot("DeleteResult")]
	public sealed class DeleteResult
	{
		public sealed class Deleted
		{
			[XmlElement("Key")]
			public string key;

			[XmlElement("VersionId")]
			public string versionId;

			[XmlElement("DeleteMarker")]
			public string deleteMarker;

			[XmlElement("DeleteMarkerVersionId")]
			public string deleteMarkerVersionId;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Deleted:\n");
				stringBuilder.Append("Key:").Append(key).Append("\n");
				stringBuilder.Append("VersionId:").Append(versionId).Append("\n");
				stringBuilder.Append("DeleteMarker:").Append(deleteMarker).Append("\n");
				stringBuilder.Append("DeleteMarkerVersionId:").Append(deleteMarkerVersionId).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class Error
		{
			[XmlElement("Key")]
			public string key;

			[XmlElement("Code")]
			public string code;

			[XmlElement("Message")]
			public string message;

			[XmlElement("VersionId")]
			public string versionId;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Error:\n");
				stringBuilder.Append("Key:").Append(key).Append("\n");
				stringBuilder.Append("Code:").Append(code).Append("\n");
				stringBuilder.Append("Message:").Append(message).Append("\n");
				stringBuilder.Append("VersionId:").Append(versionId).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		[XmlElement("Deleted")]
		public List<Deleted> deletedList;

		[XmlElement("Error")]
		public List<Error> errorList;

		public string GetInfo()
		{
			StringBuilder stringBuilder = new StringBuilder("{DeleteResult:\n");
			if (deletedList != null)
			{
				foreach (Deleted deleted in deletedList)
				{
					if (deleted != null)
					{
						stringBuilder.Append(deleted.GetInfo()).Append("\n");
					}
				}
			}
			if (errorList != null)
			{
				foreach (Error error in errorList)
				{
					if (error != null)
					{
						stringBuilder.Append(error.GetInfo()).Append("\n");
					}
				}
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
