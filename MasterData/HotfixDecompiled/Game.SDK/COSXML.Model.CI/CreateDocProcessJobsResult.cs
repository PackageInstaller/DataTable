namespace COSXML.Model.CI
{
	public sealed class CreateDocProcessJobsResult : CosDataResult<DocProcessResponse>
	{
		public DocProcessResponse docProcessResponse => _data;
	}
}
