namespace COSXML.Model.Object
{
	public class CIRequest : CosRequest
	{
		protected string bucket;

		protected string region;

		public string Bucket
		{
			get
			{
				return bucket;
			}
			set
			{
				bucket = value;
			}
		}

		public string Region
		{
			get
			{
				return region;
			}
			set
			{
				region = value;
			}
		}

		public CIRequest()
		{
		}

		public CIRequest(string bucket)
		{
			this.bucket = bucket;
		}

		public void SetRequestPath(string path)
		{
			base.path = path;
		}

		public override RequestBody GetRequestBody()
		{
			return null;
		}

		public override string GetHost()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(serviceConfig.host))
			{
				stringBuilder.Append(serviceConfig.host);
			}
			else if (string.IsNullOrEmpty(bucket))
			{
				stringBuilder.Append("ci.").Append(region).Append(".myqcloud.com");
			}
			else
			{
				stringBuilder.Append(bucket);
				if (!string.IsNullOrEmpty(appid) && !bucket.EndsWith("-" + appid))
				{
					stringBuilder.Append("-").Append(appid);
				}
				stringBuilder.Append(".ci.").Append(region).Append(".myqcloud.com");
			}
			return stringBuilder.ToString();
		}

		public override void CheckParameters()
		{
			if (requestUrlWithSign != null || (path != null && path.Length >= 1))
			{
				return;
			}
			throw new CosClientException(10000, "cosPath(null or empty)is invalid");
		}

		protected virtual void InternalUpdateQueryParameters()
		{
		}

		protected virtual void InteranlUpdateHeaders()
		{
		}

		public override Dictionary<string, string> GetRequestParamters()
		{
			InternalUpdateQueryParameters();
			return base.GetRequestParamters();
		}
	}
}
