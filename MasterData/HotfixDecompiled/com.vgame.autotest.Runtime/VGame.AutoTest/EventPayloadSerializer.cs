namespace VGame.AutoTest
{
	public static class EventPayloadSerializer
	{
		private static readonly Dictionary<Type, FieldInfo[]> s_fieldCache = new Dictionary<Type, FieldInfo[]>();

		public static Dictionary<string, object> Serialize(Type eventType, object eventData)
		{
			FieldInfo[] cachedFields = GetCachedFields(eventType);
			Dictionary<string, object> dictionary = new Dictionary<string, object>(cachedFields.Length);
			foreach (FieldInfo fieldInfo in cachedFields)
			{
				object value = fieldInfo.GetValue(eventData);
				if (value != null)
				{
					if (fieldInfo.FieldType.IsEnum)
					{
						dictionary[fieldInfo.Name] = Convert.ToInt32(value);
					}
					else if (fieldInfo.FieldType == typeof(Vector2))
					{
						Vector2 vector = (Vector2)value;
						dictionary[fieldInfo.Name] = new float[2] { vector.x, vector.y };
					}
					else if (fieldInfo.FieldType == typeof(Vector3))
					{
						Vector3 vector2 = (Vector3)value;
						dictionary[fieldInfo.Name] = new float[3] { vector2.x, vector2.y, vector2.z };
					}
					else
					{
						dictionary[fieldInfo.Name] = value;
					}
				}
			}
			return dictionary;
		}

		public static object Deserialize(Type eventType, Dictionary<string, object> payload)
		{
			object obj = Activator.CreateInstance(eventType);
			if (payload == null || payload.Count == 0)
			{
				return obj;
			}
			FieldInfo[] cachedFields = GetCachedFields(eventType);
			foreach (FieldInfo fieldInfo in cachedFields)
			{
				if (!payload.TryGetValue(fieldInfo.Name, out var value) || value == null)
				{
					continue;
				}
				try
				{
					object obj2 = ConvertValue(value, fieldInfo.FieldType);
					if (obj2 != null)
					{
						fieldInfo.SetValue(obj, obj2);
					}
				}
				catch (Exception ex)
				{
					AutoTestLog.Warn("Deserialize field '" + fieldInfo.Name + "': " + ex.Message);
				}
			}
			return obj;
		}

		private static FieldInfo[] GetCachedFields(Type type)
		{
			if (!s_fieldCache.TryGetValue(type, out var value))
			{
				FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
				List<FieldInfo> list = new List<FieldInfo>(fields.Length);
				for (int i = 0; i < fields.Length; i++)
				{
					if (IsSerializableFieldType(fields[i].FieldType))
					{
						list.Add(fields[i]);
					}
				}
				value = list.ToArray();
				s_fieldCache[type] = value;
			}
			return value;
		}

		private static object ConvertValue(object rawValue, Type targetType)
		{
			if (targetType == typeof(int))
			{
				return Convert.ToInt32(rawValue);
			}
			if (targetType == typeof(long))
			{
				return Convert.ToInt64(rawValue);
			}
			if (targetType == typeof(float))
			{
				return Convert.ToSingle(rawValue);
			}
			if (targetType == typeof(double))
			{
				return Convert.ToDouble(rawValue);
			}
			if (targetType == typeof(bool))
			{
				return Convert.ToBoolean(rawValue);
			}
			if (targetType == typeof(string))
			{
				return rawValue.ToString();
			}
			if (targetType.IsEnum)
			{
				return Enum.ToObject(targetType, Convert.ToInt32(rawValue));
			}
			if (targetType == typeof(Vector2))
			{
				if (rawValue is JArray { Count: >=2 } jArray)
				{
					return new Vector2((float)jArray[0], (float)jArray[1]);
				}
				if (rawValue is float[] array && array.Length >= 2)
				{
					return new Vector2(array[0], array[1]);
				}
			}
			if (targetType == typeof(Vector3))
			{
				if (rawValue is JArray { Count: >=3 } jArray2)
				{
					return new Vector3((float)jArray2[0], (float)jArray2[1], (float)jArray2[2]);
				}
				if (rawValue is float[] array2 && array2.Length >= 3)
				{
					return new Vector3(array2[0], array2[1], array2[2]);
				}
			}
			return null;
		}

		private static bool IsSerializableFieldType(Type fieldType)
		{
			if (fieldType.IsPrimitive)
			{
				return true;
			}
			if (fieldType == typeof(string))
			{
				return true;
			}
			if (fieldType.IsEnum)
			{
				return true;
			}
			if (fieldType == typeof(Vector2))
			{
				return true;
			}
			if (fieldType == typeof(Vector3))
			{
				return true;
			}
			return false;
		}

		public static void Reset()
		{
			s_fieldCache.Clear();
		}
	}
}
