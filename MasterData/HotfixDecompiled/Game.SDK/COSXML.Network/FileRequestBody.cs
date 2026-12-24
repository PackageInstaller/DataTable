namespace COSXML.Network
{
	public class FileRequestBody : RequestBody
	{
		private readonly string srcPath;

		private readonly long fileOffset;

		private FileStream fileStream;

		public FileRequestBody(string srcPath, long fileOffset, long sendContentSize)
		{
			this.srcPath = srcPath;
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
				fileStream = new FileStream(srcPath, FileMode.Open, FileAccess.Read);
				fileStream.Seek(fileOffset, SeekOrigin.Begin);
				return DigestUtils.GetMd5ToBase64(fileStream, contentLength);
			}
			catch (Exception ex)
			{
				QLog.Error(RequestBody.TAG, ex.Message, ex);
				throw;
			}
			finally
			{
				if (fileStream != null)
				{
					fileStream.Close();
				}
			}
		}

		public override void StartHandleRequestBody(Stream outputStream, EndRequestBody endRequestBody = null)
		{
			FileStream fileStream = null;
			try
			{
				byte[] array = new byte[65536];
				int num = 0;
				long num2 = num;
				fileStream = new FileStream(srcPath, FileMode.Open, FileAccess.Read);
				fileStream.Seek(fileOffset, SeekOrigin.Begin);
				long num3 = contentLength - num2;
				if (num3 > 0)
				{
					while ((num = fileStream.Read(array, 0, (int)((array.Length > num3) ? num3 : array.Length))) != 0)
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
