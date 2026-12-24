namespace COSXML.Model.Bucket
{
	public sealed class DeleteBucketReplicationRequest : BucketRequest
	{
		public DeleteBucketReplicationRequest(string bucket)
			: base(bucket)
		{
			method = "DELETE";
			queryParameters.Add("replication", null);
		}
	}
}
