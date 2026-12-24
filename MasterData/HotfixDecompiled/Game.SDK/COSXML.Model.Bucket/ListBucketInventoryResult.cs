namespace COSXML.Model.Bucket
{
	public sealed class ListBucketInventoryResult : CosDataResult<ListInventoryConfiguration>
	{
		public ListInventoryConfiguration listInventoryConfiguration => _data;
	}
}
