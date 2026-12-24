namespace COSXML.CosException
{
	[Serializable]
	public class CosServerException : ApplicationException
	{
		public int statusCode;

		public string statusMessage;

		public string errorCode;

		public string errorMessage;

		public string requestId;

		public string traceId;

		public string resource;

		public CosServerException(int statusCode, string statusMessage, CosServerError serverError)
			: this(statusCode, statusMessage)
		{
			if (serverError != null)
			{
				resource = serverError.resource;
				errorCode = serverError.code;
				errorMessage = serverError.message;
				requestId = serverError.requestId;
				traceId = serverError.traceId;
			}
		}

		public CosServerException(int statusCode, string statusMessage)
			: base("CosServerException: {" + statusCode + "} - {" + statusMessage + "}")
		{
			this.statusCode = statusCode;
			this.statusMessage = statusMessage;
		}

		public void SetCosServerError(CosServerError serverError)
		{
			if (serverError != null)
			{
				resource = serverError.resource;
				errorCode = serverError.code;
				errorMessage = serverError.message;
				requestId = serverError.requestId;
				traceId = serverError.traceId;
			}
		}

		public string GetInfo()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("(").Append("statusCode = ").Append(statusCode)
				.Append(", statusMessage = ")
				.Append(statusMessage)
				.Append(", errorCode = ")
				.Append(errorCode)
				.Append(", errorMessage = ")
				.Append(errorMessage)
				.Append(", requestId = ")
				.Append(requestId)
				.Append(", traceId = ")
				.Append(traceId)
				.Append(", resouce = ")
				.Append(resource)
				.Append(")");
			return stringBuilder.ToString();
		}
	}
}
