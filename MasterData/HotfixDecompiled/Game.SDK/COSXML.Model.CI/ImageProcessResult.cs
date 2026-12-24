namespace COSXML.Model.CI
{
	public sealed class ImageProcessResult : CosDataResult<PicOperationUploadResult>
	{
		public PicOperationUploadResult uploadResult => _data;
	}
}
