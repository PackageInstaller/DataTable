namespace COSXML.Model.Bucket
{
	public sealed class PutBucketLifecycleRequest : BucketRequest
	{
		private LifecycleConfiguration lifecycleConfiguration;

		public PutBucketLifecycleRequest(string bucket)
			: base(bucket)
		{
			method = "PUT";
			queryParameters.Add("lifecycle", null);
			lifecycleConfiguration = new LifecycleConfiguration();
			lifecycleConfiguration.rules = new List<LifecycleConfiguration.Rule>();
		}

		public override RequestBody GetRequestBody()
		{
			return GetXmlRequestBody(lifecycleConfiguration);
		}

		public void SetRule(LifecycleConfiguration.Rule rule)
		{
			if (rule != null)
			{
				lifecycleConfiguration.rules.Add(rule);
			}
		}

		public void SetRules(List<LifecycleConfiguration.Rule> rules)
		{
			if (rules != null)
			{
				lifecycleConfiguration.rules.AddRange(rules);
			}
		}

		public override void CheckParameters()
		{
			base.CheckParameters();
			if (lifecycleConfiguration.rules.Count == 0)
			{
				throw new CosClientException(10000, "lifecycleConfiguration.rules.Count = 0");
			}
		}
	}
}
