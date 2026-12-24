namespace COSXML.Model.Object
{
	public sealed class PostObjectRequest : ObjectRequest
	{
		private class FormStruct
		{
			public string acl;

			public Dictionary<string, string> headers;

			public string key;

			public string successActionRedirect;

			public string successActionStatus;

			public Dictionary<string, string> customHeaders;

			public string xCosStorageClass;

			public string xCOSTrafficLimit;

			public Policy policy;

			public string srcPath;

			public long fileOffset;

			public long contentLength = -1L;

			public byte[] data;

			public OnProgressCallback progressCallback;

			public FormStruct()
			{
				headers = new Dictionary<string, string>();
				customHeaders = new Dictionary<string, string>();
			}

			public Dictionary<string, string> GetFormParameters()
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				if (acl != null)
				{
					dictionary.Add("Acl", acl);
				}
				foreach (KeyValuePair<string, string> header in headers)
				{
					dictionary.Add(header.Key, header.Value);
				}
				dictionary.Add("key", key);
				if (successActionRedirect != null)
				{
					dictionary.Add("success_action_redirect", successActionRedirect);
				}
				if (successActionStatus != null)
				{
					dictionary.Add("success_action_status", successActionStatus);
				}
				foreach (KeyValuePair<string, string> customHeader in customHeaders)
				{
					dictionary.Add(customHeader.Key, customHeader.Value);
				}
				if (xCosStorageClass != null)
				{
					dictionary.Add("x-cos-storage-class", xCosStorageClass);
				}
				if (xCOSTrafficLimit != null)
				{
					dictionary.Add("x-cos-traffic-limit", xCOSTrafficLimit);
				}
				if (policy != null)
				{
					dictionary.Add("policy", DigestUtils.GetBase64(policy.Content(), Encoding.UTF8));
				}
				return dictionary;
			}

			public void CheckParameter()
			{
				if (string.IsNullOrEmpty(key))
				{
					throw new CosClientException(10000, "FormStruct.key(null or empty) is invalid");
				}
				if (srcPath == null && data == null)
				{
					throw new CosClientException(10000, "data source = null");
				}
				if (srcPath != null && !File.Exists(srcPath))
				{
					throw new CosClientException(10000, "srcPath not exist");
				}
			}
		}

		public class Policy
		{
			private string expiration;

			private StringBuilder conditions = new StringBuilder();

			public void SetExpiration(long endTimeMills)
			{
				expiration = TimeUtils.GetFormatTime("yyyy-MM-dd'T'HH:mm:ss.SSS'Z'", endTimeMills, TimeUnit.Milliseconds);
			}

			public void AddConditions(string key, string value, bool isPrefixMatch)
			{
				if (conditions.Length > 0)
				{
					conditions.Append(',');
				}
				if (isPrefixMatch)
				{
					conditions.Append('[').Append("\"starts-with\"").Append(",\"")
						.Append(key)
						.Append("\",\"")
						.Append(value)
						.Append("\"]");
				}
				else
				{
					conditions.Append("{\"").Append(key).Append("\":\"")
						.Append(value)
						.Append("\"}");
				}
			}

			public void AddContentConditions(int start, int end)
			{
				if (conditions.Length > 0)
				{
					conditions.Append(',');
				}
				conditions.Append('[').Append("\"content-length-range\"").Append(',')
					.Append(start)
					.Append(',')
					.Append(end)
					.Append(']');
			}

			public string Content()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append('{');
				if (expiration != null)
				{
					stringBuilder.Append($"\"expiration\":\"{expiration}\"");
				}
				if (conditions.Length > 0)
				{
					if (expiration != null)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append($"\"conditions\":[{conditions}]");
				}
				stringBuilder.Append('}');
				return stringBuilder.ToString();
			}
		}

		private FormStruct formStruct;

		private PostObjectRequest(string bucket, string key)
			: base(bucket, "/")
		{
			method = "POST";
			formStruct = new FormStruct();
			formStruct.key = key;
			SetHeader("Content-Type", "multipart/form-data; boundary=" + MultipartRequestBody.BOUNDARY);
			needMD5 = false;
		}

		public PostObjectRequest(string bucket, string key, string srcPath)
			: this(bucket, key, srcPath, -1L, -1L)
		{
		}

		public PostObjectRequest(string bucket, string key, string srcPath, long fileOffset, long sendContentLength)
			: this(bucket, key)
		{
			formStruct.srcPath = srcPath;
			formStruct.fileOffset = ((fileOffset < 0) ? 0 : fileOffset);
			formStruct.contentLength = ((sendContentLength < 0) ? (-1) : sendContentLength);
		}

		public PostObjectRequest(string bucket, string key, byte[] data)
			: this(bucket, key)
		{
			formStruct.data = data;
		}

		public void SetCosProgressCallback(OnProgressCallback progressCallback)
		{
			formStruct.progressCallback = progressCallback;
		}

		public void SetCosACL(CosACL cosACL)
		{
			SetCosACL(EnumUtils.GetValue(cosACL));
		}

		public void SetCosACL(string cosACL)
		{
			if (cosACL != null)
			{
				formStruct.acl = cosACL;
			}
		}

		public void SetCacheControl(string cacheControl)
		{
			SetHeader("Cache-Control", cacheControl);
		}

		public void SetContentType(string contentType)
		{
			SetHeader("Content-Type", contentType);
		}

		public void SetContentDisposition(string contentDisposition)
		{
			SetHeader("Content-Disposition", contentDisposition);
		}

		public void SetContentEncoding(string contentEncoding)
		{
			SetHeader("Content-Encoding", contentEncoding);
		}

		public void SetExpires(string expires)
		{
			SetHeader("Expires", expires);
		}

		public void SetHeader(string key, string value)
		{
			try
			{
				formStruct.headers.Add(key, value);
			}
			catch (ArgumentException)
			{
				formStruct.headers[key] = value;
			}
		}

		public void SetCustomerHeader(string key, string value)
		{
			try
			{
				formStruct.customHeaders.Add(key, value);
			}
			catch (ArgumentException)
			{
				formStruct.customHeaders[key] = value;
			}
		}

		public void SetCosStorageClass(string cosStorageClass)
		{
			formStruct.xCosStorageClass = cosStorageClass;
		}

		public void LimitTraffic(long rate)
		{
			formStruct.xCOSTrafficLimit = rate.ToString();
		}

		public void SetSuccessActionRedirect(string redirectHost)
		{
			formStruct.successActionRedirect = redirectHost;
		}

		public void SetSuccessActionStatus(int successHttpCode)
		{
			formStruct.successActionStatus = successHttpCode.ToString();
		}

		public void SetPolicy(Policy policy)
		{
			formStruct.policy = policy;
		}

		public override void CheckParameters()
		{
			formStruct.CheckParameter();
			base.CheckParameters();
		}

		public override CosXmlSignSourceProvider GetSignSourceProvider()
		{
			CosXmlSignSourceProvider signSourceProvider = base.GetSignSourceProvider();
			if (signSourceProvider != null)
			{
				signSourceProvider.RemoveHeaderKey("content-type");
				signSourceProvider.RemoveHeaderKey("content-length");
				signSourceProvider.RemoveHeaderKey("content-md5");
				signSourceProvider.onGetSign = (Request request, string sign) =>
				{
					((MultipartRequestBody)request.Body).AddParameter("Signature", sign);
				};
			}
			return signSourceProvider;
		}

		public override RequestBody GetRequestBody()
		{
			MultipartRequestBody multipartRequestBody = new MultipartRequestBody();
			multipartRequestBody.AddParamters(formStruct.GetFormParameters());
			if (formStruct.data != null)
			{
				multipartRequestBody.AddData(formStruct.data, "file", "tmp");
			}
			else if (formStruct.srcPath != null)
			{
				FileInfo fileInfo = new FileInfo(formStruct.srcPath);
				string name = fileInfo.Name;
				if (formStruct.contentLength == -1 || formStruct.contentLength + formStruct.fileOffset > fileInfo.Length)
				{
					formStruct.contentLength = fileInfo.Length - formStruct.fileOffset;
				}
				multipartRequestBody.AddData(formStruct.srcPath, formStruct.fileOffset, formStruct.contentLength, "file", name);
			}
			multipartRequestBody.ProgressCallback = formStruct.progressCallback;
			return multipartRequestBody;
		}
	}
}
