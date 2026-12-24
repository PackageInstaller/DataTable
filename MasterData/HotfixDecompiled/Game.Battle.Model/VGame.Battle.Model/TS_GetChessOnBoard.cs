namespace VGame.Battle.Model
{
	[Name("获取棋子", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Board/脚本")]
	[GraphType(EGraphType.Board)]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetChessOnBoard : ATargetScriptBase, IMemoryPackable<TS_GetChessOnBoard>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetChessOnBoardFormatter : MemoryPackFormatter<TS_GetChessOnBoard>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetChessOnBoard value)
			{
				TS_GetChessOnBoard.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetChessOnBoard value)
			{
				TS_GetChessOnBoard.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<cfg.Board.ECellType> type;

		public ValueInput<int> idx;

		static TS_GetChessOnBoard()
		{
			TS_GetChessOnBoard.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2385_default;
			__obf_state_2385_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetChessOnBoard[]>)(new ArrayFormatter<TS_GetChessOnBoard>()));
				goto IL_003e;
			__obf_state_2385_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetChessOnBoard>)(new TS_GetChessOnBoardFormatter()));
				goto IL_0026;
			__obf_state_2385_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetChessOnBoard>())
				{
					goto __obf_state_2385_5;
				}
				goto IL_0026;
			__obf_state_2385_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2385_2;
				}
				return;
			__obf_state_2385_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetChessOnBoard[]>())
				{
					goto __obf_state_2385_0;
				}
				goto IL_003e;
			__obf_state_2385_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0026:
				goto __obf_state_2385_3;
			IL_003e:
				goto __obf_state_2385_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetChessOnBoard? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetChessOnBoard? value)
		{
			int num = 17;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 51:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0123;
				case 19:
					if (5 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0853;
				case 41:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_0897;
				case 18:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0734;
				case 13:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 24;
						break;
					}
					goto IL_04c2;
				case 53:
					value._tag = text;
					goto IL_0225;
				case 35:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 20:
					value._name = text2;
					goto IL_0745;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_04c2;
				case 28:
					value._UID = uID;
					goto IL_0897;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_04c2;
				case 27:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0395;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 32;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 33;
					break;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_04c2;
				case 33:
					b2 = (byte)num2;
					num = ((b == b2) ? 25 : 6);
					break;
				case 38:
					if (value != null)
					{
						goto IL_013b;
					}
					goto IL_05f7;
				case 44:
					value._grouptag = grouptag;
					goto IL_07aa;
				case 14:
					value._inputPortValues = inputPortValues;
					goto IL_07b6;
				case 29:
					num = ((value == null) ? 12 : 27);
					break;
				case 47:
					if (2 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0181;
				case 30:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 11;
						break;
					}
					goto IL_04c2;
				case 4:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 53;
						break;
					}
					goto IL_0225;
				case 42:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					return;
				case 32:
					value = null;
					return;
				case 7:
					value._ID = iD;
					goto IL_0853;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_04c2;
				case 50:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 31;
						break;
					}
					goto IL_0335;
				case 12:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_0395;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_04c2;
				case 3:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 45;
						break;
					}
					goto IL_04c2;
				case 36:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_013b;
				case 49:
					value._ID = iD;
					goto IL_0123;
				case 5:
					value = new TS_GetChessOnBoard();
					num = ((!MemoryPackSerializer.release) ? 50 : 41);
					break;
				case 16:
					if (7 <= b)
					{
						num = 8;
						break;
					}
					return;
				case 39:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_08f6;
				case 2:
					value.nodeIndex = num3;
					return;
				case 6:
					num = ((b > b2) ? 15 : 29);
					break;
				case 1:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_05f7;
				case 8:
					value.nodeIndex = num3;
					return;
				case 10:
					value._grouptag = grouptag;
					goto IL_08f6;
				case 34:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0745;
				case 45:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 22;
						break;
					}
					goto IL_04c2;
				case 52:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_07aa;
				case 46:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0410;
				case 43:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_04c2;
				case 25:
					num = ((value != null) ? 36 : 1);
					break;
				case 55:
					value._inputPortValues = inputPortValues;
					goto IL_0410;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 23;
						break;
					}
					goto IL_04c2;
				case 48:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_07b6;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_04c2;
				case 54:
					value._name = text2;
					goto IL_0181;
				case 40:
					value._tag = text;
					goto IL_0734;
				case 31:
					value._UID = uID;
					goto IL_0335;
				case 15:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetChessOnBoard)), ((b2)), ((b)));
					return;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 43;
						break;
					}
					goto IL_04c2;
				case 11:
					{
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 3)
						{
							num = 13;
							break;
						}
						goto IL_04c2;
					}
					IL_07aa:
					num = 4;
					break;
					IL_013b:
					num = 35;
					break;
					IL_05f7:
					num = 5;
					break;
					IL_0225:
					num = 51;
					break;
					IL_0410:
					num = 16;
					break;
					IL_0123:
					num = 48;
					break;
					IL_04c2:
					num = 38;
					break;
					IL_0853:
					num = 46;
					break;
					IL_0734:
					num = 19;
					break;
					IL_08f6:
					num = 18;
					break;
					IL_0395:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 9 : 37);
						break;
					}
					goto IL_04c2;
					IL_0897:
					num = 34;
					break;
					IL_0335:
					num = 47;
					break;
					IL_0745:
					num = 52;
					break;
					IL_0181:
					num = 39;
					break;
					IL_07b6:
					num = 42;
					break;
				}
			}
		}
	}
}
