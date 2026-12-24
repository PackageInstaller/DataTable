namespace COSXML.Model.Tag
{
	[XmlRoot("Delete")]
	public sealed class Delete
	{
		public sealed class DeleteObject
		{
			[XmlElement("Key")]
			public string key;

			[XmlElement("VersionId")]
			public string versionId;
		}

		[XmlElement("Quiet")]
		public bool quiet;

		[XmlElement("Object")]
		public List<DeleteObject> deleteObjects;
	}
}
