namespace COSXML.Model.CI
{
	public sealed class DescribeDocProcessJobResult : CosDataResult<DocProcessResponse>
	{
		public DocProcessResponse taskDocProcessResult => _data;
	}
}
