namespace COSXML.Model.CI
{
	public sealed class GetVideoCensorJobRequest : CIRequest
	{
		public GetVideoCensorJobRequest(string bucket, string JobId)
			: base(bucket)
		{
			method = "GET";
			SetRequestPath("/video/auditing/" + JobId);
		}
	}
}
