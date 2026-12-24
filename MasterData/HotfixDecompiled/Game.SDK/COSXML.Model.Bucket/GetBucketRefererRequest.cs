namespace COSXML.Model.Bucket
{
	public sealed class GetBucketRefererRequest : BucketRequest
	{
		public GetBucketRefererRequest(string bucket)
			: base(bucket)
		{
			method = "GET";
			queryParameters.Add("referer", null);
		}
	}
}
