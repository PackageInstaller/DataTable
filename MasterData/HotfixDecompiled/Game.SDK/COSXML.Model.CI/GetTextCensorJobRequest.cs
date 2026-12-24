namespace COSXML.Model.CI
{
	public sealed class GetTextCensorJobRequest : CIRequest
	{
		public GetTextCensorJobRequest(string bucket, string JobId)
			: base(bucket)
		{
			method = "GET";
			SetRequestPath("/text/auditing/" + JobId);
		}
	}
}
