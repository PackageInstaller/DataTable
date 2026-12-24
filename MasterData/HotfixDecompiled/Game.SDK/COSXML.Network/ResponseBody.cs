namespace COSXML.Network
{
	public sealed class ResponseBody
	{
		private const int SEGMENT_SIZE = 4096;

		private long contentLength = -1L;

		private string contentType;

		private OnProgressCallback progressCallback;

		private OnParseStream parseStream;

		private string filePath;

		private long fileOffset;

		private FileStream fileStream;

		private bool isDownload;

		private MemoryStream memoryStream;

		public long ContentLength
		{
			get
			{
				return contentLength;
			}
			set
			{
				contentLength = value;
			}
		}

		public string ContentType
		{
			get
			{
				return contentType;
			}
			set
			{
				contentType = value;
			}
		}

		public OnProgressCallback ProgressCallback
		{
			get
			{
				return progressCallback;
			}
			set
			{
				progressCallback = value;
			}
		}

		public OnParseStream ParseStream
		{
			get
			{
				return parseStream;
			}
			set
			{
				parseStream = value;
			}
		}

		public string rawContentBodyString { get; private set; }

		public ResponseBody()
		{
		}

		public ResponseBody(string filePath, long fileOffset)
		{
			this.filePath = filePath;
			this.fileOffset = fileOffset;
			isDownload = true;
		}

		public void HandleResponseBody(Stream inputStream)
		{
			try
			{
				if (isDownload)
				{
					if (File.Exists(filePath) && new FileInfo(filePath).Length > fileOffset)
					{
						fileStream = new FileStream(filePath, FileMode.Truncate, FileAccess.Write);
					}
					else
					{
						fileStream = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write);
					}
					fileStream.Seek(fileOffset, SeekOrigin.Begin);
					byte[] array = new byte[4096];
					int num = 0;
					long num2 = num;
					while ((num = inputStream.Read(array, 0, array.Length)) != 0)
					{
						fileStream.Write(array, 0, num);
						if (progressCallback != null)
						{
							num2 += num;
							progressCallback(num2, contentLength);
						}
					}
					fileStream.Flush();
					return;
				}
				if ("application/xml".Equals(contentType, StringComparison.OrdinalIgnoreCase) && contentLength > 0 && contentLength < 10000)
				{
					memoryStream = new MemoryStream((int)contentLength);
					byte[] array2 = new byte[10000];
					int count;
					while ((count = inputStream.Read(array2, 0, array2.Length)) != 0)
					{
						memoryStream.Write(array2, 0, count);
					}
					rawContentBodyString = Encoding.UTF8.GetString(memoryStream.ToArray());
					memoryStream.Seek(0L, SeekOrigin.Begin);
					inputStream = memoryStream;
				}
				if (parseStream != null)
				{
					parseStream(inputStream, contentType, contentLength);
				}
			}
			catch (Exception ex)
			{
				QLog.Error("ResponseBody", ex.Message, ex);
				throw;
			}
			finally
			{
				if (inputStream != null)
				{
					inputStream.Close();
					inputStream.Dispose();
				}
				if (fileStream != null)
				{
					fileStream.Close();
					fileStream.Dispose();
				}
			}
		}

		public void StartHandleResponseBody(Stream inputStream, EndResponseBody endResponseBody)
		{
			ResponseBodyState responseBodyState = new ResponseBodyState();
			responseBodyState.inputStream = inputStream;
			responseBodyState.endResponseBody = endResponseBody;
			responseBodyState.completed = 0L;
			try
			{
				int num = (int)((contentLength > 4096 || contentLength <= 0) ? 4096 : contentLength);
				byte[] buffer = (responseBodyState.buffer = new byte[num]);
				if (isDownload)
				{
					if (File.Exists(filePath) && new FileInfo(filePath).Length > fileOffset)
					{
						fileStream = new FileStream(filePath, FileMode.Truncate, FileAccess.Write);
					}
					else
					{
						fileStream = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write);
					}
					fileStream.Seek(fileOffset, SeekOrigin.Begin);
					responseBodyState.inputStream.BeginRead(responseBodyState.buffer, 0, responseBodyState.buffer.Length, AsyncStreamCallback, responseBodyState);
				}
				else
				{
					memoryStream = new MemoryStream(num);
					responseBodyState.buffer = buffer;
					responseBodyState.inputStream.BeginRead(responseBodyState.buffer, 0, responseBodyState.buffer.Length, AsyncStreamCallback, responseBodyState);
				}
			}
			catch (Exception ex)
			{
				if (fileStream != null)
				{
					fileStream.Close();
					fileStream.Dispose();
				}
				if (memoryStream != null)
				{
					memoryStream.Close();
					memoryStream.Dispose();
				}
				responseBodyState.endResponseBody(isSuccess: false, ex);
				responseBodyState.Clear();
				QLog.Error("ResponseBody", ex.Message, ex);
			}
		}

		private void AsyncStreamCallback(IAsyncResult ar)
		{
			ResponseBodyState responseBodyState = ar.AsyncState as ResponseBodyState;
			Stream inputStream = responseBodyState.inputStream;
			try
			{
				int num = inputStream.EndRead(ar);
				responseBodyState.completed += num;
				if (num > 0)
				{
					if (isDownload)
					{
						fileStream.Write(responseBodyState.buffer, 0, num);
						if (progressCallback != null)
						{
							progressCallback(responseBodyState.completed, contentLength);
						}
					}
					else
					{
						memoryStream.Write(responseBodyState.buffer, 0, num);
					}
					inputStream.BeginRead(responseBodyState.buffer, 0, responseBodyState.buffer.Length, AsyncStreamCallback, responseBodyState);
				}
				else
				{
					if (num != 0)
					{
						return;
					}
					if (isDownload)
					{
						fileStream.Flush();
					}
					else
					{
						if ("application/xml".Equals(contentType, StringComparison.OrdinalIgnoreCase) && memoryStream.Length > 0 && memoryStream.Length < 10000)
						{
							memoryStream.Seek(0L, SeekOrigin.Begin);
							rawContentBodyString = Encoding.UTF8.GetString(memoryStream.ToArray());
						}
						memoryStream.Seek(0L, SeekOrigin.Begin);
						parseStream(memoryStream, contentType, responseBodyState.completed);
					}
					if (fileStream != null)
					{
						fileStream.Close();
						fileStream.Dispose();
					}
					if (memoryStream != null)
					{
						memoryStream.Close();
						memoryStream.Dispose();
					}
					responseBodyState.endResponseBody(isSuccess: true, null);
					responseBodyState.Clear();
				}
			}
			catch (Exception ex)
			{
				if (fileStream != null)
				{
					fileStream.Close();
					fileStream.Dispose();
				}
				if (memoryStream != null)
				{
					memoryStream.Close();
					memoryStream.Dispose();
				}
				responseBodyState.endResponseBody(isSuccess: false, ex);
				responseBodyState.Clear();
				QLog.Error("ResponseBody", ex.Message, ex);
			}
		}
	}
}
