namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class FriendRecentMsgRecords : IMemoryPackable<FriendRecentMsgRecords>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FriendRecentMsgRecordsFormatter : MemoryPackFormatter<FriendRecentMsgRecords>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FriendRecentMsgRecords value)
			{
				FriendRecentMsgRecords.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FriendRecentMsgRecords value)
			{
				FriendRecentMsgRecords.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("FriendRecentMsgRecordList")]
		[MemoryPackOrder(0)]
		public List<FriendRecentMsgRecord> FriendRecentMsgRecordList;

		static FriendRecentMsgRecords()
		{
			FriendRecentMsgRecords.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2505_default;
			__obf_state_2505_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<FriendRecentMsgRecord>>)(new ListFormatter<FriendRecentMsgRecord>()));
				return;
			__obf_state_2505_2:
				if (!MemoryPackFormatterProvider.IsRegistered<FriendRecentMsgRecords[]>())
				{
					goto __obf_state_2505_3;
				}
				goto IL_009b;
			__obf_state_2505_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FriendRecentMsgRecords[]>)(new ArrayFormatter<FriendRecentMsgRecords>()));
				goto IL_009b;
			__obf_state_2505_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FriendRecentMsgRecords>)(new FriendRecentMsgRecordsFormatter()));
				goto IL_00b4;
			__obf_state_2505_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FriendRecentMsgRecords>())
				{
					goto __obf_state_2505_1;
				}
				goto IL_00b4;
			__obf_state_2505_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<FriendRecentMsgRecord>>())
					{
						goto __obf_state_2505_0;
					}
					return;
				}
			IL_009b:
				goto __obf_state_2505_4;
			IL_00b4:
				goto __obf_state_2505_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FriendRecentMsgRecords? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteObjectHeader(memberCount);
			ListFormatter.SerializePackable(ref writer, value.FriendRecentMsgRecordList);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FriendRecentMsgRecords? value)
		{
			int num = 19;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			List<FriendRecentMsgRecord> friendRecentMsgRecordList = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 20:
					value = new FriendRecentMsgRecords();
					num = (MemoryPackSerializer.release ? 11 : 6);
					break;
				case 3:
					b2 = (byte)num3;
					num = ((b != b2) ? 9 : 4);
					break;
				case 9:
					num = ((b > b2) ? 5 : 10);
					break;
				case 11:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					return;
				case 18:
					friendRecentMsgRecordList = null;
					goto IL_0259;
				case 4:
					num = ((value != null) ? 13 : 12);
					break;
				case 6:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 21;
						break;
					}
					return;
				case 7:
					num2 = 1;
					goto IL_02ea;
				case 1:
					friendRecentMsgRecordList = value.FriendRecentMsgRecordList;
					goto IL_0259;
				case 13:
					friendRecentMsgRecordList = value.FriendRecentMsgRecordList;
					ListFormatter.DeserializePackable(ref reader, ref friendRecentMsgRecordList);
					goto IL_0243;
				case 14:
					value.FriendRecentMsgRecordList = friendRecentMsgRecordList;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 2);
					}
					else
					{
						num = 17;
					}
					break;
				case 17:
					value = null;
					return;
				case 21:
					value.FriendRecentMsgRecordList = friendRecentMsgRecordList;
					return;
				case 5:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(FriendRecentMsgRecords)), ((b2)), ((b)));
					return;
				case 15:
					ListFormatter.DeserializePackable(ref reader, ref friendRecentMsgRecordList);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_00e5;
				case 10:
					num = ((value == null) ? 18 : 1);
					break;
				case 2:
					num2 = 1;
					goto IL_02ea;
				case 12:
					friendRecentMsgRecordList = ListFormatter.DeserializePackable<FriendRecentMsgRecord>(ref reader);
					goto IL_00a5;
				case 0:
					ListFormatter.DeserializePackable(ref reader, ref friendRecentMsgRecordList);
					_ = 1;
					goto IL_00e5;
				case 8:
					value.FriendRecentMsgRecordList = friendRecentMsgRecordList;
					return;
				case 16:
					{
						if (value == null)
						{
							goto IL_00a5;
						}
						goto IL_0243;
					}
					IL_00a5:
					num = 20;
					break;
					IL_00e5:
					num = 16;
					break;
					IL_0259:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 15 : 0);
						break;
					}
					goto IL_00e5;
					IL_0243:
					num = 14;
					break;
					IL_02ea:
					num3 = num2;
					num = 3;
					break;
				}
			}
		}
	}
}
