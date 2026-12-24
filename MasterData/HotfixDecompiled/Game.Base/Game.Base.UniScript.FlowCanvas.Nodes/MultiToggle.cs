namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("Toggle (Multi)", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Whenever In is called the 'current' output is called as well. Calling '+' or '-' changes the current output respectively up or down.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Togglers")]
	[ContextDefinedOutputs(new Type[] { typeof(int) })]
	[MemoryPackable(GenerateType.Object)]
	public class MultiToggle : FlowControlNode, IMemoryPackable<MultiToggle>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MultiToggleFormatter : MemoryPackFormatter<MultiToggle>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MultiToggle value)
			{
				MultiToggle.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref MultiToggle value)
			{
				MultiToggle.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(MultiToggle?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public List<FlowOutput> outs;

			public MultiToggle <>4__this;

			internal unsafe void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0039;
				IL_0039:
				num = 1;
				goto IL_0008;
				IL_0008:
				FlowOutput flowOutput = default;
				IFlowReviewAgent flowReviewAgent = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						flowOutput = FlowReviewBranchSelector.Resolve((IFlowReviewAgent)(flowReviewAgent), (FlowOutput)(flowOutput), (List<FlowOutput>)(outs));
						goto IL_0029;
					case 1:
						flowOutput = outs[<>4__this._runtimeCurrent];
						if (FlowReviewBranchSelector.TryGet((IUniAgent)(((Node)(<>4__this)).graphAgent), out *(IFlowReviewAgent*)((UIntPtr)(&flowReviewAgent))))
						{
							num = 0;
							continue;
						}
						goto IL_0029;
					case 3:
						{
							((FlowOutput)(flowOutput)).Call((f));
							return;
						}
						IL_0029:
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((415317191));
				goto IL_0039;
			}

			internal void <RegisterPorts>b__1(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_00ae;
				IL_00ae:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				MultiToggle multiToggle = default;
				while (true)
				{
					MultiToggle multiToggle2;
					int num3;
					switch (num)
					{
					case 0:
						multiToggle2 = <>4__this;
						num3 = (int)(long)(TSMath.Repeat(((FP)(<>4__this._runtimeCurrent + (1))), ((FP)(<>4__this._portCount))));
						if (TraceRt.On)
						{
							num2 = num3;
							multiToggle = multiToggle2;
							num = 3;
							continue;
						}
						goto IL_00d1;
					case 3:
						multiToggle2 = multiToggle;
						num3 = TraceRt.WI((num2), (409122162));
						goto IL_00d1;
					case 1:
						{
							multiToggle._runtimeCurrent = num2;
							return;
						}
						IL_00d1:
						num2 = num3;
						multiToggle = multiToggle2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((194712242));
				goto IL_00ae;
			}

			internal void <RegisterPorts>b__2(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_000b;
				}
				goto IL_00ae;
				IL_00ae:
				num = 3;
				goto IL_000b;
				IL_000b:
				int num2 = default;
				MultiToggle multiToggle = default;
				while (true)
				{
					MultiToggle multiToggle2;
					int num3;
					switch (num)
					{
					case 3:
						multiToggle2 = <>4__this;
						num3 = (int)(long)(TSMath.Repeat(((FP)(<>4__this._runtimeCurrent - (1))), ((FP)(<>4__this._portCount))));
						if (TraceRt.On)
						{
							num2 = num3;
							multiToggle = multiToggle2;
							num = 0;
							continue;
						}
						goto IL_00d7;
					case 0:
						multiToggle2 = multiToggle;
						num3 = TraceRt.WI((num2), (151128634));
						goto IL_00d7;
					case 1:
						{
							multiToggle._runtimeCurrent = num2;
							return;
						}
						IL_00d7:
						num2 = num3;
						multiToggle = multiToggle2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((325735231));
				goto IL_00ae;
			}

			internal int <RegisterPorts>b__3()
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

		[Name("Start Index", 0)]
		[fsSerializeAs("current")]
		[MemoryPackOrder(1)]
		public int current;

		[NonSerialized]
		private int _runtimeCurrent;

		public override string name => ZString.Concat((string)(((Node)(this)).name), (string)(" "), (string)(ZString.Format((string)("[{0}]"), (string)(((MultiToggle)(this)).LiveCurrent.ToString()))));

		private int LiveCurrent
		{
			get
			{
								goto __obf_state_109_default;
				__obf_state_109_3:
					if (!((Graph)(((Node)(this)).graph)).isRunning)
					{
						goto IL_0065;
					}
					goto __obf_state_109_0;
				__obf_state_109_default:
					if (((Node)(this)).graph != null)
					{
						goto __obf_state_109_3;
					}
					goto IL_0065;
				__obf_state_109_2:
					return current;
				__obf_state_109_0:
					{
						return _runtimeCurrent;
					}
				IL_0065:
					goto __obf_state_109_2;


			}
		}

		public unsafe override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 1;
			goto IL_0008;
			IL_0008:
			MultiToggle multiToggle = default;
			int num2 = default;
			while (true)
			{
				MultiToggle multiToggle2;
				int num3;
				switch (num)
				{
				case 2:
					multiToggle2 = multiToggle;
					num3 = TraceRt.WI((num2), (ExprUtility.Add((-587158739), (944632397))));
					goto IL_00ee;
				case 1:
				{
					multiToggle2 = this;
					FP fP = TSMath.Clamp(((FP)(current)), ((FP)(0)), ((FP)(ExprUtility.Subtract((_portCount), (1)))));
					num3 = ((FP*)((nint)(&fP)))->AsInt();
					if (TraceRt.On)
					{
						num2 = num3;
						multiToggle = multiToggle2;
						num = 2;
						continue;
					}
					goto IL_00ee;
				}
				case 3:
					{
						multiToggle._runtimeCurrent = num2;
						return;
					}
					IL_00ee:
					num2 = num3;
					multiToggle = multiToggle2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((492262059));
			goto IL_0031;
		}

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_002f;
			IL_002f:
			num = 2;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass8_0 obj = default;
			int num2 = default;
			FlowOutput flowOutput2 = default;
			List<FlowOutput> list2 = default;
			while (true)
			{
				List<FlowOutput> list;
				FlowOutput flowOutput;
				switch (num)
				{
				case 6:
					list = obj.outs;
					flowOutput = ((FlowNode)(this)).AddFlowOutput((string)(num2.ToString()), (string)(""));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput;
						list2 = list;
						num = 1;
						continue;
					}
					goto IL_012a;
				case 4:
					list2.Add(flowOutput2);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00c2;
				case 0:
					num = ((num2 >= _portCount) ? 5 : 6);
					continue;
				case 2:
					obj = new <>c__DisplayClass8_0();
					obj.<>4__this = this;
					obj.outs = new List<FlowOutput>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c2;
				case 1:
					list = list2;
					flowOutput = flowOutput2;
					TraceRt.WS((389935979));
					goto IL_012a;
				case 5:
					{
						((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(this)).AddFlowInput((string)("+"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
						((FlowNode)(this)).AddFlowInput((string)("-"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__2)), (string)(""));
						((FlowNode)(this)).AddValueOutput((string)("Current"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__3)), (string)(""));
						return;
					}
					IL_012a:
					flowOutput2 = flowOutput;
					list2 = list;
					num = 4;
					continue;
					IL_00c2:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((507240984));
			goto IL_002f;
		}

		static MultiToggle()
		{
			MultiToggle.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_110_default;
			__obf_state_110_default:
				if (!MemoryPackFormatterProvider.IsRegistered<MultiToggle>())
				{
					goto __obf_state_110_2;
				}
				goto IL_007e;
			__obf_state_110_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MultiToggle[]>)(new ArrayFormatter<MultiToggle>()));
				goto IL_0076;
			__obf_state_110_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_110_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_110_4;
				}
				return;
			__obf_state_110_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MultiToggle>)(new MultiToggleFormatter()));
				goto IL_007e;
			__obf_state_110_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<MultiToggle[]>())
					{
						goto __obf_state_110_5;
					}
					goto IL_0076;
				}
			IL_007e:
				goto __obf_state_110_0;
			IL_0076:
				goto __obf_state_110_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MultiToggle? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref MultiToggle? value)
		{
			int num = 57;
			byte b = default;
			byte b2 = default;
			int num4 = default;
			int iD = default;
			int num2 = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			int portCount = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_07cd;
				case 50:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_038c;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(MultiToggle)), ((b2)), ((b)));
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num4 = (MemoryPackSerializer.release ? 9 : 9);
						num = 29;
					}
					else
					{
						num = 18;
					}
					break;
				case 21:
					value._ID = iD;
					goto IL_0811;
				case 27:
					value.current = num2;
					goto IL_0af9;
				case 3:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_076d;
				case 15:
					if ((1) <= b)
					{
						num = 58;
						break;
					}
					goto IL_0aed;
				case 12:
					value.nodeIndex = num3;
					return;
				case 28:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 39;
						break;
					}
					goto IL_038c;
				case 7:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					portCount = 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num3 = 0;
					goto IL_0b2a;
				case 55:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 64;
						break;
					}
					goto IL_038c;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 36;
						break;
					}
					goto IL_038c;
				case 62:
					if (9 <= b)
					{
						num = 37;
						break;
					}
					return;
				case 26:
					if (5 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0428;
				case 41:
					if (6 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0631;
				case 61:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 11;
						break;
					}
					goto IL_038c;
				case 25:
					if (value != null)
					{
						goto IL_0158;
					}
					goto IL_0497;
				case 46:
					value._portCount = portCount;
					goto IL_0a60;
				case 48:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 54;
						break;
					}
					goto IL_0274;
				case 29:
					b2 = (byte)num4;
					num = ((b == b2) ? 35 : 40);
					break;
				case 40:
					num = ((b > b2) ? 6 : 30);
					break;
				case 30:
					num = ((value != null) ? 59 : 7);
					break;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
						num = 16;
						break;
					}
					goto IL_038c;
				case 64:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					if (b != 7)
					{
						num = 44;
						break;
					}
					goto IL_038c;
				case 49:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 61;
						break;
					}
					goto IL_038c;
				case 4:
					if (8 <= b)
					{
						num = 67;
						break;
					}
					goto IL_0888;
				case 9:
					value._inputPortValues = inputPortValues;
					goto IL_0631;
				case 22:
					value._inputPortValues = inputPortValues;
					goto IL_03be;
				case 42:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0870;
				case 38:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0619;
				case 67:
					value.current = num2;
					goto IL_0888;
				case 45:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					portCount = value._portCount;
					num2 = value.current;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0158;
				case 53:
					if (9 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 5:
					value._grouptag = grouptag;
					goto IL_07c1;
				case 58:
					value._UID = uID;
					goto IL_0aed;
				case 54:
					value._tag = text;
					goto IL_0274;
				case 52:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out *(int*)((UIntPtr)(&portCount)), out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3)));
					goto IL_0497;
				case 23:
					if (4 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0864;
				case 18:
					value = null;
					return;
				case 60:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_03be;
				case 63:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_07c1;
				case 47:
					value._grouptag = grouptag;
					goto IL_076d;
				case 36:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					if (b != 7)
					{
						num = 13;
						break;
					}
					goto IL_038c;
				case 24:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_038c;
				case 17:
					value = new MultiToggle();
					num = (MemoryPackSerializer.release ? 15 : 42);
					break;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
						num = 20;
						break;
					}
					goto IL_038c;
				case 43:
					value._portCount = portCount;
					goto IL_094f;
				case 34:
					value._name = text2;
					goto IL_0619;
				case 66:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0811;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 9;
					goto IL_038c;
				case 19:
					value._ID = iD;
					goto IL_0428;
				case 32:
					value._name = text2;
					goto IL_07cd;
				case 31:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 50;
						break;
					}
					goto IL_038c;
				case 37:
					value.nodeIndex = num3;
					return;
				case 2:
					value._UID = uID;
					goto IL_0870;
				case 65:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_038c;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 9)
					{
					}
					goto IL_038c;
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 55;
						break;
					}
					goto IL_038c;
				case 10:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value._portCount = portCount;
					value.current = num2;
					value.nodeIndex = num3;
					return;
				case 0:
					if (7 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0a60;
				case 33:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_038c;
				case 51:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 33;
						break;
					}
					goto IL_038c;
				case 35:
					num = ((value != null) ? 45 : 52);
					break;
				case 14:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_094f;
				case 59:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					portCount = value._portCount;
					num2 = value.current;
					num3 = value.nodeIndex;
					goto IL_0b2a;
				case 1:
					if (8 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0af9;
				case 56:
					{
						value._tag = text;
						goto IL_0864;
					}
					IL_0274:
					num = 66;
					break;
					IL_0a60:
					num = 4;
					break;
					IL_0158:
					num = 10;
					break;
					IL_0497:
					num = 17;
					break;
					IL_07cd:
					num = 3;
					break;
					IL_076d:
					num = 48;
					break;
					IL_094f:
					num = 1;
					break;
					IL_0631:
					num = 0;
					break;
					IL_0428:
					num = 41;
					break;
					IL_0af9:
					num = 53;
					break;
					IL_0864:
					num = 26;
					break;
					IL_07c1:
					num = 23;
					break;
					IL_0811:
					num = 60;
					break;
					IL_0619:
					num = 63;
					break;
					IL_0870:
					num = 8;
					break;
					IL_03be:
					num = 14;
					break;
					IL_0b2a:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 51 : 65);
						break;
					}
					goto IL_038c;
					IL_0888:
					num = 62;
					break;
					IL_038c:
					num = 25;
					break;
					IL_0aed:
					num = 38;
					break;
				}
			}
		}
	}
}
