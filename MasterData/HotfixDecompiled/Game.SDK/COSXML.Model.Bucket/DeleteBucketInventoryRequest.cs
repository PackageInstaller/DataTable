namespace COSXML.Model.Bucket
{
	public sealed class DeleteBucketInventoryRequest : BucketRequest
	{
		public DeleteBucketInventoryRequest(string bucket)
			: base(bucket)
		{
			method = "DELETE";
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
