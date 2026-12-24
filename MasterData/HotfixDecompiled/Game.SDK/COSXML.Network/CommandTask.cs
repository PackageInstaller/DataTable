namespace COSXML.Network
{
	public sealed class CommandTask
	{
		internal static class HttpHeaderHandle
		{
			private static MethodInfo addHeaderMethod;

			private static readonly ICollection<PlatformID> monoPlatforms = new List<PlatformID>
			{
				PlatformID.MacOSX,
				PlatformID.Unix
			};

			private static bool? isMonoPlatform;

			internal static void AddHeader(WebHeaderCollection webHeaderCollection, string key, string value)
			{
				if (!isMonoPlatform.HasValue)
				{
					isMonoPlatform = monoPlatforms.Contains(Environment.OSVersion.Platform);
				}
				_ = false == isMonoPlatform;
				if (addHeaderMethod == null)
				{
					string text = "AddWithoutValidate";
					QLog.Debug("CommandTask", text.ToString());
					MethodInfo method = typeof(WebHeaderCollection).GetMethod(text, BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[2]
					{
						typeof(string),
						typeof(string)
					}, null);
					if (method == null)
					{
						text = "AddInternal";
						QLog.Debug("CommandTask", text.ToString());
						method = typeof(WebHeaderCollection).GetMethod(text, BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[2]
						{
							typeof(string),
							typeof(string)
						}, null);
					}
					addHeaderMethod = method;
				}
				addHeaderMethod.Invoke(webHeaderCollection, new object[2] { key, value });
			}
		}

		internal class RequestState
		{
			public HttpWebRequest httpWebRequest;

			public HttpWebResponse httpWebResponse;

			public Response response;

			public Request request;

			public int retryIndex;

			public RequestState()
			{
				httpWebRequest = null;
				httpWebResponse = null;
				response = null;
				request = null;
			}

			public void Clear()
			{
				if (httpWebRequest != null)
				{
					httpWebRequest.Abort();
				}
				if (httpWebResponse != null)
				{
					httpWebResponse.Close();
				}
				QLog.Debug("CommandTask", "Close");
			}
		}

		public const string TAG = "CommandTask";

		public static int MaxRetries = 3;

		public static HttpClientConfig config;

		public static void Init(HttpClientConfig config)
		{
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.DefaultConnectionLimit = config.ConnectionLimit;
			MaxRetries = config.MaxRetry;
			CommandTask.config = config;
		}

		public static void Excute(Request request, Response response, HttpClientConfig config)
		{
			HttpWebRequest httpWebRequest = null;
			HttpWebResponse httpWebResponse = null;
			try
			{
				httpWebRequest = WebRequest.Create(request.RequestUrlString) as HttpWebRequest;
				httpWebRequest.AllowWriteStreamBuffering = false;
				request.BindHttpWebRequest(httpWebRequest);
				HandleHttpWebRequest(httpWebRequest, request, config);
				httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse;
				request.onNotifyGetResponse();
				HandleHttpWebResponse(httpWebResponse, response);
			}
			catch (WebException ex)
			{
				if (ex.Response != null && ex.Response is HttpWebResponse)
				{
					request.onNotifyGetResponse();
					httpWebResponse = (HttpWebResponse)ex.Response;
					HandleHttpWebResponse(httpWebResponse, response);
					return;
				}
				throw;
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				if (httpWebResponse != null)
				{
					PrintResponseInfo(httpWebResponse);
					httpWebResponse.Close();
				}
				httpWebRequest?.Abort();
				QLog.Debug("CommandTask", "close");
			}
		}

		private static void HandleHttpWebRequest(HttpWebRequest httpWebRequest, Request request, HttpClientConfig config)
		{
			HandleHttpWebRequestHeaders(request, httpWebRequest, config);
			if (request.Body != null)
			{
				httpWebRequest.ContentLength = request.Body.ContentLength;
				request.Body.OnWrite(httpWebRequest.GetRequestStream());
			}
			PrintReqeustInfo(httpWebRequest);
		}

		private static void HandleHttpWebResponse(HttpWebResponse httpWebResponse, Response response)
		{
			HandleHttpWebResponseHeaders(response, httpWebResponse);
			string responseHeader = httpWebResponse.GetResponseHeader("x-cos-request-id");
			if (responseHeader == string.Empty)
			{
				responseHeader = httpWebResponse.GetResponseHeader("x-ci-request-id");
				if (responseHeader == string.Empty)
				{
					throw new CosServerException((int)httpWebResponse.StatusCode, "request has error")
					{
						requestId = responseHeader
					};
				}
			}
			try
			{
				if (response.Code != 404)
				{
					response.Body.HandleResponseBody(httpWebResponse.GetResponseStream());
				}
			}
			catch (Exception ex)
			{
				throw new CosServerException((int)httpWebResponse.StatusCode, ex.Message)
				{
					requestId = responseHeader
				};
			}
			response.OnFinish(response.Code >= 200 && response.Code < 300, null);
		}

		public static void Schedue(Request request, Response response, HttpClientConfig config, int retryIndex = 0)
		{
			HttpWebRequest httpWebRequest = null;
			RequestState requestState = new RequestState();
			try
			{
				requestState.request = request;
				requestState.response = response;
				httpWebRequest = WebRequest.Create(request.RequestUrlString) as HttpWebRequest;
				httpWebRequest.AllowWriteStreamBuffering = false;
				request.BindHttpWebRequest(httpWebRequest);
				HandleHttpWebRequestHeaders(request, httpWebRequest, config);
				requestState.httpWebRequest = httpWebRequest;
				requestState.retryIndex = retryIndex;
				if (request.Body != null)
				{
					httpWebRequest.ContentLength = request.Body.ContentLength;
					httpWebRequest.BeginGetRequestStream(AsyncRequestCallback, requestState);
				}
				else
				{
					httpWebRequest.BeginGetResponse(AsyncResponseCallback, requestState);
				}
				PrintReqeustInfo(httpWebRequest);
			}
			catch (WebException ex)
			{
				response.OnFinish(isSuccess: false, ex);
				requestState.Clear();
				QLog.Debug("CommandTask", ex.Message, ex);
			}
			catch (Exception ex2)
			{
				response.OnFinish(isSuccess: false, ex2);
				requestState.Clear();
				QLog.Error("CommandTask", ex2.Message, ex2);
			}
		}

		public static void AsyncRequestCallback(IAsyncResult ar)
		{
			RequestState requestState = ar.AsyncState as RequestState;
			Stream stream = null;
			try
			{
				HttpWebRequest httpWebRequest = requestState.httpWebRequest;
				stream = httpWebRequest.EndGetRequestStream(ar);
				requestState.request.Body.StartHandleRequestBody(stream, (Exception exception) =>
				{
					if (exception != null)
					{
						if (requestState.retryIndex < MaxRetries)
						{
							QLog.Error("CommandTask", exception.Message, exception);
							Schedue(requestState.request, requestState.response, config, requestState.retryIndex + 1);
						}
						else
						{
							requestState.response.OnFinish(isSuccess: false, exception);
							requestState.Clear();
							QLog.Error("CommandTask", exception.Message, exception);
						}
					}
					else
					{
						httpWebRequest.BeginGetResponse(AsyncResponseCallback, requestState);
					}
				});
			}
			catch (Exception ex)
			{
				if (requestState.retryIndex < MaxRetries)
				{
					QLog.Error("CommandTask", ex.Message, ex);
					Schedue(requestState.request, requestState.response, config, requestState.retryIndex + 1);
				}
				else
				{
					requestState.response.OnFinish(isSuccess: false, ex);
					requestState.Clear();
					QLog.Error("CommandTask", ex.Message, ex);
				}
			}
		}

		public static void AsyncResponseCallback(IAsyncResult ar)
		{
			RequestState requestState = ar.AsyncState as RequestState;
			HttpWebResponse httpWebResponse = null;
			try
			{
				HttpWebRequest httpWebRequest = requestState.httpWebRequest;
				httpWebResponse = (HttpWebResponse)httpWebRequest.EndGetResponse(ar);
				requestState.request.onNotifyGetResponse();
				requestState.httpWebResponse = httpWebResponse;
				HandleHttpWebResponseHeaders(requestState.response, httpWebResponse);
				Stream responseStream = httpWebResponse.GetResponseStream();
				requestState.response.Body.StartHandleResponseBody(responseStream, (bool isSuccess, Exception ex3) =>
				{
					PrintResponseInfo(httpWebResponse);
					requestState.response.OnFinish(isSuccess, ex3);
					requestState.Clear();
				});
			}
			catch (WebException ex)
			{
				if (requestState.retryIndex < MaxRetries)
				{
					Schedue(requestState.request, requestState.response, config, requestState.retryIndex + 1);
				}
				else if (ex.Response != null && ex.Response is HttpWebResponse)
				{
					requestState.request.onNotifyGetResponse();
					httpWebResponse = (HttpWebResponse)ex.Response;
					requestState.httpWebResponse = httpWebResponse;
					HandleHttpWebResponseHeaders(requestState.response, httpWebResponse);
					Stream responseStream2 = httpWebResponse.GetResponseStream();
					requestState.response.Body.StartHandleResponseBody(responseStream2, (bool isSuccess, Exception ex3) =>
					{
						PrintResponseInfo(httpWebResponse);
						requestState.response.OnFinish(isSuccess, ex3);
						requestState.Clear();
					});
				}
				else
				{
					requestState.response.OnFinish(isSuccess: false, ex);
					requestState.Clear();
					QLog.Error("CommandTask", ex.Message, ex);
				}
			}
			catch (Exception ex2)
			{
				if (requestState.retryIndex < MaxRetries)
				{
					Schedue(requestState.request, requestState.response, config, requestState.retryIndex + 1);
					return;
				}
				requestState.response.OnFinish(isSuccess: false, ex2);
				requestState.Clear();
				QLog.Error("CommandTask", ex2.Message, ex2);
			}
		}

		private static void HandleHttpWebRequestHeaders(Request request, HttpWebRequest httpWebRequest, HttpClientConfig config)
		{
			httpWebRequest.Timeout = config.ConnectionTimeoutMs;
			httpWebRequest.ReadWriteTimeout = config.ReadWriteTimeoutMs;
			httpWebRequest.Method = request.Method.ToUpperInvariant();
			httpWebRequest.UserAgent = request.UserAgent;
			httpWebRequest.AllowAutoRedirect = config.AllowAutoRedirect;
			httpWebRequest.KeepAlive = config.KeepAlive;
			foreach (KeyValuePair<string, string> header in request.Headers)
			{
				HttpHeaderHandle.AddHeader(httpWebRequest.Headers, header.Key, header.Value);
			}
			SetRequestProxy(httpWebRequest, config);
			if (request.IsHttps)
			{
				ServicePointManager.ServerCertificateValidationCallback = CheckValidationCertificate;
			}
			httpWebRequest.ContentLength = 0L;
		}

		private static void HandleHttpWebResponseHeaders(Response response, HttpWebResponse httpWebResponse)
		{
			response.Code = (int)httpWebResponse.StatusCode;
			response.Message = httpWebResponse.StatusDescription;
			WebHeaderCollection headers = httpWebResponse.Headers;
			bool flag = false;
			if (headers != null)
			{
				Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>(headers.Count);
				for (int i = 0; i < headers.Count; i++)
				{
					List<string> list = null;
					string key = headers.GetKey(i);
					if (headers.GetValues(i) != null)
					{
						list = new List<string>();
						string[] values = headers.GetValues(i);
						foreach (string item in values)
						{
							list.Add(item);
						}
					}
					dictionary.Add(key, list);
					if ("Transfer-Encoding".EndsWith(key, StringComparison.OrdinalIgnoreCase) && list.Contains("chunked"))
					{
						flag = true;
					}
				}
				response.Headers = dictionary;
			}
			if (!flag)
			{
				response.ContentLength = httpWebResponse.ContentLength;
			}
			response.ContentType = httpWebResponse.ContentType;
			if (response.Body != null)
			{
				if (!flag)
				{
					response.Body.ContentLength = httpWebResponse.ContentLength;
				}
				response.Body.ContentType = httpWebResponse.ContentType;
			}
			response.HandleResponseHeader();
		}

		private static void SetRequestProxy(HttpWebRequest httpWebRequest, HttpClientConfig config)
		{
			httpWebRequest.Proxy = null;
			if (!string.IsNullOrEmpty(config.ProxyHost))
			{
				if (config.ProxyPort < 0)
				{
					httpWebRequest.Proxy = new WebProxy(config.ProxyHost);
				}
				else
				{
					httpWebRequest.Proxy = new WebProxy(config.ProxyHost, config.ProxyPort);
				}
				if (!string.IsNullOrEmpty(config.ProxyUserName))
				{
					httpWebRequest.Proxy.Credentials = (string.IsNullOrEmpty(config.ProxyDomain) ? new NetworkCredential(config.ProxyUserName, config.ProxyUserPassword ?? string.Empty) : new NetworkCredential(config.ProxyUserName, config.ProxyUserPassword ?? string.Empty, config.ProxyDomain));
				}
				httpWebRequest.PreAuthenticate = true;
			}
		}

		private static bool CheckValidationCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors)
		{
			return true;
		}

		private static void PrintReqeustInfo(HttpWebRequest httpWebRequest)
		{
			StringBuilder stringBuilder = new StringBuilder("--->");
			stringBuilder.Append(httpWebRequest.Method).Append(' ').Append(httpWebRequest.Address.AbsoluteUri)
				.Append('\n');
			int count = httpWebRequest.Headers.Count;
			for (int i = 0; i < count; i++)
			{
				stringBuilder.Append(httpWebRequest.Headers.GetKey(i)).Append(":").Append(httpWebRequest.Headers.GetValues(i)[0])
					.Append('\n');
			}
			stringBuilder.Append("allow auto redirect: " + httpWebRequest.AllowAutoRedirect).Append('\n');
			stringBuilder.Append("connect timeout: " + httpWebRequest.Timeout).Append('\n');
			stringBuilder.Append("read write timeout: " + httpWebRequest.ReadWriteTimeout).Append('\n');
			stringBuilder.Append("AllowWriteStreamBuffering: " + httpWebRequest.AllowWriteStreamBuffering).Append('\n');
			stringBuilder.Append("<---");
			QLog.Debug("CommandTask", stringBuilder.ToString());
		}

		private static void PrintResponseInfo(HttpWebResponse httpWebResponse)
		{
			StringBuilder stringBuilder = new StringBuilder("<---");
			stringBuilder.Append(httpWebResponse.Method).Append(' ').Append(httpWebResponse.ResponseUri.AbsoluteUri)
				.Append('\n');
			stringBuilder.Append((int)httpWebResponse.StatusCode).Append(' ').Append(httpWebResponse.StatusDescription)
				.Append('\n');
			int count = httpWebResponse.Headers.Count;
			for (int i = 0; i < count; i++)
			{
				stringBuilder.Append(httpWebResponse.Headers.GetKey(i)).Append(":").Append(httpWebResponse.Headers.GetValues(i)[0])
					.Append('\n');
			}
			stringBuilder.Append("<---");
			QLog.Debug("CommandTask", stringBuilder.ToString());
		}
	}
}
