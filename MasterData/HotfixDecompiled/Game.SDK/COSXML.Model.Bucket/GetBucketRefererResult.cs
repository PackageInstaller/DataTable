namespace COSXML.Model.Bucket
{
	public sealed class GetBucketRefererResult : CosDataResult<RefererConfiguration>
	{
		public RefererConfiguration refererConfiguration => _data;
	}
}
