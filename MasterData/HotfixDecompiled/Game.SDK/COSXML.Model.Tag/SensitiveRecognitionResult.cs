namespace COSXML.Model.Tag
{
	[XmlRoot("RecognitionResult")]
	public sealed class SensitiveRecognitionResult
	{
		public sealed class RecognitionInfo
		{
			[XmlElement]
			public int Code;

			[XmlElement]
			public string Msg;

			[XmlElement]
			public int HitFlag;

			[XmlElement]
			public int Score;

			[XmlElement]
			public string Label;

			[XmlElement]
			public string Category;

			[XmlElement]
			public string SubLabel;

			[XmlElement]
			public List<AuditingJobResponseOcrResults> OcrResults;

			[XmlElement]
			public List<AuditingPictureJobResponseLibResults> LibResults;
		}

		public sealed class AuditingJobResponseOcrResults
		{
			[XmlElement]
			public string Text;

			[XmlElement]
			public List<string> Keywords;

			[XmlElement]
			public AuditingPictureJobResponseLocation Location;
		}

		public sealed class AuditingPictureJobResponseLocation
		{
			[XmlElement]
			public float X;

			[XmlElement]
			public float Y;

			[XmlElement]
			public float Height;

			[XmlElement]
			public float Width;

			[XmlElement]
			public float Rotate;
		}

		public sealed class AuditingPictureJobResponseLibResults
		{
			[XmlElement]
			public string ImageId;

			[XmlElement]
			public int Score;
		}

		[XmlElement("DataId")]
		public string DataId;

		[XmlElement("JobId")]
		public string JobId;

		[XmlElement("State")]
		public string State;

		[XmlElement("Object")]
		public string Object;

		[XmlElement("Url")]
		public string Url;

		[XmlElement("CompressionResult")]
		public int CompressionResult;

		[XmlElement("Result")]
		public int Result;

		[XmlElement("Label")]
		public string Label;

		[XmlElement("Category")]
		public string Category;

		[XmlElement("SubLabel")]
		public string SubLabel;

		[XmlElement("Score")]
		public int Score;

		[XmlElement("Text")]
		public string Text;

		[XmlElement("PornInfo")]
		public RecognitionInfo PornInfo;

		[XmlElement("QualityInfo")]
		public RecognitionInfo QualityInfo;

		[XmlElement("AdsInfo")]
		public RecognitionInfo AdsInfo;

		[XmlElement("PoliticsInfo")]
		public RecognitionInfo PoliticsInfo;

		[XmlElement("TerrorismInfo")]
		public RecognitionInfo TerrorismInfo;
	}
}
