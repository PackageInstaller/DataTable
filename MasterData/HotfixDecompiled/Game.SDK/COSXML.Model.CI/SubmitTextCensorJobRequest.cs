namespace COSXML.Model.CI
{
	public sealed class SubmitTextCensorJobRequest : CIRequest
	{
		public TextCensorJobInfo textCensorJobInfo;

		public SubmitTextCensorJobRequest(string bucket)
			: base(bucket)
		{
			textCensorJobInfo = new TextCensorJobInfo();
			method = "POST";
			SetRequestPath("/text/auditing");
			SetRequestHeader("Content-Type", "application/xml");
			textCensorJobInfo.input = new TextCensorJobInfo.Input();
			textCensorJobInfo.conf = new TextCensorJobInfo.Conf();
		}

		public void SetCensorObject(string key)
		{
			textCensorJobInfo.input.obj = key;
		}

		public void SetCensorUrl(string url)
		{
			textCensorJobInfo.input.url = url;
		}

		public void SetCensorContent(string content)
		{
			textCensorJobInfo.input.content = content;
		}

		public void SetDetectType(string detectType)
		{
			textCensorJobInfo.conf.detectType = detectType;
		}

		public void SetCallback(string callbackUrl)
		{
			textCensorJobInfo.conf.callback = callbackUrl;
		}

		public void SetBizType(string BizType)
		{
			textCensorJobInfo.conf.bizType = BizType;
		}

		public override RequestBody GetRequestBody()
		{
			return GetXmlRequestBody(textCensorJobInfo);
		}
	}
}
