namespace COSXML.Model.Object
{
	public sealed class UploadPartCopyResult : CosDataResult<CopyPartResult>
	{
		public CopyPartResult copyPart => _data;
	}
}
