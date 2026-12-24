namespace COSXML.Model.Bucket
{
	public sealed class PutBucketTaggingRequest : BucketRequest
	{
		private Tagging tagging;

		public PutBucketTaggingRequest(string bucket)
			: base(bucket)
		{
			method = "PUT";
			tagging = new Tagging();
			queryParameters.Add("tagging", null);
		}

		public void AddTag(string key, string value)
		{
			tagging.AddTag(key, value);
		}

		public override RequestBody GetRequestBody()
		{
			return GetXmlRequestBody(tagging);
		}
	}
}
