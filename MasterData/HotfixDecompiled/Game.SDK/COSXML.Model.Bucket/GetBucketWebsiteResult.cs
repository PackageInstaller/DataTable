namespace COSXML.Model.Bucket
{
	public sealed class GetBucketWebsiteResult : CosDataResult<WebsiteConfiguration>
	{
		public WebsiteConfiguration websiteConfiguration => _data;
	}
}
