namespace COSXML.Model.Bucket
{
	public sealed class PutBucketDomainRequest : BucketRequest
	{
		private DomainConfiguration domain;

		public PutBucketDomainRequest(string bucket, DomainConfiguration domain)
			: base(bucket)
		{
			method = "PUT";
			this.domain = domain;
			queryParameters.Add("domain", null);
		}

		public override RequestBody GetRequestBody()
		{
			return GetXmlRequestBody(domain);
		}
	}
}
