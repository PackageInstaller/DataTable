namespace COSXML.Model.Bucket
{
	public sealed class GetBucketLoggingRequest : BucketRequest
	{
		public GetBucketLoggingRequest(string bucket)
			: base(bucket)
		{
			method = "GET";
			queryParameters.Add("logging", null);
		}
	}
}
