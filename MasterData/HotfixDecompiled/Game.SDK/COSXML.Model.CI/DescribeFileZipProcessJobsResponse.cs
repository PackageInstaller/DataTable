namespace COSXML.Model.CI
{
	[XmlRoot("Response")]
	public sealed class DescribeFileZipProcessJobsResponse
	{
		public sealed class CreateFileZipProcessJobsResponseJobsDetail
		{
			[XmlElement]
			public string Code;

			[XmlElement]
			public string Message;

			[XmlElement]
			public string JobId;

			[XmlElement]
			public string Tag;

			[XmlElement]
			public string State;

			[XmlElement]
			public int Progress;

			[XmlElement]
			public string CreationTime;

			[XmlElement]
			public string StartTime;

			[XmlElement]
			public string EndTime;

			[XmlElement]
			public string QueueId;

			[XmlElement]
			public CreateFileZipProcessJobsResponseOperation Operation;
		}

		public sealed class CreateFileZipProcessJobsResponseOperation
		{
			[XmlElement]
			public string UserData;

			[XmlElement]
			public CreateFileZipProcessJobsOutput Output;

			[XmlElement]
			public FileCompressConfig FileCompressConfig;

			[XmlElement]
			public FileCompressResult FileCompressResult;
		}

		public sealed class CreateFileZipProcessJobsOutput
		{
			[XmlElement]
			public string Region;

			[XmlElement]
			public string Bucket;

			[XmlElement]
			public string Object;
		}

		public sealed class FileCompressConfig
		{
			[XmlElement]
			public string Flatten;

			[XmlElement]
			public string Format;

			[XmlElement]
			public string Type;

			[XmlElement]
			public string CompressKey;

			[XmlElement]
			public string UrlList;

			[XmlElement]
			public string Prefix;

			[XmlElement]
			public List<string> Key;

			[XmlElement]
			public string IgnoreError;

			[XmlElement]
			public List<KeyConfig> KeyConfig;
		}

		public sealed class KeyConfig
		{
			[XmlElement]
			public string Key;

			[XmlElement]
			public string Rename;

			[XmlElement]
			public string ImageParams;
		}

		public sealed class FileCompressResult
		{
			[XmlElement]
			public string Region;

			[XmlElement]
			public string Bucket;

			[XmlElement]
			public string Object;

			[XmlElement]
			public string CompressFileCount;

			[XmlElement]
			public string ErrorCount;
		}

		[XmlElement("JobsDetail")]
		public List<CreateFileZipProcessJobsResponseJobsDetail> JobsDetail;

		[XmlElement("NonExistJobIds")]
		public List<string> NonExistJobIds;
	}
}
