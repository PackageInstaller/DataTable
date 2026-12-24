namespace COSXML.Model.Object
{
	public sealed class PutObjectTaggingRequest : ObjectRequest
	{
		private Tagging tagging;

		public PutObjectTaggingRequest(string bucket, string key)
			: base(bucket, key)
		{
			method = "PUT";
			queryParameters.Add("tagging", null);
			tagging = new Tagging();
		}

		public void SetVersionId(string versionId)
		{
			if (versionId != null)
			{
				SetQueryParameter("versionId", versionId);
			}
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
