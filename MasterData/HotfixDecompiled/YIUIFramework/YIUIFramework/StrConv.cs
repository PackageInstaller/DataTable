namespace YIUIFramework
{
	public static class StrConv
	{
		public const string ArrSplitLv1 = "|";

		public const string ArrSplitLv2 = "*";

		public const string ArrSplitLv3 = "$";

		public const string ArrSplitLv4 = "#";

		public const char ChrArrSplitLv1 = '|';

		public const char ChrArrSplitLv2 = '*';

		public const char ChrArrSplitLv3 = '$';

		public const char ChrArrSplitLv4 = '#';

		public static bool ToU16(string valueIn, out ushort valueOut)
		{
			if (WrappersManagerImpl.IsPatched(2534))
			{
				return WrappersManagerImpl.GetPatch(2534).__Gen_Wrap_496(valueIn, out valueOut);
			}
			if (string.IsNullOrEmpty(valueIn))
			{
				valueOut = 0;
				return false;
			}
			if (!ushort.TryParse(valueIn, out valueOut))
			{
				UnityEngine.Debug.LogError("UInt16.TryParse error");
				valueOut = 0;
				return false;
			}
			return true;
		}

		[IDTag(0)]
		public static bool ToU32(string valueIn, out uint valueOut)
		{
			if (WrappersManagerImpl.IsPatched(2535))
			{
				return WrappersManagerImpl.GetPatch(2535).__Gen_Wrap_497(valueIn, out valueOut);
			}
			if (string.IsNullOrEmpty(valueIn))
			{
				valueOut = 0u;
				return false;
			}
			if (!uint.TryParse(valueIn, out valueOut))
			{
				UnityEngine.Debug.LogError("UInt32.TryParse error");
				valueOut = 0u;
				return false;
			}
			return true;
		}

		[IDTag(1)]
		public static uint ToU32(string value)
		{
			if (WrappersManagerImpl.IsPatched(2536))
			{
				return WrappersManagerImpl.GetPatch(2536).__Gen_Wrap_498(value);
			}
			uint.TryParse(value, out var result);
			return result;
		}

		public static ulong ToU64(string value)
		{
			if (WrappersManagerImpl.IsPatched(2537))
			{
				return WrappersManagerImpl.GetPatch(2537).__Gen_Wrap_499(value);
			}
			ulong.TryParse(value, out var result);
			return result;
		}

		[IDTag(0)]
		public static bool ToI32(string valueIn, out int valueOut)
		{
			if (WrappersManagerImpl.IsPatched(2538))
			{
				return WrappersManagerImpl.GetPatch(2538).__Gen_Wrap_500(valueIn, out valueOut);
			}
			if (string.IsNullOrEmpty(valueIn))
			{
				valueOut = 0;
				return false;
			}
			if (!int.TryParse(valueIn, out valueOut))
			{
				UnityEngine.Debug.LogError("UInt32.TryParse error");
				valueOut = 0;
				return false;
			}
			return true;
		}

		[IDTag(1)]
		public static int ToI32(string value)
		{
			if (WrappersManagerImpl.IsPatched(2539))
			{
				return WrappersManagerImpl.GetPatch(2539).__Gen_Wrap_88(value);
			}
			int.TryParse(value, out var result);
			return result;
		}

		public static bool ToFloat(string valueIn, out float valueOut, float per)
		{
			if (WrappersManagerImpl.IsPatched(2540))
			{
				return WrappersManagerImpl.GetPatch(2540).__Gen_Wrap_501(valueIn, out valueOut, per);
			}
			if (string.IsNullOrEmpty(valueIn))
			{
				valueOut = 0f;
				return false;
			}
			if (!float.TryParse(valueIn, out valueOut))
			{
				UnityEngine.Debug.LogError("float.TryParse error");
				valueOut = 0f;
				return false;
			}
			valueOut *= per;
			return true;
		}

		public static float ToPer1000(string value)
		{
			if (WrappersManagerImpl.IsPatched(2541))
			{
				return WrappersManagerImpl.GetPatch(2541).__Gen_Wrap_15(value);
			}
			return (float)ToU32(value) * 0.001f;
		}

		public static bool ToByte(string valueIn, out byte valueOut)
		{
			if (WrappersManagerImpl.IsPatched(2542))
			{
				return WrappersManagerImpl.GetPatch(2542).__Gen_Wrap_502(valueIn, out valueOut);
			}
			if (string.IsNullOrEmpty(valueIn))
			{
				valueOut = 0;
				return false;
			}
			if (!byte.TryParse(valueIn, out valueOut))
			{
				UnityEngine.Debug.LogError("Byte.TryParse error");
				valueOut = 0;
				return false;
			}
			return true;
		}

		public static T ToNumber<T>(string input, T defValue = default(T))
		{
			if (!ToNumber<T>(input, out var output))
			{
				return defValue;
			}
			return output;
		}

		public static bool ToNumber<T>(string input, out T output)
		{
			try
			{
				object obj;
				switch (typeof(T).GetNumericType())
				{
				case NumericType.Int32:
				{
					int.TryParse(input, out var result11);
					obj = result11;
					break;
				}
				case NumericType.UInt32:
				{
					uint.TryParse(input, out var result10);
					obj = result10;
					break;
				}
				case NumericType.Float:
				{
					float.TryParse(input, out var result9);
					obj = result9;
					break;
				}
				case NumericType.Int16:
				{
					short.TryParse(input, out var result8);
					obj = result8;
					break;
				}
				case NumericType.Int64:
				{
					long.TryParse(input, out var result7);
					obj = result7;
					break;
				}
				case NumericType.UInt16:
				{
					ushort.TryParse(input, out var result6);
					obj = result6;
					break;
				}
				case NumericType.UInt64:
				{
					ulong.TryParse(input, out var result5);
					obj = result5;
					break;
				}
				case NumericType.Byte:
				{
					byte.TryParse(input, out var result4);
					obj = result4;
					break;
				}
				case NumericType.SByte:
				{
					sbyte.TryParse(input, out var result3);
					obj = result3;
					break;
				}
				case NumericType.Double:
				{
					double.TryParse(input, out var result2);
					obj = result2;
					break;
				}
				case NumericType.Decimal:
				{
					decimal.TryParse(input, out var result);
					obj = result;
					break;
				}
				default:
					output = default;
					return false;
				}
				output = (T)obj;
				return true;
			}
			catch (Exception)
			{
				output = default;
				return false;
			}
		}

		public static bool ToEnum<TEnum>(string valueIn, out TEnum valueOut)
		{
			valueOut = (TEnum)Enum.Parse(typeof(TEnum), valueIn);
			return true;
		}

		public static TEnum ToEnum<TEnum>(string value)
		{
			return (TEnum)Enum.Parse(typeof(TEnum), value);
		}

		public static bool ToArr<T>(string valueIn, string separator, out T[] valueOut, Func<string, T> parse)
		{
			if (string.IsNullOrEmpty(valueIn))
			{
				valueOut = new T[0];
				return true;
			}
			string[] array = valueIn.Split(new string[1] { separator }, StringSplitOptions.None);
			Type typeFromHandle = typeof(T);
			if (typeof(string) == typeFromHandle)
			{
				valueOut = array as T[];
				return true;
			}
			if (parse == null)
			{
				throw new NullReferenceException("如果项非string类型，则必需设置解析器");
			}
			valueOut = new T[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				valueOut[i] = parse(array[i]);
			}
			return true;
		}

		public static T[] ToArr<T>(string[] values, Func<string, T> parse)
		{
			T[] array = new T[values.Length];
			for (int i = 0; i < values.Length; i++)
			{
				array[i] = parse(values[i]);
			}
			return array;
		}

		public static T[] ToArr<T>(string value, string separator = "|")
		{
			if (ToArr(value, separator, out var valueOut, ParseAny<T>))
			{
				return valueOut;
			}
			return new T[0];
		}

		public static T ParseAny<T>(string value)
		{
			Type typeFromHandle = typeof(T);
			if (typeFromHandle.IsEnum)
			{
				return ToEnum<T>(value);
			}
			if (typeFromHandle == typeof(string))
			{
				return (T)(object)value;
			}
			if (!double.TryParse(value, out var result))
			{
				return default;
			}
			if (typeof(T) == typeof(double))
			{
				return (T)(object)result;
			}
			try
			{
				return (T)Convert.ChangeType(result, typeof(T));
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("Error:" + ex.Message + ex.StackTrace);
				return default;
			}
		}
	}
}
