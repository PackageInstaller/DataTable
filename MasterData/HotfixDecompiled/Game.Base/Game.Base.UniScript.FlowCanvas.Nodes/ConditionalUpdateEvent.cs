namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("Conditional Event", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Other")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Checks the condition boolean input per frame and calls outputs when the value has changed", "")]
	[MemoryPackable(GenerateType.Object)]
	public class ConditionalUpdateEvent : EventNode, IUpdatable, IGraphElement, IMemoryPackable<ConditionalUpdateEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ConditionalUpdateEventFormatter : MemoryPackFormatter<ConditionalUpdateEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ConditionalUpdateEvent value)
			{
				ConditionalUpdateEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ConditionalUpdateEvent value)
			{
				ConditionalUpdateEvent.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ConditionalUpdateEvent?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		private FlowOutput becameTrue;

		private FlowOutput becameFalse;

		private ValueInput<bool> condition;

		private bool lastState;

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0131;
			IL_0131:
			num = 5;
			goto IL_0008;
			IL_0008:
			ConditionalUpdateEvent conditionalUpdateEvent3 = default;
			FlowOutput flowOutput = default;
			ConditionalUpdateEvent conditionalUpdateEvent6 = default;
			FlowOutput flowOutput4 = default;
			ValueInput<bool> valueInput = default;
			ConditionalUpdateEvent conditionalUpdateEvent = default;
			while (true)
			{
				ConditionalUpdateEvent conditionalUpdateEvent4;
				FlowOutput flowOutput2;
				ConditionalUpdateEvent conditionalUpdateEvent5;
				FlowOutput flowOutput3;
				ConditionalUpdateEvent conditionalUpdateEvent2;
				ValueInput<bool> valueInput2;
				switch (num)
				{
				case 1:
					conditionalUpdateEvent4 = conditionalUpdateEvent3;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (87404834));
					goto IL_0164;
				case 6:
					conditionalUpdateEvent6.becameTrue = flowOutput4;
					conditionalUpdateEvent4 = this;
					flowOutput2 = ((FlowNode)(this)).AddFlowOutput((string)("Became False"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						conditionalUpdateEvent3 = conditionalUpdateEvent4;
						num = 1;
						continue;
					}
					goto IL_0164;
				case 5:
					conditionalUpdateEvent5 = this;
					flowOutput3 = ((FlowNode)(this)).AddFlowOutput((string)("Became True"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput4 = flowOutput3;
						conditionalUpdateEvent6 = conditionalUpdateEvent5;
						num = 3;
						continue;
					}
					goto IL_0149;
				case 3:
					conditionalUpdateEvent5 = conditionalUpdateEvent6;
					flowOutput3 = flowOutput4;
					TraceRt.WO((flowOutput3), (ExprUtility.Multiply((129476003), (-474227456))));
					goto IL_0149;
				case 0:
					conditionalUpdateEvent3.becameFalse = flowOutput;
					conditionalUpdateEvent2 = this;
					valueInput2 = ((FlowNode)(this)).AddValueInput<bool>((string)("Condition"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						conditionalUpdateEvent = conditionalUpdateEvent2;
						num = 7;
						continue;
					}
					goto IL_0181;
				case 7:
					conditionalUpdateEvent2 = conditionalUpdateEvent;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (146027702));
					goto IL_0181;
				case 2:
					{
						conditionalUpdateEvent.condition = valueInput;
						return;
					}
					IL_0164:
					flowOutput = flowOutput2;
					conditionalUpdateEvent3 = conditionalUpdateEvent4;
					num = 0;
					continue;
					IL_0181:
					valueInput = valueInput2;
					conditionalUpdateEvent = conditionalUpdateEvent2;
					num = 2;
					continue;
					IL_0149:
					flowOutput4 = flowOutput3;
					conditionalUpdateEvent6 = conditionalUpdateEvent5;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((36770000));
			goto IL_0131;
		}

		public void Update()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0183;
			IL_0183:
			num = 3;
			goto IL_0008;
			IL_0008:
			ConditionalUpdateEvent conditionalUpdateEvent4 = default;
			int num5 = default;
			ConditionalUpdateEvent conditionalUpdateEvent = default;
			int num2 = default;
			while (true)
			{
				ConditionalUpdateEvent conditionalUpdateEvent3;
				int num4;
				ConditionalUpdateEvent conditionalUpdateEvent2;
				int num3;
				switch (num)
				{
				case 6:
					conditionalUpdateEvent4.lastState = (byte)num5 != 0;
					return;
				case 1:
					if (!lastState)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					conditionalUpdateEvent3 = conditionalUpdateEvent4;
					num4 = TraceRt.WI((num5), (29729524));
					goto IL_01c2;
				case 8:
					conditionalUpdateEvent2 = conditionalUpdateEvent;
					num3 = TraceRt.WI((num2), (261784670));
					goto IL_01a6;
				case 3:
					num = ((!((ValueInput<bool>)(condition)).value) ? 9 : 1);
					continue;
				case 9:
					if (lastState)
					{
						num = 7;
						continue;
					}
					return;
				case 4:
					((FlowOutput)(becameTrue)).Call((default));
					conditionalUpdateEvent3 = this;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num5 = num4;
						conditionalUpdateEvent4 = conditionalUpdateEvent3;
						num = 2;
						continue;
					}
					goto IL_01c2;
				case 7:
					((FlowOutput)(becameFalse)).Call((default));
					conditionalUpdateEvent2 = this;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						conditionalUpdateEvent = conditionalUpdateEvent2;
						num = 8;
						continue;
					}
					goto IL_01a6;
				case 0:
					{
						conditionalUpdateEvent.lastState = (byte)num2 != 0;
						return;
					}
					IL_01a6:
					num2 = num3;
					conditionalUpdateEvent = conditionalUpdateEvent2;
					num = 0;
					continue;
					IL_01c2:
					num5 = num4;
					conditionalUpdateEvent4 = conditionalUpdateEvent3;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1595126169), (1450572415))));
			goto IL_0183;
		}

		static ConditionalUpdateEvent()
		{
			ConditionalUpdateEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ConditionalUpdateEvent>)(new ConditionalUpdateEventFormatter()));
					goto IL_0079;
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<ConditionalUpdateEvent[]>())
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ConditionalUpdateEvent[]>)(new ArrayFormatter<ConditionalUpdateEvent>()));
					break;
				default:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<ConditionalUpdateEvent>())
						{
							num = 5;
							continue;
						}
						goto IL_0079;
					}
					IL_0079:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ConditionalUpdateEvent? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ConditionalUpdateEvent? value)
		{
			int num = 27;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 46:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ConditionalUpdateEvent)), ((b)), ((b2)));
					return;
				case 33:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 39;
						break;
					}
					goto IL_081d;
				case 29:
					value.nodeIndex = num2;
					return;
				case 49:
					if (2 <= b2)
					{
						num = 22;
						break;
					}
					goto IL_0300;
				case 12:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 51;
						break;
					}
					goto IL_07cf;
				case 22:
					value._name = text;
					goto IL_0300;
				case 42:
					if (6 <= b2)
					{
						num = 4;
						break;
					}
					goto IL_05e9;
				case 50:
					if (7 <= b2)
					{
						num = 3;
						break;
					}
					return;
				case 35:
					num = ((value == null) ? 14 : 20);
					break;
				case 28:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 9;
						break;
					}
					goto IL_07cf;
				case 10:
					if (7 <= b2)
					{
						num = 29;
						break;
					}
					return;
				case 37:
					if (5 <= b2)
					{
						num = 21;
						break;
					}
					goto IL_0324;
				case 43:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 26;
						break;
					}
					goto IL_0229;
				case 19:
					if (2 <= b2)
					{
						num = 55;
						break;
					}
					goto IL_03dd;
				case 41:
					value._ID = iD;
					goto IL_04d1;
				case 3:
					value.nodeIndex = num2;
					return;
				case 6:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 12;
						break;
					}
					goto IL_07cf;
				case 5:
					value = new ConditionalUpdateEvent();
					num = ((!MemoryPackSerializer.release) ? 36 : 33);
					break;
				case 24:
					value._grouptag = grouptag;
					goto IL_04c5;
				case 0:
					value = null;
					return;
				case 1:
					if (4 <= b2)
					{
						num = 45;
						break;
					}
					goto IL_01e2;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
						num = 7;
						break;
					}
					goto IL_07cf;
				case 38:
					if (3 <= b2)
					{
						num = 24;
						break;
					}
					goto IL_04c5;
				case 44:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 47;
						break;
					}
					goto IL_07cf;
				case 40:
					if (6 <= b2)
					{
						num = 18;
						break;
					}
					goto IL_066a;
				case 13:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 30:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 31;
						break;
					}
					goto IL_07cf;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
						num = 8;
						break;
					}
					goto IL_07cf;
				case 54:
					num = ((b2 > b) ? 46 : 35);
					break;
				case 32:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b2 != 7)
					{
					}
					goto IL_07cf;
				case 4:
					value._inputPortValues = inputPortValues;
					goto IL_05e9;
				case 48:
					if (5 <= b2)
					{
						num = 41;
						break;
					}
					goto IL_04d1;
				case 53:
					value._UID = uID;
					goto IL_0289;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 17;
					}
					else
					{
						num = 0;
					}
					break;
				case 11:
					if (3 <= b2)
					{
						num = 23;
						break;
					}
					goto IL_0192;
				case 34:
					if (value != null)
					{
						goto IL_02f4;
					}
					goto IL_06a8;
				case 55:
					value._name = text;
					goto IL_03dd;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b2 != 6)
					{
						num = 32;
						break;
					}
					goto IL_07cf;
				case 51:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 28;
						break;
					}
					goto IL_07cf;
				case 16:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 30;
						break;
					}
					goto IL_07cf;
				case 26:
					value._tag = text2;
					goto IL_0229;
				case 52:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_07cf;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b2 != 6)
					{
						num = 52;
						break;
					}
					goto IL_07cf;
				case 20:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_05f5;
				case 25:
					num = ((value != null) ? 15 : 2);
					break;
				case 47:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 16;
						break;
					}
					goto IL_07cf;
				case 18:
					value._inputPortValues = inputPortValues;
					goto IL_066a;
				case 36:
					if ((1) <= b2)
					{
						num = 53;
						break;
					}
					goto IL_0289;
				case 14:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_05f5;
				case 23:
					value._grouptag = grouptag;
					goto IL_0192;
				case 45:
					value._tag = text2;
					goto IL_01e2;
				case 17:
					b = (byte)num3;
					num = ((b2 != b) ? 54 : 25);
					break;
				case 15:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_02f4;
				case 2:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_06a8;
				case 21:
					value._ID = iD;
					goto IL_0324;
				case 39:
					{
						value._UID = uID;
						goto IL_081d;
					}
					IL_04c5:
					num = 43;
					break;
					IL_05f5:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 6 : 44);
						break;
					}
					goto IL_07cf;
					IL_05e9:
					num = 50;
					break;
					IL_04d1:
					num = 42;
					break;
					IL_02f4:
					num = 13;
					break;
					IL_06a8:
					num = 5;
					break;
					IL_03dd:
					num = 11;
					break;
					IL_0192:
					num = 1;
					break;
					IL_0229:
					num = 48;
					break;
					IL_0289:
					num = 49;
					break;
					IL_0324:
					num = 40;
					break;
					IL_07cf:
					num = 34;
					break;
					IL_066a:
					num = 10;
					break;
					IL_081d:
					num = 19;
					break;
					IL_0300:
					num = 38;
					break;
					IL_01e2:
					num = 37;
					break;
				}
			}
		}
	}
}
