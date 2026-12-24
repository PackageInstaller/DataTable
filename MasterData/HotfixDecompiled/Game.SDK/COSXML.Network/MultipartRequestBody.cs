namespace COSXML.Network
{
	public class MultipartRequestBody : RequestBody
	{
		private readonly string DASHDASH = "--";

		public static string BOUNDARY = "314159265358979323------------";

		private readonly string CRLF = "\r\n";

		private readonly string CONTENT_DISPOSITION = "Content-Disposition: form-data; ";

		private Dictionary<string, string> parameters;

		private string name;

		private string fileName;

		private byte[] data;

		private string srcPath;

		private long fileOffset;

		private Stream fileStream;

		private long realContentLength;

		private RequestBodyState requestBodyState;

		public override long ContentLength
		{
			get
			{
				ComputerContentLength();
				return base.ContentLength;
			}
		}

		public MultipartRequestBody()
		{
			contentType = "multipart/form-data; boundary=" + BOUNDARY;
			parameters = new Dictionary<string, string>();
			contentLength = -1L;
		}

		public void AddParamters(Dictionary<string, string> parameters)
		{
			if (parameters == null)
			{
				return;
			}
			foreach (KeyValuePair<string, string> parameter in parameters)
			{
				this.parameters.Add(parameter.Key, parameter.Value);
			}
		}

		public void AddParameter(string key, string value)
		{
			if (key != null)
			{
				parameters.Add(key, value);
			}
		}

		public void AddData(byte[] data, string name, string fileName)
		{
			this.data = data;
			this.name = name;
			this.fileName = fileName;
			realContentLength = data.Length;
		}

		public void AddData(string srcPath, long fileOffset, long sendContentSize, string name, string fileName)
		{
			this.srcPath = srcPath;
			this.fileOffset = fileOffset;
			this.name = name;
			this.fileName = fileName;
			realContentLength = sendContentSize;
		}

		private void ComputerContentLength()
		{
			if (contentLength != -1)
			{
				return;
			}
			contentLength = 0L;
			if (parameters != null && parameters.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (KeyValuePair<string, string> parameter in parameters)
				{
					stringBuilder.Append(DASHDASH).Append(BOUNDARY).Append(CRLF);
					stringBuilder.Append(CONTENT_DISPOSITION).Append("name=\"").Append(parameter.Key)
						.Append("\"")
						.Append(CRLF);
					stringBuilder.Append(CRLF);
					stringBuilder.Append(parameter.Value).Append(CRLF);
				}
				string s = stringBuilder.ToString();
				byte[] bytes = Encoding.UTF8.GetBytes(s);
				contentLength += bytes.Length;
			}
			if (name != null)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append(DASHDASH).Append(BOUNDARY).Append(CRLF);
				stringBuilder2.Append(CONTENT_DISPOSITION).Append("name=\"").Append(name)
					.Append("\"");
				if (!string.IsNullOrEmpty(fileName))
				{
					stringBuilder2.Append("; filename=").Append("\"").Append(fileName)
						.Append("\"");
				}
				stringBuilder2.Append(CRLF);
				stringBuilder2.Append("Content-Type: ").Append("application/octet-stream").Append(CRLF);
				stringBuilder2.Append(CRLF);
				string s2 = stringBuilder2.ToString();
				byte[] bytes2 = Encoding.UTF8.GetBytes(s2);
				contentLength += bytes2.Length;
			}
			contentLength += realContentLength;
			string s3 = CRLF + DASHDASH + BOUNDARY + DASHDASH + CRLF;
			byte[] bytes3 = Encoding.UTF8.GetBytes(s3);
			contentLength += bytes3.Length;
		}

		private void WriteParameters(Stream outputStream)
		{
			if (parameters == null || parameters.Count <= 0)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<string, string> parameter in parameters)
			{
				stringBuilder.Append(DASHDASH).Append(BOUNDARY).Append(CRLF);
				stringBuilder.Append(CONTENT_DISPOSITION).Append("name=\"").Append(parameter.Key)
					.Append("\"")
					.Append(CRLF);
				stringBuilder.Append(CRLF);
				stringBuilder.Append(parameter.Value).Append(CRLF);
			}
			string s = stringBuilder.ToString();
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			outputStream.Write(bytes, 0, bytes.Length);
		}

		private void WriteFileParameters(Stream outputStream)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(DASHDASH).Append(BOUNDARY).Append(CRLF);
			stringBuilder.Append(CONTENT_DISPOSITION).Append("name=\"").Append(name)
				.Append("\"");
			if (!string.IsNullOrEmpty(fileName))
			{
				stringBuilder.Append("; filename=").Append("\"").Append(fileName)
					.Append("\"");
			}
			stringBuilder.Append(CRLF);
			stringBuilder.Append("Content-Type: ").Append("application/octet-stream").Append(CRLF);
			stringBuilder.Append(CRLF);
			string s = stringBuilder.ToString();
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			outputStream.Write(bytes, 0, bytes.Length);
		}

		private void WriteEndLine(Stream outputStream)
		{
			string s = CRLF + DASHDASH + BOUNDARY + DASHDASH + CRLF;
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			outputStream.Write(bytes, 0, bytes.Length);
		}

		public override void OnWrite(Stream outputStream)
		{
			StartHandleRequestBody(outputStream, null);
		}

		public override void StartHandleRequestBody(Stream outputStream, EndRequestBody endRequestBody = null)
		{
			WriteParameters(outputStream);
			WriteFileParameters(outputStream);
			outputStream.Flush();
			try
			{
				if (data != null)
				{
					int num = 0;
					while (num + 65536 < realContentLength)
					{
						outputStream.Write(data, num, 65536);
						outputStream.Flush();
						num += 65536;
						if (progressCallback != null)
						{
							UpdateProgress(num, realContentLength);
						}
					}
					if (num < realContentLength)
					{
						outputStream.Write(data, num, (int)(realContentLength - num));
						if (progressCallback != null)
						{
							UpdateProgress(realContentLength, realContentLength);
						}
					}
					WriteEndLine(outputStream);
					outputStream.Flush();
				}
				else if (srcPath != null)
				{
					byte[] array = new byte[65536];
					int num2 = 0;
					long num3 = num2;
					fileStream = new FileStream(srcPath, FileMode.Open, FileAccess.Read);
					fileStream.Seek(fileOffset, SeekOrigin.Begin);
					long num4 = realContentLength - num3;
					if (num4 > 0)
					{
						while ((num2 = fileStream.Read(array, 0, (int)((array.Length > num4) ? num4 : array.Length))) != 0)
						{
							outputStream.Write(array, 0, num2);
							outputStream.Flush();
							num3 += num2;
							if (progressCallback != null)
							{
								UpdateProgress(num3, realContentLength);
							}
							num4 = realContentLength - num3;
							if (num4 == 0L)
							{
								break;
							}
						}
					}
					else if (progressCallback != null)
					{
						num3 += num2;
						UpdateProgress(num3, realContentLength);
					}
					WriteEndLine(outputStream);
					outputStream.Flush();
				}
				endRequestBody?.Invoke(null);
			}
			catch (Exception exception)
			{
				if (endRequestBody != null)
				{
					endRequestBody(exception);
					return;
				}
				throw;
			}
			finally
			{
				if (fileStream != null)
				{
					fileStream.Close();
					fileStream.Dispose();
					fileStream = null;
				}
				if (outputStream != null)
				{
					outputStream.Flush();
					outputStream.Close();
					outputStream.Dispose();
					outputStream = null;
				}
			}
		}
	}
}
