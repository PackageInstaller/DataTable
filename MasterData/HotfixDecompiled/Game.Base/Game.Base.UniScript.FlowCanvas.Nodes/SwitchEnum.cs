namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Branch the Flow based on an enum value.\nPlease connect an Enum first for the options to show, or directly select the enum type with the relevant button bellow.", "")]
	[ContextDefinedInputs(new Type[] { typeof(Enum) })]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchEnum : FlowControlNode, IMemoryPackable<SwitchEnum>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchEnumFormatter : MemoryPackFormatter<SwitchEnum>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchEnum value)
			{
				SwitchEnum.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchEnum value)
			{
				SwitchEnum.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SwitchEnum?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public ValueInput selector;

			public FlowOutput defaultCase;

			public FlowOutput[] cases;

			public object[] values;

			public SwitchEnum <>4__this;

			internal unsafe void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0009;
				}
				goto IL_00c9;
				IL_00c9:
				num = 1;
				goto IL_0009;
				IL_0009:
				object obj = default;
				FlowOutput flowOutput = default;
				int num2 = default;
				IFlowReviewAgent flowReviewAgent = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						obj = ((ValueInput)(selector)).value;
						flowOutput = defaultCase;
						num2 = 0;
						goto IL_012a;
					case 9:
						if (values[num2].Equals(obj))
						{
							num = 6;
							continue;
						}
						goto IL_0046;
					case 8:
						if (num2 < cases.Length)
						{
							num = 5;
							continue;
						}
						goto IL_011e;
					case 5:
						if (((Port)(cases[num2])).isConnected)
						{
							num = 9;
							continue;
						}
						goto IL_0046;
					case 2:
						flowOutput = FlowReviewBranchSelector.Resolve((IFlowReviewAgent)(flowReviewAgent), (FlowOutput)(flowOutput), (cases), (FlowOutput)(defaultCase));
						goto IL_00bd;
					case 6:
						flowOutput = cases[num2];
						goto IL_011e;
					case 4:
						if (FlowReviewBranchSelector.TryGet((IUniAgent)(((Node)(<>4__this)).graphAgent), out *(IFlowReviewAgent*)((UIntPtr)(&flowReviewAgent))))
						{
							num = 2;
							continue;
						}
						goto IL_00bd;
					case 7:
						num2 = ExprUtility.Add((num2), (1));
						goto IL_012a;
					case 0:
						{
							((FlowOutput)(flowOutput)).Call((f));
							return;
						}
						IL_012a:
						num = 8;
						continue;
						IL_00bd:
						num = 0;
						continue;
						IL_0046:
						num = 7;
						continue;
						IL_011e:
						num = 4;
						continue;
					}
					break;
				}
				TraceRt.E0((205192904));
				goto IL_00c9;
			}
		}

		private const string DefaultPortId = "__Default";

		[fsSerializeAs("_type")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal SerializedTypeInfo _type;

		[fsSerializeAs("cases")]
		[fsHideInInspector]
		[MemoryPackOrder(1)]
		public List<string> enumCases = new List<string>();

		private Type type
		{
			get
			{
				return (SerializedTypeInfo)(_type);
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_000b;
				}
				goto IL_002f;
				IL_002f:
				num = 4;
				goto IL_000b;
				IL_000b:
				SwitchEnum switchEnum2 = default;
				SerializedTypeInfo serializedTypeInfo2 = default;
				while (true)
				{
					SwitchEnum switchEnum;
					SerializedTypeInfo serializedTypeInfo;
					switch (num)
					{
					case 0:
						switchEnum2._type = serializedTypeInfo2;
						return;
					case 4:
						if ((SerializedTypeInfo)(_type) != value)
						{
							num = 1;
							continue;
						}
						return;
					case 1:
						switchEnum = this;
						serializedTypeInfo = new SerializedTypeInfo(value);
						if (TraceRt.On)
						{
							serializedTypeInfo2 = serializedTypeInfo;
							switchEnum2 = switchEnum;
							num = 3;
							continue;
						}
						goto IL_00c0;
					case 3:
						{
							switchEnum = switchEnum2;
							serializedTypeInfo = serializedTypeInfo2;
							TraceRt.WO((serializedTypeInfo), (294413175 ^ 0x10F187E3));
							goto IL_00c0;
						}
						IL_00c0:
						serializedTypeInfo2 = serializedTypeInfo;
						switchEnum2 = switchEnum;
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E0((88795485));
				goto IL_002f;
			}
		}

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_010e;
			IL_010e:
			num = 2;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass6_0 obj = default;
			int num2 = default;
			List<string> list = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((SwitchEnum)(this)).type = (Type)(typeof(Enum));
					goto IL_01c0;
				case 2:
					obj = new <>c__DisplayClass6_0();
					obj.<>4__this = this;
					if (((SwitchEnum)(this)).type == null)
					{
						num = 7;
						continue;
					}
					goto IL_01c0;
				case 4:
					obj.values[num2] = Enum.Parse(((SwitchEnum)(this)).type, list[num2]);
					obj.cases[num2] = ((FlowNode)(this)).AddFlowOutput((string)(list[num2]), (string)(""));
					num2 += 1;
					goto IL_0119;
				case 6:
					list = ((SwitchEnum)(this)).ShownCaseNames();
					obj.values = new object[list.Count];
					obj.cases = new FlowOutput[list.Count];
					num2 = 0;
					goto IL_0119;
				case 5:
					obj.selector = ((FlowNode)(this)).AddValueInput((string)(((SwitchEnum)(this)).type.Name), (Type)(((SwitchEnum)(this)).type), (string)("Enum"));
					if (!(((SwitchEnum)(this)).type == typeof(Enum)))
					{
						num = 6;
						continue;
					}
					return;
				case 0:
					num = ((num2 >= list.Count) ? 1 : 4);
					continue;
				case 1:
					{
						obj.defaultCase = ((FlowNode)(this)).AddFlowOutput((string)("Default"), (string)("__Default"));
						((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_01c0:
					num = 5;
					continue;
					IL_0119:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((119349642));
			goto IL_010e;
		}

		private List<string> ShownCaseNames()
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0129;
			IL_0129:
			num = 7;
			goto IL_000b;
			IL_000b:
			List<string> list = default;
			object obj = default;
			int num2 = default;
			string[] names = default;
			List<string> list3 = default;
			while (true)
			{
				List<string> list2;
				object obj2;
				switch (num)
				{
				case 3:
					list2 = list;
					obj2 = obj;
					TraceRt.WS((211870955));
					goto IL_0163;
				case 0:
					list.Add((string)obj);
					goto IL_0094;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0042;
				case 4:
					if (!((SwitchEnum)(this)).IsCaseConnected((string)(names[num2])))
					{
						goto IL_0094;
					}
					goto IL_00b1;
				case 7:
					names = Enum.GetNames(((SwitchEnum)(this)).type);
					list3 = new List<string>(names.Length);
					num2 = 0;
					goto IL_0042;
				case 2:
					if (num2 < names.Length)
					{
						num = 5;
						continue;
					}
					return list3;
				case 8:
					list2 = list3;
					obj2 = names[num2];
					if (TraceRt.On)
					{
						obj = obj2;
						list = list2;
						num = 3;
						continue;
					}
					goto IL_0163;
				case 5:
					{
						if (!enumCases.Contains(names[num2]))
						{
							num = 4;
							continue;
						}
						goto IL_00b1;
					}
					IL_0094:
					num = 1;
					continue;
					IL_0163:
					obj = obj2;
					list = list2;
					num = 0;
					continue;
					IL_00b1:
					num = 8;
					continue;
					IL_0042:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1876037081), (-853741225))));
			goto IL_0129;
		}

		private bool IsCaseConnected(string caseName)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_003e;
			IL_003e:
			num = 6;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			BinderConnection binderConnection = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 = 0;
					goto IL_0036;
				case 7:
					num = ((num2 >= ((Node)(this)).outConnections.Count) ? 0 : 3);
					continue;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0036;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					binderConnection = ((Node)(this)).outConnections[num2] as BinderConnection;
					if (binderConnection != null)
					{
						num = 5;
						continue;
					}
					goto IL_0126;
				case 5:
					if (((BinderConnection)(binderConnection)).sourcePortID == caseName)
					{
						num = 1;
						continue;
					}
					goto IL_0126;
				case 0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0036:
					num = 7;
					continue;
					IL_0126:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((450243702));
			goto IL_003e;
		}

		static SwitchEnum()
		{
			SwitchEnum.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_102_default;
			__obf_state_102_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchEnum>())
				{
					goto __obf_state_102_6;
				}
				goto IL_00a6;
			__obf_state_102_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchEnum[]>)(new ArrayFormatter<SwitchEnum>()));
				goto IL_003c;
			__obf_state_102_7:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_102_5;
				}
				return;
			__obf_state_102_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00bc;
			__obf_state_102_3:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchEnum[]>())
				{
					goto __obf_state_102_2;
				}
				goto IL_003c;
			__obf_state_102_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_102_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_102_0;
				}
				goto IL_00bc;
			__obf_state_102_6:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchEnum>)(new SwitchEnumFormatter()));
					goto IL_00a6;
				}
			IL_003c:
				goto __obf_state_102_1;
			IL_00bc:
				goto __obf_state_102_7;
			IL_00a6:
				goto __obf_state_102_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchEnum? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WritePackable(in value._type);
			writer.WriteValue(in value.enumCases);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchEnum? value)
		{
			int num = 32;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			SerializedTypeInfo serializedTypeInfo = default;
			List<string> list = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					value._name = text;
					goto IL_09c3;
				case 15:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 24;
						break;
					}
					goto IL_04f1;
				case 36:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value._type = serializedTypeInfo;
					value.enumCases = list;
					value.nodeIndex = num2;
					return;
				case 1:
					value._inputPortValues = inputPortValues;
					goto IL_0545;
				case 55:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0539;
				case 63:
					value._type = serializedTypeInfo;
					goto IL_09e7;
				case 60:
					value.nodeIndex = num2;
					return;
				case 23:
					if (value == null)
					{
						goto IL_062c;
					}
					goto IL_0b38;
				case 52:
					if (8 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0638;
				case 43:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 54;
						break;
					}
					goto IL_07a7;
				case 12:
					num = ((value == null) ? 37 : 28);
					break;
				case 44:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0545;
				case 21:
					if (3 <= b)
					{
						num = 56;
						break;
					}
					goto IL_07dc;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_0614;
				case 53:
					value._tag = text2;
					goto IL_090a;
				case 31:
					if (7 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0650;
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 50;
						break;
					}
					goto IL_0a64;
				case 67:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_0a64;
				case 51:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 59;
						break;
					}
					goto IL_0a64;
				case 25:
					value.enumCases = list;
					goto IL_05a4;
				case 3:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0614;
				case 6:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 20;
						break;
					}
					goto IL_0a64;
				case 50:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(SerializedTypeInfo?*)((UIntPtr)(&serializedTypeInfo)));
					if (b != 7)
					{
						num = 29;
						break;
					}
					goto IL_0a64;
				case 47:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_0a64;
				case 40:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					serializedTypeInfo = value._type;
					list = value.enumCases;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(SerializedTypeInfo?*)((UIntPtr)(&serializedTypeInfo)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0b38;
				case 49:
					if (9 <= b)
					{
						num = 60;
						break;
					}
					return;
				case 34:
					value._type = serializedTypeInfo;
					goto IL_0650;
				case 16:
					if (4 <= b)
					{
						num = 53;
						break;
					}
					goto IL_090a;
				case 54:
					value._UID = uID;
					goto IL_07a7;
				case 45:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_0a64;
				case 8:
					b2 = (byte)num3;
					num = ((b == b2) ? 57 : 35);
					break;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 47;
						break;
					}
					goto IL_0a64;
				case 37:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					serializedTypeInfo = null;
					list = null;
					num2 = 0;
					goto IL_0aac;
				case 19:
					value._tag = text2;
					goto IL_0598;
				case 58:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 67;
						break;
					}
					goto IL_0a64;
				case 65:
					value._ID = iD;
					goto IL_06d7;
				case 38:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_09c3;
				case 41:
					value.nodeIndex = num2;
					return;
				case 56:
					value._grouptag = grouptag;
					goto IL_07dc;
				case 24:
					value._UID = uID;
					goto IL_04f1;
				case 30:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 10;
						break;
					}
					goto IL_0a64;
				case 14:
					if (9 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 26:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_02ad;
				case 64:
					if (8 <= b)
					{
						num = 25;
						break;
					}
					goto IL_05a4;
				case 46:
					value._grouptag = grouptag;
					goto IL_0676;
				case 4:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 45;
						break;
					}
					goto IL_0a64;
				case 61:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 58;
						break;
					}
					goto IL_0a64;
				case 18:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_0a64;
				case 17:
					value._name = text;
					goto IL_02ad;
				case 10:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 61;
						break;
					}
					goto IL_0a64;
				case 28:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					serializedTypeInfo = value._type;
					list = value.enumCases;
					num2 = value.nodeIndex;
					goto IL_0aac;
				case 42:
					value.enumCases = list;
					goto IL_0638;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 7;
						break;
					}
					goto IL_0a64;
				case 57:
					num = ((value == null) ? 9 : 40);
					break;
				case 62:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SwitchEnum)), ((b2)), ((b)));
					return;
				case 22:
					value._ID = iD;
					goto IL_0539;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(SerializedTypeInfo?*)((UIntPtr)(&serializedTypeInfo)));
					if (b != 7)
					{
						num = 51;
						break;
					}
					goto IL_0a64;
				case 59:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_0a64;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 27;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 9 : 9);
					num = 8;
					break;
				case 33:
					value = new SwitchEnum();
					num = (MemoryPackSerializer.release ? 15 : 43);
					break;
				case 66:
					if (7 <= b)
					{
						num = 63;
						break;
					}
					goto IL_09e7;
				case 11:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0598;
				case 5:
					if (5 <= b)
					{
						num = 65;
						break;
					}
					goto IL_06d7;
				case 27:
					value = null;
					return;
				case 48:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0676;
				case 35:
					num = ((b > b2) ? 62 : 12);
					break;
				case 9:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					serializedTypeInfo = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<SerializedTypeInfo>();
					list = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_062c;
				case 7:
					{
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
						if (b != 6)
						{
							num = 13;
							break;
						}
						goto IL_0a64;
					}
					IL_062c:
					num = 33;
					break;
					IL_05a4:
					num = 49;
					break;
					IL_09e7:
					num = 64;
					break;
					IL_0a64:
					num = 23;
					break;
					IL_0539:
					num = 44;
					break;
					IL_0650:
					num = 52;
					break;
					IL_090a:
					num = 5;
					break;
					IL_0614:
					num = 66;
					break;
					IL_0676:
					num = 16;
					break;
					IL_07dc:
					num = 11;
					break;
					IL_02ad:
					num = 21;
					break;
					IL_0545:
					num = 31;
					break;
					IL_06d7:
					num = 3;
					break;
					IL_0598:
					num = 55;
					break;
					IL_0aac:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 30 : 4);
						break;
					}
					goto IL_0a64;
					IL_09c3:
					num = 48;
					break;
					IL_07a7:
					num = 26;
					break;
					IL_04f1:
					num = 38;
					break;
					IL_0638:
					num = 14;
					break;
					IL_0b38:
					num = 36;
					break;
				}
			}
		}
	}
}
