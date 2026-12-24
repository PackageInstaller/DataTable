namespace Patch
{
	public static class GameCfgCrypto
	{
		public enum VerifyResult
		{
			NotEncrypted,
			Ok,
			KeyMismatch
		}

		public const string GameCfgRootPrefix = "GameCfg/";

		private static readonly string[] NotEncryptedDirs = new string[4] { "AnimData", "AnimMeta", "AnimBlend", "BAnimation" };

		private const string EncryptedExtension = ".bytes";

		private static readonly byte[] Magic = new byte[8] { 86, 71, 67, 69, 1, 0, 0, 0 };

		public const int HeaderSize = 16;

		private const ulong KeySalt = 11400714819323198485uL;

		private const int KeyStreamSize = 128;

		public static bool IsGameCfgKey(string relativePath)
		{
			if (WrappersManagerImpl.IsPatched(166))
			{
				return WrappersManagerImpl.GetPatch(166).__Gen_Wrap_14(relativePath);
			}
			if (!string.IsNullOrEmpty(relativePath) && relativePath.Length > "GameCfg/".Length)
			{
				return relativePath.StartsWith("GameCfg/", StringComparison.Ordinal);
			}
			return false;
		}

		public static bool ShouldEncrypt(string path)
		{
			if (WrappersManagerImpl.IsPatched(167))
			{
				return WrappersManagerImpl.GetPatch(167).__Gen_Wrap_14(path);
			}
			if (string.IsNullOrEmpty(path))
			{
				return false;
			}
			string text = Normalize(path);
			if (text.Length == 0)
			{
				return false;
			}
			if (!text.EndsWith(".bytes", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			int num = text.IndexOf('/');
			if (num <= 0)
			{
				return true;
			}
			for (int i = 0; i < NotEncryptedDirs.Length; i++)
			{
				string text2 = NotEncryptedDirs[i];
				if (num == text2.Length && string.Compare(text, 0, text2, 0, text2.Length, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return false;
				}
			}
			return true;
		}

		public static bool IsEncrypted(byte[] data)
		{
			if (WrappersManagerImpl.IsPatched(169))
			{
				return WrappersManagerImpl.GetPatch(169).__Gen_Wrap_14(data);
			}
			if (data == null || data.Length < 16)
			{
				return false;
			}
			for (int i = 0; i < Magic.Length; i++)
			{
				if (data[i] != Magic[i])
				{
					return false;
				}
			}
			return true;
		}

		public static byte[] MaybeDecrypt(string relativePath, byte[] data)
		{
			if (WrappersManagerImpl.IsPatched(170))
			{
				return WrappersManagerImpl.GetPatch(170).__Gen_Wrap_40(relativePath, data);
			}
			if (data == null || data.Length < 16)
			{
				return data;
			}
			if (!IsGameCfgKey(relativePath) || !ShouldEncrypt(relativePath))
			{
				return data;
			}
			return TryDecrypt(data);
		}

		public static byte[] TryDecrypt(byte[] data)
		{
			if (WrappersManagerImpl.IsPatched(171))
			{
				return WrappersManagerImpl.GetPatch(171).__Gen_Wrap_30(data);
			}
			if (!IsEncrypted(data))
			{
				return data;
			}
			ulong num = 0uL;
			for (int i = 0; i < 8; i++)
			{
				num |= (ulong)data[Magic.Length + i] << i * 8;
			}
			int num2 = data.Length - 16;
			byte[] array = new byte[num2];
			Buffer.BlockCopy(data, 16, array, 0, num2);
			byte[] array2 = BuildKeyStream(num);
			for (int j = 0; j < num2; j++)
			{
				array[j] ^= array2[j % 128];
			}
			return array;
		}

		public static VerifyResult DecryptAndVerify(string relativePath, byte[] data, out byte[] plain)
		{
			if (WrappersManagerImpl.IsPatched(173))
			{
				return WrappersManagerImpl.GetPatch(173).__Gen_Wrap_50(relativePath, data, out plain);
			}
			if (!IsEncrypted(data))
			{
				plain = data;
				return VerifyResult.NotEncrypted;
			}
			ulong num = 0uL;
			for (int i = 0; i < 8; i++)
			{
				num |= (ulong)data[Magic.Length + i] << i * 8;
			}
			plain = TryDecrypt(data);
			if (DeriveKey(plain, relativePath) != num)
			{
				return VerifyResult.KeyMismatch;
			}
			return VerifyResult.Ok;
		}

		public static byte[] Encrypt(byte[] plain, string relativeFromGameCfg)
		{
			if (WrappersManagerImpl.IsPatched(175))
			{
				return WrappersManagerImpl.GetPatch(175).__Gen_Wrap_40(plain, relativeFromGameCfg);
			}
			if (plain == null)
			{
				return null;
			}
			if (IsEncrypted(plain))
			{
				return plain;
			}
			ulong num = DeriveKey(plain, relativeFromGameCfg);
			byte[] array = new byte[16 + plain.Length];
			Buffer.BlockCopy(Magic, 0, array, 0, Magic.Length);
			for (int i = 0; i < 8; i++)
			{
				array[Magic.Length + i] = (byte)((num >> i * 8) & 0xFF);
			}
			byte[] array2 = BuildKeyStream(num);
			for (int j = 0; j < plain.Length; j++)
			{
				array[16 + j] = (byte)(plain[j] ^ array2[j % 128]);
			}
			return array;
		}

		public static bool CopyOrEncryptFile(string sourcePath, string destPath, string relativeFromGameCfg)
		{
			if (WrappersManagerImpl.IsPatched(176))
			{
				return WrappersManagerImpl.GetPatch(176).__Gen_Wrap_51(sourcePath, destPath, relativeFromGameCfg);
			}
			if (!ShouldEncrypt(relativeFromGameCfg))
			{
				File.Copy(sourcePath, destPath, overwrite: true);
				return false;
			}
			byte[] bytes = Encrypt(File.ReadAllBytes(sourcePath), relativeFromGameCfg);
			if (File.Exists(destPath))
			{
				FileAttributes attributes = File.GetAttributes(destPath);
				if ((attributes & FileAttributes.ReadOnly) != 0)
				{
					File.SetAttributes(destPath, attributes & ~FileAttributes.ReadOnly);
				}
			}
			File.WriteAllBytes(destPath, bytes);
			return true;
		}

		private static ulong DeriveKey(byte[] plain, string relativeFromGameCfg)
		{
			if (WrappersManagerImpl.IsPatched(174))
			{
				return WrappersManagerImpl.GetPatch(174).__Gen_Wrap_49(plain, relativeFromGameCfg);
			}
			ulong num = 14695981039346656037uL;
			string text = Normalize(relativeFromGameCfg ?? string.Empty);
			for (int i = 0; i < text.Length; i++)
			{
				char c = char.ToLowerInvariant(text[i]);
				num = (num ^ (byte)(c & 0xFF)) * 1099511628211L;
				num = (num ^ (byte)(((int)c >> 8) & 0xFF)) * 1099511628211L;
			}
			ulong num2 = (ulong)(-3750763034362895579L ^ plain.Length);
			int num3 = ((plain.Length <= 4096) ? 1 : (plain.Length / 4096));
			for (int j = 0; j < plain.Length; j += num3)
			{
				num2 = (num2 ^ plain[j]) * 1099511628211L;
			}
			ulong num4 = num ^ num2 ^ 0x9E3779B97F4A7C15uL;
			if (num4 != 0L)
			{
				return num4;
			}
			return 11400714819323198485uL;
		}

		private static byte[] BuildKeyStream(ulong mainKey)
		{
			if (WrappersManagerImpl.IsPatched(172))
			{
				return WrappersManagerImpl.GetPatch(172).__Gen_Wrap_48(mainKey);
			}
			byte[] array = new byte[128];
			for (int i = 0; i < 4; i++)
			{
				ulong num = (ulong)(255L << i * 8);
				ulong num2 = mainKey & num;
				ulong num3 = mainKey & ~num;
				for (int j = 0; j < 4; j++)
				{
					ulong num4 = (ulong)(255L << (7 - j) * 8);
					ulong num5 = mainKey & num4;
					ulong num6 = num3 & ~num4;
					int num7 = (7 - j - i) * 8;
					ulong num8 = ((num7 >= 0) ? (num6 | (num5 >> num7) | (num2 << num7)) : (num6 | (num5 << -num7) | (num2 >> -num7)));
					for (int k = 0; k < 8; k++)
					{
						array[(i * 4 + j) * 8 + k] = (byte)((num8 >> k * 8) & 0xFF);
					}
				}
			}
			return array;
		}

		private static string Normalize(string path)
		{
			if (WrappersManagerImpl.IsPatched(168))
			{
				return WrappersManagerImpl.GetPatch(168).__Gen_Wrap_8(path);
			}
			string text = path.Replace('\\', '/').Trim().TrimStart('/');
			while (text.StartsWith("./", StringComparison.Ordinal))
			{
				text = text.Substring(2);
			}
			if (text.StartsWith("GameCfg/", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring("GameCfg/".Length);
			}
			return text.Trim('/');
		}
	}
}
