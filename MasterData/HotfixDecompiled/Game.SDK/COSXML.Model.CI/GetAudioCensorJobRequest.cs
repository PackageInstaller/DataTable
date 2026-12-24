namespace COSXML.Model.CI
{
	public sealed class GetAudioCensorJobRequest : CIRequest
	{
		public GetAudioCensorJobRequest(string bucket, string JobId)
			: base(bucket)
		{
			method = "GET";
			SetRequestPath("/audio/auditing/" + JobId);
		}
	}
}
