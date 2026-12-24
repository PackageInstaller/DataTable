namespace COSXML.Model.Object
{
	public class ObjectRequest : CosRequest
	{
		protected string bucket;

		protected string region;

		protected string key;

		protected bool ObjectKeySimplifyCheck = true;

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

		public string Key
		{
			get
			{
				return key;
			}
			set
			{
				key = value;
			}
		}

		public void SetObjectKeySimplifyCheck(bool objectKeySimplifyCheck)
		{
			ObjectKeySimplifyCheck = objectKeySimplifyCheck;
		}

		public ObjectRequest(string bucket, string key)
		{
			this.bucket = bucket;
			this.key = key;
			if (!string.IsNullOrEmpty(key) && !key.StartsWith("/"))
			{
				path = "/" + key;
			}
			else
			{
				path = key;
			}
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
			if (requestUrlWithSign == null)
			{
				if (bucket == null || bucket.Length < 1)
				{
					throw new CosClientException(10000, "bucket is null");
				}
				if (path == null || path.Length < 1)
				{
					throw new CosClientException(10000, "cosPath(null or empty)is invalid");
				}
			}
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

		public override Dictionary<string, string> GetRequestHeaders()
		{
			InteranlUpdateHeaders();
			return base.GetRequestHeaders();
		}

		public void SetCosServerSideEncryption()
		{
			SetRequestHeader("x-cos-server-side-encryption", "AES256");
		}

		public void SetCosServerSideEncryptionWithCustomerKey(string customerKey)
		{
			if (customerKey != null)
			{
				SetRequestHeader("x-cos-server-side-encryption-customer-algorithm", "AES256");
				SetRequestHeader("x-cos-server-side-encryption-customer-key", DigestUtils.GetBase64(customerKey, Encoding.UTF8));
				SetRequestHeader("x-cos-server-side-encryption-customer-key-MD5", DigestUtils.GetMd5ToBase64(customerKey, Encoding.UTF8));
			}
		}

		public void SetCosServerSideEncryptionWithKMS(string customerKeyID, string json)
		{
			SetRequestHeader("x-cos-server-side-encryption", "cos/kms");
			if (customerKeyID != null)
			{
				SetRequestHeader("x-cos-server-side-encryption-cos-kms-key-id", customerKeyID);
			}
			if (json != null)
			{
				SetRequestHeader("x-cos-server-side-encryption-context", DigestUtils.GetBase64(json, Encoding.UTF8));
			}
		}
	}
}
