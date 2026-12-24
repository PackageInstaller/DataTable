namespace COSXML.Model.CI
{
	public sealed class SubmitVideoCensorJobRequest : CIRequest
	{
		public VideoCencorJobInfo videoCencorJobInfo;

		public SubmitVideoCensorJobRequest(string bucket)
			: base(bucket)
		{
			videoCencorJobInfo = new VideoCencorJobInfo();
			method = "POST";
			SetRequestPath("/video/auditing");
			SetRequestHeader("Content-Type", "application/xml");
			videoCencorJobInfo.input = new VideoCencorJobInfo.Input();
			videoCencorJobInfo.conf = new VideoCencorJobInfo.Conf();
			videoCencorJobInfo.conf.snapshot = new VideoCencorJobInfo.Snapshot();
		}

		public void SetCensorObject(string key)
		{
			videoCencorJobInfo.input.obj = key;
		}

		public void SetCensorUrl(string url)
		{
			videoCencorJobInfo.input.url = url;
		}

		public void SetDetectType(string detectType)
		{
			videoCencorJobInfo.conf.detectType = detectType;
		}

		public void SetCallback(string callbackUrl)
		{
			videoCencorJobInfo.conf.callback = callbackUrl;
		}

		public void SetCallbackVersion(string callbackVersion)
		{
			videoCencorJobInfo.conf.callbackVersion = callbackVersion;
		}

		public void SetBizType(string BizType)
		{
			videoCencorJobInfo.conf.bizType = BizType;
		}

		public void SetDetectContent(int detectContent)
		{
			videoCencorJobInfo.conf.detectContent = detectContent.ToString();
		}

		public void SetSnapshotCount(string count)
		{
			videoCencorJobInfo.conf.snapshot.count = count;
		}

		public void SetSnapshotMode(string mode)
		{
			videoCencorJobInfo.conf.snapshot.mode = mode;
		}

		public void SetSnapshotTimeInterval(string timeInterval)
		{
			videoCencorJobInfo.conf.snapshot.timeInterval = timeInterval;
		}

		public override RequestBody GetRequestBody()
		{
			return GetXmlRequestBody(videoCencorJobInfo);
		}
	}
}
