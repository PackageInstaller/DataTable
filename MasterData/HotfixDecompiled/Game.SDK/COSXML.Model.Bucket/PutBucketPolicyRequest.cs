namespace COSXML.Model.Bucket
{
	public sealed class PutBucketPolicyRequest : BucketRequest
	{
		private string bucketPolicy;

		public PutBucketPolicyRequest(string bucket)
			: base(bucket)
		{
			method = "PUT";
			queryParameters.Add("policy", null);
		}

		public override RequestBody GetRequestBody()
		{
			return GetJsonRequestBody(bucketPolicy);
		}

		public void SetBucketPolicy(string bucketPolicyStr)
		{
			bucketPolicy = bucketPolicyStr;
		}
	}
}
