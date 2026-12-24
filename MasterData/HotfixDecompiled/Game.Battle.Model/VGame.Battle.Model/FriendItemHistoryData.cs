namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class FriendItemHistoryData : IMemoryPackable<FriendItemHistoryData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FriendItemHistoryDataFormatter : MemoryPackFormatter<FriendItemHistoryData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FriendItemHistoryData value)
			{
				FriendItemHistoryData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FriendItemHistoryData value)
			{
				FriendItemHistoryData.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("FriendItemDatas")]
		[MemoryPackOrder(0)]
		public List<FriendItemData> FriendItemDatas;

		[fsSerializeAs("TeamGroupMemberSnapshot")]
		[MemoryPackOrder(1)]
		public List<TeamGroupMemberSnapshotEntry> TeamGroupMemberSnapshot;

		static FriendItemHistoryData()
		{
			FriendItemHistoryData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2500_default;
			__obf_state_2500_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<TeamGroupMemberSnapshotEntry>>)(new ListFormatter<TeamGroupMemberSnapshotEntry>()));
				return;
			__obf_state_2500_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<TeamGroupMemberSnapshotEntry>>())
				{
					goto __obf_state_2500_3;
				}
				return;
			__obf_state_2500_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<FriendItemData>>)(new ListFormatter<FriendItemData>()));
				goto IL_0076;
			__obf_state_2500_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FriendItemHistoryData>)(new FriendItemHistoryDataFormatter()));
				goto IL_006e;
			__obf_state_2500_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FriendItemHistoryData>())
				{
					goto __obf_state_2500_0;
				}
				goto IL_006e;
			__obf_state_2500_6:
				if (!MemoryPackFormatterProvider.IsRegistered<FriendItemHistoryData[]>())
				{
					goto __obf_state_2500_5;
				}
				goto IL_0039;
			__obf_state_2500_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FriendItemHistoryData[]>)(new ArrayFormatter<FriendItemHistoryData>()));
				goto IL_0039;
			__obf_state_2500_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<FriendItemData>>())
					{
						goto __obf_state_2500_1;
					}
					goto IL_0076;
				}
			IL_0076:
				goto __obf_state_2500_2;
			IL_0039:
				goto __obf_state_2500_4;
			IL_006e:
				goto __obf_state_2500_6;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FriendItemHistoryData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteObjectHeader(memberCount);
			ListFormatter.SerializePackable(ref writer, value.FriendItemDatas);
			ListFormatter.SerializePackable(ref writer, value.TeamGroupMemberSnapshot);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FriendItemHistoryData? value)
		{
			int num = 7;
			List<TeamGroupMemberSnapshotEntry> teamGroupMemberSnapshot = default;
			byte b = default;
			List<FriendItemData> friendItemDatas = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					ListFormatter.DeserializePackable(ref reader, ref teamGroupMemberSnapshot);
					_ = 2;
					goto IL_018b;
				case 3:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 10:
					friendItemDatas = value.FriendItemDatas;
					teamGroupMemberSnapshot = value.TeamGroupMemberSnapshot;
					ListFormatter.DeserializePackable(ref reader, ref friendItemDatas);
					ListFormatter.DeserializePackable(ref reader, ref teamGroupMemberSnapshot);
					goto IL_01f9;
				case 16:
					ListFormatter.DeserializePackable(ref reader, ref friendItemDatas);
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_018b;
				case 15:
					num = ((b > b2) ? 21 : 5);
					break;
				case 14:
					value.FriendItemDatas = friendItemDatas;
					value.TeamGroupMemberSnapshot = teamGroupMemberSnapshot;
					return;
				case 12:
					value = new FriendItemHistoryData();
					num = ((!MemoryPackSerializer.release) ? 6 : 25);
					break;
				case 17:
					friendItemDatas = null;
					teamGroupMemberSnapshot = null;
					goto IL_0356;
				case 23:
					value = null;
					return;
				case 25:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_02fb;
				case 4:
					num = ((value == null) ? 8 : 10);
					break;
				case 6:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_00d4;
				case 13:
					friendItemDatas = value.FriendItemDatas;
					teamGroupMemberSnapshot = value.TeamGroupMemberSnapshot;
					goto IL_0356;
				case 22:
					ListFormatter.DeserializePackable(ref reader, ref friendItemDatas);
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_018b;
				case 19:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					return;
				case 11:
					value.TeamGroupMemberSnapshot = teamGroupMemberSnapshot;
					return;
				case 20:
					value.TeamGroupMemberSnapshot = teamGroupMemberSnapshot;
					return;
				case 8:
					friendItemDatas = ListFormatter.DeserializePackable<FriendItemData>(ref reader);
					teamGroupMemberSnapshot = ListFormatter.DeserializePackable<TeamGroupMemberSnapshotEntry>(ref reader);
					goto IL_0228;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(FriendItemHistoryData)), ((b2)), ((b)));
					return;
				case 24:
					value.FriendItemDatas = friendItemDatas;
					goto IL_00d4;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 9;
					}
					else
					{
						num = 23;
					}
					break;
				case 9:
					b2 = (byte)num2;
					num = ((b != b2) ? 15 : 4);
					break;
				case 0:
					value.FriendItemDatas = friendItemDatas;
					goto IL_02fb;
				case 5:
					num = ((value == null) ? 17 : 13);
					break;
				case 1:
					if (value != null)
					{
						goto IL_01f9;
					}
					goto IL_0228;
				case 18:
					{
						ListFormatter.DeserializePackable(ref reader, ref teamGroupMemberSnapshot);
						if (b != 2)
						{
						}
						goto IL_018b;
					}
					IL_02fb:
					num = 3;
					break;
					IL_0356:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 16 : 22);
						break;
					}
					goto IL_018b;
					IL_018b:
					num = 1;
					break;
					IL_0228:
					num = 12;
					break;
					IL_01f9:
					num = 14;
					break;
					IL_00d4:
					num = 19;
					break;
				}
			}
		}
	}
}
