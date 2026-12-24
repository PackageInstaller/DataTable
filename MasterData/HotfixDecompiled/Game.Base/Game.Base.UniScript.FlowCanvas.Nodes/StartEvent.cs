namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("On Start", 8)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Called only once and the first time the Graph is enabled.\nThis is called after all OnAwake events of all graphs and after OnEnable events of this graph.", "")]
	[ExecutionPriority(8)]
	[MemoryPackable(GenerateType.Object)]
	public class StartEvent : EventNode, IMemoryPackable<StartEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class StartEventFormatter : MemoryPackFormatter<StartEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StartEvent value)
			{
				StartEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StartEvent value)
			{
				StartEvent.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(StartEvent?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		private FlowOutput start;

		private bool called;

		public override void OnPostGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((StartEvent)(this)).OnStartCallback();
				return;
			}
			TraceRt.E0((156458330));
			goto IL_0040;
		}

		private void OnStartCallback()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0110;
			IL_0110:
			num = 0;
			goto IL_000b;
			IL_000b:
			StartEvent startEvent = default;
			int num2 = default;
			while (true)
			{
				StartEvent startEvent2;
				int num3;
				switch (num)
				{
				case 2:
					startEvent2 = startEvent;
					num3 = TraceRt.WI((num2), (449172693));
					goto IL_0128;
				case 0:
					if (!called)
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					if (((Graph)(((FlowNode)(this)).flowGraph)).isRunning)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					startEvent2 = this;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num3;
						startEvent = startEvent2;
						num = 2;
						continue;
					}
					goto IL_0128;
				case 3:
					{
						startEvent.called = (byte)num2 != 0;
						((Graph)(((Node)(this)).rootGraph)).SendEvent((GraphEventDef)(2), (FlowNode)(this));
						((FlowOutput)(start)).Call((default));
						return;
					}
					IL_0128:
					num2 = num3;
					startEvent = startEvent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((300467970));
			goto IL_0110;
		}

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0065;
			IL_0065:
			num = 1;
			goto IL_0008;
			IL_0008:
			FlowOutput flowOutput = default;
			StartEvent startEvent = default;
			while (true)
			{
				StartEvent startEvent2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 1:
					startEvent2 = this;
					flowOutput2 = ((FlowNode)(this)).AddFlowOutput((string)("Once"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						startEvent = startEvent2;
						num = 2;
						continue;
					}
					goto IL_0091;
				case 2:
					startEvent2 = startEvent;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (461052103));
					goto IL_0091;
				case 3:
					{
						startEvent.start = flowOutput;
						return;
					}
					IL_0091:
					flowOutput = flowOutput2;
					startEvent = startEvent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((460652165));
			goto IL_0065;
		}

		public override void OnGraphStoped()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0071;
			IL_0071:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			StartEvent startEvent = default;
			while (true)
			{
				StartEvent startEvent2;
				int num3;
				switch (num)
				{
				case 0:
					startEvent2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						startEvent = startEvent2;
						num = 2;
						continue;
					}
					goto IL_0083;
				case 2:
					startEvent2 = startEvent;
					num3 = TraceRt.WI((num2), (184057735));
					goto IL_0083;
				case 1:
					{
						startEvent.called = (byte)num2 != 0;
						((FlowNode)(this)).OnGraphStoped();
						return;
					}
					IL_0083:
					num2 = num3;
					startEvent = startEvent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((459304488));
			goto IL_0071;
		}

		public void OnPostGraphPrepare()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0082;
			IL_0082:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 3:
					((FlowOutput)(start)).Call((default));
					return;
				case 0:
					if (((FlowNode)(this)).isPreparing)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					if (!called)
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((257950096));
			goto IL_0082;
		}

		static StartEvent()
		{
			StartEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_85_default;
			__obf_state_85_2:
				if (!MemoryPackFormatterProvider.IsRegistered<StartEvent[]>())
				{
					goto __obf_state_85_3;
				}
				goto IL_003c;
			__obf_state_85_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_85_0;
				}
				return;
			__obf_state_85_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StartEvent>)(new StartEventFormatter()));
				goto IL_0026;
			__obf_state_85_default:
				if (!MemoryPackFormatterProvider.IsRegistered<StartEvent>())
				{
					goto __obf_state_85_4;
				}
				goto IL_0026;
			__obf_state_85_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_85_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<StartEvent[]>)(new ArrayFormatter<StartEvent>()));
					goto IL_003c;
				}
			IL_0026:
				goto __obf_state_85_2;
			IL_003c:
				goto __obf_state_85_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StartEvent? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StartEvent? value)
		{
			int num = 44;
			byte b = default;
			int num2 = default;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					value._grouptag = grouptag;
					goto IL_0157;
				case 3:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 27;
						break;
					}
					goto IL_086c;
				case 40:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 3;
						break;
					}
					goto IL_086c;
				case 34:
					num = ((value != null) ? 32 : 52);
					break;
				case 37:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_086c;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 23;
					}
					else
					{
						num = 20;
					}
					break;
				case 7:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 48;
						break;
					}
					goto IL_086c;
				case 47:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_047b;
				case 53:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_047b;
				case 19:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_086c;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_086c;
				case 49:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_05c3;
				case 51:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 24;
						break;
					}
					goto IL_086c;
				case 18:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0279;
				case 33:
					value._ID = iD;
					goto IL_0522;
				case 39:
					if (7 <= b)
					{
						num = 5;
						break;
					}
					return;
				case 55:
					value._ID = iD;
					goto IL_0544;
				case 50:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 54;
						break;
					}
					goto IL_0655;
				case 54:
					value._UID = uID;
					goto IL_0655;
				case 32:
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
					goto IL_02ff;
				case 25:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0522;
				case 13:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_086c;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 51;
						break;
					}
					goto IL_086c;
				case 9:
					value._inputPortValues = inputPortValues;
					goto IL_0823;
				case 20:
					value = null;
					return;
				case 28:
					if (7 <= b)
					{
						num = 42;
						break;
					}
					return;
				case 5:
					value.nodeIndex = num2;
					return;
				case 42:
					value.nodeIndex = num2;
					return;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 19;
						break;
					}
					goto IL_086c;
				case 31:
					if (value != null)
					{
						goto IL_02ff;
					}
					goto IL_0596;
				case 45:
					value._grouptag = grouptag;
					goto IL_05c3;
				case 12:
					value._name = text;
					goto IL_0279;
				case 26:
					value._tag = text2;
					goto IL_0163;
				case 15:
					if (4 <= b)
					{
						num = 41;
						break;
					}
					goto IL_07f1;
				case 36:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_06ee;
				case 43:
					if (5 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0544;
				case 1:
					num = ((b <= b2) ? 17 : 8);
					break;
				case 38:
					if (6 <= b)
					{
						num = 46;
						break;
					}
					goto IL_07cd;
				case 14:
					value = new StartEvent();
					num = ((!MemoryPackSerializer.release) ? 50 : 6);
					break;
				case 10:
					value._UID = uID;
					goto IL_079d;
				case 29:
					if (4 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0163;
				case 4:
					value._name = text;
					goto IL_06ee;
				case 6:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_079d;
				case 35:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_086c;
				case 41:
					value._tag = text2;
					goto IL_07f1;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 37;
						break;
					}
					goto IL_086c;
				case 46:
					value._inputPortValues = inputPortValues;
					goto IL_07cd;
				case 23:
					b2 = (byte)num3;
					num = ((b == b2) ? 34 : 1);
					break;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(StartEvent)), ((b2)), ((b)));
					return;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_086c;
				case 48:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_086c;
				case 17:
					num = ((value != null) ? 47 : 53);
					break;
				case 52:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0596;
				case 21:
					if (6 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0823;
				case 11:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 30:
					{
						if (3 <= b)
						{
							num = 2;
							break;
						}
						goto IL_0157;
					}
					IL_0655:
					num = 36;
					break;
					IL_0544:
					num = 21;
					break;
					IL_0522:
					num = 38;
					break;
					IL_0279:
					num = 49;
					break;
					IL_079d:
					num = 18;
					break;
					IL_0157:
					num = 15;
					break;
					IL_086c:
					num = 31;
					break;
					IL_07cd:
					num = 39;
					break;
					IL_05c3:
					num = 29;
					break;
					IL_06ee:
					num = 30;
					break;
					IL_07f1:
					num = 25;
					break;
					IL_0163:
					num = 43;
					break;
					IL_0596:
					num = 14;
					break;
					IL_047b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 35);
						break;
					}
					goto IL_086c;
					IL_0823:
					num = 28;
					break;
					IL_02ff:
					num = 11;
					break;
				}
			}
		}
	}
}
