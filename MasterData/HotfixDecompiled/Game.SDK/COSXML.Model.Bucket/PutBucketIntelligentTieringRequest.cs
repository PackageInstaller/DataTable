namespace COSXML.Model.Bucket
{
	public sealed class PutBucketIntelligentTieringRequest : BucketRequest
	{
		private IntelligentTieringConfiguration configuration;

		public PutBucketIntelligentTieringRequest(string bucket, IntelligentTieringConfiguration configuration)
			: base(bucket)
		{
			if (string.IsNullOrEmpty(configuration.Status))
			{
				configuration.Status = "Enabled";
			}
			if (configuration.Transition == null)
			{
				configuration.Transition = new IntelligentTieringConfiguration.IntelligentTieringTransition();
			}
			if (configuration.Transition.Days < 1)
			{
				configuration.Transition.Days = 30;
			}
			if (configuration.Transition.RequestFrequent < 1)
			{
				configuration.Transition.RequestFrequent = 1;
			}
			method = "PUT";
			queryParameters.Add("intelligenttiering", null);
			this.configuration = configuration;
		}

		public override RequestBody GetRequestBody()
		{
			return GetXmlRequestBody(configuration);
		}

		public override void CheckParameters()
		{
			base.CheckParameters();
			if (string.IsNullOrEmpty(configuration.Status))
			{
				throw new CosClientException(10000, "Status 不能为空");
			}
		}
	}
}
