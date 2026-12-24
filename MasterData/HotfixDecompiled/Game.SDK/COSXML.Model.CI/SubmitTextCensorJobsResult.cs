namespace COSXML.Model.CI
{
	public sealed class SubmitTextCensorJobsResult : CosDataResult<TextCensorJobsResponse>
	{
		public TextCensorJobsResponse textCensorJobsResponse => _data;
	}
}
