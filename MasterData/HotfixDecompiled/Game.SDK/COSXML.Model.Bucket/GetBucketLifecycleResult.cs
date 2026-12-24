namespace COSXML.Model.Bucket
{
	public sealed class GetBucketLifecycleResult : CosDataResult<LifecycleConfiguration>
	{
		public LifecycleConfiguration lifecycleConfiguration => _data;
	}
}
