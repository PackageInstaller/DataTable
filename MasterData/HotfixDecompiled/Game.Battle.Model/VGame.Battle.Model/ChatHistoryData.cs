namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class ChatHistoryData : IMemoryPackable<ChatHistoryData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ChatHistoryDataFormatter : MemoryPackFormatter<ChatHistoryData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ChatHistoryData value)
			{
				ChatHistoryData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ChatHistoryData value)
			{
				ChatHistoryData.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ChatItemDatas")]
		[MemoryPackOrder(0)]
		public List<ChatItemData> ChatItemDatas;

		static ChatHistoryData()
		{
			ChatHistoryData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2503_default;
			__obf_state_2503_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ChatHistoryData>)(new ChatHistoryDataFormatter()));
				goto IL_00a9;
			__obf_state_2503_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ChatHistoryData>())
				{
					goto __obf_state_2503_2;
				}
				goto IL_00a9;
			__obf_state_2503_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ChatItemData>>)(new ListFormatter<ChatItemData>()));
				return;
			__obf_state_2503_5:
				if (!MemoryPackFormatterProvider.IsRegistered<List<ChatItemData>>())
				{
					goto __obf_state_2503_0;
				}
				return;
			__obf_state_2503_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ChatHistoryData[]>)(new ArrayFormatter<ChatHistoryData>()));
				goto IL_00b4;
			__obf_state_2503_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<ChatHistoryData[]>())
					{
						goto __obf_state_2503_3;
					}
					goto IL_00b4;
				}
			IL_00a9:
				goto __obf_state_2503_1;
			IL_00b4:
				goto __obf_state_2503_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ChatHistoryData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteObjectHeader(memberCount);
			ListFormatter.SerializePackable(ref writer, value.ChatItemDatas);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ChatHistoryData? value)
		{
			int num = 10;
			byte b = default;
			List<ChatItemData> chatItemDatas = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 7:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 13;
						break;
					}
					return;
				case 19:
					num2 = 1;
					goto IL_02db;
				case 20:
					value = null;
					return;
				case 1:
					chatItemDatas = value.ChatItemDatas;
					goto IL_021d;
				case 4:
					num = ((value != null) ? 1 : 8);
					break;
				case 13:
					value.ChatItemDatas = chatItemDatas;
					return;
				case 15:
					value.ChatItemDatas = chatItemDatas;
					return;
				case 0:
					num = ((b <= b2) ? 4 : 18);
					break;
				case 14:
					chatItemDatas = ListFormatter.DeserializePackable<ChatItemData>(ref reader);
					goto IL_0130;
				case 18:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ChatHistoryData)), ((b2)), ((b)));
					return;
				case 2:
					b2 = (byte)num3;
					num = ((b == b2) ? 9 : 0);
					break;
				case 16:
					value = new ChatHistoryData();
					num = ((!MemoryPackSerializer.release) ? 6 : 7);
					break;
				case 9:
					num = ((value != null) ? 5 : 14);
					break;
				case 8:
					chatItemDatas = null;
					goto IL_021d;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 19 : 21);
					}
					else
					{
						num = 20;
					}
					break;
				case 21:
					num2 = 1;
					goto IL_02db;
				case 6:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					return;
				case 12:
					ListFormatter.DeserializePackable(ref reader, ref chatItemDatas);
					if (b != (1))
					{
					}
					goto IL_01b3;
				case 3:
					value.ChatItemDatas = chatItemDatas;
					return;
				case 17:
					ListFormatter.DeserializePackable(ref reader, ref chatItemDatas);
					_ = 1;
					goto IL_01b3;
				case 11:
					if (value == null)
					{
						goto IL_0130;
					}
					goto IL_02ae;
				case 5:
					{
						chatItemDatas = value.ChatItemDatas;
						ListFormatter.DeserializePackable(ref reader, ref chatItemDatas);
						goto IL_02ae;
					}
					IL_02ae:
					num = 15;
					break;
					IL_02db:
					num3 = num2;
					num = 2;
					break;
					IL_01b3:
					num = 11;
					break;
					IL_021d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 17 : 12);
						break;
					}
					goto IL_01b3;
					IL_0130:
					num = 16;
					break;
				}
			}
		}
	}
}
