namespace COSXML.Model.CI
{
	public sealed class ImageProcessRequest : ObjectRequest
	{
		public ImageProcessRequest(string bucket, string key, string operationRules)
			: base(bucket, key)
		{
			if (operationRules == null)
			{
				throw new CosClientException(10000, "operationRules = null");
			}
			method = "POST";
			queryParameters.Add("image_process", null);
			headers.Add("Pic-Operations", operationRules);
		}
	}
}
