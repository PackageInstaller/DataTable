namespace YIUIFramework
{
	public static class TypeExt
	{
		private static readonly Dictionary<Type, NumericType> g_numTypeMap;

		static TypeExt()
		{
			g_numTypeMap = new Dictionary<Type, NumericType>(11)
			{
				[typeof(byte)] = NumericType.Byte,
				[typeof(sbyte)] = NumericType.SByte,
				[typeof(short)] = NumericType.Int16,
				[typeof(int)] = NumericType.Int32,
				[typeof(long)] = NumericType.Int64,
				[typeof(ushort)] = NumericType.UInt16,
				[typeof(uint)] = NumericType.UInt32,
				[typeof(ulong)] = NumericType.UInt64,
				[typeof(float)] = NumericType.Float,
				[typeof(double)] = NumericType.Double,
				[typeof(decimal)] = NumericType.Decimal
			};
		}

		public static NumericType GetNumericType(this Type type)
		{
			if (WrappersManagerImpl.IsPatched(2566))
			{
				return WrappersManagerImpl.GetPatch(2566).__Gen_Wrap_512(type);
			}
			if (g_numTypeMap.TryGetValue(type, out var value))
			{
				return value;
			}
			return NumericType.NaN;
		}

		public static bool IsNumericType(this Type type)
		{
			if (WrappersManagerImpl.IsPatched(2567))
			{
				return WrappersManagerImpl.GetPatch(2567).__Gen_Wrap_21(type);
			}
			return g_numTypeMap.ContainsKey(type);
		}

		public static bool IsNullableNumericType(this Type type)
		{
			if (WrappersManagerImpl.IsPatched(2568))
			{
				return WrappersManagerImpl.GetPatch(2568).__Gen_Wrap_21(type);
			}
			if (type.Name.StartsWith("Nullable"))
			{
				return type.GetGenericArguments()[0].IsNumericType();
			}
			return false;
		}

		public static bool GetFieldValue<T>(this Type type, string fieldName, out T value, object obj = null)
		{
			FieldInfo field = type.GetField(fieldName);
			if (field == null)
			{
				value = default;
				return false;
			}
			value = (T)field.GetValue(obj);
			return true;
		}

		public static bool SetFieldValue(this Type type, string name, object value, object inst = null, BindingFlags bindingArray = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public)
		{
			if (WrappersManagerImpl.IsPatched(2569))
			{
				return WrappersManagerImpl.GetPatch(2569).__Gen_Wrap_513(type, name, value, inst, bindingArray);
			}
			FieldInfo field = type.GetField(name, bindingArray);
			if (field == null)
			{
				return false;
			}
			field.SetValue(inst, value);
			return true;
		}

		public static object GetPropertyValue(this Type type, string name, object inst = null, BindingFlags bindingArray = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public)
		{
			if (WrappersManagerImpl.IsPatched(2570))
			{
				return WrappersManagerImpl.GetPatch(2570).__Gen_Wrap_514(type, name, inst, bindingArray);
			}
			PropertyInfo property = type.GetProperty(name, bindingArray);
			if (property == null)
			{
				return null;
			}
			return property.GetValue(inst);
		}

		public static TReturn StaticCall<TReturn>(this Type type, string methodName, object[] param = null, TReturn defReturn = default(TReturn))
		{
			MethodInfo method = type.GetMethod(methodName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
			if (method == null)
			{
				return defReturn;
			}
			return (TReturn)method.Invoke(null, param);
		}
	}
}
