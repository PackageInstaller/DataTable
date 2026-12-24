namespace COSXML.Model.Bucket
{
	public sealed class GetBucketTaggingRequest : BucketRequest
	{
		public GetBucketTaggingRequest(string bucket)
			: base(bucket)
		{
			method = "GET";
			queryParameters.Add("tagging", null);
		}
	}
}
