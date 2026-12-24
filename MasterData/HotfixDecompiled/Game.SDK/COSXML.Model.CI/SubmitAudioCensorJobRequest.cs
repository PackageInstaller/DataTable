namespace COSXML.Model.CI
{
	public sealed class SubmitAudioCensorJobRequest : CIRequest
	{
		public AudioCencorJobInfo audioCencorJobInfo;

		public SubmitAudioCensorJobRequest(string bucket)
			: base(bucket)
		{
			audioCencorJobInfo = new AudioCencorJobInfo();
			method = "POST";
			SetRequestPath("/audio/auditing");
			SetRequestHeader("Content-Type", "application/xml");
			audioCencorJobInfo.input = new AudioCencorJobInfo.Input();
			audioCencorJobInfo.conf = new AudioCencorJobInfo.Conf();
		}

		public void SetCensorObject(string key)
		{
			audioCencorJobInfo.input.obj = key;
		}

		public void SetCensorUrl(string url)
		{
			audioCencorJobInfo.input.url = url;
		}

		public void SetDetectType(string detectType)
		{
			audioCencorJobInfo.conf.detectType = detectType;
		}

		public void SetCallback(string callbackUrl)
		{
			audioCencorJobInfo.conf.callback = callbackUrl;
		}

		public void SetCallbackVersion(string callbackVersion)
		{
			audioCencorJobInfo.conf.callbackVersion = callbackVersion;
		}

		public void SetBizType(string BizType)
		{
			audioCencorJobInfo.conf.bizType = BizType;
		}

		public override RequestBody GetRequestBody()
		{
			return GetXmlRequestBody(audioCencorJobInfo);
		}
	}
}
