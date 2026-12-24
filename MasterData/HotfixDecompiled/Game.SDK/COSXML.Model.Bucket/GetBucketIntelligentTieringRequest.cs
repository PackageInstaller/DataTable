namespace COSXML.Model.Bucket
{
	public sealed class GetBucketIntelligentTieringRequest : BucketRequest
	{
		public GetBucketIntelligentTieringRequest(string bucket)
			: base(bucket)
		{
			method = "GET";
			queryParameters.Add("intelligenttiering", null);
		}
	}
}
