namespace COSXML.Model.CI
{
	public sealed class DescribeDocProcessJobsResult : CosDataResult<ListDocProcessResponse>
	{
		public ListDocProcessResponse listDocProcessResult => _data;
	}
}
