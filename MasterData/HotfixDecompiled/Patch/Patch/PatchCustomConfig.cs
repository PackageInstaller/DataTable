namespace Patch
{
	public static class PatchCustomConfig
	{
		private const string CustomTokenKey = "token";

		private const string CustomTokenKeyAlt = "t";

		public static Dictionary<string, object> ParseCustomDic(string userDefineStr)
		{
			if (WrappersManagerImpl.IsPatched(330))
			{
				return WrappersManagerImpl.GetPatch(330).__Gen_Wrap_90(userDefineStr);
			}
			if (string.IsNullOrEmpty(userDefineStr))
			{
				return null;
			}
			try
			{
				UpdateUserDefinedContent updateUserDefinedContent = JsonUtility.FromJson<UpdateUserDefinedContent>(userDefineStr);
				if (updateUserDefinedContent == null || string.IsNullOrEmpty(updateUserDefinedContent.m_custom_str))
				{
					return null;
				}
				return ParseCustomStr(updateUserDefinedContent.m_custom_str);
			}
			catch (Exception ex)
			{
				PatchLog.Error("[PatchCustomConfig] 解析 m_custom_str 失败: " + ex.Message);
				return null;
			}
		}

		private static Dictionary<string, object> ParseCustomStr(string text)
		{
			if (WrappersManagerImpl.IsPatched(331))
			{
				return WrappersManagerImpl.GetPatch(331).__Gen_Wrap_90(text);
			}
			string text2 = text.Trim();
			if (PatchCrypto.IsEncrypted(text2))
			{
				if (!PatchCrypto.TryDecrypt(text2, out var plainText))
				{
					PatchLog.Error("[PatchCustomConfig] m_custom_str 解密失败（密钥不匹配或密文被篡改）");
					return null;
				}
				return Json.Deserialize(plainText) as Dictionary<string, object>;
			}
			if (!(Json.Deserialize(text2) is Dictionary<string, object> dictionary))
			{
				return null;
			}
			if (!dictionary.TryGetValue("token", out var value) || value == null)
			{
				dictionary.TryGetValue("t", out value);
			}
			string text3 = value?.ToString();
			if (!PatchCrypto.IsEncrypted(text3))
			{
				return dictionary;
			}
			if (!PatchCrypto.TryDecrypt(text3, out var plainText2))
			{
				PatchLog.Error("[PatchCustomConfig] token 解密失败（密钥不匹配或密文被篡改）");
				return null;
			}
			if (!(Json.Deserialize(plainText2) is Dictionary<string, object> dictionary2))
			{
				PatchLog.Error("[PatchCustomConfig] token 解出的内容不是 json 对象");
				return null;
			}
			dictionary.Remove("token");
			dictionary.Remove("t");
			foreach (KeyValuePair<string, object> item in dictionary2)
			{
				dictionary[item.Key] = item.Value;
			}
			return dictionary;
		}

		public static string GetString(Dictionary<string, object> dic, string key)
		{
			if (WrappersManagerImpl.IsPatched(333))
			{
				return WrappersManagerImpl.GetPatch(333).__Gen_Wrap_2(dic, key);
			}
			if (dic == null || !dic.TryGetValue(key, out var value) || value == null)
			{
				return null;
			}
			return value.ToString();
		}

		public static bool TryGetBool(Dictionary<string, object> dic, string key, out bool value)
		{
			if (WrappersManagerImpl.IsPatched(332))
			{
				return WrappersManagerImpl.GetPatch(332).__Gen_Wrap_91(dic, key, out value);
			}
			value = false;
			string text = GetString(dic, key);
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			value = text == "true";
			return true;
		}

		public static byte[] HexToBytes(string hex)
		{
			if (WrappersManagerImpl.IsPatched(144))
			{
				return WrappersManagerImpl.GetPatch(144).__Gen_Wrap_30(hex);
			}
			if (string.IsNullOrEmpty(hex))
			{
				return null;
			}
			string text = hex.Trim();
			if ((text.Length & 1) != 0)
			{
				return null;
			}
			byte[] array = new byte[text.Length / 2];
			for (int i = 0; i < array.Length; i++)
			{
				int num = HexVal(text[i * 2]);
				int num2 = HexVal(text[i * 2 + 1]);
				if (num < 0 || num2 < 0)
				{
					return null;
				}
				array[i] = (byte)((num << 4) | num2);
			}
			return array;
		}

		private static int HexVal(char c)
		{
			if (WrappersManagerImpl.IsPatched(145))
			{
				return WrappersManagerImpl.GetPatch(145).__Gen_Wrap_44(c);
			}
			if (c >= '0' && c <= '9')
			{
				return c - 48;
			}
			if (c >= 'a' && c <= 'f')
			{
				return c - 97 + 10;
			}
			if (c >= 'A' && c <= 'F')
			{
				return c - 65 + 10;
			}
			return -1;
		}
	}
}
