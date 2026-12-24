namespace Game.Base.UniScript.CanvasCore
{
	[MemoryPackable(GenerateType.Object)]
	public class BlackboardValue : IMemoryPackable<BlackboardValue>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BlackboardValueFormatter : MemoryPackFormatter<BlackboardValue>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BlackboardValue value)
			{
				BlackboardValue.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BlackboardValue value)
			{
				BlackboardValue.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(BlackboardValue?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("displayName")]
		[MemoryPackOrder(0)]
		public string displayName;

		[fsSerializeAs("bbName")]
		[MemoryPackOrder(1)]
		public string bbName;

		[fsSerializeAs("paramType")]
		[MemoryPackOrder(2)]
		public string paramType;

		static BlackboardValue()
		{
			BlackboardValue.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_222_default;
			__obf_state_222_0:
				if (!MemoryPackFormatterProvider.IsRegistered<BlackboardValue[]>())
				{
					goto __obf_state_222_3;
				}
				return;
			__obf_state_222_default:
				if (!MemoryPackFormatterProvider.IsRegistered<BlackboardValue>())
				{
					goto __obf_state_222_1;
				}
				goto IL_006c;
			__obf_state_222_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BlackboardValue>)(new BlackboardValueFormatter()));
				goto IL_006c;
			__obf_state_222_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<BlackboardValue[]>)(new ArrayFormatter<BlackboardValue>()));
					return;
				}
			IL_006c:
				goto __obf_state_222_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BlackboardValue? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value.displayName);
			writer.WriteString(value.bbName);
			writer.WriteString(value.paramType);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BlackboardValue? value)
		{
			int num = 29;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			string text2 = default;
			string text3 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 22;
						break;
					}
					goto IL_035d;
				case 7:
					value.paramType = text;
					return;
				case 20:
					value.bbName = text3;
					goto IL_0184;
				case 2:
					text2 = null;
					text3 = null;
					text = null;
					goto IL_0355;
				case 12:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 3;
					goto IL_035d;
				case 25:
					if (3 <= b2)
					{
						num = 7;
						break;
					}
					return;
				case 17:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 21;
						break;
					}
					goto IL_035d;
				case 6:
					if (3 <= b2)
					{
						num = 30;
						break;
					}
					return;
				case 5:
					value.displayName = text2;
					goto IL_020d;
				case 0:
					num = ((value == null) ? 10 : 23);
					break;
				case 11:
					if ((1) <= b2)
					{
						num = 31;
						break;
					}
					goto IL_0469;
				case 8:
					if (value == null)
					{
						goto IL_0111;
					}
					goto IL_03b7;
				case 27:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 1;
						break;
					}
					goto IL_035d;
				case 3:
					value = null;
					return;
				case 14:
					value = new BlackboardValue();
					num = ((!MemoryPackSerializer.release) ? 11 : 19);
					break;
				case 16:
					num = ((value != null) ? 9 : 2);
					break;
				case 26:
					value.bbName = text3;
					goto IL_00e1;
				case 13:
					num = ((b2 <= b) ? 16 : 4);
					break;
				case 21:
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 12;
						break;
					}
					goto IL_035d;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 24;
					}
					else
					{
						num = 3;
					}
					break;
				case 15:
					value.displayName = text2;
					value.bbName = text3;
					value.paramType = text;
					return;
				case 22:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
					}
					goto IL_035d;
				case 18:
					if (2 <= b2)
					{
						num = 20;
						break;
					}
					goto IL_0184;
				case 24:
					b = (byte)num2;
					num = ((b2 != b) ? 13 : 0);
					break;
				case 31:
					value.displayName = text2;
					goto IL_0469;
				case 10:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0111;
				case 23:
					text2 = value.displayName;
					text3 = value.bbName;
					text = value.paramType;
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_03b7;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 5;
						break;
					}
					goto IL_020d;
				case 28:
					if (2 <= b2)
					{
						num = 26;
						break;
					}
					goto IL_00e1;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(BlackboardValue)), ((b)), ((b2)));
					return;
				case 9:
					text2 = value.displayName;
					text3 = value.bbName;
					text = value.paramType;
					goto IL_0355;
				case 30:
					{
						value.paramType = text;
						return;
					}
					IL_03b7:
					num = 15;
					break;
					IL_0111:
					num = 14;
					break;
					IL_0355:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 17 : 27);
						break;
					}
					goto IL_035d;
					IL_0469:
					num = 28;
					break;
					IL_020d:
					num = 18;
					break;
					IL_035d:
					num = 8;
					break;
					IL_00e1:
					num = 6;
					break;
					IL_0184:
					num = 25;
					break;
				}
			}
		}
	}
}
