namespace VGame.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class LocalStorageUnit : IMemoryPackable<LocalStorageUnit>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class LocalStorageUnitFormatter : MemoryPackFormatter<LocalStorageUnit>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LocalStorageUnit value)
			{
				LocalStorageUnit.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref LocalStorageUnit value)
			{
				LocalStorageUnit.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		public string Key { get; set; }

		[MemoryPackOrder(1)]
		public object Value { get; set; }

		[MemoryPackOrder(2)]
		public string Tag { get; set; }

		static LocalStorageUnit()
		{
			LocalStorageUnit.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<LocalStorageUnit[]>())
					{
						num = 2;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<LocalStorageUnit>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<LocalStorageUnit>)(new LocalStorageUnitFormatter()));
					break;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<LocalStorageUnit[]>)(new ArrayFormatter<LocalStorageUnit>()));
					return;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LocalStorageUnit? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(((LocalStorageUnit)(value)).Key);
			writer.WriteValue<object>(((LocalStorageUnit)(value)).Value);
			writer.WriteString(((LocalStorageUnit)(value)).Tag);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref LocalStorageUnit? value)
		{
			int num = 10;
			object obj = default;
			byte b = default;
			string text2 = default;
			string text = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 23:
					text2 = ((LocalStorageUnit)(value)).Key;
					obj = ((LocalStorageUnit)(value)).Value;
					text = ((LocalStorageUnit)(value)).Tag;
					goto IL_00c8;
				case 13:
					text2 = null;
					obj = null;
					text = null;
					goto IL_00c8;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(object?*)((UIntPtr)(&obj)));
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_04a6;
				case 24:
					value = null;
					return;
				case 18:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0158;
				case 6:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					return;
				case 28:
					text2 = ((LocalStorageUnit)(value)).Key;
					obj = ((LocalStorageUnit)(value)).Value;
					text = ((LocalStorageUnit)(value)).Tag;
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(object?*)((UIntPtr)(&obj)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0331;
				case 7:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 26:
					if (value != null)
					{
						goto IL_0331;
					}
					goto IL_04dd;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 25;
					}
					else
					{
						num = 24;
					}
					break;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(object?*)((UIntPtr)(&obj)));
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_04a6;
				case 30:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_02cc;
				case 2:
					((LocalStorageUnit)(value)).Tag = (string)(text);
					return;
				case 14:
					num = ((b <= b2) ? 27 : 29);
					break;
				case 12:
					value = new LocalStorageUnit();
					num = ((!MemoryPackSerializer.release) ? 21 : 0);
					break;
				case 29:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(LocalStorageUnit)), ((b2)), ((b)));
					return;
				case 11:
					num = ((value == null) ? 8 : 28);
					break;
				case 31:
					((LocalStorageUnit)(value)).Key = (string)(text2);
					((LocalStorageUnit)(value)).Value = (obj);
					((LocalStorageUnit)(value)).Tag = (string)(text);
					return;
				case 20:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 3;
					goto IL_04a6;
				case 15:
					((LocalStorageUnit)(value)).Value = (obj);
					goto IL_0158;
				case 5:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_04a6;
				case 27:
					num = ((value == null) ? 13 : 23);
					break;
				case 25:
					b2 = (byte)num2;
					num = ((b != b2) ? 14 : 11);
					break;
				case 21:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0241;
				case 19:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 17;
						break;
					}
					goto IL_04a6;
				case 1:
					((LocalStorageUnit)(value)).Key = (string)(text2);
					goto IL_02d8;
				case 16:
					((LocalStorageUnit)(value)).Key = (string)(text2);
					goto IL_0241;
				case 22:
					((LocalStorageUnit)(value)).Value = (obj);
					goto IL_02cc;
				case 3:
					((LocalStorageUnit)(value)).Tag = (string)(text);
					return;
				case 0:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_02d8;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					obj = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<object>();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_04dd;
				case 9:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 3)
						{
						}
						goto IL_04a6;
					}
					IL_02d8:
					num = 30;
					break;
					IL_00c8:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 5 : 19);
						break;
					}
					goto IL_04a6;
					IL_0241:
					num = 18;
					break;
					IL_0158:
					num = 7;
					break;
					IL_04a6:
					num = 26;
					break;
					IL_04dd:
					num = 12;
					break;
					IL_0331:
					num = 31;
					break;
					IL_02cc:
					num = 6;
					break;
				}
			}
		}
	}
}
