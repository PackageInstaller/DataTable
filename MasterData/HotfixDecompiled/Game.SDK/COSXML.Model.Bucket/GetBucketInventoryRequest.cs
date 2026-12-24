namespace COSXML.Model.Bucket
{
	public sealed class GetBucketInventoryRequest : BucketRequest
	{
		public GetBucketInventoryRequest(string bucket)
			: base(bucket)
		{
			method = "GET";
			queryParameters.Add("inventory", null);
		}

		public void SetInventoryId(string inventoryId)
		{
			if (inventoryId != null)
			{
				SetQueryParameter("id", inventoryId);
			}
		}
	}
}
