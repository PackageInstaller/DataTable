namespace COSXML.Model.Object
{
	public sealed class HeadObjectRequest : ObjectRequest
	{
		public HeadObjectRequest(string bucket, string key)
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
