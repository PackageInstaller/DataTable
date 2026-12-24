namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Branch the Flow based on a string value. The Default output is called if there is no other matching output same as the input value", "")]
	[ContextDefinedInputs(new Type[] { typeof(string) })]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchString : FlowControlNode, IMemoryPackable<SwitchString>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchStringFormatter : MemoryPackFormatter<SwitchString>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchString value)
			{
				SwitchString.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchString value)
			{
				SwitchString.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SwitchString?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public ValueInput<string> selector;

			public SwitchString <>4__this;

			public FlowOutput defaultCase;

			public FlowOutput[] cases;

			internal unsafe void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 14;
					goto IL_000c;
				}
				goto IL_0055;
				IL_0055:
				num = 12;
				goto IL_000c;
				IL_000c:
				int num3 = default;
				string text = default;
				bool flag = default;
				int num2 = default;
				FlowOutput flowOutput = default;
				IFlowReviewAgent flowReviewAgent = default;
				while (true)
				{
					switch (num)
					{
					case 9:
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_01ec;
					case 5:
						num = ((!text.Equals(<>4__this.comparisonOutputs[num3], (StringComparison)5)) ? 8 : 0);
						continue;
					case 11:
						flag = (byte)(1) != 0;
						((FlowOutput)(cases[num2])).Call((f));
						goto IL_01c9;
					case 0:
						flowOutput = cases[num3];
						goto IL_00cb;
					case 13:
						flowOutput = defaultCase;
						if (text != null)
						{
							num = 9;
							continue;
						}
						goto IL_00cb;
					case 8:
						num3 += 1;
						goto IL_01ec;
					case 10:
						num2 += 1;
						goto IL_017d;
					case 4:
						if (num3 < <>4__this.comparisonOutputs.Count)
						{
							num = 5;
							continue;
						}
						goto IL_00cb;
					case 3:
						flag = (byte)(0) != 0;
						if (text != null)
						{
							num = 15;
							continue;
						}
						goto IL_0093;
					case 2:
						if (num2 < <>4__this.comparisonOutputs.Count)
						{
							num = 6;
							continue;
						}
						goto IL_0093;
					case 12:
						text = ((ValueInput<string>)(selector)).value;
						num = (FlowReviewBranchSelector.TryGet((IUniAgent)(((Node)(<>4__this)).graphAgent), out *(IFlowReviewAgent*)((UIntPtr)(&flowReviewAgent))) ? 13 : 3);
						continue;
					case 7:
						((FlowOutput)(FlowReviewBranchSelector.Resolve((IFlowReviewAgent)(flowReviewAgent), (FlowOutput)(flowOutput), (cases), (FlowOutput)(defaultCase)))).Call((f));
						return;
					case 6:
						if (text.Equals(<>4__this.comparisonOutputs[num2], (StringComparison)5))
						{
							num = 11;
							continue;
						}
						goto IL_01c9;
					case 15:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_017d;
					case 1:
						{
							((FlowOutput)(defaultCase)).Call((f));
							return;
						}
						IL_01ec:
						num = 4;
						continue;
						IL_00cb:
						num = 7;
						continue;
						IL_01c9:
						num = 10;
						continue;
						IL_0093:
						if (!flag)
						{
							num = 1;
							continue;
						}
						return;
						IL_017d:
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((314266484));
				goto IL_0055;
			}
		}

		[fsSerializeAs("comparisonOutputs")]
		[MemoryPackOrder(0)]
		[Name("Cases", 0)]
		public List<string> comparisonOutputs = new List<string>();

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0114;
			IL_0114:
			num = 4;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			<>c__DisplayClass1_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 >= obj.cases.Length) ? 2 : 3);
					continue;
				case 4:
					obj = new <>c__DisplayClass1_0();
					obj.<>4__this = this;
					obj.selector = ((FlowNode)(this)).AddValueInput<string>((string)("Value"), (string)(""));
					obj.cases = new FlowOutput[comparisonOutputs.Count];
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_011f;
				case 3:
					obj.cases[num2] = ((FlowNode)(this)).AddFlowOutput((string)(ZString.Format((string)("\"{0}\""), (string)(comparisonOutputs[num2]))), (string)(num2.ToString()));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_011f;
				case 2:
					{
						obj.defaultCase = ((FlowNode)(this)).AddFlowOutput((string)("Default"), (string)(""));
						((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_011f:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((6231494));
			goto IL_0114;
		}

		static SwitchString()
		{
			SwitchString.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_106_default;
			__obf_state_106_6:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_106_4;
				}
				goto IL_0039;
			__obf_state_106_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchString>)(new SwitchStringFormatter()));
				goto IL_0031;
			__obf_state_106_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0039;
			__obf_state_106_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchString[]>)(new ArrayFormatter<SwitchString>()));
				goto IL_0084;
			__obf_state_106_0:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_106_3;
				}
				return;
			__obf_state_106_2:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchString[]>())
				{
					goto __obf_state_106_1;
				}
				goto IL_0084;
			__obf_state_106_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_106_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<SwitchString>())
					{
						goto __obf_state_106_5;
					}
					goto IL_0031;
				}
			IL_0031:
				goto __obf_state_106_2;
			IL_0039:
				goto __obf_state_106_0;
			IL_0084:
				goto __obf_state_106_6;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchString? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteValue(in value.comparisonOutputs);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchString? value)
		{
			int num = 14;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			List<string> list = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_03cd;
				case 22:
					b2 = (byte)num3;
					num = ((b == b2) ? 30 : 60);
					break;
				case 34:
					if (2 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0520;
				case 16:
					value._name = text2;
					goto IL_03b5;
				case 13:
					if (6 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0a64;
				case 9:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 12;
						break;
					}
					goto IL_03cd;
				case 4:
					value.nodeIndex = num2;
					return;
				case 12:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 54;
						break;
					}
					goto IL_03cd;
				case 48:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_03cd;
				case 15:
					if (8 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 25:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 50;
						break;
					}
					goto IL_03cd;
				case 5:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.comparisonOutputs;
					num2 = value.nodeIndex;
					goto IL_0327;
				case 7:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0127;
				case 6:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_07cf;
				case 40:
					if (value != null)
					{
						goto IL_01b5;
					}
					goto IL_0273;
				case 51:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_03cd;
				case 50:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 33;
						break;
					}
					goto IL_03cd;
				case 24:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 55;
						break;
					}
					goto IL_019d;
				case 37:
					value._tag = text;
					goto IL_040c;
				case 26:
					if (8 <= b)
					{
						num = 18;
						break;
					}
					return;
				case 56:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0273;
				case 36:
					value._grouptag = grouptag;
					goto IL_0539;
				case 38:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_03cd;
				case 30:
					num = ((value != null) ? 31 : 56);
					break;
				case 23:
					value = null;
					return;
				case 47:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					list = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0327;
				case 61:
					value._UID = uID;
					goto IL_039f;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_03cd;
				case 2:
					if (5 <= b)
					{
						num = 8;
						break;
					}
					goto IL_09f9;
				case 27:
					value.comparisonOutputs = list;
					goto IL_08bf;
				case 39:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0430;
				case 53:
					value._name = text2;
					goto IL_0520;
				case 43:
					value.comparisonOutputs = list;
					goto IL_0430;
				case 33:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 35;
						break;
					}
					goto IL_03cd;
				case 60:
					num = ((b <= b2) ? 59 : 21);
					break;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SwitchString)), ((b2)), ((b)));
					return;
				case 35:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 7)
					{
						num = 42;
						break;
					}
					goto IL_03cd;
				case 59:
					num = ((value == null) ? 47 : 5);
					break;
				case 8:
					value._ID = iD;
					goto IL_09f9;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 22;
					}
					else
					{
						num = 23;
					}
					break;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 7)
					{
						num = 38;
						break;
					}
					goto IL_03cd;
				case 55:
					value._UID = uID;
					goto IL_019d;
				case 52:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 58;
						break;
					}
					goto IL_070b;
				case 10:
					value._ID = iD;
					goto IL_0127;
				case 46:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 48;
						break;
					}
					goto IL_03cd;
				case 32:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_040c;
				case 44:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 61;
						break;
					}
					goto IL_039f;
				case 31:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.comparisonOutputs;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_01b5;
				case 57:
					value = new SwitchString();
					num = ((!MemoryPackSerializer.release) ? 44 : 24);
					break;
				case 58:
					value._tag = text;
					goto IL_070b;
				case 54:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_03cd;
				case 18:
					value.nodeIndex = num2;
					return;
				case 42:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_03cd;
				case 29:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.comparisonOutputs = list;
					value.nodeIndex = num2;
					return;
				case 1:
					if (7 <= b)
					{
						num = 27;
						break;
					}
					goto IL_08bf;
				case 45:
					value._inputPortValues = inputPortValues;
					goto IL_0a64;
				case 49:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_05fd;
				case 28:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_03b5;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_05fd;
				case 19:
					value._grouptag = grouptag;
					goto IL_07cf;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_03cd;
				case 11:
					{
						if (3 <= b)
						{
							num = 36;
							break;
						}
						goto IL_0539;
					}
					IL_040c:
					num = 7;
					break;
					IL_0520:
					num = 6;
					break;
					IL_05fd:
					num = 39;
					break;
					IL_019d:
					num = 34;
					break;
					IL_01b5:
					num = 29;
					break;
					IL_0273:
					num = 57;
					break;
					IL_070b:
					num = 2;
					break;
					IL_07cf:
					num = 32;
					break;
					IL_0127:
					num = 49;
					break;
					IL_0327:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 51 : 9);
						break;
					}
					goto IL_03cd;
					IL_0a64:
					num = 1;
					break;
					IL_03b5:
					num = 11;
					break;
					IL_0430:
					num = 26;
					break;
					IL_08bf:
					num = 15;
					break;
					IL_09f9:
					num = 13;
					break;
					IL_039f:
					num = 28;
					break;
					IL_03cd:
					num = 40;
					break;
					IL_0539:
					num = 52;
					break;
				}
			}
		}
	}
}
