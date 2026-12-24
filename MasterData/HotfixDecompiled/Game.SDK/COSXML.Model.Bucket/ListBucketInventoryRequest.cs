namespace COSXML.Model.Bucket
{
	public sealed class ListBucketInventoryRequest : BucketRequest
	{
		private string continuationToken;

		public ListBucketInventoryRequest(string bucket)
			: base(bucket)
		{
			method = "GET";
			queryParameters.Add("inventory", null);
		}

		public void SetContinuationToken(string continuationToken)
		{
			if (continuationToken != null)
			{
				SetQueryParameter("continuation-token", continuationToken);
			}
		}
	}
}
