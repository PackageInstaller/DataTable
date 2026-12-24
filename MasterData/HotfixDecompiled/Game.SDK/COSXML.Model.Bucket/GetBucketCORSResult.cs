namespace COSXML.Model.Bucket
{
	public class GetBucketCORSResult : CosDataResult<CORSConfiguration>
	{
		public CORSConfiguration corsConfiguration => _data;
	}
}
