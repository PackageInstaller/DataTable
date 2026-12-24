namespace COSXML.Model.CI
{
	public sealed class GetMediaInfoResult : CosDataResult<MediaInfoResult>
	{
		public MediaInfoResult mediaInfoResult => _data;
	}
}
