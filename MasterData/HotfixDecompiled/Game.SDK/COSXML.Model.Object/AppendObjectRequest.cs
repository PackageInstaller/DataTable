namespace COSXML.Model.Object
{
	public sealed class AppendObjectRequest : ObjectRequest
	{
		private static string TAG = typeof(AppendObjectRequest).FullName;

		private string srcPath;

		private long appendPosition;

		private long fileOffset;

		private byte[] data;

		private long contentLength = -1L;

		private OnProgressCallback progressCallback;

		public AppendObjectRequest(string bucket, string key, string srcPath, long appendPosition, long fileOffset, long needSendLength)
			: this(bucket, key, srcPath, appendPosition)
		{
			this.fileOffset = ((fileOffset < 0) ? 0 : fileOffset);
			contentLength = ((needSendLength < 0) ? (-1) : needSendLength);
		}

		public AppendObjectRequest(string bucket, string key, string srcPath, long appendPosition)
			: base(bucket, key)
		{
			method = "POST";
			this.srcPath = srcPath;
			this.appendPosition = ((appendPosition < 0) ? 0 : appendPosition);
			queryParameters.Add("append", null);
			queryParameters.Add("position", appendPosition.ToString());
		}

		public AppendObjectRequest(string bucket, string key, byte[] data, long appendPosition)
			: base(bucket, key)
		{
			this.appendPosition = ((appendPosition < 0) ? 0 : appendPosition);
			queryParameters.Add("append", null);
			queryParameters.Add("position", appendPosition.ToString());
			method = "POST";
			this.data = data;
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
			if (srcPath == null && data == null)
			{
				throw new CosClientException(10000, "data source = null");
			}
			if (srcPath != null && !File.Exists(srcPath))
			{
				throw new CosClientException(10000, "file not exist");
			}
			_ = fileOffset;
			_ = 0;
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
