namespace COSXML.Model.Bucket
{
	public sealed class GetBucketResult : CosDataResult<ListBucket>
	{
		public ListBucket listBucket => _data;
	}
}
