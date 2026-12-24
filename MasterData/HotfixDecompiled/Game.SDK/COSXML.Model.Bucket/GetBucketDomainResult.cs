namespace COSXML.Model.Bucket
{
	public sealed class GetBucketDomainResult : CosDataResult<DomainConfiguration>
	{
		public DomainConfiguration domainConfiguration => _data;
	}
}
