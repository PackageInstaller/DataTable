namespace COSXML.Network
{
	public abstract class RequestBody
	{
		protected static string TAG = typeof(RequestBody).Name;

		public const int SEGMENT_SIZE = 65536;

		protected long contentLength;

		protected string contentType;

		protected OnProgressCallback progressCallback;

		public virtual long ContentLength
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

		public virtual string ContentType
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

		public virtual string GetMD5()
		{
			throw new NotImplementedException();
		}

		public abstract void OnWrite(Stream outputStream);

		public abstract void StartHandleRequestBody(Stream outputStream, EndRequestBody endRequestBody);

		internal void OnNotifyGetResponse()
		{
			if (progressCallback != null && contentLength >= 0)
			{
				progressCallback(contentLength, contentLength);
			}
		}

		protected void UpdateProgress(long complete, long total)
		{
			if (total == 0L)
			{
				progressCallback(0L, 0L);
			}
			else if (complete < total)
			{
				progressCallback(complete, total);
			}
			else
			{
				progressCallback(total - 1, total);
			}
		}
	}
}
