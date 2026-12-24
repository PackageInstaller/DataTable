namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Description("Perform a for loop", "")]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Iterators")]
	[ContextDefinedInputs(new Type[] { typeof(int) })]
	[ContextDefinedOutputs(new Type[] { typeof(int) })]
	[MemoryPackable(GenerateType.Object)]
	public class ForLoop : FlowControlNode, IMemoryPackable<ForLoop>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ForLoopFormatter : MemoryPackFormatter<ForLoop>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ForLoop value)
			{
				ForLoop.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ForLoop value)
			{
				ForLoop.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ForLoop?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public ForLoop <>4__this;

			public FlowOutput fCurrent;

			public FlowOutput fFinish;

			public FlowBreak <>9__3;

			internal int <RegisterPorts>b__0()
			{
				return <>4__this.current;
			}

			internal unsafe void <RegisterPorts>b__1(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 12;
					goto IL_000c;
				}
				goto IL_01a4;
				IL_01a4:
				num = 7;
				goto IL_000c;
				IL_000c:
				ref Flow reference = default;
				ForLoop forLoop8 = default;
				int num11 = default;
				int num10 = default;
				ForLoop forLoop4 = default;
				int num6 = default;
				ForLoop forLoop6 = default;
				int num8 = default;
				ForLoop forLoop2 = default;
				int num3 = default;
				FlowBreak flowBreak = default;
				int num12 = default;
				int num5 = default;
				while (true)
				{
					ref Flow reference2;
					FlowBreak flowBreak2;
					ForLoop forLoop7;
					int num9;
					ForLoop forLoop3;
					int num4;
					ForLoop forLoop5;
					int num7;
					ForLoop forLoop;
					int num2;
					switch (num)
					{
					case 4:
						reference2 = ref reference;
						flowBreak2 = (<>9__3 = () =>
						{
							int num13;
							if (TraceRt.On)
							{
								num13 = 0;
								goto IL_0008;
							}
							goto IL_0076;
							IL_0076:
							num13 = 1;
							goto IL_0008;
							IL_0008:
							ForLoop forLoop9 = default;
							int num14 = default;
							while (true)
							{
								ForLoop forLoop10;
								int num15;
								switch (num13)
								{
								case 2:
									forLoop10 = forLoop9;
									num15 = TraceRt.WI((num14), (ExprUtility.Multiply((-1176903467), (-571598150))));
									goto IL_0094;
								case 1:
									forLoop10 = <>4__this;
									num15 = 1;
									if (TraceRt.On)
									{
										num14 = num15;
										forLoop9 = forLoop10;
										num13 = 2;
										continue;
									}
									goto IL_0094;
								case 3:
									{
										forLoop9.broken = (byte)num14 != 0;
										return;
									}
									IL_0094:
									num14 = num15;
									forLoop9 = forLoop10;
									num13 = 3;
									continue;
								}
								break;
							}
							TraceRt.E0((136700824));
							goto IL_0076;
						});
						goto IL_03fb;
					case 14:
						forLoop7 = forLoop8;
						num9 = TraceRt.WI((num11), (1876442622 ^ 0x6D00938B));
						goto IL_041b;
					case 1:
						if (num10 >= ((ValueInput<int>)(<>4__this.last)).value)
						{
							goto IL_0198;
						}
						num = 16;
						continue;
					case 3:
						forLoop3 = forLoop4;
						num4 = TraceRt.WI((num6), (43601279));
						goto IL_043b;
					case 9:
						forLoop5 = forLoop6;
						num7 = TraceRt.WI((num8), (451107321));
						goto IL_03bb;
					case 18:
						forLoop2.broken = (byte)num3 != 0;
						reference2 = ref f;
						flowBreak2 = <>9__3;
						if (flowBreak2 == null)
						{
							flowBreak = flowBreak2;
							reference = ref reference2;
							num = 4;
							continue;
						}
						goto IL_03fb;
					case 20:
						if (!<>4__this.broken)
						{
							num = 19;
							continue;
						}
						goto IL_0198;
					case 7:
						forLoop5 = <>4__this;
						num7 = 0;
						if (TraceRt.On)
						{
							num8 = num7;
							forLoop6 = forLoop5;
							num = 9;
							continue;
						}
						goto IL_03bb;
					case 16:
						if (!<>4__this.broken)
						{
							num = 17;
							continue;
						}
						goto IL_0198;
					case 11:
						forLoop8.current = num11;
						((FlowOutput)(fCurrent)).Call((f));
						num10 = ExprUtility.Add((num10), (num12));
						goto IL_00a3;
					case 2:
						forLoop4.current = num6;
						((FlowOutput)(fCurrent)).Call((f));
						num5 -= num12;
						goto IL_031c;
					case 13:
						if (num5 >= ((ValueInput<int>)(<>4__this.first)).value)
						{
							num = 20;
							continue;
						}
						goto IL_0198;
					case 5:
						num5 = ((ValueInput<int>)(<>4__this.last)).value - (1);
						goto IL_031c;
					case 15:
					{
						((Flow*)((nint)Unsafe.AsPointer(ref reference)))->BeginBreakBlock((FlowBreak)(flowBreak));
						FP fP = TSMath.Max((TSMath.Abs(((FP)(((ValueInput<int>)(<>4__this.step)).value)))), ((FP)(ExprUtility.Xor((-2097817526), (-2097817525)))));
						num12 = ((FP*)((nint)(&fP)))->AsInt();
						num = ((!<>4__this.reverse) ? 8 : 5);
						continue;
					}
					case 10:
						forLoop6.current = num8;
						forLoop = <>4__this;
						num2 = 0;
						if (TraceRt.On)
						{
							num3 = num2;
							forLoop2 = forLoop;
							num = 6;
							continue;
						}
						goto IL_03db;
					case 8:
						num10 = ((ValueInput<int>)(<>4__this.first)).value;
						goto IL_00a3;
					case 17:
						forLoop7 = <>4__this;
						num9 = num10;
						if (TraceRt.On)
						{
							num11 = num9;
							forLoop8 = forLoop7;
							num = 14;
							continue;
						}
						goto IL_041b;
					case 19:
						forLoop3 = <>4__this;
						num4 = num5;
						if (TraceRt.On)
						{
							num6 = num4;
							forLoop4 = forLoop3;
							num = 3;
							continue;
						}
						goto IL_043b;
					case 6:
						forLoop = forLoop2;
						num2 = TraceRt.WI((num3), (86463232));
						goto IL_03db;
					case 0:
						{
							((Flow*)((nint)(&f)))->EndBreakBlock();
							((FlowOutput)(fFinish)).Call((f));
							return;
						}
						IL_03bb:
						num8 = num7;
						forLoop6 = forLoop5;
						num = 10;
						continue;
						IL_03db:
						num3 = num2;
						forLoop2 = forLoop;
						num = 18;
						continue;
						IL_043b:
						num6 = num4;
						forLoop4 = forLoop3;
						num = 2;
						continue;
						IL_0198:
						num = 0;
						continue;
						IL_031c:
						num = 13;
						continue;
						IL_00a3:
						num = 1;
						continue;
						IL_03fb:
						flowBreak = flowBreak2;
						reference = ref reference2;
						num = 15;
						continue;
						IL_041b:
						num11 = num9;
						forLoop8 = forLoop7;
						num = 11;
						continue;
					}
					break;
				}
				TraceRt.E0((413751335));
				goto IL_01a4;
			}

			internal void <RegisterPorts>b__3()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0076;
				IL_0076:
				num = 1;
				goto IL_0008;
				IL_0008:
				ForLoop forLoop = default;
				int num2 = default;
				while (true)
				{
					ForLoop forLoop2;
					int num3;
					switch (num)
					{
					case 2:
						forLoop2 = forLoop;
						num3 = TraceRt.WI((num2), (ExprUtility.Multiply((-1176903467), (-571598150))));
						goto IL_0094;
					case 1:
						forLoop2 = <>4__this;
						num3 = 1;
						if (TraceRt.On)
						{
							num2 = num3;
							forLoop = forLoop2;
							num = 2;
							continue;
						}
						goto IL_0094;
					case 3:
						{
							forLoop.broken = (byte)num2 != 0;
							return;
						}
						IL_0094:
						num2 = num3;
						forLoop = forLoop2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((136700824));
				goto IL_0076;
			}

			internal void <RegisterPorts>b__2(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0031;
				IL_0031:
				num = 2;
				goto IL_0008;
				IL_0008:
				ForLoop forLoop = default;
				int num2 = default;
				while (true)
				{
					ForLoop forLoop2;
					int num3;
					switch (num)
					{
					case 1:
						forLoop2 = forLoop;
						num3 = TraceRt.WI((num2), (85867459));
						goto IL_0088;
					case 2:
						forLoop2 = <>4__this;
						num3 = 1;
						if (TraceRt.On)
						{
							num2 = num3;
							forLoop = forLoop2;
							num = 1;
							continue;
						}
						goto IL_0088;
					case 3:
						{
							forLoop.broken = (byte)num2 != 0;
							return;
						}
						IL_0088:
						num2 = num3;
						forLoop = forLoop2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((282256206));
				goto IL_0031;
			}
		}

		[fsSerializeAs("reverse")]
		[MemoryPackOrder(0)]
		public bool reverse;

		private int current;

		private bool broken;

		private ValueInput<int> first;

		private ValueInput<int> last;

		private ValueInput<int> step;

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0036;
			IL_0036:
			num = 0;
			goto IL_000b;
			IL_000b:
			ForLoop forLoop = default;
			ValueInput<int> valueInput = default;
			ForLoop forLoop4 = default;
			ValueInput<int> valueInput4 = default;
			ForLoop forLoop3 = default;
			ValueInput<int> valueInput3 = default;
			<>c__DisplayClass6_0 obj = default;
			while (true)
			{
				ForLoop forLoop6;
				ValueInput<int> valueInput6;
				ForLoop forLoop5;
				ValueInput<int> valueInput5;
				ForLoop forLoop2;
				ValueInput<int> valueInput2;
				switch (num)
				{
				case 3:
					forLoop6 = forLoop;
					valueInput6 = valueInput;
					TraceRt.WO((valueInput6), (483865059));
					goto IL_018c;
				case 7:
					forLoop5 = forLoop4;
					valueInput5 = valueInput4;
					TraceRt.WO((valueInput5), (377509541));
					goto IL_0152;
				case 5:
					forLoop3.last = valueInput3;
					forLoop6 = this;
					valueInput6 = ((ValueInput<int>)(((FlowNode)(this)).AddValueInput<int>((string)("Step"), (string)("")))).SetDefaultAndSerializedValue((1));
					if (TraceRt.On)
					{
						valueInput = valueInput6;
						forLoop = forLoop6;
						num = 3;
						continue;
					}
					goto IL_018c;
				case 0:
					obj = new <>c__DisplayClass6_0();
					obj.<>4__this = this;
					forLoop5 = this;
					valueInput5 = ((FlowNode)(this)).AddValueInput<int>((string)("First"), (string)(""));
					if (TraceRt.On)
					{
						valueInput4 = valueInput5;
						forLoop4 = forLoop5;
						num = 7;
						continue;
					}
					goto IL_0152;
				case 4:
					forLoop4.first = valueInput4;
					forLoop2 = this;
					valueInput2 = ((FlowNode)(this)).AddValueInput<int>((string)("Last"), (string)("Loops"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						forLoop3 = forLoop2;
						num = 2;
						continue;
					}
					goto IL_016e;
				case 2:
					forLoop2 = forLoop3;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (450508166));
					goto IL_016e;
				case 6:
					{
						forLoop.step = valueInput;
						((FlowNode)(this)).AddValueOutput((string)("Index"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__0)), (string)(""));
						obj.fCurrent = ((FlowNode)(this)).AddFlowOutput((string)("Do"), (string)(""));
						obj.fFinish = ((FlowNode)(this)).AddFlowOutput((string)("Done"), (string)(""));
						((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
						((FlowNode)(this)).AddFlowInput((string)("Break"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__2)), (string)(""));
						return;
					}
					IL_0152:
					valueInput4 = valueInput5;
					forLoop4 = forLoop5;
					num = 4;
					continue;
					IL_016e:
					valueInput3 = valueInput2;
					forLoop3 = forLoop2;
					num = 5;
					continue;
					IL_018c:
					valueInput = valueInput6;
					forLoop = forLoop6;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((353600436));
			goto IL_0036;
		}

		static ForLoop()
		{
			ForLoop.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_92_default;
			__obf_state_92_1:
				if (!MemoryPackFormatterProvider.IsRegistered<ForLoop[]>())
				{
					goto __obf_state_92_2;
				}
				goto IL_006b;
			__obf_state_92_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ForLoop>)(new ForLoopFormatter()));
				goto IL_009d;
			__obf_state_92_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ForLoop>())
				{
					goto __obf_state_92_5;
				}
				goto IL_009d;
			__obf_state_92_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ForLoop[]>)(new ArrayFormatter<ForLoop>()));
				goto IL_006b;
			__obf_state_92_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_92_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_92_0;
					}
					return;
				}
			IL_006b:
				goto __obf_state_92_3;
			IL_009d:
				goto __obf_state_92_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ForLoop? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.reverse, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ForLoop? value)
		{
			int num = 12;
			int num3 = default;
			bool flag = default;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int iD = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 23:
					value.nodeIndex = num3;
					return;
				case 27:
					value.reverse = flag;
					goto IL_087c;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_0407;
				case 37:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.reverse;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_010b;
				case 24:
					value._grouptag = grouptag;
					goto IL_06fa;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
					}
					goto IL_0407;
				case 10:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_09ec;
				case 35:
					value._ID = iD;
					goto IL_03a8;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_0968;
				case 36:
					num = ((value == null) ? 17 : 55);
					break;
				case 18:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					goto IL_06fa;
				case 1:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_014b;
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_0407;
				case 48:
					value.nodeIndex = num3;
					return;
				case 34:
					value._grouptag = grouptag;
					goto IL_09ec;
				case 25:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_022f;
				case 8:
					if (value != null)
					{
						goto IL_010b;
					}
					goto IL_02f2;
				case 3:
					num = ((value == null) ? 47 : 37);
					break;
				case 58:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 49;
						break;
					}
					goto IL_092c;
				case 49:
					value._UID = uID;
					goto IL_092c;
				case 59:
					value._name = text2;
					goto IL_035f;
				case 54:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 7)
					{
						num = 15;
						break;
					}
					goto IL_0407;
				case 50:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 28;
						break;
					}
					goto IL_0407;
				case 45:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 44;
						break;
					}
					goto IL_0407;
				case 21:
					value._name = text2;
					goto IL_022f;
				case 40:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 50;
						break;
					}
					goto IL_0407;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_0407;
				case 53:
					if (7 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0477;
				case 55:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.reverse;
					num3 = value.nodeIndex;
					goto IL_09f8;
				case 9:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0694;
				case 26:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.reverse = flag;
					value.nodeIndex = num3;
					return;
				case 52:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_0407;
				case 13:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 52;
						break;
					}
					goto IL_0407;
				case 33:
					if (8 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 17:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num3 = 0;
					goto IL_09f8;
				case 60:
					value.reverse = flag;
					goto IL_0477;
				case 51:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 30;
						break;
					}
					goto IL_0407;
				case 7:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 45;
						break;
					}
					goto IL_0407;
				case 31:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 46;
						break;
					}
					goto IL_0a49;
				case 2:
					value._UID = uID;
					goto IL_0706;
				case 14:
					value._inputPortValues = inputPortValues;
					goto IL_0694;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 7)
					{
						num = 56;
						break;
					}
					goto IL_0407;
				case 56:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 8;
					goto IL_0407;
				case 11:
					num = ((b > b2) ? 22 : 36);
					break;
				case 4:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0706;
				case 38:
					value = null;
					return;
				case 42:
					value._tag = text;
					goto IL_09c8;
				case 61:
					if (4 <= b)
					{
						num = 42;
						break;
					}
					goto IL_09c8;
				case 47:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num3)));
					goto IL_02f2;
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 29;
						break;
					}
					goto IL_0407;
				case 43:
					value = new ForLoop();
					num = (MemoryPackSerializer.release ? 4 : 58);
					break;
				case 0:
					if (2 <= b)
					{
						num = 59;
						break;
					}
					goto IL_035f;
				case 57:
					if (7 <= b)
					{
						num = 27;
						break;
					}
					goto IL_087c;
				case 6:
					value._ID = iD;
					goto IL_014b;
				case 46:
					value._tag = text;
					goto IL_0a49;
				case 5:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0968;
				case 20:
					if (8 <= b)
					{
						num = 48;
						break;
					}
					return;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 38;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 19;
					break;
				case 44:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 51;
						break;
					}
					goto IL_0407;
				case 22:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ForLoop)), ((b2)), ((b)));
					return;
				case 19:
					b2 = (byte)num2;
					num = ((b == b2) ? 3 : 11);
					break;
				case 41:
					{
						if (5 <= b)
						{
							num = 35;
							break;
						}
						goto IL_03a8;
					}
					IL_087c:
					num = 20;
					break;
					IL_09ec:
					num = 31;
					break;
					IL_035f:
					num = 18;
					break;
					IL_092c:
					num = 25;
					break;
					IL_06fa:
					num = 61;
					break;
					IL_02f2:
					num = 43;
					break;
					IL_09c8:
					num = 1;
					break;
					IL_022f:
					num = 10;
					break;
					IL_0706:
					num = 0;
					break;
					IL_010b:
					num = 26;
					break;
					IL_0a49:
					num = 41;
					break;
					IL_014b:
					num = 9;
					break;
					IL_0694:
					num = 53;
					break;
					IL_09f8:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 7 : 13);
						break;
					}
					goto IL_0407;
					IL_0407:
					num = 8;
					break;
					IL_0968:
					num = 57;
					break;
					IL_0477:
					num = 33;
					break;
					IL_03a8:
					num = 5;
					break;
				}
			}
		}
	}
}
