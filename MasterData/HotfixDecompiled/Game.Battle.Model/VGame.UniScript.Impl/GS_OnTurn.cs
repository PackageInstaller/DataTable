namespace VGame.UniScript.Impl
{
	[Name("出手时", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("监听己方出手事件：listenFriend关时只在Owner本人出手才触发，开启时队友出手也触发；backTrigger控制后排是否计入。触发时通过Owner输出当前出手者。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_OnTurn : AGlobalScriptBase, IMemoryPackable<GS_OnTurn>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_OnTurnFormatter : MemoryPackFormatter<GS_OnTurn>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_OnTurn value)
			{
				GS_OnTurn.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_OnTurn value)
			{
				GS_OnTurn.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<bool> backTrigger;

		[NonSerialized]
		public ValueInput<bool> listenFriend;

		[NonSerialized]
		public FlowOutput exec;

		static GS_OnTurn()
		{
			GS_OnTurn.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2131_default;
			__obf_state_2131_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2131_2;
				}
				return;
			__obf_state_2131_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_OnTurn[]>())
				{
					goto __obf_state_2131_5;
				}
				goto IL_004d;
			__obf_state_2131_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_OnTurn[]>)(new ArrayFormatter<GS_OnTurn>()));
				goto IL_004d;
			__obf_state_2131_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_OnTurn>())
				{
					goto __obf_state_2131_0;
				}
				goto IL_0037;
			__obf_state_2131_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_OnTurn>)(new GS_OnTurnFormatter()));
				goto IL_0037;
			__obf_state_2131_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_004d:
				goto __obf_state_2131_1;
			IL_0037:
				goto __obf_state_2131_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_OnTurn? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_OnTurn? value)
		{
			int num = 17;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 40:
					if (value != null)
					{
						goto IL_016a;
					}
					goto IL_031c;
				case 7:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_08f0;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 19;
						break;
					}
					goto IL_08f0;
				case 16:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 53;
						break;
					}
					goto IL_07cb;
				case 18:
					value._name = text;
					goto IL_0787;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_031c;
				case 46:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 52:
					value._tag = text2;
					goto IL_0530;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_08f0;
				case 1:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0837;
				case 35:
					num = ((b > b2) ? 42 : 20);
					break;
				case 33:
					value._ID = iD;
					goto IL_0610;
				case 24:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_08f0;
				case 23:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_0628;
				case 28:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_061c;
				case 22:
					value.nodeIndex = num2;
					return;
				case 43:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0610;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_08f0;
				case 47:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 50:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0215;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_08f0;
				case 44:
					value = new GS_OnTurn();
					num = ((!MemoryPackSerializer.release) ? 23 : 25);
					break;
				case 37:
					value._UID = uID;
					goto IL_06be;
				case 25:
					if ((1) <= b)
					{
						num = 37;
						break;
					}
					goto IL_06be;
				case 21:
					value._grouptag = grouptag;
					goto IL_0215;
				case 38:
					value._UID = uID;
					goto IL_0628;
				case 26:
					if (7 <= b)
					{
						num = 9;
						break;
					}
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 14;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 49;
					break;
				case 29:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_08f0;
				case 12:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 10;
						break;
					}
					goto IL_08f0;
				case 2:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 27;
						break;
					}
					goto IL_08f0;
				case 14:
					value = null;
					return;
				case 49:
					b2 = (byte)num3;
					num = ((b != b2) ? 35 : 15);
					break;
				case 4:
					if (5 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0494;
				case 32:
					value._grouptag = grouptag;
					goto IL_0915;
				case 51:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_084c;
				case 8:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_01eb;
				case 6:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_08f0;
				case 34:
					value._name = text;
					goto IL_084c;
				case 30:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0915;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_08f0;
				case 0:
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
					goto IL_016a;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 41;
						break;
					}
					goto IL_08f0;
				case 3:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0787;
				case 36:
					value._inputPortValues = inputPortValues;
					goto IL_061c;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_OnTurn)), ((b2)), ((b)));
					return;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_08f0;
				case 54:
					value._ID = iD;
					goto IL_0494;
				case 9:
					value.nodeIndex = num2;
					return;
				case 15:
					num = ((value != null) ? 0 : 39);
					break;
				case 31:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0837;
				case 11:
					if (4 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0530;
				case 20:
					num = ((value != null) ? 1 : 31);
					break;
				case 53:
					value._tag = text2;
					goto IL_07cb;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_01eb;
				case 13:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 2)
						{
							num = 6;
							break;
						}
						goto IL_08f0;
					}
					IL_0215:
					num = 16;
					break;
					IL_0787:
					num = 30;
					break;
					IL_061c:
					num = 46;
					break;
					IL_01eb:
					num = 26;
					break;
					IL_0628:
					num = 51;
					break;
					IL_084c:
					num = 50;
					break;
					IL_0915:
					num = 11;
					break;
					IL_0494:
					num = 8;
					break;
					IL_0610:
					num = 28;
					break;
					IL_07cb:
					num = 43;
					break;
					IL_016a:
					num = 47;
					break;
					IL_0837:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 55 : 29);
						break;
					}
					goto IL_08f0;
					IL_031c:
					num = 44;
					break;
					IL_06be:
					num = 3;
					break;
					IL_0530:
					num = 4;
					break;
					IL_08f0:
					num = 40;
					break;
				}
			}
		}
	}
}
