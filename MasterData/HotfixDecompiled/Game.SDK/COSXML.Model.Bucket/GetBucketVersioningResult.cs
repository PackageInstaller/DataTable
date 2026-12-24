namespace COSXML.Model.Bucket
{
	public sealed class GetBucketVersioningResult : CosDataResult<VersioningConfiguration>
	{
		public VersioningConfiguration versioningConfiguration => _data;
	}
}
