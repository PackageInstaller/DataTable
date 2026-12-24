namespace COSXML.Model.Bucket
{
	public sealed class DeleteBucketLifecycleRequest : BucketRequest
	{
		public DeleteBucketLifecycleRequest(string bucket)
			: base(bucket)
		{
			method = "DELETE";
			queryParameters.Add("lifecycle", null);
		}
	}
}
