namespace COSXML.Model.Object
{
	public sealed class DeleteObjectTaggingRequest : ObjectRequest
	{
		public DeleteObjectTaggingRequest(string bucket, string key)
			: base(bucket, key)
		{
			method = "DELETE";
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
