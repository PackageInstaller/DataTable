namespace Patch
{
	public static class HotUpdateConfig
	{
		public const string AotConfigFileName = "816ec50082a393cd7d4baa452476f6c5.bytes";

		public const string LoadOrderFileName = "a9eeeec9693252e4e8ebd112c488997d.bytes";

		public const string LegacyAotConfigFileName = "AOTConfig.bytes";

		public const string LegacyLoadOrderFileName = "HotUpdateDllConfig.bytes";

		public const string LegacyMacroConfigFileName = "MacroConfig.bytes";

		public static byte[] EncryptToBytes(string plainText)
		{
			if (WrappersManagerImpl.IsPatched(181))
			{
				return WrappersManagerImpl.GetPatch(181).__Gen_Wrap_30(plainText);
			}
			if (plainText == null)
			{
				plainText = string.Empty;
			}
			return Encoding.UTF8.GetBytes(PatchCrypto.Encrypt(plainText));
		}

		public static string DecryptToText(byte[] raw)
		{
			if (WrappersManagerImpl.IsPatched(188))
			{
				return WrappersManagerImpl.GetPatch(188).__Gen_Wrap_8(raw);
			}
			if (raw == null || raw.Length == 0)
			{
				return string.Empty;
			}
			string text = Encoding.UTF8.GetString(raw).TrimStart('\ufeff');
			if (!PatchCrypto.IsEncrypted(text))
			{
				return text;
			}
			if (PatchCrypto.TryDecrypt(text, out var plainText))
			{
				return plainText;
			}
			PatchLog.Error("[HotUpdateConfig] 配置解密失败（密钥不匹配或文件损坏）");
			return null;
		}

		public static List<string> ParseAssemblyNames(byte[] raw)
		{
			if (WrappersManagerImpl.IsPatched(192))
			{
				return WrappersManagerImpl.GetPatch(192).__Gen_Wrap_0(raw);
			}
			List<string> list = new List<string>();
			string text = DecryptToText(raw);
			if (string.IsNullOrEmpty(text))
			{
				return list;
			}
			string[] array = text.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = array[i].Trim().Trim('\ufeff');
				if (text2.Length > 0)
				{
					list.Add(text2);
				}
			}
			return list;
		}
	}
}
