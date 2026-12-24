namespace VGame.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class QualityDetailRecord : IMemoryPackable<QualityDetailRecord>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class QualityDetailRecordFormatter : MemoryPackFormatter<QualityDetailRecord>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref QualityDetailRecord value)
			{
				QualityDetailRecord.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref QualityDetailRecord value)
			{
				QualityDetailRecord.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		public string Name { get; set; }

		[MemoryPackOrder(1)]
		public int Level { get; set; }

		[MemoryPackOrder(2)]
		public string ConfigJson { get; set; }

		static QualityDetailRecord()
		{
			QualityDetailRecord.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1199_default;
			__obf_state_1199_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<QualityDetailRecord[]>)(new ArrayFormatter<QualityDetailRecord>()));
				return;
			__obf_state_1199_default:
				if (!MemoryPackFormatterProvider.IsRegistered<QualityDetailRecord>())
				{
					goto __obf_state_1199_0;
				}
				goto IL_001e;
			__obf_state_1199_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<QualityDetailRecord>)(new QualityDetailRecordFormatter()));
				goto IL_001e;
			__obf_state_1199_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<QualityDetailRecord[]>())
					{
						goto __obf_state_1199_2;
					}
					return;
				}
			IL_001e:
				goto __obf_state_1199_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref QualityDetailRecord? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(((QualityDetailRecord)(value)).Name);
			writer.WriteUnmanaged<int>(((QualityDetailRecord)(value)).Level);
			writer.WriteString(((QualityDetailRecord)(value)).ConfigJson);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref QualityDetailRecord? value)
		{
			int num = 1;
			int num2 = default;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					((QualityDetailRecord)(value)).Name = (string)(text2);
					((QualityDetailRecord)(value)).Level = (num2);
					((QualityDetailRecord)(value)).ConfigJson = (string)(text);
					return;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b2 != 2)
					{
						num = 16;
						break;
					}
					goto IL_0282;
				case 22:
					b = (byte)num3;
					num = ((b2 == b) ? 3 : 12);
					break;
				case 13:
					if (value != null)
					{
						goto IL_01d9;
					}
					goto IL_03dc;
				case 28:
					text2 = ((QualityDetailRecord)(value)).Name;
					num2 = ((QualityDetailRecord)(value)).Level;
					text = ((QualityDetailRecord)(value)).ConfigJson;
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_01d9;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b2 != 2)
					{
						num = 5;
						break;
					}
					goto IL_0282;
				case 25:
					if ((1) <= b2)
					{
						num = 26;
						break;
					}
					goto IL_02e6;
				case 12:
					num = ((b2 > b) ? 21 : 8);
					break;
				case 15:
					((QualityDetailRecord)(value)).Name = (string)(text2);
					goto IL_024c;
				case 4:
					value = null;
					return;
				case 11:
					if (2 <= b2)
					{
						num = 14;
						break;
					}
					goto IL_0211;
				case 16:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 3;
					goto IL_0282;
				case 7:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_03dc;
				case 31:
					((QualityDetailRecord)(value)).ConfigJson = (string)(text);
					return;
				case 2:
					((QualityDetailRecord)(value)).Level = (num2);
					goto IL_04f6;
				case 18:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 15;
						break;
					}
					goto IL_024c;
				case 19:
					value = new QualityDetailRecord();
					num = ((!MemoryPackSerializer.release) ? 18 : 25);
					break;
				case 3:
					num = ((value != null) ? 28 : 7);
					break;
				case 27:
					((QualityDetailRecord)(value)).ConfigJson = (string)(text);
					return;
				case 0:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 23;
						break;
					}
					goto IL_0282;
				case 14:
					((QualityDetailRecord)(value)).Level = (num2);
					goto IL_0211;
				case 26:
					((QualityDetailRecord)(value)).Name = (string)(text2);
					goto IL_02e6;
				case 30:
					if (3 <= b2)
					{
						num = 27;
						break;
					}
					return;
				case 24:
					if (2 <= b2)
					{
						num = 2;
						break;
					}
					goto IL_04f6;
				case 6:
					text2 = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					text = null;
					goto IL_0502;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
					}
					goto IL_0282;
				case 29:
					text2 = ((QualityDetailRecord)(value)).Name;
					num2 = ((QualityDetailRecord)(value)).Level;
					text = ((QualityDetailRecord)(value)).ConfigJson;
					goto IL_0502;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = 4;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 3 : 3);
					num = 22;
					break;
				case 20:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 17;
						break;
					}
					goto IL_0282;
				case 10:
					if (3 <= b2)
					{
						num = 31;
						break;
					}
					return;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(QualityDetailRecord)), ((b)), ((b2)));
					return;
				case 8:
					{
						num = ((value != null) ? 29 : 6);
						break;
					}
					IL_03dc:
					num = 19;
					break;
					IL_0211:
					num = 30;
					break;
					IL_024c:
					num = 11;
					break;
					IL_0502:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 0 : 20);
						break;
					}
					goto IL_0282;
					IL_0282:
					num = 13;
					break;
					IL_02e6:
					num = 24;
					break;
					IL_01d9:
					num = 9;
					break;
					IL_04f6:
					num = 10;
					break;
				}
			}
		}
	}
}
