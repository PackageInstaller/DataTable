namespace COSXML.Model.CI
{
	public sealed class SubmitDocumentProcessJobResult : CosDataResult<DocProcessResponse>
	{
		public DocProcessResponse docProcessResponse => _data;
	}
}
