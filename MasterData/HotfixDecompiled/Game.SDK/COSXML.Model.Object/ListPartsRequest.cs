namespace COSXML.Model.Object
{
	public sealed class ListPartsRequest : ObjectRequest
	{
		private string uploadId;

		public ListPartsRequest(string bucket, string key, string uploadId)
			: base(bucket, key)
		{
			method = "GET";
			this.uploadId = uploadId;
		}

		public void SetMaxParts(int maxParts)
		{
			SetQueryParameter("max-parts", maxParts.ToString());
		}

		public void SetPartNumberMarker(int partNumberMarker)
		{
			SetQueryParameter("part-number-marker", partNumberMarker.ToString());
		}

		public void SetEncodingType(string encodingType)
		{
			SetQueryParameter("Encoding-type", encodingType);
		}

		public override void CheckParameters()
		{
			if (requestUrlWithSign == null)
			{
				base.CheckParameters();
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
		}
	}
}
