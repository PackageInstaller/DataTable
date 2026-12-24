namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("Switch Integer", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Branch the Flow based on an integer value. The Default output is called when the Index value is out of range.", "")]
	[ContextDefinedInputs(new Type[] { typeof(int) })]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchInt : FlowControlNode, IMemoryPackable<SwitchInt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchIntFormatter : MemoryPackFormatter<SwitchInt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchInt value)
			{
				SwitchInt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchInt value)
			{
				SwitchInt.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SwitchInt?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public ValueInput<int> selector;

			public FlowOutput[] cases;

			public FlowOutput defaultCase;

			public SwitchInt <>4__this;

			internal unsafe void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 5;
					goto IL_000b;
				}
				goto IL_006f;
				IL_006f:
				num = 0;
				goto IL_000b;
				IL_000b:
				FlowOutput flowOutput = default;
				FlowOutput flowOutput2 = default;
				IFlowReviewAgent flowReviewAgent = default;
				int num2 = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 2:
						flowOutput = flowOutput2;
						if (FlowReviewBranchSelector.TryGet((IUniAgent)(((Node)(<>4__this)).graphAgent), out *(IFlowReviewAgent*)((UIntPtr)(&flowReviewAgent))))
						{
							num = 7;
							continue;
						}
						goto IL_00f2;
					case 0:
						num2 = ((ValueInput<int>)(selector)).value;
						if (num2 >= 0)
						{
							num = 1;
							continue;
						}
						goto IL_0036;
					case 4:
						obj = cases[num2];
						goto IL_012e;
					case 1:
						if (num2 >= cases.Length)
						{
							goto IL_0036;
						}
						num = 4;
						continue;
					case 6:
						obj = defaultCase;
						goto IL_012e;
					case 7:
						flowOutput = FlowReviewBranchSelector.Resolve((IFlowReviewAgent)(flowReviewAgent), (FlowOutput)(flowOutput), (cases), (FlowOutput)(defaultCase));
						goto IL_00f2;
					case 3:
						{
							((Flow*)((nint)(&f)))->Call((FlowOutput)(flowOutput));
							return;
						}
						IL_012e:
						flowOutput2 = (FlowOutput)obj;
						num = 2;
						continue;
						IL_00f2:
						num = 3;
						continue;
						IL_0036:
						num = 6;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Add((99650193), (270333837))));
				goto IL_006f;
			}
		}

		[fsSerializeAs("_portCount")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		[ExposeField]
		[GatherPortsCallback]
		[DelayedField]
		private int _portCount = 4;

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0027;
			IL_0027:
			num = 2;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass1_0 obj = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					obj.cases[num2] = ((FlowNode)(this)).AddFlowOutput((string)(num2.ToString()), (string)(""));
					num2 += 1;
					goto IL_00f1;
				case 1:
					num = ((num2 < obj.cases.Length) ? 4 : 0);
					continue;
				case 2:
					obj = new <>c__DisplayClass1_0();
					obj.<>4__this = this;
					obj.selector = ((FlowNode)(this)).AddValueInput<int>((string)("Value"), (string)("Index"));
					obj.cases = new FlowOutput[_portCount];
					num2 = 0;
					goto IL_00f1;
				case 0:
					{
						obj.defaultCase = ((FlowNode)(this)).AddFlowOutput((string)("Default"), (string)(""));
						((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_00f1:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((0x74BBD57F ^ 2022084131));
			goto IL_0027;
		}

		static SwitchInt()
		{
			SwitchInt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_103_default;
			__obf_state_103_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchInt[]>)(new ArrayFormatter<SwitchInt>()));
				goto IL_005b;
			__obf_state_103_3:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchInt[]>())
				{
					goto __obf_state_103_1;
				}
				goto IL_005b;
			__obf_state_103_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_103_4;
				}
				return;
			__obf_state_103_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_103_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchInt>())
				{
					goto __obf_state_103_5;
				}
				goto IL_006b;
			__obf_state_103_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchInt>)(new SwitchIntFormatter()));
					goto IL_006b;
				}
			IL_005b:
				goto __obf_state_103_0;
			IL_006b:
				goto __obf_state_103_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchInt? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchInt? value)
		{
			int num = 29;
			byte b = default;
			int portCount = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 48:
					value = new SwitchInt();
					num = ((!MemoryPackSerializer.release) ? 3 : 5);
					break;
				case 52:
					if (7 <= b)
					{
						num = 27;
						break;
					}
					goto IL_06b4;
				case 54:
					if (5 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0a31;
				case 4:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					if (b != 7)
					{
						num = 11;
						break;
					}
					goto IL_05ed;
				case 3:
					if ((1) <= b)
					{
						num = 50;
						break;
					}
					goto IL_01dd;
				case 7:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_080e;
				case 28:
					if (4 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0794;
				case 12:
					value._inputPortValues = inputPortValues;
					goto IL_02cc;
				case 60:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_05ed;
				case 30:
					if (3 <= b)
					{
						num = 53;
						break;
					}
					goto IL_02d8;
				case 59:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value._portCount = portCount;
					value.nodeIndex = num3;
					return;
				case 61:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 6;
						break;
					}
					goto IL_05ed;
				case 23:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					portCount = value._portCount;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_02b4;
				case 16:
					num = ((value == null) ? 39 : 34);
					break;
				case 26:
					num = ((value == null) ? 43 : 23);
					break;
				case 56:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0a3d;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
					}
					goto IL_05ed;
				case 40:
					value._inputPortValues = inputPortValues;
					goto IL_06a8;
				case 0:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 57;
						break;
					}
					goto IL_05ed;
				case 42:
					value._tag = text2;
					goto IL_0794;
				case 58:
					value._tag = text2;
					goto IL_07a0;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 8;
					goto IL_05ed;
				case 35:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_06a8;
				case 38:
					value.nodeIndex = num3;
					return;
				case 20:
					if (8 <= b)
					{
						num = 38;
						break;
					}
					return;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 1;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 10;
					break;
				case 57:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_05ed;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_05ed;
				case 53:
					value._grouptag = grouptag;
					goto IL_02d8;
				case 5:
					if ((1) <= b)
					{
						num = 41;
						break;
					}
					goto IL_081a;
				case 49:
					if (6 <= b)
					{
						num = 12;
						break;
					}
					goto IL_02cc;
				case 15:
					value.nodeIndex = num3;
					return;
				case 2:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 60;
						break;
					}
					goto IL_05ed;
				case 19:
					value._ID = iD;
					goto IL_0a31;
				case 46:
					value._grouptag = grouptag;
					goto IL_080e;
				case 13:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					goto IL_041e;
				case 18:
					num = ((b <= b2) ? 16 : 24);
					break;
				case 34:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					portCount = value._portCount;
					num3 = value.nodeIndex;
					goto IL_010b;
				case 45:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_05ed;
				case 17:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 61;
						break;
					}
					goto IL_05ed;
				case 39:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					portCount = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_010b;
				case 41:
					value._UID = uID;
					goto IL_081a;
				case 32:
					value._portCount = portCount;
					goto IL_041e;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_05ed;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					if (b != 7)
					{
						num = 22;
						break;
					}
					goto IL_05ed;
				case 9:
					if (4 <= b)
					{
						num = 58;
						break;
					}
					goto IL_07a0;
				case 31:
					value._ID = iD;
					goto IL_01e9;
				case 55:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_05ed;
				case 43:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&portCount)), out *(int*)((UIntPtr)(&num3)));
					goto IL_0453;
				case 47:
					if (8 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 21:
					value._name = text;
					goto IL_0a3d;
				case 8:
					if (value != null)
					{
						goto IL_02b4;
					}
					goto IL_0453;
				case 10:
					b2 = (byte)num2;
					num = ((b == b2) ? 26 : 18);
					break;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SwitchInt)), ((b2)), ((b)));
					return;
				case 27:
					value._portCount = portCount;
					goto IL_06b4;
				case 51:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_05ed;
				case 33:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 51;
						break;
					}
					goto IL_05ed;
				case 1:
					value = null;
					return;
				case 37:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_02ff;
				case 36:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_01e9;
				case 50:
					value._UID = uID;
					goto IL_01dd;
				case 25:
					{
						value._name = text;
						goto IL_02ff;
					}
					IL_02ff:
					num = 30;
					break;
					IL_0a31:
					num = 35;
					break;
					IL_06a8:
					num = 13;
					break;
					IL_0453:
					num = 48;
					break;
					IL_080e:
					num = 9;
					break;
					IL_01e9:
					num = 49;
					break;
					IL_0a3d:
					num = 7;
					break;
					IL_010b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 55 : 45);
						break;
					}
					goto IL_05ed;
					IL_01dd:
					num = 37;
					break;
					IL_02b4:
					num = 59;
					break;
					IL_041e:
					num = 47;
					break;
					IL_05ed:
					num = 8;
					break;
					IL_081a:
					num = 56;
					break;
					IL_02d8:
					num = 28;
					break;
					IL_06b4:
					num = 20;
					break;
					IL_02cc:
					num = 52;
					break;
					IL_0794:
					num = 36;
					break;
					IL_07a0:
					num = 54;
					break;
				}
			}
		}
	}
}
