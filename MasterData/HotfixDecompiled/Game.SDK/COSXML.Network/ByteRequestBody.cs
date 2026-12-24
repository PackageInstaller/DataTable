namespace COSXML.Network
{
	public class ByteRequestBody : RequestBody
	{
		private readonly byte[] data;

		public ByteRequestBody(byte[] data)
		{
			this.data = data;
			contentLength = data.Length;
		}

		public override void OnWrite(Stream outputStream)
		{
			StartHandleRequestBody(outputStream, null);
		}

		public override string GetMD5()
		{
			return DigestUtils.GetMd5ToBase64(data);
		}

		public override void StartHandleRequestBody(Stream outputStream, EndRequestBody endRequestBody = null)
		{
			try
			{
				int num = 0;
				while (num + 65536 < contentLength)
				{
					outputStream.Write(data, num, 65536);
					outputStream.Flush();
					num += 65536;
					if (progressCallback != null)
					{
						UpdateProgress(num, contentLength);
					}
				}
				if (num < contentLength)
				{
					outputStream.Write(data, num, (int)(contentLength - num));
					outputStream.Flush();
					if (progressCallback != null)
					{
						UpdateProgress(contentLength, contentLength);
					}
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
