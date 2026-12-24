namespace COSXML.Model.Bucket
{
	public sealed class GetBucketDomainRequest : BucketRequest
	{
		public GetBucketDomainRequest(string bucket)
			: base(bucket)
		{
			method = "GET";
			queryParameters.Add("domain", null);
		}
	}
}
