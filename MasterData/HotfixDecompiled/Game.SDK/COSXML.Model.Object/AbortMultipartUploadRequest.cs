namespace COSXML.Model.Object
{
	public sealed class AbortMultipartUploadRequest : ObjectRequest
	{
		private string uploadId;

		public AbortMultipartUploadRequest(string bucket, string key, string uploadId)
			: base(bucket, key)
		{
			this.uploadId = uploadId;
			method = "DELETE";
		}

		public override void CheckParameters()
		{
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
