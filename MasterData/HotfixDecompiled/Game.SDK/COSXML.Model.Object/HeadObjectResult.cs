namespace COSXML.Model.Object
{
	public sealed class HeadObjectResult : CosResult
	{
		public string cosStorageClass;

		public long size;

		public string eTag;

		public string crc64ecma;

		public string lastModified;

		internal override void InternalParseResponseHeaders()
		{
			responseHeaders.TryGetValue("x-cos-storage-class", out var value);
			if (value != null && value.Count > 0)
			{
				cosStorageClass = value[0];
			}
			responseHeaders.TryGetValue("Content-Length", out value);
			if (value != null && value.Count > 0)
			{
				long.TryParse(value[0], out size);
			}
			responseHeaders.TryGetValue("ETag", out value);
			if (value != null && value.Count > 0)
			{
				eTag = value[0];
			}
			responseHeaders.TryGetValue("x-cos-hash-crc64ecma", out value);
			if (value != null && value.Count > 0)
			{
				crc64ecma = value[0];
			}
			responseHeaders.TryGetValue("Last-Modified", out value);
			if (value != null && value.Count > 0)
			{
				lastModified = value[0];
			}
		}
	}
}
