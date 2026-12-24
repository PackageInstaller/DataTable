namespace COSXML.Model.Bucket
{
	public sealed class DeleteBucketTaggingRequest : BucketRequest
	{
		public DeleteBucketTaggingRequest(string bucket)
			: base(bucket)
		{
			method = "DELETE";
			queryParameters.Add("tagging", null);
		}
	}
}
