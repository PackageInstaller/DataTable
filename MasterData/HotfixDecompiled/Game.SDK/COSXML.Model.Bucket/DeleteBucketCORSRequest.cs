namespace COSXML.Model.Bucket
{
	public sealed class DeleteBucketCORSRequest : BucketRequest
	{
		public DeleteBucketCORSRequest(string bucket)
			: base(bucket)
		{
			method = "DELETE";
			queryParameters.Add("cors", null);
		}
	}
}
