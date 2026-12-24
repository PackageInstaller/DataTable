namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Branch the Flow based on a comparison between two comparable FP", "")]
	[ContextDefinedInputs(new Type[] { typeof(IComparable) })]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchComparisonFP : FlowControlNode, IMemoryPackable<SwitchComparisonFP>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchComparisonFPFormatter : MemoryPackFormatter<SwitchComparisonFP>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchComparisonFP value)
			{
				SwitchComparisonFP.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchComparisonFP value)
			{
				SwitchComparisonFP.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SwitchComparisonFP?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		protected unsafe override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				FlowOutput equal = ((FlowNode)(this)).AddFlowOutput((string)("A = B"), (string)("=="));
				FlowOutput notEqual = ((FlowNode)(this)).AddFlowOutput((string)("A ≠ B"), (string)("!="));
				FlowOutput greater = ((FlowNode)(this)).AddFlowOutput((string)("A > B"), (string)(">"));
				FlowOutput less = ((FlowNode)(this)).AddFlowOutput((string)("A < B"), (string)("<"));
				ValueInput<FP> a = ((FlowNode)(this)).AddValueInput<FP>((string)("A"), (string)(""));
				ValueInput<FP> b = ((FlowNode)(this)).AddValueInput<FP>((string)("B"), (string)(""));
				((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 11;
						goto IL_0009;
					}
					goto IL_0074;
					IL_0074:
					num2 = 8;
					goto IL_0009;
					IL_0009:
					FP fP = default;
					FP fP2 = default;
					IFlowReviewAgent flowReviewAgent = default;
					FlowOutput flowOutput3 = default;
					while (true)
					{
						FlowOutput flowOutput;
						switch (num2)
						{
						case 6:
							((FlowOutput)(greater)).Call((f));
							goto IL_0206;
						case 7:
							flowOutput = notEqual;
							goto IL_0250;
						case 2:
							((FlowOutput)(notEqual)).Call((f));
							goto IL_0225;
						case 3:
							((FlowOutput)(less)).Call((f));
							return;
						case 5:
							if ((fP) < (fP2))
							{
								num2 = 3;
								continue;
							}
							return;
						case 8:
							fP = ((ValueInput<FP>)(a)).value;
							fP2 = ((ValueInput<FP>)(b)).value;
							num2 = ((!FlowReviewBranchSelector.TryGet((IUniAgent)(((Node)(this)).graphAgent), out *(IFlowReviewAgent*)((UIntPtr)(&flowReviewAgent)))) ? 4 : 1);
							continue;
						case 0:
						{
							FlowOutput flowOutput2 = flowOutput3;
							FlowOutput[] array = new FlowOutput[4];
							array[0] = equal;
							array[1] = notEqual;
							array[2] = greater;
							array[3] = less;
							FlowOutput[] array2 = array;
							((FlowOutput)(FlowReviewBranchSelector.Resolve((IFlowReviewAgent)(flowReviewAgent), (FlowOutput)(flowOutput2), (array2), (FlowOutput)(null)))).Call((f));
							return;
						}
						case 1:
							if (!(fP) == (fP2))
							{
								num2 = 7;
								continue;
							}
							flowOutput = equal;
							goto IL_0250;
						case 4:
							num2 = ((fP) == (fP2) ? 9 : 2);
							continue;
						case 10:
							if ((fP) > (fP2))
							{
								num2 = 6;
								continue;
							}
							goto IL_0206;
						case 9:
							{
								((FlowOutput)(equal)).Call((f));
								goto IL_0225;
							}
							IL_0206:
							num2 = 5;
							continue;
							IL_0225:
							num2 = 10;
							continue;
							IL_0250:
							flowOutput3 = flowOutput;
							num2 = 0;
							continue;
						}
						break;
					}
					TraceRt.E0((465696126));
					goto IL_0074;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((430565972));
			goto IL_0032;
		}

		static SwitchComparisonFP()
		{
			SwitchComparisonFP.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_101_default;
			__obf_state_101_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_101_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchComparisonFP[]>)(new ArrayFormatter<SwitchComparisonFP>()));
				goto IL_006e;
			__obf_state_101_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchComparisonFP>())
				{
					goto __obf_state_101_0;
				}
				goto IL_005e;
			__obf_state_101_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_101_4;
				}
				return;
			__obf_state_101_3:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchComparisonFP[]>())
				{
					goto __obf_state_101_5;
				}
				goto IL_006e;
			__obf_state_101_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchComparisonFP>)(new SwitchComparisonFPFormatter()));
					goto IL_005e;
				}
			IL_006e:
				goto __obf_state_101_1;
			IL_005e:
				goto __obf_state_101_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchComparisonFP? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchComparisonFP? value)
		{
			int num = 38;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 44;
						break;
					}
					goto IL_01f7;
				case 16:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_01f7;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_06e3;
				case 22:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_02e2;
				case 30:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 27;
						break;
					}
					goto IL_01f7;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_01f7;
				case 4:
					value._grouptag = grouptag;
					goto IL_02e2;
				case 37:
					if ((1) <= b)
					{
						num = 49;
						break;
					}
					goto IL_0136;
				case 43:
					value.nodeIndex = num2;
					return;
				case 19:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_06e3;
				case 42:
					value._name = text;
					goto IL_0504;
				case 44:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_01f7;
				case 10:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 35:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SwitchComparisonFP)), ((b2)), ((b)));
					return;
				case 1:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_05af;
				case 41:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_01f7;
				case 28:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_011e;
				case 29:
					if (value != null)
					{
						goto IL_02ba;
					}
					goto IL_03ff;
				case 32:
					num = ((b > b2) ? 35 : 31);
					break;
				case 50:
					if (4 <= b)
					{
						num = 2;
						break;
					}
					goto IL_030a;
				case 8:
					value._ID = iD;
					goto IL_03e7;
				case 51:
					num = ((value != null) ? 12 : 46);
					break;
				case 20:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0504;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 40;
						break;
					}
					goto IL_01f7;
				case 49:
					value._UID = uID;
					goto IL_0136;
				case 17:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_040b;
				case 23:
					value._ID = iD;
					goto IL_011e;
				case 53:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0424;
				case 25:
					value.nodeIndex = num2;
					return;
				case 45:
					value = null;
					return;
				case 11:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_071d;
				case 47:
					value = new SwitchComparisonFP();
					num = ((!MemoryPackSerializer.release) ? 13 : 37);
					break;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 45;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 15;
					break;
				case 21:
					value._tag = text2;
					goto IL_016a;
				case 13:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_0190;
				case 5:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					return;
				case 12:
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
					goto IL_02ba;
				case 2:
					value._tag = text2;
					goto IL_030a;
				case 54:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_05af;
				case 52:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_01f7;
				case 6:
					value._grouptag = grouptag;
					goto IL_071d;
				case 15:
					b2 = (byte)num3;
					num = ((b != b2) ? 32 : 51);
					break;
				case 26:
					if (5 <= b)
					{
						num = 8;
						break;
					}
					goto IL_03e7;
				case 36:
					value._inputPortValues = inputPortValues;
					goto IL_0424;
				case 40:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_01f7;
				case 39:
					value._UID = uID;
					goto IL_0190;
				case 34:
					value._name = text;
					goto IL_040b;
				case 55:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_01f7;
				case 14:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_01f7;
				case 31:
					num = ((value != null) ? 1 : 54);
					break;
				case 7:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_01f7;
				case 48:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_01f7;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 52;
						break;
					}
					goto IL_01f7;
				case 46:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_03ff;
				case 33:
					{
						if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
						{
							num = 21;
							break;
						}
						goto IL_016a;
					}
					IL_02ba:
					num = 30;
					break;
					IL_03ff:
					num = 47;
					break;
					IL_011e:
					num = 53;
					break;
					IL_05af:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 55 : 3);
						break;
					}
					goto IL_01f7;
					IL_01f7:
					num = 29;
					break;
					IL_0190:
					num = 17;
					break;
					IL_016a:
					num = 26;
					break;
					IL_02e2:
					num = 33;
					break;
					IL_071d:
					num = 50;
					break;
					IL_0504:
					num = 11;
					break;
					IL_0424:
					num = 10;
					break;
					IL_040b:
					num = 22;
					break;
					IL_06e3:
					num = 5;
					break;
					IL_03e7:
					num = 19;
					break;
					IL_0136:
					num = 20;
					break;
					IL_030a:
					num = 28;
					break;
				}
			}
		}
	}
}
