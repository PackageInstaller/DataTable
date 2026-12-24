namespace COSXML.Model.Bucket
{
	public sealed class GetBucketWebsiteRequest : BucketRequest
	{
		public GetBucketWebsiteRequest(string bucket)
			: base(bucket)
		{
			method = "GET";
			queryParameters.Add("website", null);
		}
	}
}
