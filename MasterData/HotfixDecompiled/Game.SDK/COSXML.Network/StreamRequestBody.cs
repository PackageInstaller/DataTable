namespace COSXML.Network
{
	public class StreamRequestBody : RequestBody
	{
		private readonly long fileOffset;

		private Stream stream;

		public StreamRequestBody(Stream stream, long fileOffset, long sendContentSize)
		{
			this.stream = stream;
			this.fileOffset = fileOffset;
			contentLength = sendContentSize;
		}

		public override void OnWrite(Stream outputStream)
		{
			StartHandleRequestBody(outputStream, null);
		}

		public override string GetMD5()
		{
			try
			{
				stream.Seek(fileOffset, SeekOrigin.Begin);
				return DigestUtils.GetMd5ToBase64(stream, contentLength);
			}
			catch (Exception ex)
			{
				QLog.Error(RequestBody.TAG, ex.Message, ex);
				throw;
			}
		}

		public override void StartHandleRequestBody(Stream outputStream, EndRequestBody endRequestBody = null)
		{
			try
			{
				byte[] array = new byte[65536];
				int num = 0;
				long num2 = num;
				stream.Seek(fileOffset, SeekOrigin.Begin);
				long num3 = contentLength - num2;
				if (num3 > 0)
				{
					while ((num = stream.Read(array, 0, (int)((array.Length > num3) ? num3 : array.Length))) != 0)
					{
						outputStream.Write(array, 0, num);
						outputStream.Flush();
						num2 += num;
						if (progressCallback != null)
						{
							UpdateProgress(num2, contentLength);
						}
						num3 = contentLength - num2;
						if (num3 == 0L)
						{
							break;
						}
					}
				}
				else if (progressCallback != null)
				{
					UpdateProgress(num2, contentLength);
				}
				array = null;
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
