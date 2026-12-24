namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Calls one output based on it's probability to be selected, in comparison to all other outputs. The probability of each output is respectively set by the same name float input.\nFor example, if all input values are the same (eg '1'), then all outputs have the same chance to be called.", "")]
	[ContextDefinedInputs(new Type[]
	{
		typeof(Flow),
		typeof(float)
	})]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchProbability : FlowControlNode, IMemoryPackable<SwitchProbability>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchProbabilityFormatter : MemoryPackFormatter<SwitchProbability>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchProbability value)
			{
				SwitchProbability.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchProbability value)
			{
				SwitchProbability.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SwitchProbability?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_portCount")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		[ExposeField]
		[GatherPortsCallback]
		[DelayedField]
		internal int _portCount = 2;

		private List<ValueInput<FP>> probabilityValues;

		private List<FlowOutput> probabilityOuts;

		private FP[] cacheValues;

		private int current;

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_023d;
			IL_023d:
			num = 8;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			ValueInput<FP> valueInput2 = default;
			List<ValueInput<FP>> list4 = default;
			SwitchProbability switchProbability2 = default;
			FP[] array2 = default;
			FlowOutput flowOutput2 = default;
			List<FlowOutput> list2 = default;
			SwitchProbability switchProbability4 = default;
			List<FlowOutput> list6 = default;
			List<ValueInput<FP>> list7 = default;
			SwitchProbability switchProbability5 = default;
			while (true)
			{
				List<ValueInput<FP>> list3;
				ValueInput<FP> valueInput;
				List<FlowOutput> list;
				FlowOutput flowOutput;
				SwitchProbability switchProbability;
				FP[] array;
				SwitchProbability switchProbability6;
				List<ValueInput<FP>> list8;
				SwitchProbability switchProbability3;
				List<FlowOutput> list5;
				switch (num)
				{
				case 7:
					list3 = probabilityValues;
					valueInput = ((ValueInput<FP>)(((FlowNode)(this)).AddValueInput<FP>((string)(StringUtils.GetAlphabetLetter((num2))), (string)(num2.ToString())))).SetDefaultAndSerializedValue(((FP)(1)));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						list4 = list3;
						num = 4;
						continue;
					}
					goto IL_02e9;
				case 1:
					switchProbability2.cacheValues = array2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0052;
				case 13:
					list4.Add(valueInput2);
					list = probabilityOuts;
					flowOutput = ((FlowNode)(this)).AddFlowOutput((string)(StringUtils.GetAlphabetLetter((num2))), (string)(num2.ToString()));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput;
						list2 = list;
						num = 11;
						continue;
					}
					goto IL_0307;
				case 14:
					switchProbability4.probabilityOuts = list6;
					switchProbability = this;
					array = new FP[_portCount];
					if (TraceRt.On)
					{
						array2 = array;
						switchProbability2 = switchProbability;
						num = 3;
						continue;
					}
					goto IL_02cb;
				case 8:
					switchProbability6 = this;
					list8 = new List<ValueInput<FP>>();
					if (TraceRt.On)
					{
						list7 = list8;
						switchProbability5 = switchProbability6;
						num = 6;
						continue;
					}
					goto IL_0291;
				case 5:
					num = ((num2 < _portCount) ? 7 : 9);
					continue;
				case 6:
					switchProbability6 = switchProbability5;
					list8 = list7;
					TraceRt.WO((list8), (ExprUtility.Multiply((189986557), (1257861695))));
					goto IL_0291;
				case 10:
					list2.Add(flowOutput2);
					num2 += 1;
					goto IL_0052;
				case 0:
					switchProbability5.probabilityValues = list7;
					switchProbability3 = this;
					list5 = new List<FlowOutput>();
					if (TraceRt.On)
					{
						list6 = list5;
						switchProbability4 = switchProbability3;
						num = 12;
						continue;
					}
					goto IL_02ad;
				case 12:
					switchProbability3 = switchProbability4;
					list5 = list6;
					TraceRt.WO((list5), (ExprUtility.Multiply((-1675139933), (1800329875))));
					goto IL_02ad;
				case 3:
					switchProbability = switchProbability2;
					array = array2;
					TraceRt.WO((array), (475964000));
					goto IL_02cb;
				case 4:
					list3 = list4;
					valueInput = valueInput2;
					TraceRt.WS((524803548));
					goto IL_02e9;
				case 11:
					list = list2;
					flowOutput = flowOutput2;
					TraceRt.WS((176362248));
					goto IL_0307;
				case 9:
					{
						((FlowNode)(this)).AddValueOutput((string)("Current"), (ValueHandler<int>)((ValueHandler<int>)(() => current)), (string)(""));
						((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Enter)), (string)(""));
						return;
					}
					IL_02e9:
					valueInput2 = valueInput;
					list4 = list3;
					num = 13;
					continue;
					IL_02ad:
					list6 = list5;
					switchProbability4 = switchProbability3;
					num = 14;
					continue;
					IL_0307:
					flowOutput2 = flowOutput;
					list2 = list;
					num = 10;
					continue;
					IL_0052:
					num = 5;
					continue;
					IL_0291:
					list7 = list8;
					switchProbability5 = switchProbability6;
					num = 0;
					continue;
					IL_02cb:
					array2 = array;
					switchProbability2 = switchProbability;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((932594969), (-851566771))));
			goto IL_023d;
		}

		private unsafe void Enter(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_009a;
			IL_009a:
			num = 19;
			goto IL_000c;
			IL_000c:
			FlowOutput flowOutput = default;
			int num8 = default;
			IFlowReviewAgent flowReviewAgent = default;
			SwitchProbability switchProbability5 = default;
			int num7 = default;
			FP fP2 = default;
			int num9 = default;
			SwitchProbability switchProbability7 = default;
			int num4 = default;
			FlowOutput flowOutput2 = default;
			int num11 = default;
			int num2 = default;
			SwitchProbability switchProbability = default;
			FP fP = default;
			SwitchProbability switchProbability4 = default;
			int num6 = default;
			while (true)
			{
				SwitchProbability switchProbability3;
				int num5;
				SwitchProbability switchProbability6;
				int num10;
				SwitchProbability switchProbability2;
				int num3;
				switch (num)
				{
				case 4:
					flowOutput = probabilityOuts[num8];
					num = (FlowReviewBranchSelector.TryGet((IUniAgent)(((Node)(this)).graphAgent), out *(IFlowReviewAgent*)((UIntPtr)(&flowReviewAgent))) ? 18 : 9);
					continue;
				case 16:
					switchProbability3 = switchProbability5;
					num5 = TraceRt.WI((num7), (222830185));
					goto IL_03f8;
				case 2:
					fP2 = (fP2) - (cacheValues[num9]);
					num = 6;
					continue;
				case 3:
					switchProbability6 = switchProbability7;
					num10 = num8;
					goto IL_03d8;
				case 7:
					num = ((num4 >= _portCount) ? 12 : 13);
					continue;
				case 17:
					num = ((fP2) > (cacheValues[num9]) ? 2 : 0);
					continue;
				case 20:
					switchProbability5.current = num7;
					((FlowOutput)(flowOutput2)).Call((f));
					return;
				case 18:
					flowOutput2 = FlowReviewBranchSelector.Resolve((IFlowReviewAgent)(flowReviewAgent), (FlowOutput)(flowOutput), (List<FlowOutput>)(probabilityOuts));
					num11 = probabilityOuts.IndexOf(flowOutput2);
					if (num11 < 0)
					{
						switchProbability7 = this;
						num = 3;
					}
					else
					{
						switchProbability7 = this;
						num = 8;
					}
					continue;
				case 6:
					num9 = ExprUtility.Add((num9), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_010b;
				case 9:
					switchProbability2 = this;
					num3 = num8;
					if (TraceRt.On)
					{
						num2 = num3;
						switchProbability = switchProbability2;
						num = 10;
						continue;
					}
					goto IL_0418;
				case 0:
					num8 = num9;
					goto IL_0395;
				case 8:
					switchProbability6 = switchProbability7;
					num10 = num11;
					goto IL_03d8;
				case 1:
					if (num9 < _portCount)
					{
						num = 17;
						continue;
					}
					goto IL_0395;
				case 12:
				{
					TSRandom tSRandom = ((EngineRuntime)(((Graph)(((Node)(this)).graph)).engine)).random;
					TraceRt.Rand((ExprUtility.Add((1986198922), (-1968999753))));
					fP2 = (((TSRandom)(tSRandom)).NextFP()) * (fP);
					num8 = -1;
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_010b;
				}
				case 15:
					if (num8 < 0)
					{
						return;
					}
					num = 4;
					continue;
				case 14:
					switchProbability3 = switchProbability4;
					num5 = num6;
					if (TraceRt.On)
					{
						num7 = num5;
						switchProbability5 = switchProbability3;
						num = 16;
						continue;
					}
					goto IL_03f8;
				case 13:
					cacheValues[num4] = ((ValueInput<FP>)(probabilityValues[num4])).value;
					fP = (fP) + (cacheValues[num4]);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0117;
				case 19:
					fP = (FP)(1913848805);
					num4 = 0;
					goto IL_0117;
				case 10:
					switchProbability2 = switchProbability;
					num3 = TraceRt.WI((num2), (140838014));
					goto IL_0418;
				case 11:
					{
						switchProbability.current = num2;
						((FlowOutput)(flowOutput)).Call((f));
						return;
					}
					IL_0117:
					num = 7;
					continue;
					IL_03f8:
					num7 = num5;
					switchProbability5 = switchProbability3;
					num = 20;
					continue;
					IL_0395:
					num = 15;
					continue;
					IL_0418:
					num2 = num3;
					switchProbability = switchProbability2;
					num = 11;
					continue;
					IL_010b:
					num = 1;
					continue;
					IL_03d8:
					num6 = num10;
					switchProbability4 = switchProbability6;
					num = 14;
					continue;
				}
				break;
			}
			TraceRt.E0((336771217));
			goto IL_009a;
		}

		static SwitchProbability()
		{
			SwitchProbability.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_105_default;
			__obf_state_105_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_105_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchProbability>)(new SwitchProbabilityFormatter()));
				goto IL_0082;
			__obf_state_105_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchProbability[]>)(new ArrayFormatter<SwitchProbability>()));
				goto IL_0029;
			__obf_state_105_2:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchProbability[]>())
				{
					goto __obf_state_105_1;
				}
				goto IL_0029;
			__obf_state_105_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_105_4;
				}
				return;
			__obf_state_105_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<SwitchProbability>())
					{
						goto __obf_state_105_5;
					}
					goto IL_0082;
				}
			IL_0082:
				goto __obf_state_105_2;
			IL_0029:
				goto __obf_state_105_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchProbability? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value._portCount, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchProbability? value)
		{
			int num = 42;
			byte b = default;
			int num2 = default;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int portCount = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (8 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 57:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_05f3;
				case 5:
					if (6 <= b)
					{
						num = 19;
						break;
					}
					goto IL_043b;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 2;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 9;
					break;
				case 1:
					if (5 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0176;
				case 3:
					value.nodeIndex = num2;
					return;
				case 45:
					if (7 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0320;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 32;
						break;
					}
					goto IL_05f3;
				case 61:
					num = ((value == null) ? 10 : 7);
					break;
				case 10:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					portCount = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04e8;
				case 29:
					value._name = text;
					goto IL_08e7;
				case 2:
					value = null;
					return;
				case 54:
					value._ID = iD;
					goto IL_0176;
				case 27:
					if ((1) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0746;
				case 6:
					value._grouptag = grouptag;
					goto IL_03e5;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_05f3;
				case 19:
					value._inputPortValues = inputPortValues;
					goto IL_043b;
				case 55:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_073a;
				case 52:
					if (value == null)
					{
						goto IL_042f;
					}
					goto IL_05ff;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 30;
						break;
					}
					goto IL_05f3;
				case 35:
					value._UID = uID;
					goto IL_0746;
				case 41:
					if (7 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0308;
				case 48:
					value._tag = text2;
					goto IL_029c;
				case 46:
					value._name = text;
					goto IL_02da;
				case 18:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 37;
						break;
					}
					goto IL_05f3;
				case 20:
					num = ((value == null) ? 21 : 43);
					break;
				case 59:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					if (b != 7)
					{
						num = 57;
						break;
					}
					goto IL_05f3;
				case 9:
					b2 = (byte)num3;
					num = ((b == b2) ? 20 : 36);
					break;
				case 38:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_03e5;
				case 40:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 58;
						break;
					}
					goto IL_05f3;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 59;
						break;
					}
					goto IL_05f3;
				case 25:
					if (6 <= b)
					{
						num = 4;
						break;
					}
					goto IL_08db;
				case 21:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&portCount)), out *(int*)((UIntPtr)(&num2)));
					goto IL_042f;
				case 37:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_05f3;
				case 58:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_05f3;
				case 44:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_08e7;
				case 34:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					if (b != 7)
					{
						num = 15;
						break;
					}
					goto IL_05f3;
				case 50:
					if (4 <= b)
					{
						num = 48;
						break;
					}
					goto IL_029c;
				case 17:
					value._portCount = portCount;
					goto IL_0308;
				case 49:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 47;
						break;
					}
					goto IL_05f3;
				case 56:
					value._tag = text2;
					goto IL_02ce;
				case 53:
					if (8 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_05f3;
				case 12:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 22;
						break;
					}
					goto IL_0683;
				case 60:
					if (4 <= b)
					{
						num = 56;
						break;
					}
					goto IL_02ce;
				case 7:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					portCount = value._portCount;
					num2 = value.nodeIndex;
					goto IL_04e8;
				case 8:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value._portCount = portCount;
					value.nodeIndex = num2;
					return;
				case 51:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_068f;
				case 30:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 24;
						break;
					}
					goto IL_05f3;
				case 39:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_02da;
				case 4:
					value._inputPortValues = inputPortValues;
					goto IL_08db;
				case 36:
					num = ((b > b2) ? 14 : 61);
					break;
				case 23:
					value.nodeIndex = num2;
					return;
				case 31:
					value._ID = iD;
					goto IL_068f;
				case 32:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 34;
						break;
					}
					goto IL_05f3;
				case 16:
					value = new SwitchProbability();
					num = (MemoryPackSerializer.release ? 27 : 12);
					break;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SwitchProbability)), ((b2)), ((b)));
					return;
				case 22:
					value._UID = uID;
					goto IL_0683;
				case 13:
					value._portCount = portCount;
					goto IL_0320;
				case 28:
					value._grouptag = grouptag;
					goto IL_073a;
				case 43:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					portCount = value._portCount;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_05ff;
				case 47:
					{
						text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 2)
						{
							num = 33;
							break;
						}
						goto IL_05f3;
					}
					IL_05ff:
					num = 8;
					break;
					IL_042f:
					num = 16;
					break;
					IL_0320:
					num = 53;
					break;
					IL_073a:
					num = 50;
					break;
					IL_068f:
					num = 25;
					break;
					IL_03e5:
					num = 60;
					break;
					IL_0683:
					num = 39;
					break;
					IL_02ce:
					num = 51;
					break;
					IL_0746:
					num = 44;
					break;
					IL_08e7:
					num = 55;
					break;
					IL_08db:
					num = 41;
					break;
					IL_04e8:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 49 : 40);
						break;
					}
					goto IL_05f3;
					IL_043b:
					num = 45;
					break;
					IL_0176:
					num = 5;
					break;
					IL_02da:
					num = 38;
					break;
					IL_029c:
					num = 1;
					break;
					IL_0308:
					num = 11;
					break;
					IL_05f3:
					num = 52;
					break;
				}
			}
		}
	}
}
