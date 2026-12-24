namespace COSXML.Model.Bucket
{
	public sealed class GetBucketReplicationResult : CosDataResult<ReplicationConfiguration>
	{
		public ReplicationConfiguration replicationConfiguration => _data;
	}
}
