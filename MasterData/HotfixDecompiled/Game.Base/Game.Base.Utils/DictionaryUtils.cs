namespace Game.Base.Utils
{
	public class DictionaryUtils
	{
		public static string GetStringByKey(Dictionary<string, object> dict, string key, string defaultValue = null)
		{
			int num = 0;
			string result;
			object value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					result = defaultValue;
					if (value != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					result = value.ToString();
					break;
				default:
					value = null;
					if (dict != null)
					{
						num = 1;
						continue;
					}
					goto IL_0035;
				case 1:
					{
						dict.TryGetValue(key, out value);
						goto IL_0035;
					}
					IL_0035:
					num = 2;
					continue;
				}
				break;
			}
			return result;
		}

		public static int GetIntByKey(Dictionary<string, object> dict, string key)
		{
			return DictionaryUtils.GetIntByKey((Dictionary<string, object>)(dict), (string)(key), (0));
		}

		public static int GetIntByKey(Dictionary<string, object> dict, string key, int defaultValue)
		{
			int num = 3;
			object value = default;
			int result;
			while (true)
			{
				switch (num)
				{
				default:
					value = null;
					if (dict != null && key != null)
					{
						num = 2;
						continue;
					}
					goto IL_0065;
				case 0:
					int.TryParse(value.ToString(), out result);
					break;
				case 2:
					dict.TryGetValue(key, out value);
					goto IL_0065;
				case 1:
					{
						result = defaultValue;
						if (value != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0065:
					num = 1;
					continue;
				}
				break;
			}
			return result;
		}

		public static bool TryGetIntByKey(Dictionary<string, object> dict, string key, ref int value)
		{
			int num = 0;
			bool result2 = default;
			int result = default;
			object value2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					result2 = (byte)(1) != 0;
					value = result;
					break;
				case 1:
					result = 0;
					if (int.TryParse(value2.ToString(), out result))
					{
						num = 2;
						continue;
					}
					break;
				default:
					result2 = (byte)(0) != 0;
					value2 = null;
					if (dict != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					if (dict.TryGetValue(key, out value2))
					{
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
			return result2;
		}

		public static uint GetUIntByKey(Dictionary<string, object> dict, string key)
		{
			int num = 2;
			uint result;
			object value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					result = (uint)(0);
					if (value != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					uint.TryParse(value.ToString(), out result);
					break;
				default:
					value = null;
					if (dict != null)
					{
						num = 1;
						continue;
					}
					goto IL_0037;
				case 1:
					{
						dict.TryGetValue(key, out value);
						goto IL_0037;
					}
					IL_0037:
					num = 0;
					continue;
				}
				break;
			}
			return result;
		}

		public static ulong GetULongByKey(Dictionary<string, object> dict, string key)
		{
			int num = 0;
			ulong result;
			object value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					result = (ulong)ExprUtility.Multiply((-1691519837), (0));
					if (value != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					dict.TryGetValue(key, out value);
					goto IL_0041;
				default:
					value = null;
					if (dict != null)
					{
						num = 2;
						continue;
					}
					goto IL_0041;
				case 3:
					{
						ulong.TryParse(value.ToString(), out result);
						break;
					}
					IL_0041:
					num = 1;
					continue;
				}
				break;
			}
			return result;
		}

		public static long GetLongByKey(Dictionary<string, object> dict, string key)
		{
			int num = 0;
			long result;
			object value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					result = ExprUtility.Multiply((-1691519837), (0));
					if (value != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					long.TryParse(value.ToString(), out result);
					break;
				default:
					value = null;
					if (dict != null)
					{
						num = 1;
						continue;
					}
					goto IL_006c;
				case 1:
					{
						dict.TryGetValue(key, out value);
						goto IL_006c;
					}
					IL_006c:
					num = 2;
					continue;
				}
				break;
			}
			return result;
		}

		public static bool TryGetBoolByKey(Dictionary<string, object> dict, string key, ref bool value)
		{
			bool result = default;
			object value2 = default;
						goto __obf_state_0_default;
			__obf_state_0_3:
				value = result;
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_0_1:
				dict.TryGetValue(key, out value2);
				goto IL_0042;
			__obf_state_0_default:
				value2 = null;
				if (dict != null)
				{
					goto __obf_state_0_1;
				}
				goto IL_0042;
			__obf_state_0_0:
				result = (byte)(0) != 0;
				if (bool.TryParse(value2.ToString(), out result))
				{
					goto __obf_state_0_3;
				}
				goto IL_0022;
			__obf_state_0_2:
				{
					return (byte)(0) != 0;
				}
			IL_0022:
				goto __obf_state_0_2;
			IL_0042:
				if (value2 != null)
				{
					goto __obf_state_0_0;
				}
				goto IL_0022;


		}

		public static bool GetBoolByKey(Dictionary<string, object> dict, string key, bool defaultValue = false)
		{
			int num = 0;
			object value = default;
			bool result;
			while (true)
			{
				switch (num)
				{
				case 2:
					bool.TryParse(value.ToString(), out result);
					break;
				case 1:
					result = defaultValue;
					if (value != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					value = null;
					if (dict != null)
					{
						num = 3;
						continue;
					}
					goto IL_002e;
				case 3:
					{
						dict.TryGetValue(key, out value);
						goto IL_002e;
					}
					IL_002e:
					num = 1;
					continue;
				}
				break;
			}
			return result;
		}

		public static List<object> GetListByKey(Dictionary<string, object> dict, string key)
		{
			int num = 0;
			List<object> result;
			object value = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					result = value as List<object>;
					break;
				case 2:
					result = null;
					if (value != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					dict.TryGetValue(key, out value);
					goto IL_004a;
				default:
					{
						value = null;
						if (dict != null)
						{
							num = 1;
							continue;
						}
						goto IL_004a;
					}
					IL_004a:
					num = 2;
					continue;
				}
				break;
			}
			return result;
		}

		public static Dictionary<string, object> GetDictionaryByKey(Dictionary<string, object> dict, string key)
		{
			int num = 3;
			Dictionary<string, object> result;
			object value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					result = null;
					if (value != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					result = value as Dictionary<string, object>;
					break;
				default:
					value = null;
					if (dict != null)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 0:
					{
						dict.TryGetValue(key, out value);
						goto IL_0026;
					}
					IL_0026:
					num = 1;
					continue;
				}
				break;
			}
			return result;
		}

		public static bool GetBoolByKey(Dictionary<string, bool> dict, string key, bool defaultValue)
		{
			if (dict != null)
			{
				switch (0)
				{
				}
				if (dict.TryGetValue(key, out var value))
				{
					return value;
				}
			}
			return defaultValue;
		}
	}
}
