namespace COSXML.Model.Bucket
{
	public sealed class GetBucketReplicationRequest : BucketRequest
	{
		public GetBucketReplicationRequest(string bucket)
			: base(bucket)
		{
			method = "GET";
			queryParameters.Add("replication", null);
		}
	}
}
