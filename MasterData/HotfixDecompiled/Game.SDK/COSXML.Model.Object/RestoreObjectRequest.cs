namespace COSXML.Model.Object
{
	public sealed class RestoreObjectRequest : ObjectRequest
	{
		private RestoreConfigure restoreConfigure;

		public RestoreObjectRequest(string bucket, string key)
			: base(bucket, key)
		{
			method = "POST";
			queryParameters.Add("restore", null);
			restoreConfigure = new RestoreConfigure();
			restoreConfigure.casJobParameters = new RestoreConfigure.CASJobParameters();
			restoreConfigure.days = 0;
		}

		public void SetExpireDays(int days)
		{
			if (days <= 0)
			{
				throw new CosClientException(-1, "param 'Days' ranges from 1-365, Some storage types do not need call SetExpireDays function to set Days param");
			}
			restoreConfigure.days = days;
		}

		public void SetTier(RestoreConfigure.Tier tier)
		{
			restoreConfigure.casJobParameters.tier = tier;
		}

		public void SetVersionId(string versionId)
		{
			if (versionId != null)
			{
				SetQueryParameter("versionId", versionId);
			}
		}

		public override RequestBody GetRequestBody()
		{
			if (restoreConfigure.days == 0)
			{
				RestoreConfigureNoDays restoreConfigureNoDays = new RestoreConfigureNoDays();
				restoreConfigureNoDays.casJobParameters = restoreConfigure.casJobParameters;
				return GetXmlRequestBody(restoreConfigureNoDays);
			}
			return GetXmlRequestBody(restoreConfigure);
		}
	}
}
