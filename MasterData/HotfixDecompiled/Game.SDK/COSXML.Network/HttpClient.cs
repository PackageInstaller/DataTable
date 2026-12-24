namespace COSXML.Network
{
	public sealed class HttpClient
	{
		private class CosResponse : Response
		{
			private CosResult cosResult;

			private OnSuccessCallback<CosResult> successCallback;

			private OnFailedCallback faileCallback;

			private const int MAX_BUFFER_SIZE = 4096;

			public CosResponse(CosResult cosResult, string saveFilePath, long saveFileOffset, OnProgressCallback downloadProgressCallback)
			{
				this.cosResult = cosResult;
				if (saveFilePath != null)
				{
					Body = new ResponseBody(saveFilePath, saveFileOffset);
					Body.ProgressCallback = downloadProgressCallback;
				}
				else
				{
					Body = new ResponseBody();
				}
			}

			public CosResponse(CosResult cosResult, string saveFilePath, long saveFileOffset, OnProgressCallback downloadProgressCallback, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
				: this(cosResult, saveFilePath, saveFileOffset, downloadProgressCallback)
			{
				this.successCallback = successCallback;
				faileCallback = failCallback;
			}

			public override void HandleResponseHeader()
			{
				cosResult.httpCode = Code;
				cosResult.httpMessage = Message;
				cosResult.responseHeaders = Headers;
				cosResult.InternalParseResponseHeaders();
				if (Code >= 300)
				{
					Body.ParseStream = PaserServerError;
				}
				else
				{
					Body.ParseStream = cosResult.ParseResponseBody;
				}
			}

			public void PaserServerError(Stream inputStream, string contentType, long contentLength)
			{
				CosServerException ex = new CosServerException(cosResult.httpCode, cosResult.httpMessage);
				Headers.TryGetValue("x-cos-request-id", out var value);
				ex.requestId = ((value != null && value.Count > 0) ? value[0] : null);
				Headers.TryGetValue("x-cos-trace-id", out value);
				ex.traceId = ((value != null && value.Count > 0) ? value[0] : null);
				if (inputStream != null)
				{
					try
					{
						CosServerError cosServerError = XmlParse.Deserialize<CosServerError>(inputStream);
						ex.SetCosServerError(cosServerError);
					}
					catch (Exception ex2)
					{
						QLog.Debug(TAG, ex2.Message);
					}
				}
				throw ex;
			}

			public override void OnFinish(bool isSuccess, Exception ex)
			{
				cosResult.RawContentBodyString = Body.rawContentBodyString;
				if (isSuccess && successCallback != null)
				{
					successCallback(cosResult);
				}
				else if (faileCallback != null)
				{
					if (ex is CosClientException)
					{
						faileCallback(ex as CosClientException, null);
					}
					else if (ex is CosServerException)
					{
						faileCallback(null, ex as CosServerException);
					}
					else
					{
						faileCallback(new CosClientException(20000, ex.Message, ex), null);
					}
				}
			}
		}

		private static string TAG = "HttpClient";

		private HttpClientConfig config;

		private static HttpClient instance;

		private object sync = new object();

		private static object syncInstance = new object();

		private const int MAX_ACTIVIE_TASKS = 5;

		private volatile int activieTasks;

		public int MaxRetry { private get; set; } = 3;

		public static HttpClient GetInstance()
		{
			lock (syncInstance)
			{
				if (instance == null)
				{
					instance = new HttpClient();
				}
			}
			return instance;
		}

		public void Init(HttpClientConfig config)
		{
			if (this.config != null)
			{
				return;
			}
			lock (sync)
			{
				if (this.config == null)
				{
					this.config = config;
					CommandTask.Init(this.config);
				}
			}
		}

		private HttpClient()
		{
		}

		public void Excute(CosRequest cosRequest, CosResult cosResult, QCloudCredentialProvider credentialProvider)
		{
			InternalExcute(cosRequest, cosResult, credentialProvider);
		}

		public void Schedue(CosRequest cosRequest, CosResult cosResult, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback, QCloudCredentialProvider credentialProvider)
		{
			InternalSchedue(cosRequest, cosResult, successCallback, failCallback, credentialProvider);
		}

		public void InternalExcute(CosRequest cosRequest, CosResult cosResult, QCloudCredentialProvider credentialProvider, int retryIndex = 0)
		{
			try
			{
				Request request = CreateRequest(cosRequest, credentialProvider);
				cosResult.ExternInfo(cosRequest);
				Response response;
				if (cosRequest is GetObjectRequest)
				{
					GetObjectRequest getObjectRequest = cosRequest as GetObjectRequest;
					response = new CosResponse(cosResult, getObjectRequest.GetSaveFilePath(), getObjectRequest.GetLocalFileOffset(), getObjectRequest.GetCosProgressCallback());
				}
				else if (cosRequest is GetSnapshotRequest)
				{
					GetSnapshotRequest getSnapshotRequest = cosRequest as GetSnapshotRequest;
					response = new CosResponse(cosResult, getSnapshotRequest.GetSaveFilePath(), 0L, null);
				}
				else
				{
					response = new CosResponse(cosResult, null, -1L, null);
				}
				cosRequest.BindRequest(request);
				CommandTask.Excute(request, response, config);
			}
			catch (CosServerException ex)
			{
				if (retryIndex < MaxRetry && ex.statusCode >= 300)
				{
					if (ex.requestId == string.Empty)
					{
						cosRequest.changeDefaultDomain = true;
					}
					InternalExcute(cosRequest, cosResult, credentialProvider, retryIndex + 1);
					return;
				}
				throw;
			}
			catch (CosClientException ex2)
			{
				if (retryIndex < MaxRetry && ex2.errorCode != 10000)
				{
					InternalExcute(cosRequest, cosResult, credentialProvider, retryIndex + 1);
					return;
				}
				throw;
			}
			catch (Exception ex3)
			{
				if (retryIndex < MaxRetry)
				{
					if (ex3.ToString().Contains("The operation has timed out"))
					{
						cosRequest.operationTimeOutRetry = true;
					}
					else
					{
						cosRequest.changeDefaultDomain = true;
					}
					InternalExcute(cosRequest, cosResult, credentialProvider, retryIndex + 1);
					return;
				}
				throw new CosClientException(10002, ex3.Message, ex3);
			}
		}

		public void InternalSchedue(CosRequest cosRequest, CosResult cosResult, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback, QCloudCredentialProvider credentialProvider, int retryIndex = 0)
		{
			try
			{
				Request request = CreateRequest(cosRequest, credentialProvider);
				cosResult.ExternInfo(cosRequest);
				Response response;
				if (cosRequest is GetObjectRequest)
				{
					GetObjectRequest getObjectRequest = cosRequest as GetObjectRequest;
					response = new CosResponse(cosResult, getObjectRequest.GetSaveFilePath(), getObjectRequest.GetLocalFileOffset(), getObjectRequest.GetCosProgressCallback(), successCallback, failCallback);
				}
				else
				{
					response = new CosResponse(cosResult, null, -1L, null, successCallback, failCallback);
				}
				cosRequest.BindRequest(request);
				CommandTask.Schedue(request, response, config);
			}
			catch (CosServerException serverException)
			{
				failCallback(null, serverException);
			}
			catch (CosClientException clientException)
			{
				failCallback(clientException, null);
			}
			catch (Exception ex)
			{
				failCallback(new CosClientException(10002, ex.Message, ex), null);
			}
		}

		private Request CreateRequest(CosRequest cosRequest, QCloudCredentialProvider credentialProvider)
		{
			cosRequest.CheckParameters();
			string requestURLWithSign = cosRequest.RequestURLWithSign;
			Request request = new Request();
			request.Method = cosRequest.Method;
			if (requestURLWithSign != null)
			{
				if (requestURLWithSign.StartsWith("https"))
				{
					request.IsHttps = true;
				}
				else
				{
					request.IsHttps = false;
				}
				request.RequestUrlString = requestURLWithSign;
			}
			else
			{
				request.IsHttps = cosRequest.IsHttps.Value;
				request.Url = CreateUrl(cosRequest);
				request.Host = cosRequest.GetHost();
			}
			request.UserAgent = config.UserAgnet;
			Dictionary<string, string> requestHeaders = cosRequest.GetRequestHeaders();
			if (requestHeaders != null)
			{
				foreach (KeyValuePair<string, string> item in requestHeaders)
				{
					request.AddHeader(item.Key, item.Value);
				}
			}
			request.Body = cosRequest.GetRequestBody();
			if (CheckNeedMd5(request, cosRequest.IsNeedMD5) && request.Body != null)
			{
				request.AddHeader("Content-MD5", request.Body.GetMD5());
			}
			if (request.Body != null && request.Body.ContentType != null && !request.Headers.ContainsKey("Content-Type"))
			{
				request.AddHeader("Content-Type", request.Body.ContentType);
			}
			if (requestURLWithSign == null)
			{
				CheckSign(cosRequest.GetSignSourceProvider(), request, credentialProvider);
			}
			return request;
		}

		private HttpUrl CreateUrl(CosRequest cosRequest)
		{
			HttpUrl httpUrl = new HttpUrl();
			httpUrl.Scheme = (cosRequest.IsHttps.Value ? "https" : "http");
			httpUrl.Host = cosRequest.GetHost();
			httpUrl.Path = URLEncodeUtils.EncodePathOfURL(cosRequest.RequestPath);
			httpUrl.SetQueryParameters(cosRequest.GetRequestParamters());
			return httpUrl;
		}

		private void CheckSign(IQCloudSignSource qcloudSignSource, Request request, QCloudCredentialProvider credentialProvider)
		{
			if (request.Headers.ContainsKey("Authorization"))
			{
				QLog.Debug(TAG, "has add authorizaiton in headers");
				return;
			}
			if (qcloudSignSource == null)
			{
				QLog.Debug(TAG, "signSourceProvider == null");
				return;
			}
			if (credentialProvider == null)
			{
				throw new ArgumentNullException("credentialsProvider == null");
			}
			new CosXmlSigner().Sign(request, qcloudSignSource, credentialProvider.GetQCloudCredentialsCompat(request));
		}

		private bool CheckNeedMd5(Request request, bool isNeedMd5)
		{
			bool result = isNeedMd5;
			if (request.Headers.ContainsKey("Content-MD5"))
			{
				result = false;
			}
			return result;
		}
	}
}
