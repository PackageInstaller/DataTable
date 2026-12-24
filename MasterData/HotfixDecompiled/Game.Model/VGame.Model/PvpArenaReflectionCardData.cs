namespace VGame.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class PvpArenaReflectionCardData : IMemoryPackable<PvpArenaReflectionCardData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class PvpArenaReflectionCardDataFormatter : MemoryPackFormatter<PvpArenaReflectionCardData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PvpArenaReflectionCardData value)
			{
				PvpArenaReflectionCardData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref PvpArenaReflectionCardData value)
			{
				PvpArenaReflectionCardData.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		public int id;

		[MemoryPackOrder(1)]
		public string name;

		[MemoryPackOrder(2)]
		public int star;

		[MemoryPackOrder(3)]
		public int lv;

		[MemoryPackOrder(4)]
		public int price;

		[MemoryPackOrder(5)]
		public bool equiped;

		[MemoryPackOrder(6)]
		public int cardMockId;

		static PvpArenaReflectionCardData()
		{
			PvpArenaReflectionCardData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1193_default;
			__obf_state_1193_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PvpArenaReflectionCardData>)(new PvpArenaReflectionCardDataFormatter()));
				goto IL_0074;
			__obf_state_1193_1:
				if (!MemoryPackFormatterProvider.IsRegistered<PvpArenaReflectionCardData[]>())
				{
					goto __obf_state_1193_2;
				}
				return;
			__obf_state_1193_default:
				if (!MemoryPackFormatterProvider.IsRegistered<PvpArenaReflectionCardData>())
				{
					goto __obf_state_1193_3;
				}
				goto IL_0074;
			__obf_state_1193_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<PvpArenaReflectionCardData[]>)(new ArrayFormatter<PvpArenaReflectionCardData>()));
					return;
				}
			IL_0074:
				goto __obf_state_1193_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PvpArenaReflectionCardData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.id);
			writer.WriteString(value.name);
			writer.WriteUnmanaged(in value.star, in value.lv, in value.price, in value.equiped, in value.cardMockId);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref PvpArenaReflectionCardData? value)
		{
			int num = 49;
			int num3 = default;
			byte b = default;
			int num7 = default;
			byte b2 = default;
			int num6 = default;
			int num4 = default;
			int num5 = default;
			int num2 = default;
			bool flag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 27:
					value.lv = num3;
					goto IL_08e0;
				case 4:
					b = (byte)num7;
					num = ((b2 != b) ? 5 : 24);
					break;
				case 16:
					if (3 <= b2)
					{
						num = 32;
						break;
					}
					goto IL_01c5;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b2 != 4)
					{
						num = 10;
						break;
					}
					goto IL_086f;
				case 21:
					value = new PvpArenaReflectionCardData();
					num = ((!MemoryPackSerializer.release) ? 47 : 46);
					break;
				case 43:
					if (6 <= b2)
					{
						num = 22;
						break;
					}
					goto IL_08d4;
				case 37:
					if (4 <= b2)
					{
						num = 40;
						break;
					}
					goto IL_06ee;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = 38;
						break;
					}
					num7 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 4;
					break;
				case 24:
					num = ((value == null) ? 23 : 15);
					break;
				case 2:
					value.id = num6;
					goto IL_028c;
				case 40:
					value.lv = num3;
					goto IL_06ee;
				case 52:
					value.cardMockId = num4;
					return;
				case 32:
					value.star = num5;
					goto IL_01c5;
				case 48:
					value.id = num6;
					value.name = text;
					value.star = num5;
					value.lv = num3;
					value.price = num2;
					value.equiped = flag;
					value.cardMockId = num4;
					return;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b2 != 3)
					{
						num = 41;
						break;
					}
					goto IL_086f;
				case 55:
					value.id = num6;
					goto IL_0814;
				case 38:
					value = null;
					return;
				case 47:
					if ((1) <= b2)
					{
						num = 55;
						break;
					}
					goto IL_0814;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 8;
						break;
					}
					goto IL_086f;
				case 12:
					if (6 <= b2)
					{
						num = 31;
						break;
					}
					goto IL_077e;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b2 != 3)
					{
						num = 36;
						break;
					}
					goto IL_086f;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 19;
						break;
					}
					goto IL_086f;
				case 53:
					value.name = text;
					goto IL_06e2;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b2 != 5)
					{
						num = 11;
						break;
					}
					goto IL_086f;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b2 != 5)
					{
						num = 3;
						break;
					}
					goto IL_086f;
				case 18:
					if (2 <= b2)
					{
						num = 26;
						break;
					}
					goto IL_0199;
				case 34:
					if (2 <= b2)
					{
						num = 53;
						break;
					}
					goto IL_06e2;
				case 31:
					value.equiped = flag;
					goto IL_077e;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b2 != 6)
					{
						num = 9;
						break;
					}
					goto IL_086f;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					_ = 7;
					goto IL_086f;
				case 5:
					num = ((b2 > b) ? 20 : 1);
					break;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b2 != (1))
					{
						num = 51;
						break;
					}
					goto IL_086f;
				case 25:
					num6 = 0;
					text = null;
					num5 = 0;
					num3 = 0;
					num2 = 0;
					flag = (byte)(0) != 0;
					num4 = 0;
					goto IL_03d1;
				case 17:
					value.cardMockId = num4;
					return;
				case 26:
					value.name = text;
					goto IL_0199;
				case 33:
					if (5 <= b2)
					{
						num = 29;
						break;
					}
					goto IL_0808;
				case 45:
					if (5 <= b2)
					{
						num = 50;
						break;
					}
					goto IL_06fa;
				case 15:
					num6 = value.id;
					text = value.name;
					num5 = value.star;
					num3 = value.lv;
					num2 = value.price;
					flag = value.equiped;
					num4 = value.cardMockId;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					goto IL_0391;
				case 51:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 6;
						break;
					}
					goto IL_086f;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b2 != 6)
					{
						num = 44;
						break;
					}
					goto IL_086f;
				case 1:
					num = ((value == null) ? 25 : 13);
					break;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int, bool, int>(out *(int*)((UIntPtr)(&num5)), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num4)));
					goto IL_010d;
				case 13:
					num6 = value.id;
					text = value.name;
					num5 = value.star;
					num3 = value.lv;
					num2 = value.price;
					flag = value.equiped;
					num4 = value.cardMockId;
					goto IL_03d1;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b2 != (1))
					{
						num = 14;
						break;
					}
					goto IL_086f;
				case 22:
					value.equiped = flag;
					goto IL_08d4;
				case 42:
					value.star = num5;
					goto IL_0498;
				case 54:
					if (4 <= b2)
					{
						num = 27;
						break;
					}
					goto IL_08e0;
				case 39:
					if (7 <= b2)
					{
						num = 52;
						break;
					}
					return;
				case 35:
					if (7 <= b2)
					{
						num = 17;
						break;
					}
					return;
				case 29:
					value.price = num2;
					goto IL_0808;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b2 != 7)
					{
					}
					goto IL_086f;
				case 7:
					if (3 <= b2)
					{
						num = 42;
						break;
					}
					goto IL_0498;
				case 46:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 2;
						break;
					}
					goto IL_028c;
				case 0:
					if (value == null)
					{
						goto IL_010d;
					}
					goto IL_0391;
				case 50:
					value.price = num2;
					goto IL_06fa;
				case 20:
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(PvpArenaReflectionCardData)), ((b)), ((b2)));
						return;
					}
					IL_06ee:
					num = 45;
					break;
					IL_0498:
					num = 37;
					break;
					IL_010d:
					num = 21;
					break;
					IL_0814:
					num = 34;
					break;
					IL_08e0:
					num = 33;
					break;
					IL_0391:
					num = 48;
					break;
					IL_06fa:
					num = 12;
					break;
					IL_0808:
					num = 43;
					break;
					IL_03d1:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 28 : 30);
						break;
					}
					goto IL_086f;
					IL_028c:
					num = 18;
					break;
					IL_08d4:
					num = 35;
					break;
					IL_01c5:
					num = 54;
					break;
					IL_0199:
					num = 7;
					break;
					IL_086f:
					num = 0;
					break;
					IL_06e2:
					num = 16;
					break;
					IL_077e:
					num = 39;
					break;
				}
			}
		}
	}
}
