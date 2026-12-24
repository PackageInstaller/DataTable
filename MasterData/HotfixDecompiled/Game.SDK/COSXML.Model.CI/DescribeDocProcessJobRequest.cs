namespace COSXML.Model.CI
{
	public sealed class DescribeDocProcessJobRequest : CIRequest
	{
		public DescribeDocProcessJobRequest(string bucket, string jobId)
			: base(bucket)
		{
			method = "GET";
			SetRequestPath("/doc_jobs/" + jobId);
			SetRequestHeader("Content-Type", "application/xml");
		}
	}
}
