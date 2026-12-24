namespace COSXML.Model.Bucket
{
	public sealed class GetBucketTaggingResult : CosDataResult<Tagging>
	{
		public Tagging tagging => _data;
	}
}
