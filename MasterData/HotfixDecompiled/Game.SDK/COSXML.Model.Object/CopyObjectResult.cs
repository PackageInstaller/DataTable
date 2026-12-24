namespace COSXML.Model.Object
{
	public sealed class CopyObjectResult : CosDataResult<CopyObject>
	{
		public CopyObject copyObject => _data;
	}
}
