namespace COSXML.Model.Bucket
{
	public sealed class GetBucketInventoryResult : CosDataResult<InventoryConfiguration>
	{
		public InventoryConfiguration inventoryConfiguration => _data;
	}
}
