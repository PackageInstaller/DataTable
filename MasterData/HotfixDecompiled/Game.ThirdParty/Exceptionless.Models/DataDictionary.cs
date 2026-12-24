namespace Exceptionless.Models
{
	public class DataDictionary : Dictionary<string, object>
	{
		public DataDictionary()
			: base((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
		{
		}

		public DataDictionary(IEnumerable<KeyValuePair<string, object>> values)
			: base((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
		{
			foreach (KeyValuePair<string, object> value in values)
			{
				Add(value.Key, value.Value);
			}
		}

		public object GetValueOrDefault(string key)
		{
			if (!TryGetValue(key, out var value))
			{
				return null;
			}
			return value;
		}

		public object GetValueOrDefault(string key, object defaultValue)
		{
			if (!TryGetValue(key, out var value))
			{
				return defaultValue;
			}
			return value;
		}

		public object GetValueOrDefault(string key, Func<object> defaultValueProvider)
		{
			if (!TryGetValue(key, out var value))
			{
				return defaultValueProvider();
			}
			return value;
		}

		public string GetString(string name)
		{
			return GetString(name, string.Empty);
		}

		public string GetString(string name, string @default)
		{
			if (!TryGetValue(name, out var value))
			{
				return @default;
			}
			if (value is string)
			{
				return (string)value;
			}
			return string.Empty;
		}
	}
}
