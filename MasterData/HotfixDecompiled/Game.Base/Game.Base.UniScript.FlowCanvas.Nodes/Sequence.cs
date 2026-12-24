namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("Flip Flop (Multi)", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Togglers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Each time input is signaled, the next output in order is called. After the last output, the order loops from the start.\nReset, resets the current index to zero.", "")]
	[ContextDefinedOutputs(new Type[] { typeof(int) })]
	[MemoryPackable(GenerateType.Object)]
	public class Sequence : FlowControlNode, IMemoryPackable<Sequence>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SequenceFormatter : MemoryPackFormatter<Sequence>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Sequence value)
			{
				Sequence.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Sequence value)
			{
				Sequence.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Sequence?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public List<FlowOutput> outs;

			public Sequence <>4__this;

			internal unsafe void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_011a;
				IL_011a:
				num = 1;
				goto IL_0008;
				IL_0008:
				Sequence sequence = default;
				int num2 = default;
				FlowOutput flowOutput = default;
				IFlowReviewAgent flowReviewAgent = default;
				while (true)
				{
					Sequence sequence2;
					int num3;
					switch (num)
					{
					case 4:
						sequence2 = sequence;
						num3 = TraceRt.WI((num2), (ExprUtility.Multiply((-1349763791), (-1523276002))));
						goto IL_016a;
					case 2:
						((FlowOutput)(flowOutput)).Call((f));
						sequence2 = <>4__this;
						num3 = (int)(long)(TSMath.Repeat(((FP)(<>4__this._runtimeCurrent + (1))), ((FP)(<>4__this._portCount))));
						if (TraceRt.On)
						{
							num2 = num3;
							sequence = sequence2;
							num = 4;
							continue;
						}
						goto IL_016a;
					case 1:
						flowOutput = outs[<>4__this._runtimeCurrent];
						if (FlowReviewBranchSelector.TryGet((IUniAgent)(((Node)(<>4__this)).graphAgent), out *(IFlowReviewAgent*)((UIntPtr)(&flowReviewAgent))))
						{
							num = 3;
							continue;
						}
						goto IL_0104;
					case 3:
						flowOutput = FlowReviewBranchSelector.Resolve((IFlowReviewAgent)(flowReviewAgent), (FlowOutput)(flowOutput), (List<FlowOutput>)(outs));
						goto IL_0104;
					case 5:
						{
							sequence._runtimeCurrent = num2;
							return;
						}
						IL_0104:
						num = 2;
						continue;
						IL_016a:
						num2 = num3;
						sequence = sequence2;
						num = 5;
						continue;
					}
					break;
				}
				TraceRt.E0((0x5A9FEBA4 ^ 1234612335));
				goto IL_011a;
			}

			internal void <RegisterPorts>b__1(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_006e;
				IL_006e:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				Sequence sequence = default;
				while (true)
				{
					Sequence sequence2;
					int num3;
					switch (num)
					{
					case 0:
						sequence2 = <>4__this;
						num3 = 0;
						if (TraceRt.On)
						{
							num2 = num3;
							sequence = sequence2;
							num = 3;
							continue;
						}
						goto IL_0088;
					case 3:
						sequence2 = sequence;
						num3 = TraceRt.WI((num2), (32940884));
						goto IL_0088;
					case 1:
						{
							sequence._runtimeCurrent = num2;
							return;
						}
						IL_0088:
						num2 = num3;
						sequence = sequence2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((98959656));
				goto IL_006e;
			}

			internal int <RegisterPorts>b__2()
			{
				return <>4__this._runtimeCurrent;
			}
		}

		[fsSerializeAs("_portCount")]
		[MemoryPackOrder(0)]
		[ExposeField]
		[GatherPortsCallback]
		[DelayedField]
		private int _portCount = 4;

		[fsSerializeAs("current")]
		[MemoryPackOrder(1)]
		public int current;

		[NonSerialized]
		private int _runtimeCurrent;

		public override string name => ZString.Concat((string)(((Node)(this)).name), (string)(" "), (string)(ZString.Format((string)("[{0}]"), (string)(((Sequence)(this)).LiveCurrent.ToString()))));

		private int LiveCurrent
		{
			get
			{
								goto __obf_state_111_default;
				__obf_state_111_3:
					if (((Graph)(((Node)(this)).graph)).isRunning)
					{
						goto __obf_state_111_2;
					}
					goto IL_0055;
				__obf_state_111_default:
					if (((Node)(this)).graph != null)
					{
						goto __obf_state_111_3;
					}
					goto IL_0055;
				__obf_state_111_0:
					return current;
				__obf_state_111_2:
					{
						return _runtimeCurrent;
					}
				IL_0055:
					goto __obf_state_111_0;


			}
		}

		public unsafe override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0042;
			IL_0042:
			num = 2;
			goto IL_000b;
			IL_000b:
			Sequence sequence = default;
			int num2 = default;
			while (true)
			{
				Sequence sequence2;
				int num3;
				switch (num)
				{
				case 1:
					sequence2 = sequence;
					num3 = TraceRt.WI((num2), (233974189));
					goto IL_00fd;
				case 2:
				{
					sequence2 = this;
					FP fP = TSMath.Clamp(((FP)(current)), ((FP)(0)), ((FP)(ExprUtility.Subtract((_portCount), (1)))));
					num3 = ((FP*)((nint)(&fP)))->AsInt();
					if (TraceRt.On)
					{
						num2 = num3;
						sequence = sequence2;
						num = 1;
						continue;
					}
					goto IL_00fd;
				}
				case 3:
					{
						sequence._runtimeCurrent = num2;
						return;
					}
					IL_00fd:
					num2 = num3;
					sequence = sequence2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1746635497), (-993401925))));
			goto IL_0042;
		}

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0111;
			IL_0111:
			num = 0;
			goto IL_000b;
			IL_000b:
			List<FlowOutput> list2 = default;
			FlowOutput flowOutput2 = default;
			int num2 = default;
			<>c__DisplayClass8_0 obj = default;
			while (true)
			{
				List<FlowOutput> list;
				FlowOutput flowOutput;
				switch (num)
				{
				case 4:
					list = list2;
					flowOutput = flowOutput2;
					TraceRt.WS((365653415));
					goto IL_012a;
				case 6:
					list2.Add(flowOutput2);
					num2 += 1;
					goto IL_0106;
				case 0:
					obj = new <>c__DisplayClass8_0();
					obj.<>4__this = this;
					obj.outs = new List<FlowOutput>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0106;
				case 5:
					list = obj.outs;
					flowOutput = ((FlowNode)(this)).AddFlowOutput((string)(num2.ToString()), (string)(""));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput;
						list2 = list;
						num = 4;
						continue;
					}
					goto IL_012a;
				case 1:
					num = ((num2 < _portCount) ? 5 : 2);
					continue;
				case 2:
					{
						((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(this)).AddFlowInput((string)("Reset"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
						((FlowNode)(this)).AddValueOutput((string)("Current"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__2)), (string)(""));
						return;
					}
					IL_0106:
					num = 1;
					continue;
					IL_012a:
					flowOutput2 = flowOutput;
					list2 = list;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((405522234));
			goto IL_0111;
		}

		static Sequence()
		{
			Sequence.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_112_default;
			__obf_state_112_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Sequence[]>)(new ArrayFormatter<Sequence>()));
				goto IL_003f;
			__obf_state_112_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Sequence>)(new SequenceFormatter()));
				goto IL_007f;
			__obf_state_112_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Sequence>())
				{
					goto __obf_state_112_0;
				}
				goto IL_007f;
			__obf_state_112_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_112_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Sequence[]>())
				{
					goto __obf_state_112_4;
				}
				goto IL_003f;
			__obf_state_112_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_112_5;
					}
					return;
				}
			IL_007f:
				goto __obf_state_112_2;
			IL_003f:
				goto __obf_state_112_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Sequence? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value._portCount, in value.current, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Sequence? value)
		{
			int num = 10;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int portCount = default;
			int num3 = default;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			int num4 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 30:
					value = new Sequence();
					num = ((!MemoryPackSerializer.release) ? 2 : 12);
					break;
				case 65:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					portCount = ExprUtility.Multiply((-1691519837), (0));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0139;
				case 29:
					if (2 <= b)
					{
						num = 63;
						break;
					}
					goto IL_0321;
				case 59:
					value._portCount = portCount;
					goto IL_0695;
				case 3:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out *(int*)((UIntPtr)(&portCount)), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0629;
				case 40:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 33;
						break;
					}
					goto IL_055b;
				case 1:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 27;
						break;
					}
					goto IL_055b;
				case 47:
					value.nodeIndex = num2;
					return;
				case 16:
					value._grouptag = grouptag;
					goto IL_0a36;
				case 57:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_055b;
				case 61:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_055b;
				case 7:
					value._inputPortValues = inputPortValues;
					goto IL_0315;
				case 21:
					value.current = num3;
					goto IL_0399;
				case 38:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_05a8;
				case 8:
					value._name = text;
					goto IL_05a8;
				case 45:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0511;
				case 49:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_05b4;
				case 19:
					value.nodeIndex = num2;
					return;
				case 67:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_078f;
				case 58:
					num = ((b <= b2) ? 5 : 28);
					break;
				case 2:
					if ((1) <= b)
					{
						num = 25;
						break;
					}
					goto IL_072c;
				case 56:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
						num = 22;
						break;
					}
					goto IL_055b;
				case 51:
					if (7 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0695;
				case 28:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Sequence)), ((b2)), ((b)));
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num4 = (MemoryPackSerializer.release ? 9 : 9);
						num = 9;
					}
					else
					{
						num = 36;
					}
					break;
				case 52:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 34;
						break;
					}
					goto IL_055b;
				case 42:
					value._tag = text2;
					goto IL_08c3;
				case 23:
					value._tag = text2;
					goto IL_0757;
				case 46:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 57;
						break;
					}
					goto IL_055b;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 61;
						break;
					}
					goto IL_055b;
				case 11:
					if (8 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0399;
				case 14:
					if (8 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0583;
				case 60:
					value._ID = iD;
					goto IL_07cb;
				case 20:
					value._grouptag = grouptag;
					goto IL_0511;
				case 41:
					value.current = num3;
					goto IL_0583;
				case 33:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 31;
						break;
					}
					goto IL_055b;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_055b;
				case 48:
					if (7 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0472;
				case 35:
					value._ID = iD;
					goto IL_078f;
				case 50:
					value._UID = uID;
					goto IL_0432;
				case 36:
					value = null;
					return;
				case 44:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 13;
						break;
					}
					goto IL_055b;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 52;
						break;
					}
					goto IL_055b;
				case 31:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_055b;
				case 62:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0757;
				case 0:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0a36;
				case 43:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0315;
				case 66:
					num = ((value == null) ? 3 : 37);
					break;
				case 64:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value._portCount = portCount;
					value.current = num3;
					value.nodeIndex = num2;
					return;
				case 55:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					portCount = value._portCount;
					num3 = value.current;
					num2 = value.nodeIndex;
					goto IL_0139;
				case 24:
					value._portCount = portCount;
					goto IL_0472;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_05b4;
				case 39:
					if (9 <= b)
					{
						num = 47;
						break;
					}
					return;
				case 18:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 46;
						break;
					}
					goto IL_055b;
				case 4:
					if (5 <= b)
					{
						num = 60;
						break;
					}
					goto IL_07cb;
				case 9:
					b2 = (byte)num4;
					num = ((b == b2) ? 66 : 58);
					break;
				case 63:
					value._name = text;
					goto IL_0321;
				case 37:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					portCount = value._portCount;
					num3 = value.current;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_04f7;
				case 53:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
						num = 54;
						break;
					}
					goto IL_055b;
				case 6:
					if (9 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 25:
					value._UID = uID;
					goto IL_072c;
				case 15:
					if (value != null)
					{
						goto IL_04f7;
					}
					goto IL_0629;
				case 32:
					if (4 <= b)
					{
						num = 42;
						break;
					}
					goto IL_08c3;
				case 54:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_055b;
				case 5:
					num = ((value != null) ? 55 : 65);
					break;
				case 34:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					if (b != 7)
					{
						num = 53;
						break;
					}
					goto IL_055b;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					if (b != 7)
					{
						num = 56;
						break;
					}
					goto IL_055b;
				case 12:
					{
						if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
						{
							num = 50;
							break;
						}
						goto IL_0432;
					}
					IL_072c:
					num = 38;
					break;
					IL_0629:
					num = 30;
					break;
					IL_04f7:
					num = 64;
					break;
					IL_078f:
					num = 49;
					break;
					IL_0695:
					num = 11;
					break;
					IL_05b4:
					num = 48;
					break;
					IL_0511:
					num = 32;
					break;
					IL_055b:
					num = 15;
					break;
					IL_05a8:
					num = 0;
					break;
					IL_0432:
					num = 29;
					break;
					IL_0472:
					num = 14;
					break;
					IL_0399:
					num = 6;
					break;
					IL_07cb:
					num = 43;
					break;
					IL_0583:
					num = 39;
					break;
					IL_0315:
					num = 51;
					break;
					IL_0321:
					num = 45;
					break;
					IL_0757:
					num = 4;
					break;
					IL_08c3:
					num = 67;
					break;
					IL_0a36:
					num = 62;
					break;
					IL_0139:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 18 : 40);
						break;
					}
					goto IL_055b;
				}
			}
		}
	}
}
