namespace GCloudTdr
{
	public class TdrVisualBuf
	{
		private string visualBuf;

		public TdrVisualBuf()
		{
			visualBuf = "";
		}

		public TdrError.ErrorType sprintf(string format, params object[] args)
		{
			TdrError.ErrorType errorType = TdrError.ErrorType.TDR_NO_ERROR;
			string text = "";
			try
			{
				text = string.Format(format, args);
			}
			catch (ArgumentNullException ex)
			{
				Console.WriteLine("Error: " + ex.Message);
				errorType = TdrError.ErrorType.TDR_ERR_ARGUMENT_NULL_EXCEPTION;
			}
			catch (FormatException ex2)
			{
				Console.WriteLine("Error: " + ex2.Message);
				errorType = TdrError.ErrorType.TDR_ERR_INVALID_FORMAT;
			}
			if (errorType == TdrError.ErrorType.TDR_NO_ERROR)
			{
				visualBuf += text;
			}
			return errorType;
		}

		public string getVisualBuf()
		{
			return visualBuf;
		}
	}
}
