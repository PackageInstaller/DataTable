namespace COSXML.Model.Bucket
{
	public sealed class DeleteBucketPolicyRequest : BucketRequest
	{
		public DeleteBucketPolicyRequest(string bucket)
			: base(bucket)
		{
			method = "DELETE";
			queryParameters.Add("policy", null);
		}
	}
}
