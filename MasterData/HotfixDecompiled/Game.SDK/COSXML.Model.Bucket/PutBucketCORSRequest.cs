namespace COSXML.Model.Bucket
{
	public sealed class PutBucketCORSRequest : BucketRequest
	{
		private CORSConfiguration corsConfiguration;

		public PutBucketCORSRequest(string bucket)
			: base(bucket)
		{
			method = "PUT";
			queryParameters.Add("cors", null);
			corsConfiguration = new CORSConfiguration();
			corsConfiguration.corsRules = new List<CORSConfiguration.CORSRule>();
		}

		public override RequestBody GetRequestBody()
		{
			return GetXmlRequestBody(corsConfiguration);
		}

		public void SetCORSRule(CORSConfiguration.CORSRule corsRule)
		{
			if (corsRule != null)
			{
				corsConfiguration.corsRules.Add(corsRule);
			}
		}

		public void SetCORSRules(List<CORSConfiguration.CORSRule> corsRules)
		{
			if (corsRules != null)
			{
				corsConfiguration.corsRules.AddRange(corsRules);
			}
		}

		public override void CheckParameters()
		{
			base.CheckParameters();
			if (corsConfiguration.corsRules.Count == 0)
			{
				throw new CosClientException(10000, "corsConfiguration.corsRules.Count = 0");
			}
		}
	}
}
