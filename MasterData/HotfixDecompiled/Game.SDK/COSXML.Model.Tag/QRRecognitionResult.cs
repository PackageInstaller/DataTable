namespace COSXML.Model.Tag
{
	[XmlRoot("Response")]
	public sealed class QRRecognitionResult
	{
		public sealed class QRcodeRecognitionInfo
		{
			[XmlElement]
			public string CodeUrl;

			[XmlElement]
			public CodeLocationInfo CodeLocation;
		}

		public sealed class CodeLocationInfo
		{
			[XmlElement]
			public List<string> Point;
		}

		[XmlElement]
		public int CodeStatus;

		[XmlElement]
		public QRcodeRecognitionInfo QRcodeInfo;

		[XmlElement]
		public string ResultImage;
	}
}
