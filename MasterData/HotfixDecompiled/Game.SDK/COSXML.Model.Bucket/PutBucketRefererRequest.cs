namespace COSXML.Model.Bucket
{
	public sealed class PutBucketRefererRequest : BucketRequest
	{
		public RefererConfiguration refererConfiguration;

		public PutBucketRefererRequest(string bucket)
			: base(bucket)
		{
			method = "PUT";
			queryParameters.Add("referer", null);
		}

		public void SetRefererConfiguration(RefererConfiguration refererConfiguration)
		{
			this.refererConfiguration = refererConfiguration;
		}

		public override RequestBody GetRequestBody()
		{
			return GetXmlRequestBody(refererConfiguration);
		}
	}
}
