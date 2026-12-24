namespace COSXML.Model.Bucket
{
	public sealed class GetBucketACLResult : CosDataResult<AccessControlPolicy>
	{
		public AccessControlPolicy accessControlPolicy => _data;
	}
}
