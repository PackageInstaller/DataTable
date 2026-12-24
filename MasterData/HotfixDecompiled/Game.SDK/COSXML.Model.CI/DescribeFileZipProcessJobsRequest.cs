namespace COSXML.Model.CI
{
	public sealed class DescribeFileZipProcessJobsRequest : CIRequest
	{
		public DescribeFileZipProcessJobsRequest(string bucket, string jobId)
			: base(bucket)
		{
			method = "GET";
			SetRequestPath("/jobs/" + jobId);
		}
	}
}
