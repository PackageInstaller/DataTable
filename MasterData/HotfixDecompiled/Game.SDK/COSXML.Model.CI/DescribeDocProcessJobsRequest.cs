namespace COSXML.Model.CI
{
	public sealed class DescribeDocProcessJobsRequest : CIRequest
	{
		public DescribeDocProcessJobsRequest(string bucket)
			: base(bucket)
		{
			method = "GET";
			SetRequestPath("/doc_jobs");
			SetRequestHeader("Content-Type", "application/xml");
		}

		public void SetTag(string tag)
		{
			queryParameters.Add("tag", tag);
		}

		public void SetQueueId(string queueId)
		{
			queryParameters.Add("queueId", queueId);
		}

		public void SetOrderByTime(string orderByTime)
		{
			queryParameters.Add("orderByTime", orderByTime);
		}

		public void SetNextToken(string nextToken)
		{
			queryParameters.Add("nextToken", nextToken);
		}

		public void SetSize(string size)
		{
			queryParameters.Add("size", size);
		}

		public void SetStates(string states)
		{
			queryParameters.Add("states", states);
		}

		public void SetStartCreationTime(string startCreationTime)
		{
			queryParameters.Add("startCreationTime", URLEncodeUtils.Encode(startCreationTime));
		}

		public void SetEndCreationTime(string endCreationTime)
		{
			queryParameters.Add("endCreationTime", URLEncodeUtils.Encode(endCreationTime));
		}
	}
}
