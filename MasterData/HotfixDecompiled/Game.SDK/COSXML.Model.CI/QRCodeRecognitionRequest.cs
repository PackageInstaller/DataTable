namespace COSXML.Model.CI
{
	public sealed class QRCodeRecognitionRequest : ObjectRequest
	{
		public QRCodeRecognitionRequest(string bucket, string key, int cover)
			: base(bucket, key)
		{
			method = "GET";
			queryParameters.Add("ci-process", "QRcode");
			queryParameters.Add("cover", cover.ToString());
		}
	}
}
