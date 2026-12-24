namespace VGame.UniScript.Impl
{
	[Name("状态机事件分歧", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("根据Owner FSM当前满足的手动事件条件走对应分支，都不满足则走default。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_SwitchFSMEvent : ATargetScriptBase, IMemoryPackable<TS_SwitchFSMEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_SwitchFSMEventFormatter : MemoryPackFormatter<TS_SwitchFSMEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SwitchFSMEvent value)
			{
				TS_SwitchFSMEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_SwitchFSMEvent value)
			{
				TS_SwitchFSMEvent.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("fsmEvents")]
		[MemoryPackOrder(0)]
		public List<string> fsmEvents = new List<string>();

		[NonSerialized]
		public List<FlowOutput> flowOutputs = new List<FlowOutput>();

		[NonSerialized]
		public FlowOutput defaultFlowOutput;

		[NonSerialized]
		public List<EInputKey> fsmKeys = new List<EInputKey>();

		static TS_SwitchFSMEvent()
		{
			TS_SwitchFSMEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2255_default;
			__obf_state_2255_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_2255_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SwitchFSMEvent>())
				{
					goto __obf_state_2255_3;
				}
				goto IL_0098;
			__obf_state_2255_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2255_7;
				}
				goto IL_0082;
			__obf_state_2255_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0082;
			__obf_state_2255_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SwitchFSMEvent[]>)(new ArrayFormatter<TS_SwitchFSMEvent>()));
				goto IL_002e;
			__obf_state_2255_6:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_2255_2;
				}
				return;
			__obf_state_2255_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SwitchFSMEvent>)(new TS_SwitchFSMEventFormatter()));
				goto IL_0098;
			__obf_state_2255_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_SwitchFSMEvent[]>())
					{
						goto __obf_state_2255_1;
					}
					goto IL_002e;
				}
			IL_002e:
				goto __obf_state_2255_4;
			IL_0098:
				goto __obf_state_2255_0;
			IL_0082:
				goto __obf_state_2255_6;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SwitchFSMEvent? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteValue(in value.fsmEvents);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_SwitchFSMEvent? value)
		{
			int num = 52;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			List<string> list = default;
			int num3 = default;
			byte b = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0786;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 27;
						break;
					}
					goto IL_0289;
				case 12:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 48;
						break;
					}
					goto IL_0289;
				case 36:
					if (7 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0508;
				case 41:
					value = new TS_SwitchFSMEvent();
					num = (MemoryPackSerializer.release ? 32 : 37);
					break;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_0289;
				case 54:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0640;
				case 51:
					value._grouptag = grouptag;
					goto IL_043d;
				case 58:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_081f;
				case 18:
					value.fsmEvents = list;
					goto IL_0199;
				case 8:
					value.fsmEvents = list;
					goto IL_0508;
				case 35:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_0289;
				case 42:
					value._inputPortValues = inputPortValues;
					goto IL_0492;
				case 3:
					if (5 <= b)
					{
						num = 55;
						break;
					}
					goto IL_056f;
				case 45:
					num = ((value != null) ? 5 : 34);
					break;
				case 25:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.fsmEvents = list;
					value.nodeIndex = num3;
					return;
				case 28:
					num = ((value == null) ? 9 : 13);
					break;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_0289;
				case 56:
					value._tag = text;
					goto IL_0402;
				case 10:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_043d;
				case 22:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 2;
						break;
					}
					goto IL_0289;
				case 40:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_071f;
				case 61:
					value._grouptag = grouptag;
					goto IL_03df;
				case 6:
					value.nodeIndex = num3;
					return;
				case 43:
					value._name = text2;
					goto IL_0431;
				case 17:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0431;
				case 9:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					list = null;
					num3 = 0;
					goto IL_03f7;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 60;
						break;
					}
					goto IL_0289;
				case 47:
					if (3 <= b)
					{
						num = 61;
						break;
					}
					goto IL_03df;
				case 38:
					value._UID = uID;
					goto IL_0707;
				case 26:
					if (7 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0199;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 30;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 8 : 8);
					num = 44;
					break;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 8;
					goto IL_0289;
				case 4:
					if (8 <= b)
					{
						num = 6;
						break;
					}
					return;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_081f;
				case 1:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0492;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 24;
						break;
					}
					goto IL_0289;
				case 5:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.fsmEvents;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_010b;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 7;
						break;
					}
					goto IL_0289;
				case 13:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.fsmEvents;
					num3 = value.nodeIndex;
					goto IL_03f7;
				case 29:
					num = ((b > b2) ? 53 : 28);
					break;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_0289;
				case 55:
					value._ID = iD;
					goto IL_056f;
				case 33:
					value._ID = iD;
					goto IL_0640;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 8)
					{
					}
					goto IL_0289;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 50;
						break;
					}
					goto IL_0289;
				case 16:
					if (8 <= b)
					{
						num = 21;
						break;
					}
					return;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 57;
						break;
					}
					goto IL_0289;
				case 48:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0289;
				case 31:
					if (4 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0a22;
				case 19:
					if (value != null)
					{
						goto IL_010b;
					}
					goto IL_0786;
				case 21:
					value.nodeIndex = num3;
					return;
				case 32:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_0707;
				case 39:
					value._tag = text;
					goto IL_0a22;
				case 30:
					value = null;
					return;
				case 23:
					value._name = text2;
					goto IL_071f;
				case 59:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 56;
						break;
					}
					goto IL_0402;
				case 44:
					b2 = (byte)num2;
					num = ((b != b2) ? 29 : 45);
					break;
				case 14:
					value._UID = uID;
					goto IL_03eb;
				case 7:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_0289;
				case 53:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_SwitchFSMEvent)), ((b2)), ((b)));
					return;
				case 37:
					{
						if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
						{
							num = 14;
							break;
						}
						goto IL_03eb;
					}
					IL_03eb:
					num = 40;
					break;
					IL_0640:
					num = 58;
					break;
					IL_0402:
					num = 54;
					break;
					IL_0a22:
					num = 3;
					break;
					IL_0786:
					num = 41;
					break;
					IL_010b:
					num = 25;
					break;
					IL_056f:
					num = 1;
					break;
					IL_0492:
					num = 36;
					break;
					IL_0289:
					num = 19;
					break;
					IL_0707:
					num = 17;
					break;
					IL_0199:
					num = 4;
					break;
					IL_03f7:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 12 : 15);
						break;
					}
					goto IL_0289;
					IL_0508:
					num = 16;
					break;
					IL_081f:
					num = 26;
					break;
					IL_043d:
					num = 31;
					break;
					IL_0431:
					num = 47;
					break;
					IL_03df:
					num = 59;
					break;
					IL_071f:
					num = 10;
					break;
				}
			}
		}
	}
}
