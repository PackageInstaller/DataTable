namespace COSXML.Model.Object
{
	public sealed class UploadPartRequest : ObjectRequest
	{
		private static string TAG = typeof(UploadPartRequest).FullName;

		private int partNumber;

		private string uploadId;

		private string srcPath;

		private long fileOffset = -1L;

		private long contentLength = -1L;

		private OnProgressCallback progressCallback;

		private UploadPartRequest(string bucket, string key, int partNumber, string uploadId)
			: base(bucket, key)
		{
			method = "PUT";
			this.partNumber = partNumber;
			this.uploadId = uploadId;
		}

		public UploadPartRequest(string bucket, string key, int partNumber, string uploadId, string srcPath, long fileOffset, long fileSendLength)
			: this(bucket, key, partNumber, uploadId)
		{
			this.srcPath = srcPath;
			this.fileOffset = ((fileOffset < 0) ? 0 : fileOffset);
			contentLength = ((fileSendLength < 0) ? (-1) : fileSendLength);
		}

		public void LimitTraffic(long rate)
		{
			SetRequestHeader("x-cos-traffic-limit", rate.ToString());
		}

		public void SetCosProgressCallback(OnProgressCallback progressCallback)
		{
			this.progressCallback = progressCallback;
		}

		public override void CheckParameters()
		{
			if (srcPath == null)
			{
				throw new CosClientException(10000, "data source = null");
			}
			if (srcPath != null && !File.Exists(srcPath))
			{
				throw new CosClientException(10000, "file not exist");
			}
			if (requestUrlWithSign == null)
			{
				base.CheckParameters();
				if (partNumber <= 0)
				{
					throw new CosClientException(10000, "partNumber < 1");
				}
				if (uploadId == null)
				{
					throw new CosClientException(10000, "uploadId = null");
				}
			}
		}

		protected override void InternalUpdateQueryParameters()
		{
			try
			{
				queryParameters.Add("uploadId", uploadId);
			}
			catch (ArgumentException)
			{
				queryParameters["uploadId"] = uploadId;
			}
			try
			{
				queryParameters.Add("partNumber", partNumber.ToString());
			}
			catch (ArgumentException)
			{
				queryParameters["partNumber"] = partNumber.ToString();
			}
		}

		public override RequestBody GetRequestBody()
		{
			RequestBody requestBody = null;
			if (srcPath != null)
			{
				FileInfo fileInfo = new FileInfo(srcPath);
				if (contentLength == -1 || contentLength + fileOffset > fileInfo.Length)
				{
					contentLength = fileInfo.Length - fileOffset;
				}
				requestBody = new FileRequestBody(srcPath, fileOffset, contentLength);
				requestBody.ProgressCallback = progressCallback;
			}
			return requestBody;
		}
	}
}
