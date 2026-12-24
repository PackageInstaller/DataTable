namespace VGame.Function
{
	[MemoryPackable(GenerateType.Object)]
	public class StoryDetailData : IMemoryPackable<StoryDetailData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class StoryDetailDataFormatter : MemoryPackFormatter<StoryDetailData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StoryDetailData value)
			{
				StoryDetailData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StoryDetailData value)
			{
				StoryDetailData.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		public List<int> TriggeredNodes = new List<int>();

		public unsafe ByteString ToByteString()
		{
			return ByteString.CopyFrom((MemoryPackSerializer.Serialize(in *(StoryDetailData?*)((UIntPtr)(&this)), (MemoryPackSerializerOptions?)(null))));
		}

		public static StoryDetailData FromByteString(ByteString data)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((ByteString)(data)).Length == 0)
					{
						goto IL_002d;
					}
					try
					{
						return 0 switch
						{
							_ => MemoryPackSerializer.Deserialize<StoryDetailData>((((ByteString)(data)).Span), (MemoryPackSerializerOptions?)(null)), 
						};
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							Log.LogError((string)(ZString.Format((string)("[StoryDetailData] 反序列化失败: {0}"), (string)(ex2.Message))));
							return null;
						}
						}
					}
				default:
					{
						if (!(ByteString)(data) == (ByteString)(null))
						{
							break;
						}
						goto IL_002d;
					}
					IL_002d:
					return null;
				}
				num = 0;
			}
		}

		static StoryDetailData()
		{
			StoryDetailData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_169_default;
			__obf_state_169_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_169_4:
				if (!MemoryPackFormatterProvider.IsRegistered<StoryDetailData[]>())
				{
					goto __obf_state_169_2;
				}
				goto IL_005c;
			__obf_state_169_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StoryDetailData[]>)(new ArrayFormatter<StoryDetailData>()));
				goto IL_005c;
			__obf_state_169_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StoryDetailData>)(new StoryDetailDataFormatter()));
				goto IL_0090;
			__obf_state_169_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_169_0;
				}
				return;
			__obf_state_169_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<StoryDetailData>())
					{
						goto __obf_state_169_5;
					}
					goto IL_0090;
				}
			IL_005c:
				goto __obf_state_169_1;
			IL_0090:
				goto __obf_state_169_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StoryDetailData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteObjectHeader(memberCount);
			writer.WriteValue(in value.TriggeredNodes);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StoryDetailData? value)
		{
			int num = 15;
			byte b = default;
			List<int> triggeredNodes = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 12:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					return;
				case 14:
					value.TriggeredNodes = triggeredNodes;
					return;
				case 4:
					if (value == null)
					{
						goto IL_02bc;
					}
					goto IL_02c7;
				case 6:
					num = ((value == null) ? 0 : 8);
					break;
				case 7:
					num = ((b > b2) ? 20 : 9);
					break;
				case 17:
					triggeredNodes = value.TriggeredNodes;
					goto IL_0153;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&triggeredNodes)));
					_ = 1;
					goto IL_01dc;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 16 : 13);
					}
					else
					{
						num = 3;
					}
					break;
				case 16:
					num2 = 1;
					goto IL_02e4;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(StoryDetailData)), ((b2)), ((b)));
					return;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&triggeredNodes)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_01dc;
				case 5:
					value.TriggeredNodes = triggeredNodes;
					return;
				case 18:
					b2 = (byte)num3;
					num = ((b != b2) ? 7 : 6);
					break;
				case 0:
					triggeredNodes = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					goto IL_02bc;
				case 9:
					num = ((value != null) ? 17 : 1);
					break;
				case 3:
					value = null;
					return;
				case 13:
					num2 = 1;
					goto IL_02e4;
				case 8:
					triggeredNodes = value.TriggeredNodes;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&triggeredNodes)));
					goto IL_02c7;
				case 10:
					value.TriggeredNodes = triggeredNodes;
					return;
				case 11:
					value = new StoryDetailData();
					num = ((!MemoryPackSerializer.release) ? 12 : 19);
					break;
				case 19:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					return;
				case 1:
					{
						triggeredNodes = null;
						goto IL_0153;
					}
					IL_0153:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 21 : 2);
						break;
					}
					goto IL_01dc;
					IL_01dc:
					num = 4;
					break;
					IL_02e4:
					num3 = num2;
					num = 18;
					break;
					IL_02c7:
					num = 5;
					break;
					IL_02bc:
					num = 11;
					break;
				}
			}
		}
	}
}
