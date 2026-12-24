namespace COSXML.Model.Bucket
{
	public sealed class GetBucketACLRequest : BucketRequest
	{
		public GetBucketACLRequest(string bucket)
			: base(bucket)
		{
			method = "GET";
			queryParameters.Add("acl", null);
		}
	}
}
