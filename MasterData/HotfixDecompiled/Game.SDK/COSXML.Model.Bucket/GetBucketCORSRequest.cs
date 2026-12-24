namespace COSXML.Model.Bucket
{
	public sealed class GetBucketCORSRequest : BucketRequest
	{
		public GetBucketCORSRequest(string bucket)
			: base(bucket)
		{
			method = "GET";
			queryParameters.Add("cors", null);
		}
	}
}
