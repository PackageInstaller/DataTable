namespace Exceptionless.Extensions
{
	public static class ExceptionExtensions
	{
		private static readonly string _marker = "@exceptionless";

		public static Exception GetInnermostException(this Exception exception)
		{
			if (exception == null)
			{
				return null;
			}
			Exception ex = exception;
			while (ex.InnerException != null)
			{
				ex = ex.InnerException;
			}
			return ex;
		}

		public static string GetMessage(this Exception exception)
		{
			if (exception == null)
			{
				return string.Empty;
			}
			if (exception is AggregateException ex)
			{
				return string.Join(Environment.NewLine, from exception2 in ex.Flatten().InnerExceptions
					where !string.IsNullOrEmpty(exception2.GetInnermostException().Message)
					select exception2.GetInnermostException().Message);
			}
			return exception.GetInnermostException().Message;
		}

		public static void MarkProcessed(this Exception exception)
		{
			if (exception == null)
			{
				return;
			}
			try
			{
				if (exception.Data != null)
				{
					Type[] genericArguments = exception.Data.GetType().GetGenericArguments();
					if (genericArguments.Length == 0 || genericArguments[0].GetTypeInfo().IsAssignableFrom(typeof(string).GetTypeInfo()))
					{
						exception.Data[_marker] = ((genericArguments.Length != 0) ? genericArguments[1].GetDefaultValue() : null);
					}
				}
			}
			catch (Exception)
			{
			}
			exception.InnerException.MarkProcessed();
		}

		public static bool IsProcessed(this Exception exception)
		{
			if (exception == null)
			{
				return false;
			}
			try
			{
				if (exception.Data != null && exception.Data.Contains(_marker))
				{
					return true;
				}
			}
			catch (Exception)
			{
			}
			return exception.InnerException.IsProcessed();
		}
	}
}
