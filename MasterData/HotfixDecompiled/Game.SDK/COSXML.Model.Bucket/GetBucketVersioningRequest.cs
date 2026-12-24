namespace COSXML.Model.Bucket
{
	public sealed class GetBucketVersioningRequest : BucketRequest
	{
		public GetBucketVersioningRequest(string bucket)
			: base(bucket)
		{
			method = "GET";
			queryParameters.Add("versioning", null);
		}
	}
}
