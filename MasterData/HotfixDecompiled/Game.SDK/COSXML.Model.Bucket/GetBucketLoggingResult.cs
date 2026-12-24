namespace COSXML.Model.Bucket
{
	public sealed class GetBucketLoggingResult : CosDataResult<BucketLoggingStatus>
	{
		public BucketLoggingStatus bucketLoggingStatus => _data;
	}
}
