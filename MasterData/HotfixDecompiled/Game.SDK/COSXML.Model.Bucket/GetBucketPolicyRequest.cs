namespace COSXML.Model.Bucket
{
	public sealed class GetBucketPolicyRequest : BucketRequest
	{
		public GetBucketPolicyRequest(string bucket)
			: base(bucket)
		{
			method = "GET";
			queryParameters.Add("policy", null);
		}
	}
}
