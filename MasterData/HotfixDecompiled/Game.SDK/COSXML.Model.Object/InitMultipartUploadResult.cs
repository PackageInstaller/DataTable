namespace COSXML.Model.Object
{
	public sealed class InitMultipartUploadResult : CosDataResult<InitiateMultipartUpload>
	{
		public InitiateMultipartUpload initMultipartUpload => _data;
	}
}
