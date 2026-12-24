namespace COSXML.Model.CI
{
	public sealed class GetVideoCensorJobResult : CosDataResult<VideoCensorResult>
	{
		public VideoCensorResult resultStruct => _data;
	}
}
