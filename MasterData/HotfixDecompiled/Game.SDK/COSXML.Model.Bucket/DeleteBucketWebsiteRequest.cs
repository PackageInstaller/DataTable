namespace COSXML.Model.Bucket
{
	public sealed class DeleteBucketWebsiteRequest : BucketRequest
	{
		public DeleteBucketWebsiteRequest(string bucket)
			: base(bucket)
		{
			method = "DELETE";
			queryParameters.Add("website", null);
		}
	}
}
