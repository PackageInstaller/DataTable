namespace COSXML.Model.Object
{
	public sealed class GetObjectTaggingRequest : ObjectRequest
	{
		public GetObjectTaggingRequest(string bucket, string key)
			: base(bucket, key)
		{
			method = "GET";
			queryParameters.Add("tagging", null);
		}

		public void SetVersionId(string versionId)
		{
			if (versionId != null)
			{
				SetQueryParameter("versionId", versionId);
			}
		}
	}
}
