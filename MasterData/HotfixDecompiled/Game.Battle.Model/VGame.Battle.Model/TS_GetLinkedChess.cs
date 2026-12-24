namespace VGame.Battle.Model
{
	[Name("获取连接棋子", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Chess/脚本")]
	[GraphType(EGraphType.Chess)]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetLinkedChess : ATargetScriptBase, IMemoryPackable<TS_GetLinkedChess>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetLinkedChessFormatter : MemoryPackFormatter<TS_GetLinkedChess>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetLinkedChess value)
			{
				TS_GetLinkedChess.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetLinkedChess value)
			{
				TS_GetLinkedChess.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<EChessLinkType> linkType;

		public List<DetailChess> ret = new List<DetailChess>();

		static TS_GetLinkedChess()
		{
			TS_GetLinkedChess.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2387_default;
			__obf_state_2387_2:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetLinkedChess[]>())
				{
					goto __obf_state_2387_1;
				}
				goto IL_0044;
			__obf_state_2387_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2387_4;
				}
				return;
			__obf_state_2387_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetLinkedChess>)(new TS_GetLinkedChessFormatter()));
				goto IL_003c;
			__obf_state_2387_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetLinkedChess[]>)(new ArrayFormatter<TS_GetLinkedChess>()));
				goto IL_0044;
			__obf_state_2387_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2387_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_GetLinkedChess>())
					{
						goto __obf_state_2387_5;
					}
					goto IL_003c;
				}
			IL_003c:
				goto __obf_state_2387_2;
			IL_0044:
				goto __obf_state_2387_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetLinkedChess? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetLinkedChess? value)
		{
			int num = 49;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			byte b = default;
			int num3 = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_0135;
				case 32:
					value = null;
					return;
				case 48:
					value = new TS_GetLinkedChess();
					num = ((!MemoryPackSerializer.release) ? 47 : 2);
					break;
				case 30:
					value._ID = iD;
					goto IL_01ee;
				case 51:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_03ec;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 38;
						break;
					}
					goto IL_02dc;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 8;
					}
					else
					{
						num = 32;
					}
					break;
				case 2:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_071e;
				case 53:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_015f;
				case 5:
					value._grouptag = grouptag;
					goto IL_0113;
				case 19:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_02dc;
				case 23:
					value.nodeIndex = num2;
					return;
				case 6:
					if (value != null)
					{
						goto IL_027b;
					}
					goto IL_0287;
				case 40:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_02dc;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_02dc;
				case 16:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 18;
						break;
					}
					goto IL_02dc;
				case 33:
					if (7 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 35:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_02dc;
				case 21:
					if (4 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0107;
				case 24:
					num = ((value != null) ? 43 : 53);
					break;
				case 46:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetLinkedChess)), ((b2)), ((b)));
					return;
				case 9:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_0216;
				case 15:
					value.nodeIndex = num2;
					return;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_02dc;
				case 34:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_02dc;
				case 8:
					b2 = (byte)num3;
					num = ((b != b2) ? 42 : 11);
					break;
				case 11:
					num = ((value == null) ? 36 : 55);
					break;
				case 26:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0343;
				case 54:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_01ee;
				case 1:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 31;
						break;
					}
					goto IL_02dc;
				case 29:
					value._grouptag = grouptag;
					goto IL_03ec;
				case 52:
					value._tag = text2;
					goto IL_0107;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0287;
				case 41:
					value._UID = uID;
					goto IL_0302;
				case 0:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_06e5;
				case 50:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0257;
				case 47:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 41;
						break;
					}
					goto IL_0302;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_02dc;
				case 17:
					value._UID = uID;
					goto IL_071e;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_02dc;
				case 14:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0135;
				case 20:
					value._ID = iD;
					goto IL_0257;
				case 44:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_02dc;
				case 10:
					value._inputPortValues = inputPortValues;
					goto IL_0368;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_02dc;
				case 7:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0113;
				case 43:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_015f;
				case 4:
					if (6 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0368;
				case 28:
					value._tag = text2;
					goto IL_0216;
				case 42:
					num = ((b > b2) ? 46 : 24);
					break;
				case 37:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 55:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_027b;
				case 27:
					value._name = text;
					goto IL_0343;
				case 12:
					value._name = text;
					goto IL_06e5;
				case 25:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 40;
							break;
						}
						goto IL_02dc;
					}
					IL_0368:
					num = 44;
					break;
					IL_01ee:
					num = 4;
					break;
					IL_027b:
					num = 37;
					break;
					IL_0287:
					num = 48;
					break;
					IL_0257:
					num = 14;
					break;
					IL_06e5:
					num = 51;
					break;
					IL_0302:
					num = 0;
					break;
					IL_0113:
					num = 21;
					break;
					IL_0343:
					num = 7;
					break;
					IL_015f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 39 : 25);
						break;
					}
					goto IL_02dc;
					IL_0135:
					num = 33;
					break;
					IL_02dc:
					num = 6;
					break;
					IL_0216:
					num = 50;
					break;
					IL_071e:
					num = 26;
					break;
					IL_03ec:
					num = 9;
					break;
					IL_0107:
					num = 54;
					break;
				}
			}
		}
	}
}
