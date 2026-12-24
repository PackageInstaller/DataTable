namespace Game.Base.UniScript.CanvasCore
{
	[MemoryPackable(GenerateType.Object)]
	public class BlackboardEditorConfig : IMemoryPackable<BlackboardEditorConfig>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BlackboardEditorConfigFormatter : MemoryPackFormatter<BlackboardEditorConfig>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BlackboardEditorConfig value)
			{
				BlackboardEditorConfig.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BlackboardEditorConfig value)
			{
				BlackboardEditorConfig.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(BlackboardEditorConfig?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("commonBlackboardValues")]
		[MemoryPackOrder(0)]
		public List<BlackboardValue> commonBlackboardValues = new List<BlackboardValue>();

		static BlackboardEditorConfig()
		{
			BlackboardEditorConfig.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_221_default;
			__obf_state_221_1:
				if (!MemoryPackFormatterProvider.IsRegistered<BlackboardEditorConfig[]>())
				{
					goto __obf_state_221_2;
				}
				goto IL_00a6;
			__obf_state_221_default:
				if (!MemoryPackFormatterProvider.IsRegistered<BlackboardEditorConfig>())
				{
					goto __obf_state_221_3;
				}
				goto IL_0071;
			__obf_state_221_0:
				if (!MemoryPackFormatterProvider.IsRegistered<List<BlackboardValue>>())
				{
					goto __obf_state_221_4;
				}
				return;
			__obf_state_221_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BlackboardEditorConfig>)(new BlackboardEditorConfigFormatter()));
				goto IL_0071;
			__obf_state_221_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BlackboardEditorConfig[]>)(new ArrayFormatter<BlackboardEditorConfig>()));
				goto IL_00a6;
			__obf_state_221_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<BlackboardValue>>)(new ListFormatter<BlackboardValue>()));
					return;
				}
			IL_00a6:
				goto __obf_state_221_0;
			IL_0071:
				goto __obf_state_221_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BlackboardEditorConfig? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteObjectHeader(memberCount);
			ListFormatter.SerializePackable(ref writer, value.commonBlackboardValues);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BlackboardEditorConfig? value)
		{
			int num = 11;
			byte b2 = default;
			byte b = default;
			List<BlackboardValue> list = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 8:
					value = new BlackboardEditorConfig();
					num = (MemoryPackSerializer.release ? 18 : 21);
					break;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(BlackboardEditorConfig)), ((b2)), ((b)));
					return;
				case 16:
					list = ListFormatter.DeserializePackable<BlackboardValue>(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)));
					goto IL_02d1;
				case 13:
					num = ((b <= b2) ? 10 : 20);
					break;
				case 2:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02e7;
				case 0:
					if (value != null)
					{
						goto IL_009b;
					}
					goto IL_02d1;
				case 21:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					return;
				case 19:
					num = ((value == null) ? 16 : 6);
					break;
				case 15:
					b2 = (byte)num3;
					num = ((b != b2) ? 13 : 19);
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 2 : 7);
					}
					else
					{
						num = 9;
					}
					break;
				case 10:
					num = ((value == null) ? 1 : 4);
					break;
				case 17:
					value.commonBlackboardValues = list;
					return;
				case 7:
					num2 = 1;
					goto IL_02e7;
				case 12:
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<BlackboardValue?>?*)((UIntPtr)(&list)));
					_ = 1;
					goto IL_02dc;
				case 3:
					value.commonBlackboardValues = list;
					return;
				case 14:
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<BlackboardValue?>?*)((UIntPtr)(&list)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_02dc;
				case 1:
					list = null;
					goto IL_00c2;
				case 9:
					value = null;
					return;
				case 6:
					list = value.commonBlackboardValues;
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<BlackboardValue?>?*)((UIntPtr)(&list)));
					goto IL_009b;
				case 4:
					list = value.commonBlackboardValues;
					goto IL_00c2;
				case 5:
					value.commonBlackboardValues = list;
					return;
				case 18:
					{
						if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
						{
							num = 3;
							break;
						}
						return;
					}
					IL_00c2:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 14 : 12);
						break;
					}
					goto IL_02dc;
					IL_02dc:
					num = 0;
					break;
					IL_02d1:
					num = 8;
					break;
					IL_009b:
					num = 17;
					break;
					IL_02e7:
					num3 = num2;
					num = 15;
					break;
				}
			}
		}
	}
}
