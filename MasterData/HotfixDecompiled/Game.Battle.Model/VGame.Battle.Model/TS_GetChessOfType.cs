namespace VGame.Battle.Model
{
	[Name("获取棋子列表", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Board/脚本")]
	[GraphType(EGraphType.Board)]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetChessOfType : ATargetScriptBase, IMemoryPackable<TS_GetChessOfType>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetChessOfTypeFormatter : MemoryPackFormatter<TS_GetChessOfType>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetChessOfType value)
			{
				TS_GetChessOfType.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetChessOfType value)
			{
				TS_GetChessOfType.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<cfg.Board.ECellType> type;

		static TS_GetChessOfType()
		{
			TS_GetChessOfType.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2384_default;
			__obf_state_2384_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2384_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetChessOfType>())
				{
					goto __obf_state_2384_2;
				}
				goto IL_006d;
			__obf_state_2384_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetChessOfType>)(new TS_GetChessOfTypeFormatter()));
				goto IL_006d;
			__obf_state_2384_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetChessOfType[]>())
				{
					goto __obf_state_2384_1;
				}
				goto IL_0047;
			__obf_state_2384_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetChessOfType[]>)(new ArrayFormatter<TS_GetChessOfType>()));
				goto IL_0047;
			__obf_state_2384_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2384_5;
					}
					return;
				}
			IL_006d:
				goto __obf_state_2384_4;
			IL_0047:
				goto __obf_state_2384_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetChessOfType? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetChessOfType? value)
		{
			int num = 53;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_05bb;
				case 49:
					value._ID = iD;
					goto IL_05bb;
				case 50:
					if ((1) <= b)
					{
						num = 51;
						break;
					}
					goto IL_0930;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 54;
						break;
					}
					goto IL_0899;
				case 42:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 30:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0179;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 39;
						break;
					}
					goto IL_0899;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0899;
				case 9:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 37;
						break;
					}
					goto IL_0899;
				case 24:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0543;
				case 51:
					value._UID = uID;
					goto IL_0930;
				case 17:
					value = null;
					return;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_0899;
				case 0:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_093c;
				case 47:
					value._grouptag = grouptag;
					goto IL_0543;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_022a;
				case 45:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_055b;
				case 14:
					num = ((value == null) ? 20 : 52);
					break;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_0899;
				case 55:
					if (7 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 44:
					value._tag = text;
					goto IL_071e;
				case 22:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 13;
						break;
					}
					goto IL_0773;
				case 54:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_0899;
				case 31:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_02b3;
				case 46:
					value._name = text2;
					goto IL_093c;
				case 2:
					b2 = (byte)num3;
					num = ((b != b2) ? 25 : 5);
					break;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0899;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_0767;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 17;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 2;
					break;
				case 25:
					num = ((b <= b2) ? 14 : 29);
					break;
				case 29:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetChessOfType)), ((b2)), ((b)));
					return;
				case 52:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0405;
				case 28:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_022a;
				case 23:
					value._ID = iD;
					goto IL_0179;
				case 10:
					value._grouptag = grouptag;
					goto IL_0185;
				case 48:
					value.nodeIndex = num2;
					return;
				case 43:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_0899;
				case 34:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0185;
				case 20:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0405;
				case 12:
					value = new TS_GetChessOfType();
					num = ((!MemoryPackSerializer.release) ? 31 : 50);
					break;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 21;
						break;
					}
					goto IL_0899;
				case 36:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_033c;
				case 19:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_0899;
				case 33:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0767;
				case 16:
					if (value == null)
					{
						goto IL_011d;
					}
					goto IL_055b;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 6;
						break;
					}
					goto IL_0899;
				case 38:
					value._name = text2;
					goto IL_033c;
				case 8:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_011d;
				case 40:
					value.nodeIndex = num2;
					return;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 41;
						break;
					}
					goto IL_0899;
				case 18:
					if (4 <= b)
					{
						num = 44;
						break;
					}
					goto IL_071e;
				case 15:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 27:
					value._UID = uID;
					goto IL_02b3;
				case 13:
					value._tag = text;
					goto IL_0773;
				case 5:
					num = ((value == null) ? 8 : 45);
					break;
				case 21:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 4;
							break;
						}
						goto IL_0899;
					}
					IL_0773:
					num = 7;
					break;
					IL_071e:
					num = 30;
					break;
					IL_0179:
					num = 33;
					break;
					IL_011d:
					num = 12;
					break;
					IL_033c:
					num = 34;
					break;
					IL_055b:
					num = 42;
					break;
					IL_022a:
					num = 55;
					break;
					IL_0185:
					num = 18;
					break;
					IL_0405:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 35 : 3);
						break;
					}
					goto IL_0899;
					IL_093c:
					num = 24;
					break;
					IL_0899:
					num = 16;
					break;
					IL_0543:
					num = 22;
					break;
					IL_0767:
					num = 15;
					break;
					IL_05bb:
					num = 28;
					break;
					IL_02b3:
					num = 36;
					break;
					IL_0930:
					num = 0;
					break;
				}
			}
		}
	}
}
