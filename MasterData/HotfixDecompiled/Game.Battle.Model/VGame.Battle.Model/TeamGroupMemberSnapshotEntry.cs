namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class TeamGroupMemberSnapshotEntry : IMemoryPackable<TeamGroupMemberSnapshotEntry>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TeamGroupMemberSnapshotEntryFormatter : MemoryPackFormatter<TeamGroupMemberSnapshotEntry>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TeamGroupMemberSnapshotEntry value)
			{
				TeamGroupMemberSnapshotEntry.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TeamGroupMemberSnapshotEntry value)
			{
				TeamGroupMemberSnapshotEntry.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("DirectoryId")]
		[MemoryPackOrder(0)]
		public int DirectoryId;

		[fsSerializeAs("IpIds")]
		[MemoryPackOrder(1)]
		public List<int> IpIds;

		static TeamGroupMemberSnapshotEntry()
		{
			TeamGroupMemberSnapshotEntry.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2501_default;
			__obf_state_2501_0:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2501_4;
				}
				return;
			__obf_state_2501_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TeamGroupMemberSnapshotEntry[]>)(new ArrayFormatter<TeamGroupMemberSnapshotEntry>()));
				goto IL_0068;
			__obf_state_2501_2:
				if (!MemoryPackFormatterProvider.IsRegistered<TeamGroupMemberSnapshotEntry[]>())
				{
					goto __obf_state_2501_3;
				}
				goto IL_0068;
			__obf_state_2501_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TeamGroupMemberSnapshotEntry>)(new TeamGroupMemberSnapshotEntryFormatter()));
				goto IL_0058;
			__obf_state_2501_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2501_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TeamGroupMemberSnapshotEntry>())
					{
						goto __obf_state_2501_1;
					}
					goto IL_0058;
				}
			IL_0068:
				goto __obf_state_2501_0;
			IL_0058:
				goto __obf_state_2501_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TeamGroupMemberSnapshotEntry? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.DirectoryId);
			writer.WriteValue(in value.IpIds);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TeamGroupMemberSnapshotEntry? value)
		{
			int num = 0;
			List<int> ipIds = default;
			int directoryId = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref ipIds);
					_ = 2;
					goto IL_0172;
				case 13:
					value = null;
					return;
				case 19:
					directoryId = value.DirectoryId;
					ipIds = value.IpIds;
					goto IL_0201;
				case 7:
					directoryId = value.DirectoryId;
					ipIds = value.IpIds;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out directoryId);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref ipIds);
					goto IL_0131;
				case 1:
					value.IpIds = ipIds;
					return;
				case 8:
					num = ((value != null) ? 7 : 24);
					break;
				case 4:
					value.DirectoryId = directoryId;
					goto IL_0279;
				case 12:
					value = new TeamGroupMemberSnapshotEntry();
					num = (MemoryPackSerializer.release ? 21 : 9);
					break;
				case 6:
					value.IpIds = ipIds;
					return;
				case 9:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 4;
						break;
					}
					goto IL_0279;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out directoryId);
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_0172;
				case 21:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_037c;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out directoryId);
					ipIds = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					goto IL_0326;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref ipIds);
					if (b != 2)
					{
					}
					goto IL_0172;
				case 10:
					directoryId = 0;
					ipIds = null;
					goto IL_0201;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TeamGroupMemberSnapshotEntry)), ((b2)), ((b)));
					return;
				case 2:
					b2 = (byte)num2;
					num = ((b == b2) ? 8 : 17);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 2;
					}
					else
					{
						num = 13;
					}
					break;
				case 14:
					value.DirectoryId = directoryId;
					goto IL_037c;
				case 18:
					value.DirectoryId = directoryId;
					value.IpIds = ipIds;
					return;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out directoryId);
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_0172;
				case 17:
					num = ((b <= b2) ? 22 : 25);
					break;
				case 23:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					return;
				case 22:
					num = ((value == null) ? 10 : 19);
					break;
				case 5:
					if (value != null)
					{
						goto IL_0131;
					}
					goto IL_0326;
				case 15:
					{
						if (2 <= b)
						{
							num = 1;
							break;
						}
						return;
					}
					IL_0131:
					num = 18;
					break;
					IL_0201:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 16 : 20);
						break;
					}
					goto IL_0172;
					IL_0279:
					num = 15;
					break;
					IL_0172:
					num = 5;
					break;
					IL_0326:
					num = 12;
					break;
					IL_037c:
					num = 23;
					break;
				}
			}
		}
	}
}
