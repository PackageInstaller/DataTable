namespace COSXML.Model.Tag
{
	[XmlRoot("Response")]
	public sealed class DocProcessResponse
	{
		public class Detail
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
			public string CreationTime;

			[XmlElement]
			public string StartTime;

			[XmlElement]
			public string EndTime;

			[XmlElement]
			public string QueueId;

			[XmlElement]
			public string QueueType;

			[XmlElement]
			public InputInfo Input;

			[XmlElement]
			public Operation Operation;
		}

		public class InputInfo
		{
			[XmlElement]
			public string BucketId;

			[XmlElement]
			public string Object;

			[XmlElement]
			public string Region;
		}

		public class Operation
		{
			[XmlElement]
			public DocProcess DocProcess;

			[XmlElement]
			public DocProcessResult DocProcessResult;

			[XmlElement]
			public Output Output;
		}

		public class DocProcess
		{
			[XmlElement]
			public string SrcType;

			[XmlElement]
			public string TgtType;

			[XmlElement]
			public string StartPage;

			[XmlElement]
			public string EndPage;

			[XmlElement]
			public string ImageDpi;

			[XmlElement]
			public string ImageParams;

			[XmlElement]
			public string PageRanges;

			[XmlElement]
			public string Comments;

			[XmlElement]
			public string DocPassword;

			[XmlElement]
			public string PaperDirection;

			[XmlElement]
			public string PicPagination;

			[XmlElement]
			public string PaperSize;

			[XmlElement]
			public string Quality;

			[XmlElement]
			public string SheetId;

			[XmlElement]
			public string Zoom;
		}

		public class DocProcessResult
		{
			[XmlElement]
			public string FailPageCount;

			[XmlElement]
			public string SuccPageCount;

			[XmlElement]
			public string TaskId;

			[XmlElement]
			public string TgtType;

			[XmlElement]
			public string TotalPageCount;

			[XmlElement]
			public string TotalSheetCount;

			[XmlElement]
			public List<PageInfo> PageInfo;
		}

		public class PageInfo
		{
			[XmlElement]
			public string PageNo;

			[XmlElement]
			public string PicIndex;

			[XmlElement]
			public string PicNum;

			[XmlElement]
			public string TgtUri;

			[XmlElement("X-SheetPics")]
			public string SheetPics;
		}

		public class Output
		{
			[XmlElement]
			public string Bucket;

			[XmlElement]
			public string Object;

			[XmlElement]
			public string Region;
		}

		[XmlElement("JobsDetail")]
		public Detail JobsDetail;
	}
}
