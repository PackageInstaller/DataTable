namespace Patch
{
	public static class DllPackCrypto
	{
		public enum Source
		{
			Placeholder,
			Dolphin
		}

		public const int KeyLength = 32;

		private const int KeystreamSize = 4096;

		private static readonly byte[] s_placeholderKey = new byte[32]
		{
			0, 17, 34, 51, 68, 85, 102, 119, 136, 153,
			170, 187, 204, 221, 238, 255, 15, 30, 45, 60,
			75, 90, 105, 120, 135, 150, 165, 180, 195, 210,
			225, 240
		};

		private static byte[] s_rawKey = s_placeholderKey;

		private static byte[] s_derivedKey;

		public static Source KeySource { get; private set; } = Source.Placeholder;

		public static bool KeyReady
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(125))
				{
					return WrappersManagerImpl.GetPatch(125).__Gen_Wrap_34();
				}
				return KeySource == Source.Dolphin;
			}
		}

		public static bool SetKey(byte[] key)
		{
			if (WrappersManagerImpl.IsPatched(140))
			{
				return WrappersManagerImpl.GetPatch(140).__Gen_Wrap_14(key);
			}
			if (key == null || key.Length != 32)
			{
				PatchLog.Error($"[DllPackCrypto] 密钥长度非法，期望 {32} 字节，" + $"实际 {key?.Length ?? (-1)}，沿用原密钥");
				return false;
			}
			bool flag = s_rawKey != null && s_rawKey.Length == key.Length;
			if (flag)
			{
				for (int i = 0; i < key.Length; i++)
				{
					if (s_rawKey[i] != key[i])
					{
						flag = false;
						break;
					}
				}
			}
			s_rawKey = (byte[])key.Clone();
			s_derivedKey = null;
			KeySource = Source.Dolphin;
			if (!flag)
			{
				DllPackLoader.Reset();
			}
			PatchLog.Info($"[DllPackCrypto] 已装入下发密钥, changed={!flag}");
			return true;
		}

		public static void Transform(byte[] buffer, int offset, int length)
		{
			if (WrappersManagerImpl.IsPatched(120))
			{
				WrappersManagerImpl.GetPatch(120).__Gen_Wrap_32(buffer, offset, length);
			}
			else if (buffer != null && length > 0)
			{
				byte[] keystream = GetKeystream();
				for (int i = 0; i < length; i++)
				{
					buffer[offset + i] ^= keystream[i % 4096];
				}
			}
		}

		public static void TransformWith(byte[] key, byte[] buffer, int offset, int length)
		{
			if (WrappersManagerImpl.IsPatched(134))
			{
				WrappersManagerImpl.GetPatch(134).__Gen_Wrap_39(key, buffer, offset, length);
			}
			else if (buffer != null && length > 0)
			{
				if (key == null || key.Length != 32)
				{
					throw new ArgumentException($"密钥必须为 {32} 字节");
				}
				byte[] array = DeriveKeystream(Derive(key));
				for (int i = 0; i < length; i++)
				{
					buffer[offset + i] ^= array[i % 4096];
				}
			}
		}

		private static byte[] GetKeystream()
		{
			if (WrappersManagerImpl.IsPatched(121))
			{
				return WrappersManagerImpl.GetPatch(121).__Gen_Wrap_31();
			}
			if (s_derivedKey == null)
			{
				s_derivedKey = DeriveKeystream(Derive(s_rawKey));
			}
			return s_derivedKey;
		}

		private static byte[] Derive(byte[] rawKey)
		{
			if (WrappersManagerImpl.IsPatched(122))
			{
				return WrappersManagerImpl.GetPatch(122).__Gen_Wrap_30(rawKey);
			}
			using SHA256 sHA = SHA256.Create();
			return sHA.ComputeHash(rawKey);
		}

		private static byte[] DeriveKeystream(byte[] key)
		{
			if (WrappersManagerImpl.IsPatched(123))
			{
				return WrappersManagerImpl.GetPatch(123).__Gen_Wrap_30(key);
			}
			byte[] array = new byte[4096];
			using HMACSHA256 hMACSHA = new HMACSHA256(key);
			byte[] array2 = new byte[4];
			int num = 0;
			uint num2 = 0u;
			while (num < 4096)
			{
				array2[0] = (byte)(num2 >> 24);
				array2[1] = (byte)(num2 >> 16);
				array2[2] = (byte)(num2 >> 8);
				array2[3] = (byte)num2;
				byte[] array3 = hMACSHA.ComputeHash(array2);
				int num3 = Math.Min(array3.Length, 4096 - num);
				Buffer.BlockCopy(array3, 0, array, num, num3);
				num += num3;
				num2++;
			}
			return array;
		}

		public static byte[] ParseHexKey(string hex)
		{
			if (WrappersManagerImpl.IsPatched(143))
			{
				return WrappersManagerImpl.GetPatch(143).__Gen_Wrap_30(hex);
			}
			byte[] array = PatchCustomConfig.HexToBytes(hex);
			if (array == null || array.Length != 32)
			{
				return null;
			}
			return array;
		}
	}
}
