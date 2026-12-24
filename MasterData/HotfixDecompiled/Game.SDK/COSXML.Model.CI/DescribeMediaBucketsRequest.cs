namespace COSXML.Model.CI
{
	public sealed class DescribeMediaBucketsRequest : CIRequest
	{
		public DescribeMediaBucketsRequest()
		{
			method = "GET";
			SetRequestPath("/mediabucket");
		}

		public void SetRegions(string regions)
		{
			queryParameters.Add("regions", regions);
		}

		public void SetBucketNames(string bucketNames)
		{
			queryParameters.Add("bucketNames", bucketNames);
		}

		public void SetBucketName(string bucketName)
		{
			queryParameters.Add("bucketName", bucketName);
		}

		public void SetPageNumber(string pageNumber)
		{
			queryParameters.Add("pageNumber", pageNumber);
		}

		public void SetPageSize(string pageSize)
		{
			queryParameters.Add("pageSize", pageSize);
		}
	}
}
