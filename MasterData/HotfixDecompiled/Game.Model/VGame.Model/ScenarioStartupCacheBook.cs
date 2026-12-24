namespace VGame.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class ScenarioStartupCacheBook : IMemoryPackable<ScenarioStartupCacheBook>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ScenarioStartupCacheBookFormatter : MemoryPackFormatter<ScenarioStartupCacheBook>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ScenarioStartupCacheBook value)
			{
				ScenarioStartupCacheBook.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ScenarioStartupCacheBook value)
			{
				ScenarioStartupCacheBook.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		public Dictionary<int, ScenarioStartupCacheData> Entries { get; set; }

		[MemoryPackOrder(1)]
		public bool AutoMaxDifficulty { get; set; }

		[MemoryPackOrder(2)]
		public Dictionary<int, ScenarioStartupCacheData> CommissionEntries { get; set; }

		static ScenarioStartupCacheBook()
		{
			ScenarioStartupCacheBook.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1197_default;
			__obf_state_1197_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ScenarioStartupCacheBook[]>)(new ArrayFormatter<ScenarioStartupCacheBook>()));
				goto IL_0069;
			__obf_state_1197_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<int, ScenarioStartupCacheData>>)(new DictionaryFormatter<int, ScenarioStartupCacheData>()));
				return;
			__obf_state_1197_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ScenarioStartupCacheBook>)(new ScenarioStartupCacheBookFormatter()));
				goto IL_00b1;
			__obf_state_1197_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ScenarioStartupCacheBook>())
				{
					goto __obf_state_1197_1;
				}
				goto IL_00b1;
			__obf_state_1197_5:
				if (!MemoryPackFormatterProvider.IsRegistered<ScenarioStartupCacheBook[]>())
				{
					goto __obf_state_1197_3;
				}
				goto IL_0069;
			__obf_state_1197_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<int, ScenarioStartupCacheData>>())
					{
						goto __obf_state_1197_0;
					}
					return;
				}
			IL_0069:
				goto __obf_state_1197_2;
			IL_00b1:
				goto __obf_state_1197_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ScenarioStartupCacheBook? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteObjectHeader(memberCount);
			writer.WriteValue<Dictionary<int, ScenarioStartupCacheData>>(((ScenarioStartupCacheBook)(value)).Entries);
			writer.WriteUnmanaged<bool>(((ScenarioStartupCacheBook)(value)).AutoMaxDifficulty);
			writer.WriteValue<Dictionary<int, ScenarioStartupCacheData>>(((ScenarioStartupCacheBook)(value)).CommissionEntries);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ScenarioStartupCacheBook? value)
		{
			int num = 27;
			Dictionary<int, ScenarioStartupCacheData> dictionary = default;
			bool flag = default;
			Dictionary<int, ScenarioStartupCacheData> dictionary2 = default;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					dictionary = ((ScenarioStartupCacheBook)(value)).Entries;
					flag = ((ScenarioStartupCacheBook)(value)).AutoMaxDifficulty;
					dictionary2 = ((ScenarioStartupCacheBook)(value)).CommissionEntries;
					goto IL_00fc;
				case 24:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 5:
					value = null;
					return;
				case 14:
					dictionary = null;
					flag = (byte)(0) != 0;
					dictionary2 = null;
					goto IL_00fc;
				case 28:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_01e0;
				case 18:
					((ScenarioStartupCacheBook)(value)).Entries = (Dictionary<int, ScenarioStartupCacheData>)(dictionary);
					goto IL_01cd;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 5;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 4;
					break;
				case 1:
					num = ((value != null) ? 19 : 14);
					break;
				case 4:
					b2 = (byte)num2;
					num = ((b != b2) ? 26 : 13);
					break;
				case 13:
					num = ((value != null) ? 20 : 6);
					break;
				case 26:
					num = ((b <= b2) ? 1 : 22);
					break;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, ScenarioStartupCacheData>?*)((UIntPtr)(&dictionary)));
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_0153;
				case 16:
					((ScenarioStartupCacheBook)(value)).Entries = (Dictionary<int, ScenarioStartupCacheData>)(dictionary);
					goto IL_02ec;
				case 20:
					dictionary = ((ScenarioStartupCacheBook)(value)).Entries;
					flag = ((ScenarioStartupCacheBook)(value)).AutoMaxDifficulty;
					dictionary2 = ((ScenarioStartupCacheBook)(value)).CommissionEntries;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, ScenarioStartupCacheData>?*)((UIntPtr)(&dictionary)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, ScenarioStartupCacheData>?*)((UIntPtr)(&dictionary2)));
					goto IL_04f4;
				case 0:
					((ScenarioStartupCacheBook)(value)).Entries = (Dictionary<int, ScenarioStartupCacheData>)(dictionary);
					((ScenarioStartupCacheBook)(value)).AutoMaxDifficulty = ((flag ? ((byte)1) : ((byte)0))) != 0;
					((ScenarioStartupCacheBook)(value)).CommissionEntries = (Dictionary<int, ScenarioStartupCacheData>)(dictionary2);
					return;
				case 21:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_02ec;
				case 10:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0111;
				case 11:
					if (3 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 2:
					value = new ScenarioStartupCacheBook();
					num = (MemoryPackSerializer.release ? 25 : 21);
					break;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, ScenarioStartupCacheData>?*)((UIntPtr)(&dictionary2)));
					if (b != 3)
					{
					}
					goto IL_0153;
				case 22:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ScenarioStartupCacheBook)), ((b2)), ((b)));
					return;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_0153;
				case 6:
					dictionary = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<int, ScenarioStartupCacheData>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					dictionary2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<int, ScenarioStartupCacheData>>();
					goto IL_044c;
				case 8:
					((ScenarioStartupCacheBook)(value)).AutoMaxDifficulty = ((flag ? ((byte)1) : ((byte)0))) != 0;
					goto IL_01e0;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_0153;
				case 12:
					if (value == null)
					{
						goto IL_044c;
					}
					goto IL_04f4;
				case 23:
					((ScenarioStartupCacheBook)(value)).CommissionEntries = (Dictionary<int, ScenarioStartupCacheData>)(dictionary2);
					return;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, ScenarioStartupCacheData>?*)((UIntPtr)(&dictionary2)));
					_ = 3;
					goto IL_0153;
				case 15:
					((ScenarioStartupCacheBook)(value)).CommissionEntries = (Dictionary<int, ScenarioStartupCacheData>)(dictionary2);
					return;
				case 3:
					((ScenarioStartupCacheBook)(value)).AutoMaxDifficulty = ((flag ? ((byte)1) : ((byte)0))) != 0;
					goto IL_0111;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, ScenarioStartupCacheData>?*)((UIntPtr)(&dictionary)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 9;
						break;
					}
					goto IL_0153;
				case 25:
					{
						if ((1) <= b)
						{
							num = 18;
							break;
						}
						goto IL_01cd;
					}
					IL_01cd:
					num = 10;
					break;
					IL_044c:
					num = 2;
					break;
					IL_00fc:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 17 : 31);
						break;
					}
					goto IL_0153;
					IL_01e0:
					num = 11;
					break;
					IL_0111:
					num = 24;
					break;
					IL_04f4:
					num = 0;
					break;
					IL_02ec:
					num = 28;
					break;
					IL_0153:
					num = 12;
					break;
				}
			}
		}
	}
}
