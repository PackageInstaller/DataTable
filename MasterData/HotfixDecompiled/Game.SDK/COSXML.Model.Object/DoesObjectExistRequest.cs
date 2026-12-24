namespace COSXML.Model.Object
{
	public sealed class DoesObjectExistRequest : ObjectRequest
	{
		public DoesObjectExistRequest(string bucket, string key)
			: base(bucket, key)
		{
			method = "HEAD";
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
