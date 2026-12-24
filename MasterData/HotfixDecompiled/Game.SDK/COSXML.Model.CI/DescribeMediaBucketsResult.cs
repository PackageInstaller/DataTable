namespace COSXML.Model.CI
{
	public sealed class DescribeMediaBucketsResult : CosDataResult<MediaBuckets>
	{
		public MediaBuckets mediaBuckets => _data;
	}
}
