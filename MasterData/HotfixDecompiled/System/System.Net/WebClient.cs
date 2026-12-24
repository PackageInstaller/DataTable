namespace System.Net
{
	public class WebClient : Component
	{
		private sealed class ProgressData
		{
			internal long BytesSent;

			internal long TotalBytesToSend;

			internal long BytesReceived;

			internal long TotalBytesToReceive;

			internal bool HasUploadPhase;

			internal void Reset()
			{
				BytesSent = 0L;
				TotalBytesToSend = -1L;
				BytesReceived = 0L;
				TotalBytesToReceive = -1L;
				HasUploadPhase = false;
			}
		}

		private Uri _baseAddress;

		private ICredentials _credentials;

		private WebHeaderCollection _headers;

		private NameValueCollection _requestParameters;

		private WebResponse _webResponse;

		private WebRequest _webRequest;

		private Encoding _encoding = Encoding.Default;

		private string _method;

		private long _contentLength = -1L;

		private bool _canceled;

		private ProgressData _progress;

		private IWebProxy _proxy;

		private bool _proxySet;

		private int _callNesting;

		private static readonly char[] s_parseContentTypeSeparators = new char[3] { ';', '=', ' ' };

		private static readonly Encoding[] s_knownEncodings = new Encoding[4]
		{
			Encoding.UTF8,
			Encoding.UTF32,
			Encoding.Unicode,
			Encoding.BigEndianUnicode
		};

		public Encoding Encoding => _encoding;

		public ICredentials Credentials => _credentials;

		public WebHeaderCollection Headers => _headers ?? (_headers = new WebHeaderCollection());

		public RequestCachePolicy CachePolicy { get; }

		public WebClient()
		{
			if (GetType() == typeof(WebClient))
			{
				GC.SuppressFinalize(this);
			}
		}

		private void StartOperation()
		{
			if (Interlocked.Increment(ref _callNesting) > 1)
			{
				EndOperation();
				throw new NotSupportedException("WebClient does not support concurrent I/O operations.");
			}
			_contentLength = -1L;
			_webResponse = null;
			_webRequest = null;
			_method = null;
			_canceled = false;
			_progress?.Reset();
		}

		private void EndOperation()
		{
			Interlocked.Decrement(ref _callNesting);
		}

		protected virtual WebRequest GetWebRequest(Uri address)
		{
			WebRequest webRequest = WebRequest.Create(address);
			CopyHeadersTo(webRequest);
			if (Credentials != null)
			{
				webRequest.Credentials = Credentials;
			}
			if (_method != null)
			{
				webRequest.Method = _method;
			}
			if (_contentLength != -1)
			{
				webRequest.ContentLength = _contentLength;
			}
			if (_proxySet)
			{
				webRequest.Proxy = _proxy;
			}
			if (CachePolicy != null)
			{
				webRequest.CachePolicy = CachePolicy;
			}
			return webRequest;
		}

		protected virtual WebResponse GetWebResponse(WebRequest request)
		{
			return _webResponse = request.GetResponse();
		}

		private byte[] UploadDataInternal(Uri address, string method, byte[] data, out WebRequest request)
		{
			request = null;
			try
			{
				_method = method;
				_contentLength = data.Length;
				request = (_webRequest = GetWebRequest(GetUri(address)));
				return UploadBits(request, null, data, 0, null, null);
			}
			catch (Exception ex) when (!(ex is OutOfMemoryException))
			{
				AbortRequest(request);
				if (ex is WebException || ex is SecurityException)
				{
					throw;
				}
				throw new WebException("An exception occurred during a WebClient request.", ex);
			}
		}

		public string UploadString(string address, string data)
		{
			return UploadString(GetUri(address), null, data);
		}

		public string UploadString(Uri address, string method, string data)
		{
			ThrowIfNull(address, "address");
			ThrowIfNull(data, "data");
			if (method == null)
			{
				method = MapToDefaultMethod(address);
			}
			StartOperation();
			try
			{
				byte[] bytes = Encoding.GetBytes(data);
				byte[] data2 = UploadDataInternal(address, method, bytes, out var request);
				return GetStringUsingEncoding(request, data2);
			}
			finally
			{
				EndOperation();
			}
		}

		private static void AbortRequest(WebRequest request)
		{
			try
			{
				request?.Abort();
			}
			catch (Exception ex) when (!(ex is OutOfMemoryException))
			{
			}
		}

		private void CopyHeadersTo(WebRequest request)
		{
			if (_headers != null && request is HttpWebRequest httpWebRequest)
			{
				string text = _headers["Accept"];
				string text2 = _headers["Connection"];
				string text3 = _headers["Content-Type"];
				string text4 = _headers["Expect"];
				string text5 = _headers["Referer"];
				string text6 = _headers["User-Agent"];
				string text7 = _headers["Host"];
				_headers.Remove("Accept");
				_headers.Remove("Connection");
				_headers.Remove("Content-Type");
				_headers.Remove("Expect");
				_headers.Remove("Referer");
				_headers.Remove("User-Agent");
				_headers.Remove("Host");
				request.Headers = _headers;
				if (!string.IsNullOrEmpty(text))
				{
					httpWebRequest.Accept = text;
				}
				if (!string.IsNullOrEmpty(text2))
				{
					httpWebRequest.Connection = text2;
				}
				if (!string.IsNullOrEmpty(text3))
				{
					httpWebRequest.ContentType = text3;
				}
				if (!string.IsNullOrEmpty(text4))
				{
					httpWebRequest.Expect = text4;
				}
				if (!string.IsNullOrEmpty(text5))
				{
					httpWebRequest.Referer = text5;
				}
				if (!string.IsNullOrEmpty(text6))
				{
					httpWebRequest.UserAgent = text6;
				}
				if (!string.IsNullOrEmpty(text7))
				{
					httpWebRequest.Host = text7;
				}
			}
		}

		private Uri GetUri(string address)
		{
			ThrowIfNull(address, "address");
			Uri result;
			if (_baseAddress != null)
			{
				if (!Uri.TryCreate(_baseAddress, address, out result))
				{
					return new Uri(Path.GetFullPath(address));
				}
			}
			else if (!Uri.TryCreate(address, UriKind.Absolute, out result))
			{
				return new Uri(Path.GetFullPath(address));
			}
			return GetUri(result);
		}

		private Uri GetUri(Uri address)
		{
			ThrowIfNull(address, "address");
			Uri result = address;
			if (!address.IsAbsoluteUri && _baseAddress != null && !Uri.TryCreate(_baseAddress, address, out result))
			{
				return address;
			}
			if (string.IsNullOrEmpty(result.Query) && _requestParameters != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				string value = string.Empty;
				for (int i = 0; i < _requestParameters.Count; i++)
				{
					stringBuilder.Append(value).Append(_requestParameters.AllKeys[i]).Append('=')
						.Append(_requestParameters[i]);
					value = "&";
				}
				result = new UriBuilder(result)
				{
					Query = stringBuilder.ToString()
				}.Uri;
			}
			return result;
		}

		private byte[] DownloadBits(WebRequest request, Stream writeStream)
		{
			try
			{
				WebResponse webResponse = (_webResponse = GetWebResponse(request));
				long contentLength = webResponse.ContentLength;
				byte[] array = new byte[(contentLength == -1 || contentLength > 65536) ? 65536 : contentLength];
				if (writeStream is ChunkedMemoryStream)
				{
					if (contentLength > int.MaxValue)
					{
						throw new WebException("The message length limit was exceeded", WebExceptionStatus.MessageLengthLimitExceeded);
					}
					writeStream.SetLength(array.Length);
				}
				using (Stream stream = webResponse.GetResponseStream())
				{
					if (stream != null)
					{
						int count;
						while ((count = stream.Read(array, 0, array.Length)) != 0)
						{
							writeStream.Write(array, 0, count);
						}
					}
				}
				return (writeStream as ChunkedMemoryStream)?.ToArray();
			}
			catch (Exception ex) when (!(ex is OutOfMemoryException))
			{
				writeStream?.Close();
				AbortRequest(request);
				if (ex is WebException || ex is SecurityException)
				{
					throw;
				}
				throw new WebException("An exception occurred during a WebClient request.", ex);
			}
		}

		private byte[] UploadBits(WebRequest request, Stream readStream, byte[] buffer, int chunkSize, byte[] header, byte[] footer)
		{
			try
			{
				if (request.RequestUri.Scheme == Uri.UriSchemeFile)
				{
					header = (footer = null);
				}
				using (Stream stream = request.GetRequestStream())
				{
					if (header != null)
					{
						stream.Write(header, 0, header.Length);
					}
					if (readStream != null)
					{
						using (readStream)
						{
							while (true)
							{
								int num = readStream.Read(buffer, 0, buffer.Length);
								if (num > 0)
								{
									stream.Write(buffer, 0, num);
									continue;
								}
								break;
							}
						}
					}
					else
					{
						int num2;
						for (int i = 0; i < buffer.Length; i += num2)
						{
							num2 = buffer.Length - i;
							if (chunkSize != 0 && num2 > chunkSize)
							{
								num2 = chunkSize;
							}
							stream.Write(buffer, i, num2);
						}
					}
					if (footer != null)
					{
						stream.Write(footer, 0, footer.Length);
					}
				}
				return DownloadBits(request, new ChunkedMemoryStream());
			}
			catch (Exception ex) when (!(ex is OutOfMemoryException))
			{
				AbortRequest(request);
				if (ex is WebException || ex is SecurityException)
				{
					throw;
				}
				throw new WebException("An exception occurred during a WebClient request.", ex);
			}
		}

		private static bool ByteArrayHasPrefix(byte[] prefix, byte[] byteArray)
		{
			if (prefix == null || byteArray == null || prefix.Length > byteArray.Length)
			{
				return false;
			}
			for (int i = 0; i < prefix.Length; i++)
			{
				if (prefix[i] != byteArray[i])
				{
					return false;
				}
			}
			return true;
		}

		private string GetStringUsingEncoding(WebRequest request, byte[] data)
		{
			Encoding encoding = null;
			int num = -1;
			string text;
			try
			{
				text = request.ContentType;
			}
			catch (Exception ex) when (ex is NotImplementedException || ex is NotSupportedException)
			{
				text = null;
			}
			if (text != null)
			{
				text = text.ToLower(CultureInfo.InvariantCulture);
				string[] array = text.Split(s_parseContentTypeSeparators);
				bool flag = false;
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					if (text2 == "charset")
					{
						flag = true;
					}
					else if (flag)
					{
						try
						{
							encoding = Encoding.GetEncoding(text2);
						}
						catch (ArgumentException)
						{
							break;
						}
					}
				}
			}
			if (encoding == null)
			{
				Encoding[] array3 = s_knownEncodings;
				for (int j = 0; j < array3.Length; j++)
				{
					byte[] preamble = array3[j].GetPreamble();
					if (ByteArrayHasPrefix(preamble, data))
					{
						encoding = array3[j];
						num = preamble.Length;
						break;
					}
				}
			}
			if (encoding == null)
			{
				encoding = Encoding;
			}
			if (num == -1)
			{
				byte[] preamble2 = encoding.GetPreamble();
				num = (ByteArrayHasPrefix(preamble2, data) ? preamble2.Length : 0);
			}
			return encoding.GetString(data, num, data.Length - num);
		}

		private string MapToDefaultMethod(Uri address)
		{
			if (!string.Equals(((!address.IsAbsoluteUri && _baseAddress != null) ? new Uri(_baseAddress, address) : address).Scheme, Uri.UriSchemeFtp, StringComparison.Ordinal))
			{
				return "POST";
			}
			return "STOR";
		}

		private static void ThrowIfNull(object argument, string parameterName)
		{
			if (argument == null)
			{
				throw new ArgumentNullException(parameterName);
			}
		}
	}
}
