namespace COSXML.Model.Object
{
	public sealed class UploadPartResult : CosResult
	{
		public string eTag;

		internal override void InternalParseResponseHeaders()
		{
			responseHeaders.TryGetValue("ETag", out var value);
			if (value != null && value.Count > 0)
			{
				eTag = value[0];
			}
		}
	}
}
