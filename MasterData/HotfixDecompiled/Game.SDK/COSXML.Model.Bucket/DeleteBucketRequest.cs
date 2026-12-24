namespace COSXML.Model.Bucket
{
	public sealed class DeleteBucketRequest : BucketRequest
	{
		public DeleteBucketRequest(string bucket)
			: base(bucket)
		{
			method = "DELETE";
		}
	}
}
