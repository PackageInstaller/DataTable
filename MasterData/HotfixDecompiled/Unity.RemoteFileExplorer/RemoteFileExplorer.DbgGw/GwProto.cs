namespace RemoteFileExplorer.DbgGw
{
	public static class GwProto
	{
		public const int HeaderSize = 24;

		public const int MacSize = 16;

		public const ushort Magic = 18262;

		public const byte Version = 2;

		public const byte FlagMac = 1;

		public const int ChunkHeaderSize = 24;

		public const string Audience = "vgdbg-gw";

		private static readonly byte[] Label = Encoding.ASCII.GetBytes("vgdbg2");

		private static readonly Regex IdentRe = new Regex("^[A-Za-z0-9._:@-]{1,128}$");

		private static readonly Regex JtiRe = new Regex("^[A-Za-z0-9_-]{8,64}$");

		private static readonly Regex B64uRe = new Regex("^[A-Za-z0-9_-]*$");

		public static bool ValidIdent(string s)
		{
			if (s != null)
			{
				return IdentRe.IsMatch(s);
			}
			return false;
		}

		public static bool ValidJti(string s)
		{
			if (s != null)
			{
				return JtiRe.IsMatch(s);
			}
			return false;
		}

		public static void PutU16(byte[] b, int o, ushort v)
		{
			b[o] = (byte)v;
			b[o + 1] = (byte)(v >> 8);
		}

		public static void PutU32(byte[] b, int o, uint v)
		{
			for (int i = 0; i < 4; i++)
			{
				b[o + i] = (byte)(v >> 8 * i);
			}
		}

		public static void PutU64(byte[] b, int o, ulong v)
		{
			for (int i = 0; i < 8; i++)
			{
				b[o + i] = (byte)(v >> 8 * i);
			}
		}

		public static ushort U16(byte[] b, int o)
		{
			return (ushort)(b[o] | (b[o + 1] << 8));
		}

		public static uint U32(byte[] b, int o)
		{
			return (uint)(b[o] | (b[o + 1] << 8) | (b[o + 2] << 16) | (b[o + 3] << 24));
		}

		public static ulong U64(byte[] b, int o)
		{
			return U32(b, o) | ((ulong)U32(b, o + 4) << 32);
		}

		public static byte[] Encode(ushort type, byte[] body, int bodyOffset, int bodyLen, uint stream, uint seq, HMACSHA256 mac)
		{
			int num = 24 + bodyLen + ((mac != null) ? 16 : 0);
			byte[] array = new byte[num];
			PutU32(array, 0, (uint)num);
			PutU16(array, 4, 18262);
			array[6] = 2;
			array[7] = ((mac != null) ? ((byte)1) : ((byte)0));
			PutU16(array, 8, type);
			PutU16(array, 10, 0);
			PutU32(array, 12, seq);
			PutU32(array, 16, stream);
			PutU32(array, 20, 0u);
			if (bodyLen > 0)
			{
				Buffer.BlockCopy(body, bodyOffset, array, 24, bodyLen);
			}
			if (mac != null)
			{
				Buffer.BlockCopy(mac.ComputeHash(array, 0, 24 + bodyLen), 0, array, 24 + bodyLen, 16);
			}
			return array;
		}

		public static byte[] Lp(params object[] parts)
		{
			int num = 0;
			byte[][] array = new byte[parts.Length][];
			for (int i = 0; i < parts.Length; i++)
			{
				array[i] = (parts[i] as byte[]) ?? Encoding.UTF8.GetBytes((string)parts[i]);
				num += 4 + array[i].Length;
			}
			byte[] array2 = new byte[num];
			int num2 = 0;
			byte[][] array3 = array;
			foreach (byte[] array4 in array3)
			{
				PutU32(array2, num2, (uint)array4.Length);
				Buffer.BlockCopy(array4, 0, array2, num2 + 4, array4.Length);
				num2 += 4 + array4.Length;
			}
			return array2;
		}

		public static byte[] Hm(byte[] key, byte[] msg)
		{
			using HMACSHA256 hMACSHA = new HMACSHA256(key);
			return hMACSHA.ComputeHash(msg);
		}

		public static byte[] SessionKey(byte[] baseKey, string role, string ident, byte[] sn, byte[] cn)
		{
			return Hm(baseKey, Lp(Label, "sk", role, ident, sn, cn));
		}

		public static void Proofs(byte[] sk, out byte[] cp, out byte[] sp)
		{
			cp = Hm(sk, Lp(Label, "auth", "c2s"));
			sp = Hm(sk, Lp(Label, "auth", "s2c"));
		}

		public static void DirKeys(byte[] sk, out byte[] c2s, out byte[] s2c)
		{
			c2s = Hm(sk, Lp(Label, "mac", "c2s"));
			s2c = Hm(sk, Lp(Label, "mac", "s2c"));
		}

		public static bool FixedEquals(byte[] a, int ao, byte[] b, int bo, int n)
		{
			if (a == null || b == null || ao + n > a.Length || bo + n > b.Length)
			{
				return false;
			}
			int num = 0;
			for (int i = 0; i < n; i++)
			{
				num |= a[ao + i] ^ b[bo + i];
			}
			return num == 0;
		}

		public static bool FixedEquals(byte[] a, byte[] b)
		{
			if (a != null && b != null && a.Length == b.Length)
			{
				return FixedEquals(a, 0, b, 0, a.Length);
			}
			return false;
		}

		public static string B64u(byte[] data)
		{
			return Convert.ToBase64String(data).TrimEnd('=').Replace('+', '-')
				.Replace('/', '_');
		}

		public static byte[] B64uDec(string s)
		{
			if (s == null || !B64uRe.IsMatch(s))
			{
				throw new FormatException("bad base64url");
			}
			string text = s.Replace('-', '+').Replace('_', '/');
			switch (text.Length % 4)
			{
			case 2:
				text += "==";
				break;
			case 3:
				text += "=";
				break;
			case 1:
				throw new FormatException("bad base64url length");
			}
			return Convert.FromBase64String(text);
		}

		public static byte[] Random(int n)
		{
			byte[] array = new byte[n];
			using RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create();
			randomNumberGenerator.GetBytes(array);
			return array;
		}

		public static byte[] PackChunk(uint fileIdx, uint chunkIdx, uint chunkTotal, ulong offset, byte[] data, int dataOffset, int len)
		{
			byte[] array = new byte[24 + len];
			PutU32(array, 0, fileIdx);
			PutU32(array, 4, chunkIdx);
			PutU32(array, 8, chunkTotal);
			PutU64(array, 12, offset);
			PutU32(array, 20, (uint)len);
			Buffer.BlockCopy(data, dataOffset, array, 24, len);
			return array;
		}

		public static bool TryUnpackChunk(byte[] body, out uint fileIdx, out uint chunkIdx, out uint chunkTotal, out ulong offset, out int dataLen)
		{
			fileIdx = (chunkIdx = (chunkTotal = 0u));
			offset = 0uL;
			dataLen = 0;
			if (body == null || body.Length < 24)
			{
				return false;
			}
			fileIdx = U32(body, 0);
			chunkIdx = U32(body, 4);
			chunkTotal = U32(body, 8);
			offset = U64(body, 12);
			uint num = U32(body, 20);
			if (24L + (long)num != body.Length)
			{
				return false;
			}
			dataLen = (int)num;
			return true;
		}
	}
}
