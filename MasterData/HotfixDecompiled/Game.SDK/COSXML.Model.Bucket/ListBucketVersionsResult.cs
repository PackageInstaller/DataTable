namespace COSXML.Model.Bucket
{
	public sealed class ListBucketVersionsResult : CosDataResult<ListBucketVersions>
	{
		public ListBucketVersions listBucketVersions => _data;
	}
}
