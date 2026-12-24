namespace COSXML.Model.Object
{
	public sealed class DeleteObjectRequest : ObjectRequest
	{
		public DeleteObjectRequest(string bucket, string key)
			: base(bucket, key)
		{
			method = "DELETE";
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
