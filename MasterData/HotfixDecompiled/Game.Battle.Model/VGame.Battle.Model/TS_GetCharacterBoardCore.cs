namespace VGame.Battle.Model
{
	[Name("获取角色棋盘核心角色棋子", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Board/脚本")]
	[GraphType(EGraphType.Board)]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetCharacterBoardCore : ATargetScriptBase, IMemoryPackable<TS_GetCharacterBoardCore>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetCharacterBoardCoreFormatter : MemoryPackFormatter<TS_GetCharacterBoardCore>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetCharacterBoardCore value)
			{
				TS_GetCharacterBoardCore.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetCharacterBoardCore value)
			{
				TS_GetCharacterBoardCore.Deserialize(ref reader, ref value);
			}
		}

		static TS_GetCharacterBoardCore()
		{
			TS_GetCharacterBoardCore.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2383_default;
			__obf_state_2383_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetCharacterBoardCore[]>())
				{
					goto __obf_state_2383_2;
				}
				goto IL_0079;
			__obf_state_2383_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2383_1;
				}
				return;
			__obf_state_2383_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetCharacterBoardCore>)(new TS_GetCharacterBoardCoreFormatter()));
				goto IL_002e;
			__obf_state_2383_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetCharacterBoardCore>())
				{
					goto __obf_state_2383_3;
				}
				goto IL_002e;
			__obf_state_2383_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetCharacterBoardCore[]>)(new ArrayFormatter<TS_GetCharacterBoardCore>()));
				goto IL_0079;
			__obf_state_2383_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_002e:
				goto __obf_state_2383_4;
			IL_0079:
				goto __obf_state_2383_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetCharacterBoardCore? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetCharacterBoardCore? value)
		{
			int num = 16;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			int iD = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 46;
						break;
					}
					goto IL_0220;
				case 52:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 43;
						break;
					}
					goto IL_0220;
				case 28:
					value._grouptag = grouptag;
					goto IL_0207;
				case 54:
					if (7 <= b2)
					{
						num = 30;
						break;
					}
					return;
				case 4:
					num = ((value != null) ? 25 : 50);
					break;
				case 31:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 37;
						break;
					}
					goto IL_0220;
				case 38:
					b = (byte)num2;
					num = ((b2 != b) ? 19 : 45);
					break;
				case 43:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 13;
						break;
					}
					goto IL_0220;
				case 8:
					value._name = text2;
					goto IL_05bf;
				case 19:
					num = ((b2 > b) ? 21 : 4);
					break;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0707;
				case 29:
					value._inputPortValues = inputPortValues;
					goto IL_0186;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_0220;
				case 7:
					if (2 <= b2)
					{
						num = 47;
						break;
					}
					goto IL_053b;
				case 51:
					value = null;
					return;
				case 20:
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
					goto IL_06a5;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num2 = (MemoryPackSerializer.release ? 7 : 7);
						num = 38;
					}
					else
					{
						num = 51;
					}
					break;
				case 11:
					if (3 <= b2)
					{
						num = 48;
						break;
					}
					goto IL_03e6;
				case 27:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 31;
						break;
					}
					goto IL_0220;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 5;
						break;
					}
					goto IL_0220;
				case 12:
					if ((1) <= b2)
					{
						num = 44;
						break;
					}
					goto IL_0311;
				case 25:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_08cb;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_019e;
				case 45:
					num = ((value == null) ? 15 : 20);
					break;
				case 10:
					value._ID = iD;
					goto IL_0621;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						break;
					}
					goto IL_0220;
				case 1:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 27;
						break;
					}
					goto IL_0220;
				case 44:
					value._UID = uID;
					goto IL_0311;
				case 47:
					value._name = text2;
					goto IL_053b;
				case 49:
					value._tag = text;
					goto IL_02ba;
				case 0:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 39;
						break;
					}
					goto IL_0239;
				case 30:
					value.nodeIndex = num3;
					return;
				case 14:
					if (4 <= b2)
					{
						num = 49;
						break;
					}
					goto IL_02ba;
				case 22:
					if (6 <= b2)
					{
						num = 29;
						break;
					}
					goto IL_0186;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b2 != 7)
					{
					}
					goto IL_0220;
				case 55:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 2;
						break;
					}
					goto IL_031d;
				case 41:
					value.nodeIndex = num3;
					return;
				case 2:
					value._UID = uID;
					goto IL_031d;
				case 6:
					value._ID = iD;
					goto IL_0957;
				case 42:
					if (7 <= b2)
					{
						num = 41;
						break;
					}
					return;
				case 35:
					if (5 <= b2)
					{
						num = 6;
						break;
					}
					goto IL_0957;
				case 40:
					if (5 <= b2)
					{
						num = 10;
						break;
					}
					goto IL_0621;
				case 26:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 50:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_08cb;
				case 39:
					value._tag = text;
					goto IL_0239;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 18;
						break;
					}
					goto IL_0220;
				case 53:
					if (2 <= b2)
					{
						num = 8;
						break;
					}
					goto IL_05bf;
				case 36:
					value = new TS_GetCharacterBoardCore();
					num = ((!MemoryPackSerializer.release) ? 55 : 12);
					break;
				case 48:
					value._grouptag = grouptag;
					goto IL_03e6;
				case 34:
					if (6 <= b2)
					{
						num = 17;
						break;
					}
					goto IL_019e;
				case 32:
					if (value != null)
					{
						goto IL_06a5;
					}
					goto IL_0707;
				case 3:
					if (3 <= b2)
					{
						num = 28;
						break;
					}
					goto IL_0207;
				case 23:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 24;
						break;
					}
					goto IL_0220;
				case 13:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 23;
						break;
					}
					goto IL_0220;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 33;
						break;
					}
					goto IL_0220;
				case 21:
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetCharacterBoardCore)), ((b)), ((b2)));
						return;
					}
					IL_03e6:
					num = 14;
					break;
					IL_0207:
					num = 0;
					break;
					IL_06a5:
					num = 26;
					break;
					IL_0957:
					num = 34;
					break;
					IL_031d:
					num = 53;
					break;
					IL_053b:
					num = 11;
					break;
					IL_0239:
					num = 40;
					break;
					IL_02ba:
					num = 35;
					break;
					IL_0186:
					num = 54;
					break;
					IL_0621:
					num = 22;
					break;
					IL_0707:
					num = 36;
					break;
					IL_019e:
					num = 42;
					break;
					IL_08cb:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 9 : 52);
						break;
					}
					goto IL_0220;
					IL_0220:
					num = 32;
					break;
					IL_0311:
					num = 7;
					break;
					IL_05bf:
					num = 3;
					break;
				}
			}
		}
	}
}
