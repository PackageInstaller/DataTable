namespace COSXML.Model.Object
{
	public sealed class GetObjectRequest : ObjectRequest
	{
		public string localDir;

		public string localFileName;

		private long localFileOffset;

		private OnProgressCallback progressCallback;

		public GetObjectRequest(string bucket, string key, string localDir, string localFileName)
			: base(bucket, key)
		{
			method = "GET";
			this.localDir = localDir;
			this.localFileName = localFileName;
		}

		public void SetCosProgressCallback(OnProgressCallback progressCallback)
		{
			this.progressCallback = progressCallback;
		}

		internal OnProgressCallback GetCosProgressCallback()
		{
			return progressCallback;
		}

		public void SetLocalFileOffset(long localFileOffset)
		{
			this.localFileOffset = ((localFileOffset > 0) ? localFileOffset : 0);
		}

		public long GetLocalFileOffset()
		{
			return localFileOffset;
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

		public void LimitTraffic(long rate)
		{
			SetRequestHeader("x-cos-traffic-limit", rate.ToString());
		}

		public void SetVersionId(string versionId)
		{
			if (versionId != null)
			{
				SetQueryParameter("versionId", versionId);
			}
		}

		public override void CheckParameters()
		{
			if (localDir == null)
			{
				throw new CosClientException(10000, "localDir = null");
			}
			if (requestUrlWithSign != null && localFileName == null)
			{
				throw new CosClientException(10000, "localFileName = null");
			}
			if (ObjectKeySimplifyCheck && requestUrlWithSign == null && StringUtils.MergePath(path) == "/")
			{
				throw new CosClientException(10000, "The Getobject Key is illegal");
			}
			base.CheckParameters();
		}

		public string GetSaveFilePath()
		{
			string text = localDir;
			DirectoryInfo directoryInfo = new DirectoryInfo(localDir);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			if (string.IsNullOrEmpty(localFileName))
			{
				localFileName = path;
			}
			string text2 = localDir;
			char directorySeparatorChar = Path.DirectorySeparatorChar;
			if (text2.EndsWith(directorySeparatorChar.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				return text + localFileName;
			}
			string text3 = text;
			directorySeparatorChar = Path.DirectorySeparatorChar;
			return text3 + directorySeparatorChar + localFileName;
		}
	}
}
