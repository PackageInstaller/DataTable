namespace ShaderVariantCollector
{
	public static class EnumHelper
	{
		internal class EnumValues
		{
			internal Dictionary<long, EnumValue> _infoLUT;

			internal Dictionary<string, long> _name2ValueLUT;

			internal EnumValue[] _values;
		}

		private static Dictionary<Type, EnumValues> s_enumValueCache = new Dictionary<Type, EnumValues>();

		internal static EnumValues GetCache(Type t)
		{
			if (WrappersManagerImpl.IsPatched(145))
			{
				return WrappersManagerImpl.GetPatch(145).__Gen_Wrap_64(t);
			}
			if (!t.IsEnum)
			{
				return null;
			}
			if (!s_enumValueCache.TryGetValue(t, out var value))
			{
				int num = Marshal.SizeOf(Enum.GetUnderlyingType(t));
				int num2 = Marshal.SizeOf(typeof(long));
				if (num > num2)
				{
					return null;
				}
				value = new EnumValues();
				Array values = Enum.GetValues(t);
				string[] names = Enum.GetNames(t);
				value._infoLUT = new Dictionary<long, EnumValue>(values.Length);
				value._name2ValueLUT = new Dictionary<string, long>(names.Length);
				value._values = new EnumValue[values.Length];
				try
				{
					for (int i = 0; i < values.Length; i++)
					{
						string name = names.GetValue(i) as string;
						object value2 = values.GetValue(i);
						long num3 = Convert.ToInt64(value2);
						EnumValue enumValue = new EnumValue
						{
							index = i,
							boxed = value2,
							name = name,
							value = num3
						};
						value._values[i] = enumValue;
						if (!value._infoLUT.ContainsKey(num3))
						{
							value._infoLUT.Add(num3, enumValue);
						}
					}
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
				s_enumValueCache.Add(t, value);
			}
			return value;
		}

		[IDTag(1)]
		public static object ToObject(Type enumType, int value)
		{
			if (WrappersManagerImpl.IsPatched(146))
			{
				return WrappersManagerImpl.GetPatch(146).__Gen_Wrap_66(enumType, value);
			}
			return ToObject(enumType, (long)value);
		}

		[IDTag(0)]
		public static object ToObject(Type enumType, long value)
		{
			if (WrappersManagerImpl.IsPatched(147))
			{
				return WrappersManagerImpl.GetPatch(147).__Gen_Wrap_65(enumType, value);
			}
			try
			{
				EnumValues cache = GetCache(enumType);
				if (cache != null)
				{
					if (cache._infoLUT.TryGetValue(value, out var value2))
					{
						return value2.boxed;
					}
				}
				else if (enumType.IsEnum)
				{
					return Enum.ToObject(enumType, value);
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
			}
			return null;
		}
	}
}
