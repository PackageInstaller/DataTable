namespace Exceptionless
{
	public static class DataDictionaryExtensions
	{
		public static T GetValue<T>(this DataDictionary items, string key, IJsonSerializer serializer = null)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (!items.TryGetValue(key, out var value))
			{
				throw new KeyNotFoundException($"The key '{key}' was not found.");
			}
			if (value == null || value is T)
			{
				return (T)value;
			}
			string json = (value as string) ?? value.ToString();
			serializer = serializer ?? DependencyResolver.Default.GetJsonSerializer();
			return serializer.Deserialize<T>(json);
		}

		public static void SetProperty(this IData target, string name, object value, int? maxDepth = null, IEnumerable<string> excludedPropertyNames = null, bool ignoreSerializationErrors = false, ExceptionlessClient client = null)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			target.AddObject(value, name, maxDepth, excludedPropertyNames, ignoreSerializationErrors, client);
		}

		public static void AddObject(this IData data, object value, string name = null, int? maxDepth = null, IEnumerable<string> excludedPropertyNames = null, bool ignoreSerializationErrors = false, ExceptionlessClient client = null)
		{
			if (client == null)
			{
				client = ExceptionlessClient.Default;
			}
			if (value == null)
			{
				return;
			}
			ExtendedDataInfo extendedDataInfo;
			if (value is ExtendedDataInfo)
			{
				extendedDataInfo = value as ExtendedDataInfo;
			}
			else
			{
				extendedDataInfo = new ExtendedDataInfo
				{
					Data = value,
					Name = name,
					MaxDepthToSerialize = maxDepth,
					IgnoreSerializationErrors = ignoreSerializationErrors
				};
				if (excludedPropertyNames != null)
				{
					extendedDataInfo.ExcludedPropertyNames.AddRange(excludedPropertyNames);
				}
			}
			data.AddObject(extendedDataInfo, client);
		}

		public static void AddObject(this IData data, ExtendedDataInfo info, ExceptionlessClient client = null)
		{
			if (client == null)
			{
				client = ExceptionlessClient.Default;
			}
			if (info == null || info.Data == null)
			{
				return;
			}
			string[] array = ((info.ExcludedPropertyNames != null) ? client.Configuration.DataExclusions.Union(info.ExcludedPropertyNames).ToArray() : client.Configuration.DataExclusions.ToArray());
			string text = ((!string.IsNullOrWhiteSpace(info.Name)) ? info.Name.Trim() : null);
			Type type = info.Data.GetType();
			if (string.IsNullOrEmpty(text))
			{
				text = type.Name;
				int num = 1;
				while (data.Data.ContainsKey(text))
				{
					text = type.Name + num++;
				}
			}
			else if (array.Length != 0 && text.AnyWildcardMatches(array))
			{
				return;
			}
			if (type == typeof(bool) || type == typeof(string) || type.IsNumeric())
			{
				if (data.Data.ContainsKey(text))
				{
					data.Data[text] = info.Data;
				}
				else
				{
					data.Data.Add(text, info.Data);
				}
				return;
			}
			string value;
			try
			{
				value = ((!type.IsPrimitiveType()) ? client.Configuration.Resolver.GetJsonSerializer().Serialize(info.Data, array, info.MaxDepthToSerialize.HasValue ? info.MaxDepthToSerialize.Value : 5, info.IgnoreSerializationErrors) : info.Data.ToString());
			}
			catch (Exception ex)
			{
				value = ex.ToString();
			}
			if (!string.IsNullOrEmpty(value))
			{
				if (data.Data.ContainsKey(text))
				{
					data.Data[text] = value;
				}
				else
				{
					data.Data.Add(text, value);
				}
			}
		}
	}
}
