namespace COSXML.Model.Tag
{
	[XmlRoot("Response")]
	public sealed class MediaBuckets
	{
		public sealed class MediaBucketListInfo
		{
			[XmlElement]
			public string BucketId;

			[XmlElement]
			public string Name;

			[XmlElement]
			public string Region;

			[XmlElement]
			public string CreateTime;
		}

		[XmlElement]
		public string RequestId;

		[XmlElement]
		public int TotalCount;

		[XmlElement]
		public int PageNumber;

		[XmlElement]
		public int PageSize;

		[XmlElement]
		public List<MediaBucketListInfo> MediaBucketList;
	}
}
