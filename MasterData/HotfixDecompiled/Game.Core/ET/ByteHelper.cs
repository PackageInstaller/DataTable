namespace ET
{
	public static class ByteHelper
	{
		[IDTag(0)]
		public static string ToHex(this byte b)
		{
			if (WrappersManagerImpl.IsPatched(392))
			{
				return WrappersManagerImpl.GetPatch(392).__Gen_Wrap_151(b);
			}
			return b.ToString("X2");
		}

		[IDTag(1)]
		public static string ToHex(this byte[] bytes)
		{
			if (WrappersManagerImpl.IsPatched(393))
			{
				return WrappersManagerImpl.GetPatch(393).__Gen_Wrap_7(bytes);
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte b in bytes)
			{
				stringBuilder.Append(b.ToString("X2"));
			}
			return stringBuilder.ToString();
		}

		[IDTag(2)]
		public static string ToHex(this byte[] bytes, string format)
		{
			if (WrappersManagerImpl.IsPatched(394))
			{
				return WrappersManagerImpl.GetPatch(394).__Gen_Wrap_16(bytes, format);
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte b in bytes)
			{
				stringBuilder.Append(b.ToString(format));
			}
			return stringBuilder.ToString();
		}

		[IDTag(3)]
		public static string ToHex(this byte[] bytes, int offset, int count)
		{
			if (WrappersManagerImpl.IsPatched(395))
			{
				return WrappersManagerImpl.GetPatch(395).__Gen_Wrap_152(bytes, offset, count);
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = offset; i < offset + count; i++)
			{
				stringBuilder.Append(bytes[i].ToString("X2"));
			}
			return stringBuilder.ToString();
		}

		[IDTag(0)]
		public static string ToStr(this byte[] bytes)
		{
			if (WrappersManagerImpl.IsPatched(396))
			{
				return WrappersManagerImpl.GetPatch(396).__Gen_Wrap_7(bytes);
			}
			return Encoding.Default.GetString(bytes);
		}

		[IDTag(1)]
		public static string ToStr(this byte[] bytes, int index, int count)
		{
			if (WrappersManagerImpl.IsPatched(397))
			{
				return WrappersManagerImpl.GetPatch(397).__Gen_Wrap_152(bytes, index, count);
			}
			return Encoding.Default.GetString(bytes, index, count);
		}

		[IDTag(0)]
		public static string Utf8ToStr(this byte[] bytes)
		{
			if (WrappersManagerImpl.IsPatched(398))
			{
				return WrappersManagerImpl.GetPatch(398).__Gen_Wrap_7(bytes);
			}
			return Encoding.UTF8.GetString(bytes);
		}

		[IDTag(1)]
		public static string Utf8ToStr(this byte[] bytes, int index, int count)
		{
			if (WrappersManagerImpl.IsPatched(399))
			{
				return WrappersManagerImpl.GetPatch(399).__Gen_Wrap_152(bytes, index, count);
			}
			return Encoding.UTF8.GetString(bytes, index, count);
		}

		[IDTag(0)]
		public static void WriteTo(this byte[] bytes, int offset, uint num)
		{
			if (WrappersManagerImpl.IsPatched(400))
			{
				WrappersManagerImpl.GetPatch(400).__Gen_Wrap_153(bytes, offset, num);
				return;
			}
			bytes[offset] = (byte)(num & 0xFF);
			bytes[offset + 1] = (byte)((num & 0xFF00) >> 8);
			bytes[offset + 2] = (byte)((num & 0xFF0000) >> 16);
			bytes[offset + 3] = (byte)((num & 0xFF000000u) >> 24);
		}

		[IDTag(1)]
		public static void WriteTo(this byte[] bytes, int offset, int num)
		{
			if (WrappersManagerImpl.IsPatched(401))
			{
				WrappersManagerImpl.GetPatch(401).__Gen_Wrap_154(bytes, offset, num);
				return;
			}
			bytes[offset] = (byte)(num & 0xFF);
			bytes[offset + 1] = (byte)((num & 0xFF00) >> 8);
			bytes[offset + 2] = (byte)((num & 0xFF0000) >> 16);
			bytes[offset + 3] = (byte)((num & 0xFF000000u) >> 24);
		}

		[IDTag(2)]
		public static void WriteTo(this byte[] bytes, int offset, byte num)
		{
			if (WrappersManagerImpl.IsPatched(402))
			{
				WrappersManagerImpl.GetPatch(402).__Gen_Wrap_155(bytes, offset, num);
			}
			else
			{
				bytes[offset] = num;
			}
		}

		[IDTag(3)]
		public static void WriteTo(this byte[] bytes, int offset, short num)
		{
			if (WrappersManagerImpl.IsPatched(403))
			{
				WrappersManagerImpl.GetPatch(403).__Gen_Wrap_156(bytes, offset, num);
				return;
			}
			bytes[offset] = (byte)(num & 0xFF);
			bytes[offset + 1] = (byte)((num & 0xFF00) >> 8);
		}

		[IDTag(4)]
		public static void WriteTo(this byte[] bytes, int offset, ushort num)
		{
			if (WrappersManagerImpl.IsPatched(404))
			{
				WrappersManagerImpl.GetPatch(404).__Gen_Wrap_157(bytes, offset, num);
				return;
			}
			bytes[offset] = (byte)(num & 0xFF);
			bytes[offset + 1] = (byte)((num & 0xFF00) >> 8);
		}

		[IDTag(5)]
		public unsafe static void WriteTo(this byte[] bytes, int offset, long num)
		{
			if (WrappersManagerImpl.IsPatched(405))
			{
				WrappersManagerImpl.GetPatch(405).__Gen_Wrap_158(bytes, offset, num);
				return;
			}
			byte* ptr = (byte*)(&num);
			for (int i = 0; i < 8; i++)
			{
				bytes[offset + i] = ptr[i];
			}
		}
	}
}
