namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class CharacterVTypeInfo : IMemoryPackable<CharacterVTypeInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CharacterVTypeInfoFormatter : MemoryPackFormatter<CharacterVTypeInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterVTypeInfo value)
			{
				CharacterVTypeInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CharacterVTypeInfo value)
			{
				CharacterVTypeInfo.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("vid")]
		public int curStyleID;

		public void CopyFrom(CharacterVTypeInfo orignal)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0042;
			IL_0042:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			CharacterVTypeInfo characterVTypeInfo = default;
			while (true)
			{
				CharacterVTypeInfo characterVTypeInfo2;
				int num3;
				switch (num)
				{
				case 0:
					characterVTypeInfo2 = this;
					num3 = orignal.curStyleID;
					if (TraceRt.On)
					{
						num2 = num3;
						characterVTypeInfo = characterVTypeInfo2;
						num = 2;
						continue;
					}
					goto IL_007e;
				case 2:
					characterVTypeInfo2 = characterVTypeInfo;
					num3 = TraceRt.WI((num2), (157356657));
					goto IL_007e;
				case 1:
					{
						characterVTypeInfo.curStyleID = num2;
						return;
					}
					IL_007e:
					num2 = num3;
					characterVTypeInfo = characterVTypeInfo2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((276521020));
			goto IL_0042;
		}

		public bool HasDiff(CharacterVTypeInfo other)
		{
			return ((curStyleID == other.curStyleID) ? 1 : 0) == 0;
		}

		static CharacterVTypeInfo()
		{
			CharacterVTypeInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2483_default;
			__obf_state_2483_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterVTypeInfo>)(new CharacterVTypeInfoFormatter()));
				goto IL_0047;
			__obf_state_2483_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterVTypeInfo[]>)(new ArrayFormatter<CharacterVTypeInfo>()));
				return;
			__obf_state_2483_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CharacterVTypeInfo[]>())
				{
					goto __obf_state_2483_2;
				}
				return;
			__obf_state_2483_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CharacterVTypeInfo>())
					{
						goto __obf_state_2483_0;
					}
					goto IL_0047;
				}
			IL_0047:
				goto __obf_state_2483_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterVTypeInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2097817526), (-2097817525)) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.curStyleID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CharacterVTypeInfo? value)
		{
			int num = 15;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 19:
					value = new CharacterVTypeInfo();
					num = ((!MemoryPackSerializer.release) ? 21 : 16);
					break;
				case 9:
					value = null;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 4 : 0);
					}
					else
					{
						num = 9;
					}
					break;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 1;
					goto IL_0155;
				case 6:
					num2 = 0;
					goto IL_006e;
				case 1:
					if (value == null)
					{
						goto IL_018f;
					}
					goto IL_0236;
				case 0:
					num4 = 1;
					goto IL_02ef;
				case 2:
					value.curStyleID = num2;
					return;
				case 21:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					return;
				case 18:
					num2 = value.curStyleID;
					goto IL_006e;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CharacterVTypeInfo)), ((b2)), ((b)));
					return;
				case 10:
					value.curStyleID = num2;
					return;
				case 14:
					num = ((value != null) ? 18 : 6);
					break;
				case 4:
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02ef;
				case 8:
					b2 = (byte)num3;
					num = ((b == b2) ? 3 : 13);
					break;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_018f;
				case 16:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 10;
						break;
					}
					return;
				case 7:
					num2 = value.curStyleID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0236;
				case 3:
					num = ((value == null) ? 12 : 7);
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != (1))
					{
					}
					goto IL_0155;
				case 5:
					value.curStyleID = num2;
					return;
				case 13:
					{
						num = ((b <= b2) ? 14 : 20);
						break;
					}
					IL_0236:
					num = 5;
					break;
					IL_018f:
					num = 19;
					break;
					IL_006e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 17);
						break;
					}
					goto IL_0155;
					IL_0155:
					num = 1;
					break;
					IL_02ef:
					num3 = num4;
					num = 8;
					break;
				}
			}
		}
	}
}
