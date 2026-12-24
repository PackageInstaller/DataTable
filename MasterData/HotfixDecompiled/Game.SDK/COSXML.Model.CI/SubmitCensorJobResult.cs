namespace COSXML.Model.CI
{
	public sealed class SubmitCensorJobResult : CosDataResult<CensorJobsResponse>
	{
		public CensorJobsResponse censorJobsResponse => _data;
	}
}
