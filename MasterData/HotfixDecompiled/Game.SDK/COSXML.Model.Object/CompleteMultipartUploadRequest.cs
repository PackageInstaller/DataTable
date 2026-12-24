namespace COSXML.Model.Object
{
	public sealed class CompleteMultipartUploadRequest : ObjectRequest
	{
		private CompleteMultipartUpload completeMultipartUpload;

		private string uploadId;

		public CompleteMultipartUploadRequest(string bucket, string key, string uploadId)
			: base(bucket, key)
		{
			method = "POST";
			this.uploadId = uploadId;
			completeMultipartUpload = new CompleteMultipartUpload();
			completeMultipartUpload.parts = new List<CompleteMultipartUpload.Part>();
		}

		public void SetPartNumberAndETag(int partNumber, string eTag)
		{
			CompleteMultipartUpload.Part part = new CompleteMultipartUpload.Part();
			part.partNumber = partNumber;
			part.eTag = eTag;
			completeMultipartUpload.parts.Add(part);
		}

		public void SetPartNumberAndETag(Dictionary<int, string> partNumberAndETags)
		{
			if (partNumberAndETags == null)
			{
				return;
			}
			foreach (KeyValuePair<int, string> partNumberAndETag in partNumberAndETags)
			{
				SetPartNumberAndETag(partNumberAndETag.Key, partNumberAndETag.Value);
			}
		}

		public override RequestBody GetRequestBody()
		{
			return GetXmlRequestBody(completeMultipartUpload);
		}

		public override void CheckParameters()
		{
			if (completeMultipartUpload.parts.Count == 0)
			{
				throw new CosClientException(10000, "completeMultipartUpload.parts count = 0");
			}
			if (requestUrlWithSign == null)
			{
				base.CheckParameters();
				if (uploadId == null)
				{
					throw new CosClientException(10000, "uploadId is null");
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
		}
	}
}
