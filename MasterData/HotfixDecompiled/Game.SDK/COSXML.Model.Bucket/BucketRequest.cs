namespace COSXML.Model.Bucket
{
	public abstract class BucketRequest : CosRequest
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

		public BucketRequest(string bucket)
		{
			this.bucket = bucket;
			path = "/";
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
			else
			{
				stringBuilder.Append(bucket);
				if (!string.IsNullOrEmpty(appid) && !bucket.EndsWith("-" + appid))
				{
					stringBuilder.Append("-").Append(appid);
				}
				if (serviceConfig.endpointSuffix != null)
				{
					stringBuilder.Append(".").Append(serviceConfig.endpointSuffix);
				}
				else
				{
					stringBuilder.Append(".cos.").Append(region).Append(".myqcloud.com");
				}
			}
			string text = stringBuilder.ToString();
			if (userKeepDefaultDomain && !operationTimeOutRetry)
			{
				return text;
			}
			if (operationTimeOutRetry || changeDefaultDomain)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append(".cos.").Append(region).Append(".myqcloud.com");
				string text2 = stringBuilder2.ToString();
				if (text.EndsWith(text2))
				{
					StringBuilder stringBuilder3 = new StringBuilder();
					stringBuilder3.Append(".cos.").Append(region).Append(".tencentcos.cn");
					return text.Replace(text2, stringBuilder3.ToString());
				}
			}
			return text;
		}

		public override void CheckParameters()
		{
			if (requestUrlWithSign != null || bucket != null)
			{
				return;
			}
			throw new CosClientException(10000, "bucket is null");
		}
	}
}
