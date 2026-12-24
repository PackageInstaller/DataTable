namespace Exceptionless.Models
{
	public class SettingsDictionary : ObservableDictionary<string, string>
	{
		public static class KnownKeys
		{
			public const string DataExclusions = "@@DataExclusions";

			public const string UserAgentBotPatterns = "@@UserAgentBotPatterns";

			public const string LogLevelPrefix = "@@log:";
		}

		private readonly ConcurrentDictionary<string, Exceptionless.Logging.LogLevel> _minLogLevels = new ConcurrentDictionary<string, Exceptionless.Logging.LogLevel>(StringComparer.OrdinalIgnoreCase);

		private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, bool>> _typeSourceEnabled = new ConcurrentDictionary<string, ConcurrentDictionary<string, bool>>(StringComparer.OrdinalIgnoreCase);

		private readonly ConcurrentDictionary<string, string> _eventTypes = new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		public SettingsDictionary()
			: base((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
		{
		}

		public SettingsDictionary(IEnumerable<KeyValuePair<string, string>> values)
			: base((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
		{
			foreach (KeyValuePair<string, string> value in values)
			{
				Add(value.Key, value.Value);
			}
		}

		public string GetString(string name)
		{
			return GetString(name, string.Empty);
		}

		public string GetString(string name, string @default)
		{
			if (name != null && TryGetValue(name, out var value))
			{
				return value;
			}
			return @default;
		}

		public bool GetBoolean(string name)
		{
			return GetBoolean(name, @default: false);
		}

		public bool GetBoolean(string name, bool @default)
		{
			string value = null;
			if (string.IsNullOrWhiteSpace(name) || !TryGetValue(name, out value))
			{
				return @default;
			}
			if (string.IsNullOrEmpty(value))
			{
				return @default;
			}
			return value.ToBoolean(@default);
		}

		public int GetInt32(string name)
		{
			return GetInt32(name, 0);
		}

		public int GetInt32(string name, int @default)
		{
			string value = null;
			if (name == null || !TryGetValue(name, out value))
			{
				return @default;
			}
			if (!int.TryParse(value, out var result))
			{
				return @default;
			}
			return result;
		}

		public long GetInt64(string name)
		{
			return GetInt64(name, 0L);
		}

		public long GetInt64(string name, long @default)
		{
			string value = null;
			if (name == null || !TryGetValue(name, out value))
			{
				return @default;
			}
			if (!long.TryParse(value, out var result))
			{
				return @default;
			}
			return result;
		}

		public double GetDouble(string name, double @default = 0.0)
		{
			string value = null;
			if (name == null || !TryGetValue(name, out value))
			{
				return @default;
			}
			if (!double.TryParse(value, out var result))
			{
				return @default;
			}
			return result;
		}

		public DateTime GetDateTime(string name)
		{
			return GetDateTime(name, DateTime.MinValue);
		}

		public DateTime GetDateTime(string name, DateTime @default)
		{
			string value = null;
			if (name == null || !TryGetValue(name, out value))
			{
				return @default;
			}
			if (!DateTime.TryParse(value, out var result))
			{
				return @default;
			}
			return result;
		}

		public DateTimeOffset GetDateTimeOffset(string name)
		{
			return GetDateTimeOffset(name, DateTimeOffset.MinValue);
		}

		public DateTimeOffset GetDateTimeOffset(string name, DateTimeOffset @default)
		{
			string value = null;
			if (name == null || !TryGetValue(name, out value))
			{
				return @default;
			}
			if (!DateTimeOffset.TryParse(value, out var result))
			{
				return @default;
			}
			return result;
		}

		public Guid GetGuid(string name)
		{
			return GetGuid(name, Guid.Empty);
		}

		public Guid GetGuid(string name, Guid @default)
		{
			string value = null;
			if (name == null || !TryGetValue(name, out value))
			{
				return @default;
			}
			return new Guid(value);
		}

		public IEnumerable<string> GetStringCollection(string name)
		{
			return GetStringCollection(name, null);
		}

		public IEnumerable<string> GetStringCollection(string name, string @default)
		{
			string text = GetString(name, @default);
			if (string.IsNullOrEmpty(text))
			{
				return new List<string>();
			}
			string[] array = text.Split(new string[3]
			{
				",",
				";",
				Environment.NewLine
			}, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = array[i].Trim();
			}
			return new List<string>(array);
		}

		protected override void OnChanged(ChangedEventArgs<KeyValuePair<string, string>> args)
		{
			if (args.Item.Key == null || !args.Item.Key.StartsWith("@@"))
			{
				base.OnChanged(args);
				return;
			}
			if (args.Item.Key.StartsWith("@@log:"))
			{
				List<string> list = new List<string>();
				foreach (string key in _minLogLevels.Keys)
				{
					if (key.IsPatternMatch(args.Item.Key.Substring(6)))
					{
						list.Add(key);
					}
				}
				foreach (string item in list)
				{
					_minLogLevels.TryRemove(item, out var _);
				}
			}
			foreach (KeyValuePair<string, string> eventType in _eventTypes)
			{
				if (eventType.Key == null || !_typeSourceEnabled.TryGetValue(eventType.Key, out var value2) || !args.Item.Key.StartsWith(eventType.Value))
				{
					continue;
				}
				List<string> list2 = new List<string>();
				foreach (string key2 in value2.Keys)
				{
					if (key2.IsPatternMatch(args.Item.Key.Substring(eventType.Value.Length)))
					{
						list2.Add(key2);
					}
				}
				foreach (string item2 in list2)
				{
					value2.TryRemove(item2, out var _);
				}
			}
			base.OnChanged(args);
		}

		public Exceptionless.Logging.LogLevel GetMinLogLevel(string source)
		{
			if (source == null)
			{
				source = string.Empty;
			}
			if (_minLogLevels.TryGetValue(source, out var minLogLevel))
			{
				return minLogLevel;
			}
			string typeAndSourceSetting = GetTypeAndSourceSetting("log", source, Exceptionless.Logging.LogLevel.Warn.ToString());
			if (typeAndSourceSetting == null)
			{
				_minLogLevels.AddOrUpdate(source, Exceptionless.Logging.LogLevel.Trace, (string logName, Exceptionless.Logging.LogLevel level) => Exceptionless.Logging.LogLevel.Trace);
				return Exceptionless.Logging.LogLevel.Trace;
			}
			minLogLevel = Exceptionless.Logging.LogLevel.FromString(typeAndSourceSetting);
			_minLogLevels.AddOrUpdate(source, minLogLevel, (string logName, Exceptionless.Logging.LogLevel level) => minLogLevel);
			return minLogLevel;
		}

		public bool GetTypeAndSourceEnabled(string type, string source)
		{
			if (type == null)
			{
				return true;
			}
			if (source != null && _typeSourceEnabled.TryGetValue(type, out var value) && value.TryGetValue(source, out var value2))
			{
				return value2;
			}
			return GetTypeAndSourceSetting(type, source, "true").ToBoolean(@default: true);
		}

		private string GetTypeAndSourceSetting(string type, string source, string defaultValue)
		{
			if (type == null)
			{
				return defaultValue;
			}
			string sourcePrefix;
			if (!_typeSourceEnabled.TryGetValue(type, out var value))
			{
				value = new ConcurrentDictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
				_typeSourceEnabled.TryAdd(type, value);
				sourcePrefix = "@@" + type + ":";
				_eventTypes.TryAdd(type, sourcePrefix);
			}
			else
			{
				sourcePrefix = _eventTypes[type];
			}
			if (TryGetValue(sourcePrefix + source, out var value2))
			{
				return value2;
			}
			foreach (KeyValuePair<string, string> item in (from kvp in this
				where kvp.Key.StartsWith(sourcePrefix)
				select new KeyValuePair<string, string>(kvp.Key.Substring(sourcePrefix.Length), kvp.Value) into s
				orderby s.Key.Length descending, s.Key descending
				select s).ToList())
			{
				if (source.IsPatternMatch(item.Key))
				{
					return item.Value;
				}
			}
			return defaultValue;
		}

		public void Apply(IEnumerable<KeyValuePair<string, string>> values)
		{
			if (values == null)
			{
				return;
			}
			foreach (KeyValuePair<string, string> value2 in values)
			{
				if (value2.Key != null && (!TryGetValue(value2.Key, out var value) || value2.Value != value))
				{
					base[value2.Key] = value2.Value;
				}
			}
		}
	}
}
