namespace COSXML.Model.Bucket
{
	public sealed class PutBucketVersioningRequest : BucketRequest
	{
		private VersioningConfiguration versioningConfiguration;

		public PutBucketVersioningRequest(string bucket)
			: base(bucket)
		{
			method = "PUT";
			queryParameters.Add("versioning", null);
			versioningConfiguration = new VersioningConfiguration();
		}

		public override RequestBody GetRequestBody()
		{
			return GetXmlRequestBody(versioningConfiguration);
		}

		public void IsEnableVersionConfig(bool isEnable)
		{
			if (isEnable)
			{
				versioningConfiguration.status = "Enabled";
			}
			else
			{
				versioningConfiguration.status = "Suspended";
			}
		}
	}
}
