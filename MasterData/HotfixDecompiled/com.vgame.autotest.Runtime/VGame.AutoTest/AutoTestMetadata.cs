namespace VGame.AutoTest
{
	public static class AutoTestMetadata
	{
		private static readonly HashSet<string> s_reservedKeys = new HashSet<string>
		{
			"action", "target", "w", "h", "dpi", "orient", "safeX", "safeY", "safeW", "safeH",
			"platform", "timeScale"
		};

		private static readonly Dictionary<string, Func<string>> s_providers = new Dictionary<string, Func<string>>(8);

		public static void Register(string key, Func<string> provider)
		{
			if (string.IsNullOrEmpty(key))
			{
				AutoTestLog.Warn("AutoTestMetadata.Register: empty key, ignored.");
			}
			else if (provider == null)
			{
				AutoTestLog.Warn("AutoTestMetadata.Register('" + key + "'): null provider, ignored.");
			}
			else if (s_reservedKeys.Contains(key))
			{
				AutoTestLog.Warn("AutoTestMetadata.Register('" + key + "'): key reserved by built-in schema, ignored.");
			}
			else
			{
				s_providers[key] = provider;
			}
		}

		public static bool Unregister(string key)
		{
			if (!string.IsNullOrEmpty(key))
			{
				return s_providers.Remove(key);
			}
			return false;
		}

		public static void Clear()
		{
			s_providers.Clear();
		}

		public static void Snapshot(Dictionary<string, object> payload)
		{
			if (payload == null || s_providers.Count == 0)
			{
				return;
			}
			foreach (KeyValuePair<string, Func<string>> s_provider in s_providers)
			{
				if (!s_reservedKeys.Contains(s_provider.Key))
				{
					string value;
					try
					{
						value = s_provider.Value?.Invoke();
					}
					catch (Exception ex)
					{
						AutoTestLog.Warn("Metadata provider '" + s_provider.Key + "' threw: " + ex.Message);
						continue;
					}
					if (!string.IsNullOrEmpty(value))
					{
						payload[s_provider.Key] = value;
					}
				}
			}
		}
	}
}
