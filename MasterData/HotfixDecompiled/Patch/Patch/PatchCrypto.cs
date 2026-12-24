namespace Patch
{
	public static class PatchCrypto
	{
		public const string Prefix = "VG1:";

		private const string Passphrase = "VGame#AB@2026$HdrKey";

		private const int NonceLen = 8;

		private const int TagLen = 8;

		private static readonly byte[] s_magic = new byte[3] { 86, 71, 49 };

		private static byte[] s_key;

		private static byte[] GetKey()
		{
			if (WrappersManagerImpl.IsPatched(184))
			{
				return WrappersManagerImpl.GetPatch(184).__Gen_Wrap_31();
			}
			if (s_key == null)
			{
				using SHA256 sHA = SHA256.Create();
				s_key = sHA.ComputeHash(Encoding.UTF8.GetBytes("VGame#AB@2026$HdrKey"));
			}
			return s_key;
		}

		public static bool IsEncrypted(string text)
		{
			if (WrappersManagerImpl.IsPatched(189))
			{
				return WrappersManagerImpl.GetPatch(189).__Gen_Wrap_14(text);
			}
			if (!string.IsNullOrEmpty(text))
			{
				return text.Trim().StartsWith("VG1:", StringComparison.Ordinal);
			}
			return false;
		}

		public static bool TryDecrypt(string cipherText, out string plainText)
		{
			if (WrappersManagerImpl.IsPatched(190))
			{
				return WrappersManagerImpl.GetPatch(190).__Gen_Wrap_54(cipherText, out plainText);
			}
			plainText = null;
			if (string.IsNullOrEmpty(cipherText))
			{
				return false;
			}
			string text = cipherText.Trim();
			if (!text.StartsWith("VG1:", StringComparison.Ordinal))
			{
				return false;
			}
			byte[] array;
			try
			{
				array = FromBase64Url(text.Substring("VG1:".Length));
			}
			catch (Exception)
			{
				return false;
			}
			if (array == null || array.Length < 16)
			{
				return false;
			}
			int num = array.Length - 8 - 8;
			byte[] array2 = new byte[8];
			Buffer.BlockCopy(array, 0, array2, 0, 8);
			byte[] array3 = new byte[num];
			Buffer.BlockCopy(array, 8, array3, 0, num);
			byte[] key = GetKey();
			byte[] array4 = ComputeTag(key, array2, array3);
			bool flag = true;
			for (int i = 0; i < 8; i++)
			{
				flag &= array[8 + num + i] == array4[i];
			}
			if (!flag)
			{
				return false;
			}
			byte[] bytes = XorKeystream(key, array2, array3);
			try
			{
				plainText = Encoding.UTF8.GetString(bytes);
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}

		[IDTag(1)]
		public static string Encrypt(string plainText)
		{
			if (WrappersManagerImpl.IsPatched(182))
			{
				return WrappersManagerImpl.GetPatch(182).__Gen_Wrap_8(plainText);
			}
			if (plainText == null)
			{
				throw new ArgumentNullException("plainText");
			}
			byte[] array = new byte[8];
			using (RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create())
			{
				randomNumberGenerator.GetBytes(array);
			}
			return Encrypt(plainText, array);
		}

		[IDTag(0)]
		internal static string Encrypt(string plainText, byte[] nonce)
		{
			if (WrappersManagerImpl.IsPatched(183))
			{
				return WrappersManagerImpl.GetPatch(183).__Gen_Wrap_2(plainText, nonce);
			}
			byte[] key = GetKey();
			byte[] array = XorKeystream(key, nonce, Encoding.UTF8.GetBytes(plainText));
			byte[] src = ComputeTag(key, nonce, array);
			byte[] array2 = new byte[8 + array.Length + 8];
			Buffer.BlockCopy(nonce, 0, array2, 0, 8);
			Buffer.BlockCopy(array, 0, array2, 8, array.Length);
			Buffer.BlockCopy(src, 0, array2, 8 + array.Length, 8);
			return "VG1:" + ToBase64Url(array2);
		}

		private static byte[] ComputeTag(byte[] key, byte[] nonce, byte[] cipher)
		{
			if (WrappersManagerImpl.IsPatched(186))
			{
				return WrappersManagerImpl.GetPatch(186).__Gen_Wrap_53(key, nonce, cipher);
			}
			byte[] array = new byte[s_magic.Length + nonce.Length + cipher.Length];
			Buffer.BlockCopy(s_magic, 0, array, 0, s_magic.Length);
			Buffer.BlockCopy(nonce, 0, array, s_magic.Length, nonce.Length);
			Buffer.BlockCopy(cipher, 0, array, s_magic.Length + nonce.Length, cipher.Length);
			using HMACSHA256 hMACSHA = new HMACSHA256(key);
			byte[] src = hMACSHA.ComputeHash(array);
			byte[] array2 = new byte[8];
			Buffer.BlockCopy(src, 0, array2, 0, 8);
			return array2;
		}

		private static byte[] XorKeystream(byte[] key, byte[] nonce, byte[] data)
		{
			if (WrappersManagerImpl.IsPatched(185))
			{
				return WrappersManagerImpl.GetPatch(185).__Gen_Wrap_53(key, nonce, data);
			}
			byte[] array = new byte[data.Length];
			if (data.Length == 0)
			{
				return array;
			}
			using HMACSHA256 hMACSHA = new HMACSHA256(key);
			byte[] array2 = new byte[nonce.Length + 4];
			Buffer.BlockCopy(nonce, 0, array2, 0, nonce.Length);
			int num = 0;
			uint num2 = 0u;
			while (num < data.Length)
			{
				array2[nonce.Length] = (byte)(num2 >> 24);
				array2[nonce.Length + 1] = (byte)(num2 >> 16);
				array2[nonce.Length + 2] = (byte)(num2 >> 8);
				array2[nonce.Length + 3] = (byte)num2;
				byte[] array3 = hMACSHA.ComputeHash(array2);
				int num3 = Math.Min(array3.Length, data.Length - num);
				for (int i = 0; i < num3; i++)
				{
					array[num + i] = (byte)(data[num + i] ^ array3[i]);
				}
				num += num3;
				num2++;
			}
			return array;
		}

		private static string ToBase64Url(byte[] raw)
		{
			if (WrappersManagerImpl.IsPatched(187))
			{
				return WrappersManagerImpl.GetPatch(187).__Gen_Wrap_8(raw);
			}
			return Convert.ToBase64String(raw).TrimEnd('=').Replace('+', '-')
				.Replace('/', '_');
		}

		private static byte[] FromBase64Url(string text)
		{
			if (WrappersManagerImpl.IsPatched(191))
			{
				return WrappersManagerImpl.GetPatch(191).__Gen_Wrap_30(text);
			}
			string text2 = text.Replace('-', '+').Replace('_', '/');
			switch (text2.Length % 4)
			{
			case 2:
				text2 += "==";
				break;
			case 3:
				text2 += "=";
				break;
			case 1:
				return null;
			}
			return Convert.FromBase64String(text2);
		}
	}
}
