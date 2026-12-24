namespace VGame.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class OneShotRedDotStore : IMemoryPackable<OneShotRedDotStore>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class OneShotRedDotStoreFormatter : MemoryPackFormatter<OneShotRedDotStore>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OneShotRedDotStore value)
			{
				OneShotRedDotStore.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref OneShotRedDotStore value)
			{
				OneShotRedDotStore.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		public Dictionary<int, OneShotRedDotRecord> Records = new Dictionary<int, OneShotRedDotRecord>();

		static OneShotRedDotStore()
		{
			OneShotRedDotStore.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1195_default;
			__obf_state_1195_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OneShotRedDotStore>)(new OneShotRedDotStoreFormatter()));
				goto IL_0065;
			__obf_state_1195_default:
				if (!MemoryPackFormatterProvider.IsRegistered<OneShotRedDotStore>())
				{
					goto __obf_state_1195_0;
				}
				goto IL_0065;
			__obf_state_1195_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<int, OneShotRedDotRecord>>)(new DictionaryFormatter<int, OneShotRedDotRecord>()));
				return;
			__obf_state_1195_3:
				if (!MemoryPackFormatterProvider.IsRegistered<OneShotRedDotStore[]>())
				{
					goto __obf_state_1195_5;
				}
				goto IL_0026;
			__obf_state_1195_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<int, OneShotRedDotRecord>>())
				{
					goto __obf_state_1195_4;
				}
				return;
			__obf_state_1195_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<OneShotRedDotStore[]>)(new ArrayFormatter<OneShotRedDotStore>()));
					goto IL_0026;
				}
			IL_0065:
				goto __obf_state_1195_3;
			IL_0026:
				goto __obf_state_1195_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OneShotRedDotStore? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2097817526), (-2097817525)) : (1));
			writer.WriteObjectHeader(memberCount);
			writer.WriteValue(in value.Records);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref OneShotRedDotStore? value)
		{
			int num = 7;
			Dictionary<int, OneShotRedDotRecord> records = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, OneShotRedDotRecord>?*)((UIntPtr)(&records)));
					ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01e8;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 21 : 3);
					}
					else
					{
						num = 16;
					}
					break;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, OneShotRedDotRecord>?*)((UIntPtr)(&records)));
					if (b != (1))
					{
					}
					goto IL_01e8;
				case 16:
					value = null;
					return;
				case 20:
					num = ((b <= b2) ? 19 : 8);
					break;
				case 9:
					records = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<int, OneShotRedDotRecord>>();
					goto IL_015e;
				case 1:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					return;
				case 17:
					num = ((value == null) ? 9 : 5);
					break;
				case 18:
					b2 = (byte)num3;
					num = ((b == b2) ? 17 : 20);
					break;
				case 19:
					num = ((value != null) ? 12 : 11);
					break;
				case 3:
					num2 = 1;
					goto IL_02cc;
				case 2:
					value.Records = records;
					return;
				case 13:
					value.Records = records;
					return;
				case 21:
					num2 = 1;
					goto IL_02cc;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(OneShotRedDotStore)), ((b2)), ((b)));
					return;
				case 6:
					value.Records = records;
					return;
				case 11:
					records = null;
					goto IL_00f2;
				case 5:
					records = value.Records;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, OneShotRedDotRecord>?*)((UIntPtr)(&records)));
					goto IL_01b3;
				case 14:
					value = new OneShotRedDotStore();
					num = ((!MemoryPackSerializer.release) ? 1 : 10);
					break;
				case 10:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					return;
				case 15:
					if (value == null)
					{
						goto IL_015e;
					}
					goto IL_01b3;
				case 12:
					{
						records = value.Records;
						goto IL_00f2;
					}
					IL_01b3:
					num = 2;
					break;
					IL_00f2:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 0 : 4);
						break;
					}
					goto IL_01e8;
					IL_02cc:
					num3 = num2;
					num = 18;
					break;
					IL_015e:
					num = 14;
					break;
					IL_01e8:
					num = 15;
					break;
				}
			}
		}
	}
}
