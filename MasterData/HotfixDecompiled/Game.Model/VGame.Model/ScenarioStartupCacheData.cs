namespace VGame.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class ScenarioStartupCacheData : IMemoryPackable<ScenarioStartupCacheData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ScenarioStartupCacheDataFormatter : MemoryPackFormatter<ScenarioStartupCacheData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ScenarioStartupCacheData value)
			{
				ScenarioStartupCacheData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ScenarioStartupCacheData value)
			{
				ScenarioStartupCacheData.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		public int ScriptID { get; set; }

		[MemoryPackOrder(1)]
		public List<int> MemoryCardIDs { get; set; }

		[MemoryPackOrder(2)]
		public int ChessBagID { get; set; }

		[MemoryPackOrder(3)]
		public List<int> ChessCardIDs { get; set; }

		[MemoryPackOrder(4)]
		public List<int> CharacterIPs { get; set; }

		[MemoryPackOrder(5)]
		public List<int> AssistCardIDs { get; set; }

		[MemoryPackOrder(6)]
		public int Difficulty { get; set; }

		static ScenarioStartupCacheData()
		{
			ScenarioStartupCacheData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1198_default;
			__obf_state_1198_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ScenarioStartupCacheData[]>)(new ArrayFormatter<ScenarioStartupCacheData>()));
				goto IL_0063;
			__obf_state_1198_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_1198_0;
				}
				return;
			__obf_state_1198_3:
				if (!MemoryPackFormatterProvider.IsRegistered<ScenarioStartupCacheData[]>())
				{
					goto __obf_state_1198_5;
				}
				goto IL_0063;
			__obf_state_1198_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ScenarioStartupCacheData>())
				{
					goto __obf_state_1198_4;
				}
				goto IL_002e;
			__obf_state_1198_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ScenarioStartupCacheData>)(new ScenarioStartupCacheDataFormatter()));
				goto IL_002e;
			__obf_state_1198_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
					return;
				}
			IL_0063:
				goto __obf_state_1198_2;
			IL_002e:
				goto __obf_state_1198_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ScenarioStartupCacheData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader<int>(propertyCount, ((ScenarioStartupCacheData)(value)).ScriptID);
			writer.WriteValue<List<int>>(((ScenarioStartupCacheData)(value)).MemoryCardIDs);
			writer.WriteUnmanaged<int>(((ScenarioStartupCacheData)(value)).ChessBagID);
			writer.WriteValue<List<int>>(((ScenarioStartupCacheData)(value)).ChessCardIDs);
			writer.WriteValue<List<int>>(((ScenarioStartupCacheData)(value)).CharacterIPs);
			writer.WriteValue<List<int>>(((ScenarioStartupCacheData)(value)).AssistCardIDs);
			writer.WriteUnmanaged<int>(((ScenarioStartupCacheData)(value)).Difficulty);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ScenarioStartupCacheData? value)
		{
			int num = 44;
			int num4 = default;
			byte b = default;
			int num2 = default;
			List<int> list4 = default;
			int num3 = default;
			List<int> list3 = default;
			List<int> list = default;
			List<int> list2 = default;
			byte b2 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					((ScenarioStartupCacheData)(value)).Difficulty = (num4);
					return;
				case 6:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_01cf;
				case 0:
					num2 = ((ScenarioStartupCacheData)(value)).ScriptID;
					list4 = ((ScenarioStartupCacheData)(value)).MemoryCardIDs;
					num3 = ((ScenarioStartupCacheData)(value)).ChessBagID;
					list3 = ((ScenarioStartupCacheData)(value)).ChessCardIDs;
					list = ((ScenarioStartupCacheData)(value)).CharacterIPs;
					list2 = ((ScenarioStartupCacheData)(value)).AssistCardIDs;
					num4 = ((ScenarioStartupCacheData)(value)).Difficulty;
					goto IL_046b;
				case 55:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_02c1;
				case 46:
					((ScenarioStartupCacheData)(value)).ChessCardIDs = (List<int>)(list3);
					goto IL_05e1;
				case 22:
					((ScenarioStartupCacheData)(value)).ChessBagID = (num3);
					goto IL_02a9;
				case 30:
					((ScenarioStartupCacheData)(value)).AssistCardIDs = (List<int>)(list2);
					goto IL_04c0;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list4)));
					if (b != 2)
					{
						num = 54;
						break;
					}
					goto IL_0218;
				case 8:
					if (6 <= b)
					{
						num = 37;
						break;
					}
					goto IL_05f9;
				case 20:
					num = ((b <= b2) ? 31 : 17);
					break;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_0218;
				case 12:
					value = new ScenarioStartupCacheData();
					num = (MemoryPackSerializer.release ? 6 : 3);
					break;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 5)
					{
						num = 27;
						break;
					}
					goto IL_0218;
				case 16:
					num2 = 0;
					list4 = null;
					num3 = 0;
					list3 = null;
					list = null;
					list2 = null;
					num4 = 0;
					goto IL_046b;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ScenarioStartupCacheData)), ((b2)), ((b)));
					return;
				case 41:
					((ScenarioStartupCacheData)(value)).ScriptID = (num2);
					((ScenarioStartupCacheData)(value)).MemoryCardIDs = (List<int>)(list4);
					((ScenarioStartupCacheData)(value)).ChessBagID = (num3);
					((ScenarioStartupCacheData)(value)).ChessCardIDs = (List<int>)(list3);
					((ScenarioStartupCacheData)(value)).CharacterIPs = (List<int>)(list);
					((ScenarioStartupCacheData)(value)).AssistCardIDs = (List<int>)(list2);
					((ScenarioStartupCacheData)(value)).Difficulty = (num4);
					return;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_0218;
				case 32:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0946;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_0218;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num5 = (MemoryPackSerializer.release ? 7 : 7);
						num = 15;
					}
					else
					{
						num = 28;
					}
					break;
				case 49:
					((ScenarioStartupCacheData)(value)).CharacterIPs = (List<int>)(list);
					goto IL_0562;
				case 23:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0368;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					list4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					list3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					goto IL_08f1;
				case 42:
					((ScenarioStartupCacheData)(value)).MemoryCardIDs = (List<int>)(list4);
					goto IL_0946;
				case 19:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_05d5;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list2)));
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_0218;
				case 28:
					value = null;
					return;
				case 43:
					((ScenarioStartupCacheData)(value)).Difficulty = (num4);
					return;
				case 34:
					((ScenarioStartupCacheData)(value)).ChessBagID = (num3);
					goto IL_05d5;
				case 31:
					num = ((value != null) ? 0 : 16);
					break;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 7)
					{
					}
					goto IL_0218;
				case 15:
					b2 = (byte)num5;
					num = ((b != b2) ? 20 : 51);
					break;
				case 35:
					((ScenarioStartupCacheData)(value)).ChessCardIDs = (List<int>)(list3);
					goto IL_0368;
				case 7:
					((ScenarioStartupCacheData)(value)).ScriptID = (num2);
					goto IL_01cf;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list3)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 26;
						break;
					}
					goto IL_0218;
				case 48:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0562;
				case 39:
					num2 = ((ScenarioStartupCacheData)(value)).ScriptID;
					list4 = ((ScenarioStartupCacheData)(value)).MemoryCardIDs;
					num3 = ((ScenarioStartupCacheData)(value)).ChessBagID;
					list3 = ((ScenarioStartupCacheData)(value)).ChessCardIDs;
					list = ((ScenarioStartupCacheData)(value)).CharacterIPs;
					list2 = ((ScenarioStartupCacheData)(value)).AssistCardIDs;
					num4 = ((ScenarioStartupCacheData)(value)).Difficulty;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					goto IL_04cc;
				case 40:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					return;
				case 2:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_02a9;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list4)));
					if (b != 2)
					{
						num = 50;
						break;
					}
					goto IL_0218;
				case 24:
					if (value != null)
					{
						goto IL_04cc;
					}
					goto IL_08f1;
				case 14:
					if (7 <= b)
					{
						num = 21;
						break;
					}
					return;
				case 9:
					if (4 <= b)
					{
						num = 46;
						break;
					}
					goto IL_05e1;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_0218;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list3)));
					if (b != 4)
					{
						num = 4;
						break;
					}
					goto IL_0218;
				case 18:
					((ScenarioStartupCacheData)(value)).ScriptID = (num2);
					goto IL_024f;
				case 33:
					((ScenarioStartupCacheData)(value)).CharacterIPs = (List<int>)(list);
					goto IL_02c1;
				case 1:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_04c0;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					_ = 7;
					goto IL_0218;
				case 3:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_024f;
				case 36:
					((ScenarioStartupCacheData)(value)).MemoryCardIDs = (List<int>)(list4);
					goto IL_01fa;
				case 37:
					((ScenarioStartupCacheData)(value)).AssistCardIDs = (List<int>)(list2);
					goto IL_05f9;
				case 52:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_01fa;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list2)));
					if (b != 6)
					{
						num = 38;
						break;
					}
					goto IL_0218;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_0218;
				case 51:
					{
						num = ((value != null) ? 39 : 53);
						break;
					}
					IL_02a9:
					num = 9;
					break;
					IL_0946:
					num = 2;
					break;
					IL_01fa:
					num = 19;
					break;
					IL_05e1:
					num = 55;
					break;
					IL_024f:
					num = 52;
					break;
					IL_0218:
					num = 24;
					break;
					IL_04cc:
					num = 41;
					break;
					IL_02c1:
					num = 1;
					break;
					IL_046b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 47);
						break;
					}
					goto IL_0218;
					IL_05d5:
					num = 23;
					break;
					IL_08f1:
					num = 12;
					break;
					IL_05f9:
					num = 14;
					break;
					IL_0368:
					num = 48;
					break;
					IL_0562:
					num = 8;
					break;
					IL_01cf:
					num = 32;
					break;
					IL_04c0:
					num = 40;
					break;
				}
			}
		}
	}
}
