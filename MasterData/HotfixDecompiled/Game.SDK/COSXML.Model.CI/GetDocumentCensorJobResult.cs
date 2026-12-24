namespace COSXML.Model.CI
{
	public sealed class GetDocumentCensorJobResult : CosDataResult<DocumentCensorResult>
	{
		public DocumentCensorResult resultStruct => _data;
	}
}
