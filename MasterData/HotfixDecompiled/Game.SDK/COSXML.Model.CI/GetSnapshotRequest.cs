namespace COSXML.Model.CI
{
	public sealed class GetSnapshotRequest : ObjectRequest
	{
		private string localFilePath;

		public GetSnapshotRequest(string bucket, string key, float time, string localFilePath, int width = 0, int height = 0, string format = "jpg", string rotate = "auto", string mode = "exactframe")
			: base(bucket, key)
		{
			if (time < 0f)
			{
				throw new CosClientException(10000, "time less than 0");
			}
			method = "GET";
			queryParameters.Add("ci-process", "snapshot");
			queryParameters.Add("time", time.ToString());
			if (width != 0)
			{
				queryParameters.Add("width", width.ToString());
			}
			if (height != 0)
			{
				queryParameters.Add("height", height.ToString());
			}
			if (format != "jpg")
			{
				queryParameters.Add("format", format);
			}
			if (rotate != "auto")
			{
				queryParameters.Add("rotate", rotate);
			}
			if (mode != "exactframe")
			{
				queryParameters.Add("mode", mode);
			}
			this.localFilePath = localFilePath;
			CheckParameters();
		}

		public override void CheckParameters()
		{
			if (localFilePath == null)
			{
				throw new CosClientException(10000, "localFileName = null");
			}
			base.CheckParameters();
		}

		public string GetSaveFilePath()
		{
			return localFilePath;
		}
	}
}
