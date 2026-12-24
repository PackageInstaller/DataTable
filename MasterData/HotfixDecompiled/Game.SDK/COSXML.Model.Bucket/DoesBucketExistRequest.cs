namespace COSXML.Model.Bucket
{
	public sealed class DoesBucketExistRequest : BucketRequest
	{
		public DoesBucketExistRequest(string bucket)
			: base(bucket)
		{
			method = "HEAD";
		}
	}
}
