namespace COSXML.Model.Object
{
	public sealed class CompleteMultipartUploadResult : CosDataResult<CompleteResult>
	{
		public CompleteResult completeResult => _data;
	}
}
