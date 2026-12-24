namespace Patch
{
	public static class DllPack
	{
		public sealed class Entry
		{
			public string Name;

			public int Offset;

			public int Length;

			public uint Crc32;
		}

		public sealed class Archive
		{
			private readonly byte[] m_raw;

			private readonly int m_dataOffset;

			private readonly Dictionary<string, Entry> m_entries;

			public int Count
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(135))
					{
						return WrappersManagerImpl.GetPatch(135).__Gen_Wrap_1(this);
					}
					return m_entries.Count;
				}
			}

			public IEnumerable<string> Names
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(136))
					{
						return WrappersManagerImpl.GetPatch(136).__Gen_Wrap_41(this);
					}
					return m_entries.Keys;
				}
			}

			internal Archive(byte[] raw, int dataOffset, Dictionary<string, Entry> entries)
			{
				m_raw = raw;
				m_dataOffset = dataOffset;
				m_entries = entries;
			}

			public bool Contains(string name)
			{
				if (WrappersManagerImpl.IsPatched(137))
				{
					return WrappersManagerImpl.GetPatch(137).__Gen_Wrap_5(this, name);
				}
				return m_entries.ContainsKey(NormalizeName(name));
			}

			public byte[] Read(string name, bool verifyCrc = true)
			{
				if (WrappersManagerImpl.IsPatched(138))
				{
					return WrappersManagerImpl.GetPatch(138).__Gen_Wrap_42(this, name, verifyCrc);
				}
				if (!m_entries.TryGetValue(NormalizeName(name), out var value))
				{
					return null;
				}
				byte[] array = new byte[value.Length];
				Buffer.BlockCopy(m_raw, m_dataOffset + value.Offset, array, 0, value.Length);
				if (verifyCrc && Crc32Util.Compute(array, 0, array.Length) != value.Crc32)
				{
					PatchLog.Error("[DllPack] 条目 CRC 校验失败，数据已损坏: " + name);
					return null;
				}
				return array;
			}
		}

		public const string FileName = "05ae3014f9b9be7a033a47b91b17d732.bytes";

		public const string RelativePath = "ae4c7e11acc1d072a82a20d9a181bd7f/05ae3014f9b9be7a033a47b91b17d732.bytes";

		public const string PatchFileName = "29f10f28529e1905c9f65dc73a78cd6a.bytes";

		public const string PatchRelativePath = "ae4c7e11acc1d072a82a20d9a181bd7f/29f10f28529e1905c9f65dc73a78cd6a.bytes";

		public static readonly string[] AllRelativePaths = new string[2] { "ae4c7e11acc1d072a82a20d9a181bd7f/29f10f28529e1905c9f65dc73a78cd6a.bytes", "ae4c7e11acc1d072a82a20d9a181bd7f/05ae3014f9b9be7a033a47b91b17d732.bytes" };

		public const int FormatVersion = 2;

		private const uint Magic = 844121174u;

		private const int HeaderSize = 20;

		public const int FlagEncrypted = 1;

		public static Archive Parse(byte[] raw, string debugTag = null)
		{
			if (WrappersManagerImpl.IsPatched(117))
			{
				return WrappersManagerImpl.GetPatch(117).__Gen_Wrap_35(raw, debugTag);
			}
			string text = debugTag ?? "<memory>";
			if (raw == null || raw.Length < 20)
			{
				PatchLog.Error($"[DllPack] 容器长度不足: {text}, len={raw?.Length ?? (-1)}");
				return null;
			}
			try
			{
				int pos = 0;
				uint num = ReadUInt32(raw, ref pos);
				if (num != 844121174)
				{
					PatchLog.Error($"[DllPack] magic 不匹配: {text}, magic=0x{num:X8}");
					return null;
				}
				int num2 = ReadUInt16(raw, ref pos);
				int num3 = ReadUInt16(raw, ref pos);
				int num4 = (int)ReadUInt32(raw, ref pos);
				int num5 = (int)ReadUInt32(raw, ref pos);
				uint num6 = ReadUInt32(raw, ref pos);
				if (num2 != 2)
				{
					PatchLog.Error($"[DllPack] 不支持的格式版本: {text}, ver={num2}（当前支持 {2}）");
					return null;
				}
				if (num4 < 0 || num5 < 20 || num5 > raw.Length)
				{
					PatchLog.Error($"[DllPack] 头部字段非法: {text}, entryCount={num4}, dataOffset={num5}, len={raw.Length}");
					return null;
				}
				bool flag = (num3 & 1) != 0;
				if (flag)
				{
					DllPackCrypto.Transform(raw, 20, raw.Length - 20);
				}
				if (Crc32Util.Compute(raw, 20, num5 - 20) != num6)
				{
					if (flag && !DllPackCrypto.KeyReady)
					{
						PatchLog.Warning("[DllPack] 密钥未下发，容器无法解开（这是未开通下发时的预期行为）: " + text);
					}
					else if (flag)
					{
						PatchLog.Error("[DllPack] 索引区校验失败：下发的密钥与该容器不匹配，或容器已损坏: " + text);
					}
					else
					{
						PatchLog.Error("[DllPack] 索引区 CRC 校验失败，容器已损坏: " + text);
					}
					return null;
				}
				Dictionary<string, Entry> dictionary = new Dictionary<string, Entry>(num4, StringComparer.Ordinal);
				int num7 = raw.Length - num5;
				for (int i = 0; i < num4; i++)
				{
					int num8 = ReadUInt16(raw, ref pos);
					if (num8 <= 0 || pos + num8 > num5)
					{
						PatchLog.Error($"[DllPack] 索引条目 {i} 名称长度非法: {text}, nameLen={num8}");
						return null;
					}
					string text2 = Encoding.UTF8.GetString(raw, pos, num8);
					pos += num8;
					Entry entry = new Entry();
					entry.Name = text2;
					entry.Offset = (int)ReadUInt32(raw, ref pos);
					entry.Length = (int)ReadUInt32(raw, ref pos);
					entry.Crc32 = ReadUInt32(raw, ref pos);
					if (entry.Offset < 0 || entry.Length < 0 || entry.Offset + entry.Length > num7)
					{
						PatchLog.Error($"[DllPack] 索引条目越界: {text}, name={text2}, offset={entry.Offset}, len={entry.Length}, dataLen={num7}");
						return null;
					}
					dictionary[NormalizeName(text2)] = entry;
				}
				return new Archive(raw, num5, dictionary);
			}
			catch (Exception ex)
			{
				PatchLog.Error("[DllPack] 解析容器异常: " + text + ", " + ex.Message);
				return null;
			}
		}

		public static byte[] Build(IEnumerable<KeyValuePair<string, byte[]>> entries, byte[] encryptKey = null)
		{
			if (WrappersManagerImpl.IsPatched(128))
			{
				return WrappersManagerImpl.GetPatch(128).__Gen_Wrap_40(entries, encryptKey);
			}
			if (entries == null)
			{
				throw new ArgumentNullException("entries");
			}
			List<KeyValuePair<string, byte[]>> list = new List<KeyValuePair<string, byte[]>>();
			foreach (KeyValuePair<string, byte[]> entry in entries)
			{
				if (string.IsNullOrEmpty(entry.Key))
				{
					throw new ArgumentException("条目名不能为空");
				}
				if (entry.Value == null)
				{
					throw new ArgumentException("条目数据不能为 null: " + entry.Key);
				}
				list.Add(new KeyValuePair<string, byte[]>(NormalizeName(entry.Key), entry.Value));
			}
			list.Sort((KeyValuePair<string, byte[]> a, KeyValuePair<string, byte[]> b) => string.CompareOrdinal(a.Key, b.Key));
			int num = 0;
			foreach (KeyValuePair<string, byte[]> item in list)
			{
				num += 2 + Encoding.UTF8.GetByteCount(item.Key) + 4 + 4 + 4;
			}
			int num2 = 20 + num;
			int num3 = 0;
			foreach (KeyValuePair<string, byte[]> item2 in list)
			{
				num3 += item2.Value.Length;
			}
			byte[] array = new byte[num2 + num3];
			int pos = 20;
			int num4 = 0;
			foreach (KeyValuePair<string, byte[]> item3 in list)
			{
				byte[] bytes = Encoding.UTF8.GetBytes(item3.Key);
				WriteUInt16(array, ref pos, (ushort)bytes.Length);
				Buffer.BlockCopy(bytes, 0, array, pos, bytes.Length);
				pos += bytes.Length;
				WriteUInt32(array, ref pos, (uint)num4);
				WriteUInt32(array, ref pos, (uint)item3.Value.Length);
				WriteUInt32(array, ref pos, Crc32Util.Compute(item3.Value, 0, item3.Value.Length));
				Buffer.BlockCopy(item3.Value, 0, array, num2 + num4, item3.Value.Length);
				num4 += item3.Value.Length;
			}
			uint v = Crc32Util.Compute(array, 20, num);
			int pos2 = 0;
			WriteUInt32(array, ref pos2, 844121174u);
			WriteUInt16(array, ref pos2, 2);
			WriteUInt16(array, ref pos2, (encryptKey != null) ? ((ushort)1) : ((ushort)0));
			WriteUInt32(array, ref pos2, (uint)list.Count);
			WriteUInt32(array, ref pos2, (uint)num2);
			WriteUInt32(array, ref pos2, v);
			if (encryptKey != null)
			{
				DllPackCrypto.TransformWith(encryptKey, array, 20, array.Length - 20);
			}
			return array;
		}

		public static string NormalizeName(string name)
		{
			if (WrappersManagerImpl.IsPatched(127))
			{
				return WrappersManagerImpl.GetPatch(127).__Gen_Wrap_8(name);
			}
			if (string.IsNullOrEmpty(name))
			{
				return name;
			}
			string text = name.Replace('\\', '/').Trim();
			while (text.StartsWith("./", StringComparison.Ordinal))
			{
				text = text.Substring(2);
			}
			while (text.StartsWith("/", StringComparison.Ordinal))
			{
				text = text.Substring(1);
			}
			return text;
		}

		private static ushort ReadUInt16(byte[] b, ref int pos)
		{
			if (WrappersManagerImpl.IsPatched(119))
			{
				return WrappersManagerImpl.GetPatch(119).__Gen_Wrap_29(b, ref pos);
			}
			ushort result = (ushort)(b[pos] | (b[pos + 1] << 8));
			pos += 2;
			return result;
		}

		private static uint ReadUInt32(byte[] b, ref int pos)
		{
			if (WrappersManagerImpl.IsPatched(118))
			{
				return WrappersManagerImpl.GetPatch(118).__Gen_Wrap_28(b, ref pos);
			}
			int result = b[pos] | (b[pos + 1] << 8) | (b[pos + 2] << 16) | (b[pos + 3] << 24);
			pos += 4;
			return (uint)result;
		}

		private static void WriteUInt16(byte[] b, ref int pos, ushort v)
		{
			if (WrappersManagerImpl.IsPatched(132))
			{
				WrappersManagerImpl.GetPatch(132).__Gen_Wrap_37(b, ref pos, v);
				return;
			}
			b[pos++] = (byte)v;
			b[pos++] = (byte)(v >> 8);
		}

		private static void WriteUInt32(byte[] b, ref int pos, uint v)
		{
			if (WrappersManagerImpl.IsPatched(133))
			{
				WrappersManagerImpl.GetPatch(133).__Gen_Wrap_38(b, ref pos, v);
				return;
			}
			b[pos++] = (byte)v;
			b[pos++] = (byte)(v >> 8);
			b[pos++] = (byte)(v >> 16);
			b[pos++] = (byte)(v >> 24);
		}
	}
}
