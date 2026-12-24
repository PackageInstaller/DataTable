namespace COSXML.Model.Bucket
{
	public sealed class GetBucketLifecycleRequest : BucketRequest
	{
		public GetBucketLifecycleRequest(string bucket)
			: base(bucket)
		{
			method = "GET";
			queryParameters.Add("lifecycle", null);
		}
	}
}
