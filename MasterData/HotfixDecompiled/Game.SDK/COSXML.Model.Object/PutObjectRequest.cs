namespace COSXML.Model.Object
{
	public sealed class PutObjectRequest : ObjectRequest
	{
		private static string TAG = typeof(PutObjectRequest).FullName;

		private string srcPath;

		private long fileOffset;

		private byte[] data;

		private long contentLength = -1L;

		private Stream stream;

		private OnProgressCallback progressCallback;

		public PutObjectRequest(string bucket, string key, string srcPath)
			: this(bucket, key, srcPath, -1L, -1L)
		{
		}

		public PutObjectRequest(string bucket, string key, string srcPath, long fileOffset, long needSendLength)
			: base(bucket, key)
		{
			method = "PUT";
			this.srcPath = srcPath;
			this.fileOffset = ((fileOffset < 0) ? 0 : fileOffset);
			contentLength = ((needSendLength < 0) ? (-1) : needSendLength);
		}

		public PutObjectRequest(string bucket, string key, byte[] data)
			: base(bucket, key)
		{
			method = "PUT";
			this.data = data;
		}

		public PutObjectRequest(string bucket, string key, Stream stream)
			: base(bucket, key)
		{
			this.stream = stream;
			method = "PUT";
		}

		public PutObjectRequest(string bucket, string key, Stream stream, long offset)
			: this(bucket, key, stream)
		{
			fileOffset = offset;
		}

		public PutObjectRequest(string bucket, string key, Stream stream, long offset, long needSendLength)
			: this(bucket, key, stream, offset)
		{
			contentLength = ((needSendLength < 0) ? (-1) : needSendLength);
		}

		public void SetCosProgressCallback(OnProgressCallback progressCallback)
		{
			this.progressCallback = progressCallback;
		}

		public void SetCosStorageClass(string cosStorageClass)
		{
			SetRequestHeader("x-cos-storage-class", cosStorageClass);
		}

		public override void CheckParameters()
		{
			if (srcPath == null && data == null && stream == null)
			{
				throw new CosClientException(10000, "data source = null");
			}
			if (srcPath != null && !File.Exists(srcPath))
			{
				throw new CosClientException(10000, "file not exist");
			}
			if (stream != null && (stream.Length <= fileOffset || !stream.CanRead || !stream.CanSeek))
			{
				throw new CosClientException(10000, "stream invalid");
			}
			base.CheckParameters();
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
			else if (data != null)
			{
				requestBody = new ByteRequestBody(data);
				requestBody.ProgressCallback = progressCallback;
			}
			else if (stream != null)
			{
				if (fileOffset < 0)
				{
					fileOffset = 0L;
				}
				if (contentLength == -1)
				{
					contentLength = stream.Length - fileOffset;
				}
				if (fileOffset + contentLength > stream.Length)
				{
					throw new CosClientException(10000, "stream offset + contentLength greater than stream.Length");
				}
				requestBody = new StreamRequestBody(stream, fileOffset, contentLength);
				requestBody.ProgressCallback = progressCallback;
			}
			return requestBody;
		}

		public void SetCosACL(string cosACL)
		{
			if (cosACL != null)
			{
				SetRequestHeader("x-cos-acl", cosACL);
			}
		}

		public void LimitTraffic(long rate)
		{
			SetRequestHeader("x-cos-traffic-limit", rate.ToString());
		}

		public void SetCosACL(CosACL cosACL)
		{
			SetCosACL(EnumUtils.GetValue(cosACL));
		}

		public void SetXCosGrantRead(GrantAccount grantAccount)
		{
			if (grantAccount != null)
			{
				SetRequestHeader("x-cos-grant-read", grantAccount.GetGrantAccounts());
			}
		}

		public void SetXCosReadWrite(GrantAccount grantAccount)
		{
			if (grantAccount != null)
			{
				SetRequestHeader("x-cos-grant-full-control", grantAccount.GetGrantAccounts());
			}
		}
	}
}
