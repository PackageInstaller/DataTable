namespace COSXML.Model.CI
{
	public sealed class SubmitDocumentCensorJobRequest : CIRequest
	{
		public DocumentCensorJobInfo documentCensorJobInfo;

		public SubmitDocumentCensorJobRequest(string bucket)
			: base(bucket)
		{
			documentCensorJobInfo = new DocumentCensorJobInfo();
			method = "POST";
			SetRequestPath("/document/auditing");
			SetRequestHeader("Content-Type", "application/xml");
			documentCensorJobInfo.input = new DocumentCensorJobInfo.Input();
			documentCensorJobInfo.conf = new DocumentCensorJobInfo.Conf();
		}

		public void SetUrl(string Url)
		{
			documentCensorJobInfo.input.url = Url;
		}

		public void SetType(string type)
		{
			documentCensorJobInfo.input.type = type;
		}

		public void SetDetectType(string detectType)
		{
			documentCensorJobInfo.conf.detectType = detectType;
		}

		public void SetCallback(string callbackUrl)
		{
			documentCensorJobInfo.conf.callback = callbackUrl;
		}

		public void SetBizType(string BizType)
		{
			documentCensorJobInfo.conf.bizType = BizType;
		}

		public override RequestBody GetRequestBody()
		{
			return GetXmlRequestBody(documentCensorJobInfo);
		}
	}
}
