namespace COSXML.Model.CI
{
	public sealed class GetMediaInfoRequest : ObjectRequest
	{
		public GetMediaInfoRequest(string bucket, string key)
			: base(bucket, key)
		{
			method = "GET";
			queryParameters.Add("ci-process", "videoinfo");
		}
	}
}
