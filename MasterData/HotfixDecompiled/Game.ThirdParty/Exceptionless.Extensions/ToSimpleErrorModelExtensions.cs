namespace Exceptionless.Extensions
{
	internal static class ToSimpleErrorModelExtensions
	{
		private static readonly string[] _exceptionExclusions = new string[17]
		{
			"@exceptionless", "Data", "HelpLink", "ExceptionContext", "InnerExceptions", "InnerException", "Errors", "Types", "Message", "Source",
			"StackTrace", "TargetSite", "HResult", "Entries", "StateEntries", "PersistedState", "Results"
		};

		public static SimpleError ToSimpleErrorModel(this Exception exception, ExceptionlessClient client = null)
		{
			if (client == null)
			{
				client = ExceptionlessClient.Default;
			}
			return exception.ToSimpleErrorModelInternal(client);
		}

		private static SimpleError ToSimpleErrorModelInternal(this Exception exception, ExceptionlessClient client, bool isInner = false)
		{
			if (client == null)
			{
				client = ExceptionlessClient.Default;
			}
			IExceptionlessLog log = client.Configuration.Resolver.GetLog();
			Type type = exception.GetType();
			string typeDisplayName = type.GetTypeDisplayName();
			SimpleError simpleError = new SimpleError
			{
				Message = exception.GetMessage(typeDisplayName),
				Type = typeDisplayName,
				StackTrace = exception.Demystify().StackTrace
			};
			if (!isInner)
			{
				simpleError.Modules = ToErrorModelExtensions.GetLoadedModules(log);
			}
			List<string> exclusions = _exceptionExclusions.Union(client.Configuration.DataExclusions).ToList();
			try
			{
				if (exception.Data != null)
				{
					foreach (object key in exception.Data.Keys)
					{
						string text = key?.ToString();
						if (!string.IsNullOrEmpty(text) && !text.AnyWildcardMatches(exclusions))
						{
							object obj = exception.Data[key];
							if (obj != null)
							{
								simpleError.Data[text] = obj;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				log.Error(typeof(ExceptionlessClient), ex, "Error populating Data: " + ex.Message);
			}
			try
			{
				Dictionary<string, object> source = (from p in type.GetPublicProperties()
					where !p.Name.AnyWildcardMatches(exclusions)
					select p).ToDictionary((PropertyInfo p) => p.Name, (PropertyInfo p) =>
				{
					try
					{
						return p.GetValue(exception, null);
					}
					catch
					{
					}
					return (object)null;
				});
				source = source.Where((KeyValuePair<string, object> kvp) => !ValueIsEmpty(kvp.Value)).ToDictionary((KeyValuePair<string, object> kvp) => kvp.Key, (KeyValuePair<string, object> kvp) => kvp.Value);
				if (source.Count > 0 && !simpleError.Data.ContainsKey("@ext"))
				{
					simpleError.AddObject(new ExtendedDataInfo
					{
						Data = source,
						Name = "@ext",
						IgnoreSerializationErrors = true,
						MaxDepthToSerialize = 5
					}, client);
				}
			}
			catch
			{
			}
			if (exception.InnerException != null)
			{
				simpleError.Inner = exception.InnerException.ToSimpleErrorModel(client);
			}
			return simpleError;
		}

		private static bool ValueIsEmpty(object value)
		{
			if (value == null)
			{
				return true;
			}
			if (value is IEnumerable && !(value as IEnumerable).Cast<object>().Any())
			{
				return true;
			}
			return false;
		}

		private static string GetMessage(this Exception exception, string typeName)
		{
			string result = $"Exception of type '{typeName}' was thrown.";
			string text = ((!string.IsNullOrEmpty(exception.Message)) ? exception.Message.Trim() : null);
			if (string.IsNullOrEmpty(text))
			{
				return result;
			}
			return text;
		}
	}
}
