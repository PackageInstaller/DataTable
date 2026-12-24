namespace COSXML.Model.CI
{
	public sealed class SubmitDocumentProcessJobRequest : CIRequest
	{
		public DocumentProcessJobInfo documentProcessJobInfo;

		public SubmitDocumentProcessJobRequest(string bucket)
			: base(bucket)
		{
			documentProcessJobInfo = new DocumentProcessJobInfo();
			method = "POST";
			SetRequestPath("/doc_jobs");
			SetRequestHeader("Content-Type", "application/xml");
			documentProcessJobInfo.input = new DocumentProcessJobInfo.Input();
			documentProcessJobInfo.operation = new DocumentProcessJobInfo.Operation();
			documentProcessJobInfo.operation.output = new DocumentProcessJobInfo.Output();
			documentProcessJobInfo.operation.docProcess = new DocumentProcessJobInfo.DocProcess();
		}

		public void SetTag(string tag)
		{
			documentProcessJobInfo.tag = tag;
		}

		public void SetInputObject(string inputObject)
		{
			documentProcessJobInfo.input.inputObject = inputObject;
		}

		public void SetOutputRegion(string outputRegion)
		{
			documentProcessJobInfo.operation.output.region = outputRegion;
		}

		public void SetOutputBucket(string outputBucket)
		{
			documentProcessJobInfo.operation.output.bucket = outputBucket;
		}

		public void SetOutputObject(string outputObject)
		{
			documentProcessJobInfo.operation.output.outPutObject = outputObject;
		}

		public void SetSrcType(string srcType)
		{
			documentProcessJobInfo.operation.docProcess.srcType = srcType;
		}

		public void SetTgtType(string tgtType)
		{
			documentProcessJobInfo.operation.docProcess.tgtType = tgtType;
		}

		public void SetStartPage(string startPage)
		{
			documentProcessJobInfo.operation.docProcess.startPage = startPage;
		}

		public void SetEndPage(string endPage)
		{
			documentProcessJobInfo.operation.docProcess.endPage = endPage;
		}

		public void SetSheetId(string sheetId)
		{
			documentProcessJobInfo.operation.docProcess.sheetId = sheetId;
		}

		public void SetPaperDirection(string paperDirection)
		{
			documentProcessJobInfo.operation.docProcess.paperDirection = paperDirection;
		}

		public void SetPaperSize(string paperSize)
		{
			documentProcessJobInfo.operation.docProcess.paperSize = paperSize;
		}

		public void SetImageParams(string imageParams)
		{
			documentProcessJobInfo.operation.docProcess.imageParams = imageParams;
		}

		public void SetQuality(string quality)
		{
			documentProcessJobInfo.operation.docProcess.quality = quality;
		}

		public void SetZoom(string zoom)
		{
			documentProcessJobInfo.operation.docProcess.zoom = zoom;
		}

		public void SetImageDpi(string imageDpi)
		{
			documentProcessJobInfo.operation.docProcess.imageDpi = imageDpi;
		}

		public void SetPicPagination(string picPagination)
		{
			documentProcessJobInfo.operation.docProcess.picPagination = picPagination;
		}

		public override RequestBody GetRequestBody()
		{
			return GetXmlRequestBody(documentProcessJobInfo);
		}
	}
}
