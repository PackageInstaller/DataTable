namespace COSXML.Model.Tag
{
	public sealed class CopySourceStruct
	{
		public string appid;

		public string bucket;

		public string region;

		public string key;

		public string versionId;

		public CopySourceStruct(string appid, string bucket, string region, string key, string versionId)
		{
			this.appid = appid;
			this.bucket = bucket;
			this.region = region;
			this.key = key;
			this.versionId = versionId;
		}

		public CopySourceStruct(string appid, string bucket, string region, string key)
			: this(appid, bucket, region, key, null)
		{
		}

		public void CheckParameters()
		{
			if (bucket == null)
			{
				throw new CosClientException(10000, "copy source bucket = null");
			}
			if (key == null)
			{
				throw new CosClientException(10000, "copy source cosPath = null");
			}
			if (region == null)
			{
				throw new CosClientException(10000, "copy source region = null");
			}
		}

		public string GetCopySouce()
		{
			if (!key.StartsWith("/"))
			{
				key = "/" + key;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(bucket);
			if (!string.IsNullOrEmpty(appid) && !bucket.EndsWith("-" + appid))
			{
				stringBuilder.Append("-").Append(appid);
			}
			stringBuilder.Append(".").Append("cos").Append(".")
				.Append(region)
				.Append(".")
				.Append("myqcloud.com")
				.Append(URLEncodeUtils.EncodePathOfURL(key));
			if (versionId != null)
			{
				stringBuilder.Append("?versionId=").Append(versionId);
			}
			return stringBuilder.ToString();
		}
	}
}
