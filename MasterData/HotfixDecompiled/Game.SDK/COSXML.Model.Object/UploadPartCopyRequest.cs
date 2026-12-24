namespace COSXML.Model.Object
{
	public sealed class UploadPartCopyRequest : ObjectRequest
	{
		private CopySourceStruct copySourceStruct;

		private int partNumber = -1;

		private string uploadId;

		public UploadPartCopyRequest(string bucket, string key, int partNumber, string uploadId)
			: base(bucket, key)
		{
			method = "PUT";
			this.partNumber = partNumber;
			this.uploadId = uploadId;
		}

		public void SetCopySource(CopySourceStruct copySource)
		{
			copySourceStruct = copySource;
		}

		public void SetCopyRange(long start, long end)
		{
			if (start >= 0 && end >= start)
			{
				string value = $"bytes={start}-{end}";
				SetRequestHeader("x-cos-copy-source-range", value);
			}
		}

		public override void CheckParameters()
		{
			if (copySourceStruct == null)
			{
				throw new CosClientException(10000, "copy source = null");
			}
			copySourceStruct.CheckParameters();
			if (requestUrlWithSign == null)
			{
				base.CheckParameters();
				if (partNumber <= 0)
				{
					throw new CosClientException(10000, "partNumber < 1");
				}
				if (uploadId == null)
				{
					throw new CosClientException(10000, "uploadID = null");
				}
			}
		}

		protected override void InternalUpdateQueryParameters()
		{
			try
			{
				queryParameters.Add("partNumber", partNumber.ToString());
			}
			catch (ArgumentException)
			{
				queryParameters["partNumber"] = partNumber.ToString();
			}
			try
			{
				queryParameters.Add("uploadId", uploadId);
			}
			catch (ArgumentException)
			{
				queryParameters["uploadId"] = uploadId;
			}
		}

		protected override void InteranlUpdateHeaders()
		{
			try
			{
				headers.Add("x-cos-copy-source", copySourceStruct.GetCopySouce());
			}
			catch (ArgumentException)
			{
				headers["x-cos-copy-source"] = copySourceStruct.GetCopySouce();
			}
		}
	}
}
