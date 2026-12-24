namespace COSXML.Model.Tag
{
	[XmlRoot("UploadResult")]
	public sealed class PicOperationUploadResult
	{
		public sealed class OriginalInfo
		{
			[XmlElement]
			public string Key;

			[XmlElement]
			public string Location;

			[XmlElement]
			public string ETag;

			[XmlElement("ImageInfo")]
			public ImageInfo imageInfo;
		}

		public sealed class ImageInfo
		{
			[XmlElement]
			public string Format;

			[XmlElement]
			public int Width;

			[XmlElement]
			public int Height;

			[XmlElement]
			public int Quality;

			[XmlElement]
			public string Ave;

			[XmlElement]
			public int Orientation;
		}

		public sealed class ProcessResults
		{
			[XmlElement("Object")]
			public List<ProcessResult> results;

			public ProcessResults()
			{
				results = new List<ProcessResult>();
			}
		}

		public sealed class ProcessResult
		{
			[XmlElement]
			public string Key;

			[XmlElement]
			public string Location;

			[XmlElement]
			public string Format;

			[XmlElement]
			public int Width;

			[XmlElement]
			public int Height;

			[XmlElement]
			public int Size;

			[XmlElement]
			public int Quality;

			[XmlElement]
			public string ETag;

			[XmlElement]
			public int WatermarkStatus;

			[XmlElement]
			public int CodeStatus;

			[XmlElement]
			public QRcodeInfo QRcodeInfo;
		}

		public sealed class QRcodeInfo
		{
			[XmlElement]
			public string CodeUrl;

			[XmlElement]
			public CodeLocation CodeLocation;
		}

		public sealed class CodeLocation
		{
			[XmlElement]
			public List<string> Point;
		}

		[XmlElement("OriginalInfo")]
		public OriginalInfo originalInfo;

		[XmlElement("ProcessResults")]
		public ProcessResults processResults;
	}
}
