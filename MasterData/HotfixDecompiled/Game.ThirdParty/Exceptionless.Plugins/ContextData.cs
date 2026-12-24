namespace Exceptionless.Plugins
{
	public class ContextData : Dictionary<string, object>
	{
		public static class KnownKeys
		{
			public const string IsUnhandledError = "@@_IsUnhandledError";

			public const string SubmissionMethod = "@@_SubmissionMethod";

			public const string Exception = "@@_Exception";
		}

		public bool IsUnhandledError
		{
			get
			{
				if (!ContainsKey("@@_IsUnhandledError"))
				{
					return false;
				}
				if (!(base["@@_IsUnhandledError"] is bool))
				{
					return false;
				}
				return (bool)base["@@_IsUnhandledError"];
			}
		}

		public ContextData()
			: base((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
		{
		}

		public ContextData(IDictionary<string, object> dictionary)
			: base(dictionary, (IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
		{
		}

		public void SetException(Exception ex)
		{
			base["@@_Exception"] = ex;
		}

		public bool HasException()
		{
			return ContainsKey("@@_Exception");
		}

		public Exception GetException()
		{
			if (!HasException())
			{
				return null;
			}
			return base["@@_Exception"] as Exception;
		}

		public void MarkAsUnhandledError()
		{
			base["@@_IsUnhandledError"] = true;
		}

		public void SetSubmissionMethod(string method)
		{
			base["@@_SubmissionMethod"] = method;
		}

		public string GetSubmissionMethod()
		{
			if (!ContainsKey("@@_SubmissionMethod"))
			{
				return null;
			}
			return base["@@_SubmissionMethod"] as string;
		}
	}
}
