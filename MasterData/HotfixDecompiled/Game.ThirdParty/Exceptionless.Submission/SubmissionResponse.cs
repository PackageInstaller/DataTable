namespace Exceptionless.Submission
{
	public class SubmissionResponse
	{
		internal static SubmissionResponse Ok200 { get; } = new SubmissionResponse(200, "OK");

		internal static SubmissionResponse InvalidClientConfig500 { get; } = new SubmissionResponse(500, "Invalid client configuration settings");

		public bool Success
		{
			get
			{
				if (StatusCode >= 200)
				{
					return StatusCode <= 299;
				}
				return false;
			}
		}

		public bool BadRequest => StatusCode == 400;

		public bool ServiceUnavailable => StatusCode == 503;

		public bool PaymentRequired => StatusCode == 402;

		public bool UnableToAuthenticate
		{
			get
			{
				if (StatusCode != 401)
				{
					return StatusCode == 403;
				}
				return true;
			}
		}

		public bool NotFound => StatusCode == 404;

		public bool RequestEntityTooLarge => StatusCode == 413;

		public int StatusCode { get; }

		public string Message { get; }

		public Exception Exception { get; }

		public SubmissionResponse(int statusCode, string message = null, Exception exception = null)
		{
			StatusCode = statusCode;
			Message = message;
			Exception = exception;
		}
	}
}
