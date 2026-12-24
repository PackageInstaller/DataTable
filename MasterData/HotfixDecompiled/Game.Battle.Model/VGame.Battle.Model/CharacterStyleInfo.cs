namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class CharacterStyleInfo : IMemoryPackable<CharacterStyleInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CharacterStyleInfoFormatter : MemoryPackFormatter<CharacterStyleInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterStyleInfo value)
			{
				CharacterStyleInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CharacterStyleInfo value)
			{
				VGame.Battle.Model.CharacterStyleInfo.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("vtypeID")]
		[MemoryPackOrder(0)]
		public int vtypeID;

		[fsSerializeAs("styleID")]
		[MemoryPackOrder(1)]
		public List<int> styleID = new List<int>();

		[MemoryPackConstructor]
		public CharacterStyleInfo()
		{
		}

		public CharacterStyleInfo(Cfg.CharacterStyleInfo data)
		{
			vtypeID = ((Cfg.CharacterStyleInfo)(data)).VtypeID;
			styleID.Clear();
			styleID.AddRange(((Cfg.CharacterStyleInfo)(data)).StyleID);
		}

		static CharacterStyleInfo()
		{
			VGame.Battle.Model.CharacterStyleInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2488_default;
			__obf_state_2488_default:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.Battle.Model.CharacterStyleInfo>())
				{
					goto __obf_state_2488_3;
				}
				goto IL_0026;
			__obf_state_2488_0:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2488_4;
				}
				return;
			__obf_state_2488_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2488_5:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.Battle.Model.CharacterStyleInfo[]>())
				{
					goto __obf_state_2488_1;
				}
				goto IL_007a;
			__obf_state_2488_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.Battle.Model.CharacterStyleInfo[]>)(new ArrayFormatter<CharacterStyleInfo>()));
				goto IL_007a;
			__obf_state_2488_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.Battle.Model.CharacterStyleInfo>)(new CharacterStyleInfoFormatter()));
					goto IL_0026;
				}
			IL_007a:
				goto __obf_state_2488_0;
			IL_0026:
				goto __obf_state_2488_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterStyleInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.vtypeID);
			writer.WriteValue(in value.styleID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CharacterStyleInfo? value)
		{
			int num = 12;
			int num2 = default;
			List<int> list = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					num2 = value.vtypeID;
					list = value.styleID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					goto IL_007b;
				case 22:
					value = new CharacterStyleInfo();
					num = (MemoryPackSerializer.release ? 3 : 9);
					break;
				case 25:
					value.styleID = list;
					return;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						break;
					}
					goto IL_0215;
				case 9:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_033f;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					_ = 2;
					goto IL_0215;
				case 18:
					num = ((value == null) ? 0 : 16);
					break;
				case 19:
					num = ((value != null) ? 23 : 20);
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					goto IL_014c;
				case 5:
					value = null;
					return;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CharacterStyleInfo)), ((b2)), ((b)));
					return;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 2)
					{
					}
					goto IL_0215;
				case 10:
					b2 = (byte)num3;
					num = ((b != b2) ? 8 : 18);
					break;
				case 6:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_0215;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 10;
					}
					else
					{
						num = 5;
					}
					break;
				case 17:
					value.vtypeID = num2;
					goto IL_033f;
				case 23:
					num2 = value.vtypeID;
					list = value.styleID;
					goto IL_00d2;
				case 20:
					num2 = 0;
					list = null;
					goto IL_00d2;
				case 7:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 15:
					value.styleID = list;
					return;
				case 1:
					value.vtypeID = num2;
					goto IL_01be;
				case 8:
					num = ((b > b2) ? 13 : 19);
					break;
				case 14:
					if (value != null)
					{
						goto IL_007b;
					}
					goto IL_014c;
				case 3:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_01be;
				case 21:
					{
						value.vtypeID = num2;
						value.styleID = list;
						return;
					}
					IL_01be:
					num = 6;
					break;
					IL_00d2:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 24 : 4);
						break;
					}
					goto IL_0215;
					IL_014c:
					num = 22;
					break;
					IL_007b:
					num = 21;
					break;
					IL_0215:
					num = 14;
					break;
					IL_033f:
					num = 7;
					break;
				}
			}
		}
	}
}
