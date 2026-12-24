namespace VGame.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class OneShotRedDotRecord : IMemoryPackable<OneShotRedDotRecord>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class OneShotRedDotRecordFormatter : MemoryPackFormatter<OneShotRedDotRecord>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OneShotRedDotRecord value)
			{
				OneShotRedDotRecord.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref OneShotRedDotRecord value)
			{
				OneShotRedDotRecord.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		public int Key;

		[MemoryPackOrder(1)]
		public int State;

		[MemoryPackOrder(2)]
		public long FirstSeenTs;

		static OneShotRedDotRecord()
		{
			OneShotRedDotRecord.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<OneShotRedDotRecord[]>())
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<OneShotRedDotRecord[]>)(new ArrayFormatter<OneShotRedDotRecord>()));
					return;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<OneShotRedDotRecord>)(new OneShotRedDotRecordFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<OneShotRedDotRecord>())
					{
						num = 2;
						continue;
					}
					break;
				}
				num = 3;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OneShotRedDotRecord? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.Key, in value.State, in value.FirstSeenTs);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref OneShotRedDotRecord? value)
		{
			int num = 19;
			long firstSeenTs = default;
			byte b = default;
			byte b2 = default;
			int key = default;
			int state = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					value = new OneShotRedDotRecord();
					num = (MemoryPackSerializer.release ? 15 : 5);
					break;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&firstSeenTs)));
					_ = 3;
					goto IL_00e4;
				case 18:
					num = ((b > b2) ? 10 : 31);
					break;
				case 5:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_01a1;
				case 28:
					value.Key = key;
					goto IL_01a1;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&key)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						break;
					}
					goto IL_00e4;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, long>(out *(int*)((UIntPtr)(&key)), out *(int*)((UIntPtr)(&state)), out *(long*)((UIntPtr)(&firstSeenTs)));
					goto IL_02eb;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&state)));
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_00e4;
				case 9:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					return;
				case 7:
					if (value != null)
					{
						goto IL_021f;
					}
					goto IL_02eb;
				case 14:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0173;
				case 13:
					key = ExprUtility.Multiply((-1691519837), (0));
					state = ExprUtility.Multiply((-1691519837), (0));
					firstSeenTs = 0;
					goto IL_022b;
				case 22:
					key = value.Key;
					state = value.State;
					firstSeenTs = value.FirstSeenTs;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&key)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&state)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&firstSeenTs)));
					goto IL_021f;
				case 31:
					num = ((value != null) ? 20 : 13);
					break;
				case 16:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					value.FirstSeenTs = firstSeenTs;
					return;
				case 15:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 12;
						break;
					}
					goto IL_00c1;
				case 12:
					value.Key = key;
					goto IL_00c1;
				case 30:
					value.State = state;
					goto IL_0125;
				case 25:
					b2 = (byte)num2;
					num = ((b == b2) ? 17 : 18);
					break;
				case 0:
					value.Key = key;
					value.State = state;
					value.FirstSeenTs = firstSeenTs;
					return;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(OneShotRedDotRecord)), ((b2)), ((b)));
					return;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&firstSeenTs)));
					if (b != 3)
					{
					}
					goto IL_00e4;
				case 8:
					value.State = state;
					goto IL_0173;
				case 11:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0125;
				case 29:
					value.FirstSeenTs = firstSeenTs;
					return;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&key)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_00e4;
				case 20:
					key = value.Key;
					state = value.State;
					firstSeenTs = value.FirstSeenTs;
					goto IL_022b;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 3 : 3);
						num = 25;
					}
					else
					{
						num = 4;
					}
					break;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&state)));
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_00e4;
				case 4:
					value = null;
					return;
				case 17:
					{
						num = ((value == null) ? 21 : 22);
						break;
					}
					IL_01a1:
					num = 11;
					break;
					IL_021f:
					num = 0;
					break;
					IL_0173:
					num = 16;
					break;
					IL_00e4:
					num = 7;
					break;
					IL_0125:
					num = 9;
					break;
					IL_00c1:
					num = 14;
					break;
					IL_02eb:
					num = 26;
					break;
					IL_022b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 27 : 24);
						break;
					}
					goto IL_00e4;
				}
			}
		}
	}
}
