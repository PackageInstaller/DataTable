namespace COSXML.Model.Object
{
	public sealed class DeleteMultiObjectResult : CosDataResult<DeleteResult>
	{
		public DeleteResult deleteResult => _data;
	}
}
