namespace COSXML.Model.Bucket
{
	public sealed class HeadBucketRequest : BucketRequest
	{
		public HeadBucketRequest(string bucket)
			: base(bucket)
		{
			method = "HEAD";
		}
	}
}
