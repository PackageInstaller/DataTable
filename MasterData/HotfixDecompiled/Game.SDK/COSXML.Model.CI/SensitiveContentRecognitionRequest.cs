namespace COSXML.Model.CI
{
	public sealed class SensitiveContentRecognitionRequest : ObjectRequest
	{
		public SensitiveContentRecognitionRequest(string bucket, string key)
			: base(bucket, key)
		{
			method = "GET";
			queryParameters.Add("ci-process", "sensitive-content-recognition");
		}

		public void SetBizType(string bizType)
		{
			queryParameters.Add("biz-type", bizType);
		}

		public void SetDetectUrl(string detectUrl)
		{
			queryParameters.Add("detect-url", detectUrl);
		}

		public void SetInterval(string interval)
		{
			queryParameters.Add("interval", interval);
		}

		public void SetMaxFrames(string maxFrames)
		{
			queryParameters.Add("max-frames", maxFrames);
		}

		public void SetLargeImageDetect(string largeImageDetect)
		{
			queryParameters.Add("large-image-detect", largeImageDetect);
		}

		public void SetDataid(string dataid)
		{
			queryParameters.Add("dataid", dataid);
		}

		public void SetAsync(string async)
		{
			queryParameters.Add("async", async);
		}

		public void SetCallback(string callback)
		{
			queryParameters.Add("callback", callback);
		}
	}
}
