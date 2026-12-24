namespace COSXML.Model.Bucket
{
	public sealed class GetBucketIntelligentTieringResult : CosDataResult<IntelligentTieringConfiguration>
	{
		public IntelligentTieringConfiguration configuration => _data;
	}
}
