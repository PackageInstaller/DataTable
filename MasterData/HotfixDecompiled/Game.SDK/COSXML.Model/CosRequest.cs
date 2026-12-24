namespace COSXML.Model
{
	public abstract class CosRequest
	{
		private static string TAG = typeof(CosRequest).FullName;

		protected Request realRequest;

		protected bool? isHttps;

		protected string method = "GET";

		protected string path;

		protected Dictionary<string, string> queryParameters = new Dictionary<string, string>();

		protected Dictionary<string, string> headers = new Dictionary<string, string>();

		protected string appid;

		protected CosXmlSignSourceProvider cosXmlSignSourceProvider = new CosXmlSignSourceProvider();

		protected bool needMD5 = true;

		public bool userKeepDefaultDomain;

		public bool changeDefaultDomain;

		public bool operationTimeOutRetry;

		protected string requestUrlWithSign;

		public CosXmlConfig serviceConfig { get; set; }

		public bool? IsHttps
		{
			get
			{
				return isHttps;
			}
			set
			{
				isHttps = value;
			}
		}

		public string Method
		{
			get
			{
				return method;
			}
			set
			{
				method = value;
			}
		}

		public string RequestPath
		{
			get
			{
				return path;
			}
			private set
			{
			}
		}

		public string APPID
		{
			get
			{
				return appid;
			}
			set
			{
				appid = value;
			}
		}

		public bool IsNeedMD5
		{
			get
			{
				return needMD5;
			}
			set
			{
				needMD5 = value;
			}
		}

		public string RequestURLWithSign
		{
			get
			{
				return requestUrlWithSign;
			}
			set
			{
				requestUrlWithSign = value;
			}
		}

		public virtual Dictionary<string, string> GetRequestParamters()
		{
			return queryParameters;
		}

		public virtual Dictionary<string, string> GetRequestHeaders()
		{
			return headers;
		}

		public void SetQueryParameter(string key, string value)
		{
			SetQueryParameter(key, value, isNeedUrlEncode: true);
		}

		public void SetQueryParameter(string key, string value, bool isNeedUrlEncode)
		{
			try
			{
				if (value == null)
				{
					value = "";
				}
				if (isNeedUrlEncode)
				{
					value = URLEncodeUtils.Encode(value);
				}
				queryParameters.Add(key, value);
			}
			catch (ArgumentException)
			{
				queryParameters[key] = value;
			}
		}

		public void SetRequestHeader(string key, string value)
		{
			SetRequestHeader(key, value, isNeedUrlEncode: false);
		}

		public void SetRequestHeaders(Dictionary<string, string> headers)
		{
			foreach (KeyValuePair<string, string> header in headers)
			{
				SetRequestHeader(header.Key, header.Value);
			}
		}

		public void SetRequestHeader(string key, string value, bool isNeedUrlEncode)
		{
			try
			{
				if (value == null)
				{
					value = "";
				}
				if (isNeedUrlEncode)
				{
					value = URLEncodeUtils.Encode(value);
				}
				headers.Add(key, value);
			}
			catch (ArgumentException)
			{
				headers[key] = value;
			}
		}

		public abstract string GetHost();

		public abstract RequestBody GetRequestBody();

		protected RequestBody GetXmlRequestBody(object d)
		{
			string s = XmlBuilder.Serialize(d);
			return new ByteRequestBody(Encoding.UTF8.GetBytes(s));
		}

		protected RequestBody GetJsonRequestBody(string content)
		{
			return new ByteRequestBody(Encoding.UTF8.GetBytes(content));
		}

		public abstract void CheckParameters();

		public virtual void SetSign(long signStartTimeSecond, long durationSecond)
		{
			cosXmlSignSourceProvider.SetSignTime(signStartTimeSecond, durationSecond);
		}

		public virtual void SetSign(long signStartTimeSecond, long durationSecond, List<string> headerKeys, List<string> queryParameterKeys)
		{
			cosXmlSignSourceProvider.SetSignTime(signStartTimeSecond, durationSecond);
			cosXmlSignSourceProvider.AddHeaderKeys(headerKeys);
			cosXmlSignSourceProvider.AddParameterKeys(queryParameterKeys);
		}

		public virtual void SetSign(string sign)
		{
			SetRequestHeader("Authorization", sign);
		}

		public virtual CosXmlSignSourceProvider GetSignSourceProvider()
		{
			cosXmlSignSourceProvider.AddHeaderKeys(new List<string>
			{
				"cache-control", "content-disposition", "content-encoding", "content-length", "content-md5", "content-type", "expect", "expires", "host", "if-match",
				"if-modified-since", "if-none-match", "if-unmodified-since", "origin", "range", "response-cache-control", "response-content-disposition", "response-content-encoding", "response-content-language", "response-content-type",
				"response-expires", "transfer-encoding", "versionid", "pic-operations"
			});
			foreach (KeyValuePair<string, string> header in headers)
			{
				if (header.Key.StartsWith("x-cos-") || header.Key.StartsWith("x-ci-"))
				{
					cosXmlSignSourceProvider.AddHeaderKey(header.Key.ToLower());
				}
			}
			foreach (KeyValuePair<string, string> queryParameter in queryParameters)
			{
				cosXmlSignSourceProvider.AddParameterKey(queryParameter.Key.ToLower());
			}
			return cosXmlSignSourceProvider;
		}

		public void BindRequest(Request request)
		{
			realRequest = request;
		}

		public void Cancel()
		{
			if (realRequest != null)
			{
				realRequest.Cancel();
			}
		}
	}
}
