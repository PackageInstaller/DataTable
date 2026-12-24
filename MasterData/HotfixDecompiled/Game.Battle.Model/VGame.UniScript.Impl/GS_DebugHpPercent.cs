namespace VGame.UniScript.Impl
{
	[Name("打印双方队伍血量百分比", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("调试用：把己方和敌方队伍的当前血量百分比输出到战斗日志。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_DebugHpPercent : AGlobalScriptBase, IMemoryPackable<GS_DebugHpPercent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_DebugHpPercentFormatter : MemoryPackFormatter<GS_DebugHpPercent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_DebugHpPercent value)
			{
				GS_DebugHpPercent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_DebugHpPercent value)
			{
				GS_DebugHpPercent.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput output;

		static GS_DebugHpPercent()
		{
			GS_DebugHpPercent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2092_default;
			__obf_state_2092_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_DebugHpPercent[]>())
				{
					goto __obf_state_2092_5;
				}
				goto IL_0073;
			__obf_state_2092_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2092_2;
				}
				return;
			__obf_state_2092_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_DebugHpPercent[]>)(new ArrayFormatter<GS_DebugHpPercent>()));
				goto IL_0073;
			__obf_state_2092_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_DebugHpPercent>)(new GS_DebugHpPercentFormatter()));
				goto IL_007b;
			__obf_state_2092_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2092_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_DebugHpPercent>())
					{
						goto __obf_state_2092_4;
					}
					goto IL_007b;
				}
			IL_007b:
				goto __obf_state_2092_1;
			IL_0073:
				goto __obf_state_2092_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_DebugHpPercent? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_DebugHpPercent? value)
		{
			int num = 12;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			byte b2 = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					if (7 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 53:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_024b;
				case 35:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num3 = 0;
					goto IL_0886;
				case 37:
					value._tag = text2;
					goto IL_08fc;
				case 41:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0810;
				case 51:
					value.nodeIndex = num3;
					return;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_DebugHpPercent)), ((b2)), ((b)));
					return;
				case 55:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_02e2;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_02e2;
				case 33:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 31;
						break;
					}
					goto IL_02e2;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 38;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 2;
					break;
				case 42:
					if (value != null)
					{
						goto IL_052d;
					}
					goto IL_05f8;
				case 30:
					if (3 <= b)
					{
						num = 14;
						break;
					}
					goto IL_068d;
				case 32:
					value._name = text;
					goto IL_024b;
				case 38:
					value = null;
					return;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_02e2;
				case 21:
					if (7 <= b)
					{
						num = 51;
						break;
					}
					return;
				case 1:
					value._UID = uID;
					goto IL_0177;
				case 6:
					value._inputPortValues = inputPortValues;
					goto IL_0372;
				case 48:
					value.nodeIndex = num3;
					return;
				case 29:
					if (6 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0372;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 28;
						break;
					}
					goto IL_02e2;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_05f8;
				case 16:
					num = ((b > b2) ? 3 : 10);
					break;
				case 43:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 52;
						break;
					}
					goto IL_02e2;
				case 45:
					value._ID = iD;
					goto IL_02ca;
				case 14:
					value._grouptag = grouptag;
					goto IL_068d;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_02e2;
				case 11:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_0456;
				case 46:
					value._inputPortValues = inputPortValues;
					goto IL_01e7;
				case 47:
					value._ID = iD;
					goto IL_0545;
				case 15:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_043d;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_02e2;
				case 25:
					value._name = text;
					goto IL_023f;
				case 17:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0545;
				case 40:
					value._tag = text2;
					goto IL_043d;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 49;
						break;
					}
					goto IL_02e2;
				case 34:
					num = ((value == null) ? 9 : 27);
					break;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 43;
						break;
					}
					goto IL_02e2;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_02e2;
				case 20:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0177;
				case 8:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_023f;
				case 54:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 0:
					if (6 <= b)
					{
						num = 46;
						break;
					}
					goto IL_01e7;
				case 44:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0886;
				case 5:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_08fc;
				case 27:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_052d;
				case 13:
					value._grouptag = grouptag;
					goto IL_0810;
				case 39:
					value._UID = uID;
					goto IL_0456;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 19;
						break;
					}
					goto IL_02e2;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_02e2;
				case 4:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_02ca;
				case 23:
					value = new GS_DebugHpPercent();
					num = (MemoryPackSerializer.release ? 11 : 20);
					break;
				case 2:
					b2 = (byte)num2;
					num = ((b != b2) ? 16 : 34);
					break;
				case 10:
					num = ((value == null) ? 35 : 44);
					break;
				case 7:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 55;
							break;
						}
						goto IL_02e2;
					}
					IL_0177:
					num = 8;
					break;
					IL_02e2:
					num = 42;
					break;
					IL_068d:
					num = 15;
					break;
					IL_052d:
					num = 54;
					break;
					IL_05f8:
					num = 23;
					break;
					IL_0810:
					num = 5;
					break;
					IL_0886:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 36);
						break;
					}
					goto IL_02e2;
					IL_023f:
					num = 41;
					break;
					IL_08fc:
					num = 17;
					break;
					IL_043d:
					num = 4;
					break;
					IL_0545:
					num = 29;
					break;
					IL_01e7:
					num = 18;
					break;
					IL_0456:
					num = 53;
					break;
					IL_02ca:
					num = 0;
					break;
					IL_024b:
					num = 30;
					break;
					IL_0372:
					num = 21;
					break;
				}
			}
		}
	}
}
