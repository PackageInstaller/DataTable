namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Togglers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Flip Flops between the 2 outputs each time In is called", "")]
	[ContextDefinedOutputs(new Type[] { typeof(bool) })]
	[MemoryPackable(GenerateType.Object)]
	public class FlipFlop : FlowControlNode, IMemoryPackable<FlipFlop>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FlipFlopFormatter : MemoryPackFormatter<FlipFlop>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FlipFlop value)
			{
				FlipFlop.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FlipFlop value)
			{
				FlipFlop.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FlipFlop?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("isFlip")]
		[MemoryPackOrder(0)]
		public bool isFlip = (byte)(1) != 0;

		[NonSerialized]
		private bool _runtimeIsFlip;

		public override string name
		{
			get
			{
				int num = 3;
				object obj5 = default;
				object obj7 = default;
				object obj = default;
				object obj2 = default;
				object obj3 = default;
				while (true)
				{
					object obj4;
					object obj6;
					string text;
					switch (num)
					{
					case 1:
						obj4 = obj5;
						obj6 = obj7;
						text = "[FLIP]";
						goto IL_006b;
					case 2:
						obj4 = obj5;
						obj6 = obj7;
						text = "[FLOP]";
						goto IL_006b;
					case 0:
						{
							return ZString.Concat((string)(obj), (string)(obj2), (string)(obj3));
						}
						IL_006b:
						obj3 = text;
						obj2 = obj6;
						obj = obj4;
						num = 0;
						continue;
					}
					string text2 = ((Node)(this)).name;
					if (!((FlipFlop)(this)).LiveIsFlip)
					{
						obj7 = " ";
						obj5 = text2;
						num = 2;
					}
					else
					{
						obj7 = " ";
						obj5 = text2;
						num = 1;
					}
				}
			}
		}

		private bool LiveIsFlip
		{
			get
			{
								goto __obf_state_107_default;
				__obf_state_107_1:
					if (!((Graph)(((Node)(this)).graph)).isRunning)
					{
						goto IL_0047;
					}
					goto __obf_state_107_2;
				__obf_state_107_0:
					return isFlip;
				__obf_state_107_default:
					if (((Node)(this)).graph != null)
					{
						goto __obf_state_107_1;
					}
					goto IL_0047;
				__obf_state_107_2:
					{
						return _runtimeIsFlip;
					}
				IL_0047:
					goto __obf_state_107_0;


			}
		}

		public override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0062;
			IL_0062:
			num = 2;
			goto IL_0008;
			IL_0008:
			FlipFlop flipFlop = default;
			int num2 = default;
			while (true)
			{
				FlipFlop flipFlop2;
				int num3;
				switch (num)
				{
				case 0:
					flipFlop2 = flipFlop;
					num3 = TraceRt.WI((num2), (477643658));
					goto IL_0090;
				case 2:
					flipFlop2 = this;
					num3 = (isFlip ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num3;
						flipFlop = flipFlop2;
						num = 0;
						continue;
					}
					goto IL_0090;
				case 1:
					{
						flipFlop._runtimeIsFlip = (byte)num2 != 0;
						return;
					}
					IL_0090:
					num2 = num3;
					flipFlop = flipFlop2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-898309683), (1724264578))));
			goto IL_0062;
		}

		protected unsafe override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				FlowOutput fFlip = ((FlowNode)(this)).AddFlowOutput((string)("Flip"), (string)(""));
				FlowOutput fFlop = ((FlowNode)(this)).AddFlowOutput((string)("Flop"), (string)(""));
				((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 6;
						goto IL_0008;
					}
					goto IL_0086;
					IL_0086:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					FlowOutput flowOutput = default;
					FlowOutput flowOutput3 = default;
					IFlowReviewAgent flowReviewAgent = default;
					int num3 = default;
					FlipFlop flipFlop = default;
					while (true)
					{
						FlowOutput flowOutput2;
						FlipFlop flipFlop2;
						int num4;
						switch (num2)
						{
						case 0:
							if (!_runtimeIsFlip)
							{
								num2 = 7;
								continue;
							}
							flowOutput2 = fFlip;
							goto IL_012d;
						case 3:
							flowOutput = flowOutput3;
							if (FlowReviewBranchSelector.TryGet((IUniAgent)(((Node)(this)).graphAgent), out *(IFlowReviewAgent*)((UIntPtr)(&flowReviewAgent))))
							{
								num2 = 5;
								continue;
							}
							goto IL_004c;
						case 7:
							flowOutput2 = fFlop;
							goto IL_012d;
						case 2:
							((Flow*)((nint)(&f)))->Call((FlowOutput)(flowOutput));
							flipFlop2 = this;
							num4 = (((_runtimeIsFlip ? 1 : 0) == 0) ? 1 : 0);
							if (TraceRt.On)
							{
								num3 = num4;
								flipFlop = flipFlop2;
								num2 = 1;
								continue;
							}
							goto IL_0148;
						case 5:
							flowOutput = FlowReviewBranchSelector.Resolve((IFlowReviewAgent)(flowReviewAgent), (FlowOutput)(flowOutput), (FlowOutput)(fFlip), (FlowOutput)(fFlop));
							goto IL_004c;
						case 1:
							flipFlop2 = flipFlop;
							num4 = TraceRt.WI((num3), (47589451));
							goto IL_0148;
						case 4:
							{
								flipFlop._runtimeIsFlip = (byte)num3 != 0;
								return;
							}
							IL_0148:
							num3 = num4;
							flipFlop = flipFlop2;
							num2 = 4;
							continue;
							IL_012d:
							flowOutput3 = flowOutput2;
							num2 = 3;
							continue;
							IL_004c:
							num2 = 2;
							continue;
						}
						break;
					}
					TraceRt.E0((293149811));
					goto IL_0086;
				})), (string)(""));
				((FlowNode)(this)).AddFlowInput((string)("Reset"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_0008;
					}
					goto IL_0020;
					IL_0020:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					int num3 = default;
					FlipFlop flipFlop = default;
					while (true)
					{
						FlipFlop flipFlop2;
						int num4;
						switch (num2)
						{
						case 1:
							flipFlop2 = this;
							num4 = 0;
							if (TraceRt.On)
							{
								num3 = num4;
								flipFlop = flipFlop2;
								num2 = 2;
								continue;
							}
							goto IL_0091;
						case 2:
							flipFlop2 = flipFlop;
							num4 = TraceRt.WI((num3), (110716657));
							goto IL_0091;
						case 3:
							{
								flipFlop._runtimeIsFlip = (byte)num3 != 0;
								return;
							}
							IL_0091:
							num3 = num4;
							flipFlop = flipFlop2;
							num2 = 3;
							continue;
						}
						break;
					}
					TraceRt.E0((1016964196 ^ 0x3147BDEF));
					goto IL_0020;
				})), (string)(""));
				((FlowNode)(this)).AddValueOutput((string)("Is Flip"), (ValueHandler<bool>)((ValueHandler<bool>)(() => _runtimeIsFlip)), (string)(""));
				return;
			}
			}
			TraceRt.E0((290673287));
			goto IL_0029;
		}

		static FlipFlop()
		{
			FlipFlop.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_108_default;
			__obf_state_108_4:
				if (!MemoryPackFormatterProvider.IsRegistered<FlipFlop[]>())
				{
					goto __obf_state_108_2;
				}
				goto IL_0092;
			__obf_state_108_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FlipFlop>())
				{
					goto __obf_state_108_3;
				}
				goto IL_0034;
			__obf_state_108_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_108_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FlipFlop>)(new FlipFlopFormatter()));
				goto IL_0034;
			__obf_state_108_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_108_1;
				}
				return;
			__obf_state_108_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FlipFlop[]>)(new ArrayFormatter<FlipFlop>()));
					goto IL_0092;
				}
			IL_0092:
				goto __obf_state_108_5;
			IL_0034:
				goto __obf_state_108_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FlipFlop? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.isFlip, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FlipFlop? value)
		{
			int num = 50;
			int iD = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			bool flag = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_0a10;
				case 40:
					if (4 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0a39;
				case 22:
					num = ((value == null) ? 49 : 41);
					break;
				case 32:
					value = null;
					return;
				case 49:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0391;
				case 27:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.isFlip;
					num2 = value.nodeIndex;
					goto IL_05d0;
				case 59:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_015b;
				case 46:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 1;
						break;
					}
					goto IL_0a10;
				case 53:
					value._ID = iD;
					goto IL_09bb;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 24;
						break;
					}
					goto IL_0a10;
				case 31:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 17;
						break;
					}
					goto IL_0a10;
				case 12:
					num = ((value == null) ? 11 : 27);
					break;
				case 47:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FlipFlop)), ((b2)), ((b)));
					return;
				case 56:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0683;
				case 6:
					value = new FlipFlop();
					num = ((!MemoryPackSerializer.release) ? 7 : 59);
					break;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 32;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 26;
					break;
				case 36:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_0a10;
				case 55:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 7)
					{
						num = 52;
						break;
					}
					goto IL_0a10;
				case 18:
					value._name = text2;
					goto IL_0683;
				case 7:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_0270;
				case 0:
					value._grouptag = grouptag;
					goto IL_07bd;
				case 14:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.isFlip = flag;
					value.nodeIndex = num2;
					return;
				case 26:
					b2 = (byte)num3;
					num = ((b == b2) ? 22 : 8);
					break;
				case 20:
					value.nodeIndex = num2;
					return;
				case 48:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_0a10;
				case 2:
					if (5 <= b)
					{
						num = 53;
						break;
					}
					goto IL_09bb;
				case 60:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_0a10;
				case 58:
					if (7 <= b)
					{
						num = 61;
						break;
					}
					goto IL_08e9;
				case 23:
					if (8 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 44:
					value._UID = uID;
					goto IL_015b;
				case 19:
					value._inputPortValues = inputPortValues;
					goto IL_068f;
				case 45:
					value._ID = iD;
					goto IL_03d9;
				case 57:
					value._inputPortValues = inputPortValues;
					goto IL_0355;
				case 21:
					value._UID = uID;
					goto IL_0270;
				case 35:
					if (value == null)
					{
						goto IL_0391;
					}
					goto IL_0415;
				case 30:
					if (2 <= b)
					{
						num = 51;
						break;
					}
					goto IL_018d;
				case 5:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_0a10;
				case 9:
					if (8 <= b)
					{
						num = 29;
						break;
					}
					return;
				case 61:
					value.isFlip = flag;
					goto IL_08e9;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 7)
					{
						num = 48;
						break;
					}
					goto IL_0a10;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_0a10;
				case 13:
					value._tag = text;
					goto IL_0a39;
				case 15:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 42;
						break;
					}
					goto IL_0361;
				case 33:
					if (6 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0355;
				case 11:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					flag = (byte)(0) != 0;
					num2 = 0;
					goto IL_05d0;
				case 42:
					value._tag = text;
					goto IL_0361;
				case 54:
					value.isFlip = flag;
					goto IL_0624;
				case 28:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_07bd;
				case 41:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.isFlip;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0415;
				case 17:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_0a10;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_0a10;
				case 4:
					if (3 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0294;
				case 8:
					num = ((b <= b2) ? 12 : 47);
					break;
				case 51:
					value._name = text2;
					goto IL_018d;
				case 34:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 60;
						break;
					}
					goto IL_0a10;
				case 37:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 10;
						break;
					}
					goto IL_0a10;
				case 3:
					if (7 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0624;
				case 29:
					value.nodeIndex = num2;
					return;
				case 52:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_0a10;
				case 38:
					if (6 <= b)
					{
						num = 19;
						break;
					}
					goto IL_068f;
				case 39:
					value._grouptag = grouptag;
					goto IL_0294;
				case 43:
					{
						if (5 <= b)
						{
							num = 45;
							break;
						}
						goto IL_03d9;
					}
					IL_09bb:
					num = 33;
					break;
					IL_015b:
					num = 30;
					break;
					IL_0294:
					num = 15;
					break;
					IL_0a39:
					num = 2;
					break;
					IL_0624:
					num = 23;
					break;
					IL_05d0:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 31 : 5);
						break;
					}
					goto IL_0a10;
					IL_0361:
					num = 43;
					break;
					IL_0683:
					num = 4;
					break;
					IL_018d:
					num = 28;
					break;
					IL_0415:
					num = 14;
					break;
					IL_0355:
					num = 58;
					break;
					IL_03d9:
					num = 38;
					break;
					IL_068f:
					num = 3;
					break;
					IL_0a10:
					num = 35;
					break;
					IL_08e9:
					num = 9;
					break;
					IL_0391:
					num = 6;
					break;
					IL_07bd:
					num = 40;
					break;
					IL_0270:
					num = 56;
					break;
				}
			}
		}
	}
}
