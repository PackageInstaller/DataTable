namespace COSXML.Model.CI
{
	public sealed class GetDocumentCensorJobRequest : CIRequest
	{
		public GetDocumentCensorJobRequest(string bucket, string JobId)
			: base(bucket)
		{
			method = "GET";
			SetRequestPath("/document/auditing/" + JobId);
		}
	}
}
