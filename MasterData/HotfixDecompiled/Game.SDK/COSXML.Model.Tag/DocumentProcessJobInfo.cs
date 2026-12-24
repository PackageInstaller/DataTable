namespace COSXML.Model.Tag
{
	[XmlRoot("Request")]
	public sealed class DocumentProcessJobInfo
	{
		public sealed class Input
		{
			[XmlElement("Object")]
			public string inputObject;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Input:\n");
				stringBuilder.Append("Object:").Append(inputObject).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class Operation
		{
			[XmlElement("DocProcess")]
			public DocProcess docProcess;

			[XmlElement("Output")]
			public Output output;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Operation:\n");
				if (docProcess != null)
				{
					stringBuilder.Append(docProcess.GetInfo()).Append("\n");
				}
				stringBuilder.Append(output.GetInfo()).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class DocProcess
		{
			[XmlElement("SrcType")]
			public string srcType;

			[XmlElement("TgtType")]
			public string tgtType;

			[XmlElement("StartPage")]
			public string startPage;

			[XmlElement("EndPage")]
			public string endPage;

			[XmlElement("SheetId")]
			public string sheetId;

			[XmlElement("PaperDirection")]
			public string paperDirection;

			[XmlElement("PaperSize")]
			public string paperSize;

			[XmlElement("ImageParams")]
			public string imageParams;

			[XmlElement("Quality")]
			public string quality;

			[XmlElement("Zoom")]
			public string zoom;

			[XmlElement("ImageDpi")]
			public string imageDpi;

			[XmlElement("PicPagination")]
			public string picPagination;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{DocProcess:\n");
				if (srcType != null)
				{
					stringBuilder.Append("SrcType:").Append(srcType).Append("\n");
				}
				if (tgtType != null)
				{
					stringBuilder.Append("TgtType:").Append(tgtType).Append("\n");
				}
				if (startPage != null)
				{
					stringBuilder.Append("StartPage:").Append(startPage).Append("\n");
				}
				if (endPage != null)
				{
					stringBuilder.Append("EndPage:").Append(endPage).Append("\n");
				}
				if (sheetId != null)
				{
					stringBuilder.Append("SheetId:").Append(sheetId).Append("\n");
				}
				if (paperDirection != null)
				{
					stringBuilder.Append("PaperDirection:").Append(paperDirection).Append("\n");
				}
				if (paperSize != null)
				{
					stringBuilder.Append("PaperSize:").Append(paperSize).Append("\n");
				}
				if (imageParams != null)
				{
					stringBuilder.Append("ImageParams:").Append(imageParams).Append("\n");
				}
				if (quality != null)
				{
					stringBuilder.Append("Quality:").Append(quality).Append("\n");
				}
				if (zoom != null)
				{
					stringBuilder.Append("Zoom:").Append(zoom).Append("\n");
				}
				if (imageDpi != null)
				{
					stringBuilder.Append("ImageDpi:").Append(imageDpi).Append("\n");
				}
				if (picPagination != null)
				{
					stringBuilder.Append("PicPagination:").Append(picPagination).Append("\n");
				}
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class Output
		{
			[XmlElement("Region")]
			public string region;

			[XmlElement("Bucket")]
			public string bucket;

			[XmlElement("Object")]
			public string outPutObject;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Output:\n");
				stringBuilder.Append("Region:").Append(region).Append("\n");
				stringBuilder.Append("Bucket:").Append(bucket).Append("\n");
				stringBuilder.Append("Object:").Append(outPutObject).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		[XmlElement("Tag")]
		public string tag = "DocProcess";

		[XmlElement("Input")]
		public Input input;

		[XmlElement("Operation")]
		public Operation operation;

		[XmlElement("QueueId")]
		public string queueId;

		public string GetInfo()
		{
			StringBuilder stringBuilder = new StringBuilder("{Request:\n");
			stringBuilder.Append("Tag:" + tag + "\n");
			stringBuilder.Append(input.GetInfo()).Append("\n");
			stringBuilder.Append(operation.GetInfo()).Append("\n");
			if (queueId != null)
			{
				stringBuilder.Append("QueueId:" + queueId + "\n");
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
