namespace COSXML.CosException
{
	[Serializable]
	public class CosClientException : ApplicationException
	{
		public int errorCode;

		public CosClientException(int errorCode, string message)
			: base(message)
		{
			this.errorCode = errorCode;
		}

		public CosClientException(int errorCode, string message, Exception cause)
			: base(message, cause)
		{
			this.errorCode = errorCode;
		}
	}
}
