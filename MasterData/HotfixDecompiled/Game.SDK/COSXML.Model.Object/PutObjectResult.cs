namespace COSXML.Model.Object
{
	public sealed class PutObjectResult : CosDataResult<PicOperationUploadResult>
	{
		public string eTag;

		public string crc64ecma;

		public PicOperationUploadResult uploadResult => _data;

		internal override void InternalParseResponseHeaders()
		{
			responseHeaders.TryGetValue("ETag", out var value);
			if (value != null && value.Count > 0)
			{
				eTag = value[0];
			}
			responseHeaders.TryGetValue("x-cos-hash-crc64ecma", out value);
			if (value != null && value.Count > 0)
			{
				crc64ecma = value[0];
			}
		}
	}
}
