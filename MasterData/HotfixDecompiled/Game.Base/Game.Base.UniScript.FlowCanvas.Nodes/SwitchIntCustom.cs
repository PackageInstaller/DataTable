namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("Switch Integer Custom", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Branch the Flow based on an integer value. The Default output is called when the Index value is out of range.", "")]
	[ContextDefinedInputs(new Type[] { typeof(int) })]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchIntCustom : FlowControlNode, IMemoryPackable<SwitchIntCustom>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchIntCustomFormatter : MemoryPackFormatter<SwitchIntCustom>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchIntCustom value)
			{
				SwitchIntCustom.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchIntCustom value)
			{
				SwitchIntCustom.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SwitchIntCustom?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public ValueInput<int> selector;

			public SwitchIntCustom <>4__this;

			public FlowOutput defaultCase;

			public FlowOutput[] cases;

			internal unsafe void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 10;
					goto IL_000c;
				}
				goto IL_00eb;
				IL_00eb:
				num = 5;
				goto IL_000c;
				IL_000c:
				int num2 = default;
				int num4 = default;
				bool flag = default;
				int num3 = default;
				IFlowReviewAgent flowReviewAgent = default;
				FlowOutput flowOutput = default;
				while (true)
				{
					switch (num)
					{
					case 9:
						if (num2 < <>4__this.intCases.Count)
						{
							num = 3;
							continue;
						}
						goto IL_00b2;
					case 6:
						if (num4 >= <>4__this.intCases.Count)
						{
							if (flag)
							{
								return;
							}
							num = 12;
						}
						else
						{
							num = 8;
						}
						continue;
					case 4:
						num4 += 1;
						goto IL_010e;
					case 8:
						if (num3 == <>4__this.intCases[num4])
						{
							num = 2;
							continue;
						}
						goto IL_00df;
					case 0:
						num2 += 1;
						goto IL_0272;
					case 13:
						flag = (byte)(0) != 0;
						num4 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_010e;
					case 11:
						((FlowOutput)(FlowReviewBranchSelector.Resolve((IFlowReviewAgent)(flowReviewAgent), (FlowOutput)(flowOutput), (cases), (FlowOutput)(defaultCase)))).Call((f));
						return;
					case 7:
						flowOutput = defaultCase;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0272;
					case 5:
						num3 = ((ValueInput<int>)(selector)).value;
						num = (FlowReviewBranchSelector.TryGet((IUniAgent)(((Node)(<>4__this)).graphAgent), out *(IFlowReviewAgent*)((UIntPtr)(&flowReviewAgent))) ? 7 : 13);
						continue;
					case 2:
						flag = (byte)(1) != 0;
						((FlowOutput)(cases[num4])).Call((f));
						goto IL_00df;
					case 3:
						num = ((num3 == <>4__this.intCases[num2]) ? 1 : 0);
						continue;
					case 12:
						((FlowOutput)(defaultCase)).Call((f));
						return;
					case 1:
						{
							flowOutput = cases[num2];
							goto IL_00b2;
						}
						IL_010e:
						num = 6;
						continue;
						IL_0272:
						num = 9;
						continue;
						IL_00b2:
						num = 11;
						continue;
						IL_00df:
						num = 4;
						continue;
					}
					break;
				}
				TraceRt.E0((480035776));
				goto IL_00eb;
			}
		}

		[fsSerializeAs("cases")]
		[MemoryPackOrder(0)]
		public List<int> intCases = new List<int>();

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_004b;
			IL_004b:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			<>c__DisplayClass1_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 >= obj.cases.Length) ? 2 : 1);
					continue;
				case 1:
					obj.cases[num2] = ((FlowNode)(this)).AddFlowOutput((string)(intCases[num2].ToString()), (string)(num2.ToString()));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00ca;
				case 3:
					obj = new <>c__DisplayClass1_0();
					obj.<>4__this = this;
					obj.selector = ((FlowNode)(this)).AddValueInput<int>((string)("Value"), (string)("Index"));
					obj.cases = new FlowOutput[intCases.Count];
					num2 = 0;
					goto IL_00ca;
				case 2:
					{
						obj.defaultCase = ((FlowNode)(this)).AddFlowOutput((string)("Default"), (string)(""));
						((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_00ca:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((277565033));
			goto IL_004b;
		}

		static SwitchIntCustom()
		{
			SwitchIntCustom.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_104_default;
			__obf_state_104_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_104_3;
				}
				return;
			__obf_state_104_5:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchIntCustom[]>())
				{
					goto __obf_state_104_1;
				}
				goto IL_0077;
			__obf_state_104_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchIntCustom>())
				{
					goto __obf_state_104_7;
				}
				goto IL_0090;
			__obf_state_104_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00b4;
			__obf_state_104_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_104_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_104_2;
				}
				goto IL_00b4;
			__obf_state_104_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchIntCustom[]>)(new ArrayFormatter<SwitchIntCustom>()));
				goto IL_0077;
			__obf_state_104_7:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchIntCustom>)(new SwitchIntCustomFormatter()));
					goto IL_0090;
				}
			IL_00b4:
				goto __obf_state_104_4;
			IL_0077:
				goto __obf_state_104_0;
			IL_0090:
				goto __obf_state_104_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchIntCustom? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteValue(in value.intCases);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchIntCustom? value)
		{
			int num = 57;
			List<int> list = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int iD = default;
			int num2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 7)
					{
						num = 3;
						break;
					}
					goto IL_061f;
				case 59:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 58;
						break;
					}
					goto IL_061f;
				case 20:
					if (5 <= b)
					{
						num = 50;
						break;
					}
					goto IL_034a;
				case 53:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 30;
						break;
					}
					goto IL_061f;
				case 29:
					value = null;
					return;
				case 39:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 56;
						break;
					}
					goto IL_061f;
				case 58:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 54;
						break;
					}
					goto IL_061f;
				case 26:
					if (2 <= b)
					{
						num = 49;
						break;
					}
					goto IL_029e;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SwitchIntCustom)), ((b2)), ((b)));
					return;
				case 54:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 61;
						break;
					}
					goto IL_061f;
				case 18:
					if (8 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 34:
					value._UID = uID;
					goto IL_0771;
				case 46:
					num = ((value != null) ? 28 : 37);
					break;
				case 38:
					value._tag = text2;
					goto IL_0286;
				case 6:
					value = new SwitchIntCustom();
					num = ((!MemoryPackSerializer.release) ? 2 : 0);
					break;
				case 11:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_05e2;
				case 42:
					if (7 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0186;
				case 50:
					value._ID = iD;
					goto IL_034a;
				case 51:
					value._ID = iD;
					goto IL_0332;
				case 0:
					if ((1) <= b)
					{
						num = 12;
						break;
					}
					goto IL_09c5;
				case 45:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.intCases = list;
					value.nodeIndex = num2;
					return;
				case 52:
					if (8 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 61:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_061f;
				case 15:
					if (value == null)
					{
						goto IL_0356;
					}
					goto IL_0a00;
				case 41:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 8;
						break;
					}
					goto IL_061f;
				case 43:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0683;
				case 60:
					value.intCases = list;
					goto IL_0573;
				case 36:
					if (4 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0286;
				case 28:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.intCases;
					num2 = value.nodeIndex;
					goto IL_047c;
				case 44:
					num = ((b <= b2) ? 46 : 25);
					break;
				case 31:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_09e8;
				case 40:
					value._inputPortValues = inputPortValues;
					goto IL_0683;
				case 55:
					if (7 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0573;
				case 12:
					value._UID = uID;
					goto IL_09c5;
				case 14:
					value._grouptag = grouptag;
					goto IL_0302;
				case 56:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_061f;
				case 49:
					value._name = text;
					goto IL_029e;
				case 33:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_06c7;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 21;
					}
					else
					{
						num = 29;
					}
					break;
				case 1:
					value.nodeIndex = num2;
					return;
				case 37:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					list = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_047c;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 53;
						break;
					}
					goto IL_061f;
				case 10:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_05d6;
				case 4:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 7)
					{
						num = 7;
						break;
					}
					goto IL_061f;
				case 19:
					value._grouptag = grouptag;
					goto IL_09e8;
				case 17:
					num = ((value == null) ? 5 : 48);
					break;
				case 9:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 39;
						break;
					}
					goto IL_061f;
				case 27:
					value.intCases = list;
					goto IL_0186;
				case 32:
					value._name = text;
					goto IL_06c7;
				case 47:
					value._tag = text2;
					goto IL_05e2;
				case 22:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 35;
						break;
					}
					goto IL_061f;
				case 21:
					b2 = (byte)num3;
					num = ((b != b2) ? 44 : 17);
					break;
				case 3:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_061f;
				case 5:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0356;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_05d6;
				case 48:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.intCases;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0a00;
				case 35:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 59;
						break;
					}
					goto IL_061f;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_061f;
				case 2:
					if ((1) <= b)
					{
						num = 34;
						break;
					}
					goto IL_0771;
				case 23:
					value.nodeIndex = num2;
					return;
				case 13:
					if (3 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0302;
				case 16:
					{
						if (5 <= b)
						{
							num = 51;
							break;
						}
						goto IL_0332;
					}
					IL_029e:
					num = 13;
					break;
					IL_09c5:
					num = 33;
					break;
					IL_0332:
					num = 43;
					break;
					IL_0186:
					num = 52;
					break;
					IL_05d6:
					num = 42;
					break;
					IL_034a:
					num = 10;
					break;
					IL_05e2:
					num = 16;
					break;
					IL_06c7:
					num = 31;
					break;
					IL_0286:
					num = 20;
					break;
					IL_0302:
					num = 36;
					break;
					IL_09e8:
					num = 11;
					break;
					IL_047c:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 9 : 22);
						break;
					}
					goto IL_061f;
					IL_0771:
					num = 26;
					break;
					IL_061f:
					num = 15;
					break;
					IL_0573:
					num = 18;
					break;
					IL_0683:
					num = 55;
					break;
					IL_0a00:
					num = 45;
					break;
					IL_0356:
					num = 6;
					break;
				}
			}
		}
	}
}
