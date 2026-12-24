namespace COSXML.Model.Object
{
	public sealed class GetObjectBytesRequest : ObjectRequest
	{
		private OnProgressCallback progressCallback;

		public GetObjectBytesRequest(string bucket, string key)
			: base(bucket, key)
		{
			method = "GET";
		}

		public void SetCosProgressCallback(OnProgressCallback progressCallback)
		{
			this.progressCallback = progressCallback;
		}

		internal OnProgressCallback GetCosProgressCallback()
		{
			return progressCallback;
		}

		public void SetRange(long start, long end)
		{
			if (start >= 0)
			{
				if (end < start)
				{
					end = -1L;
				}
				SetRequestHeader("Range", string.Format("bytes={0}-{1}", start, (end == -1) ? "" : end.ToString()));
			}
		}

		public void SetRange(long start)
		{
			SetRange(start, -1L);
		}

		public void SetVersionId(string versionId)
		{
			if (versionId != null)
			{
				SetQueryParameter("versionId", versionId);
			}
		}
	}
}
