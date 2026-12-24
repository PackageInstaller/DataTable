namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("Switch Condition", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Branch the Flow based on a conditional boolean value", "")]
	[ContextDefinedInputs(new Type[] { typeof(bool) })]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchBool : FlowControlNode, IMemoryPackable<SwitchBool>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchBoolFormatter : MemoryPackFormatter<SwitchBool>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchBool value)
			{
				SwitchBool.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchBool value)
			{
				SwitchBool.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SwitchBool?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		protected unsafe override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				ValueInput<bool> selector = ((FlowNode)(this)).AddValueInput<bool>((string)("Condition"), (string)(""));
				FlowOutput caseTrue = ((FlowNode)(this)).AddFlowOutput((string)("True"), (string)(""));
				FlowOutput caseFalse = ((FlowNode)(this)).AddFlowOutput((string)("False"), (string)(""));
				FlowOutput caseThen = ((FlowNode)(this)).AddFlowOutput((string)("Then"), (string)(""));
				((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_000b;
					}
					goto IL_002b;
					IL_002b:
					num2 = 3;
					goto IL_000b;
					IL_000b:
					FlowOutput flowOutput = default;
					FlowOutput flowOutput2 = default;
					IFlowReviewAgent flowReviewAgent = default;
					while (true)
					{
						FlowOutput flowOutput3;
						switch (num2)
						{
						case 3:
							if (!((ValueInput<bool>)(selector)).value)
							{
								num2 = 5;
								continue;
							}
							flowOutput3 = caseTrue;
							goto IL_00db;
						case 5:
							flowOutput3 = caseFalse;
							goto IL_00db;
						case 4:
							flowOutput = flowOutput2;
							if (FlowReviewBranchSelector.TryGet((IUniAgent)(((Node)(this)).graphAgent), out *(IFlowReviewAgent*)((UIntPtr)(&flowReviewAgent))))
							{
								num2 = 1;
								continue;
							}
							goto IL_0048;
						case 1:
							flowOutput = FlowReviewBranchSelector.Resolve((IFlowReviewAgent)(flowReviewAgent), (FlowOutput)(flowOutput), (FlowOutput)(caseTrue), (FlowOutput)(caseFalse));
							goto IL_0048;
						case 2:
							{
								((Flow*)((nint)(&f)))->Call((FlowOutput)(flowOutput));
								((Flow*)((nint)(&f)))->Call((FlowOutput)(caseThen));
								return;
							}
							IL_00db:
							flowOutput2 = flowOutput3;
							num2 = 4;
							continue;
							IL_0048:
							num2 = 2;
							continue;
						}
						break;
					}
					TraceRt.E0((78020987));
					goto IL_002b;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((504981049));
			goto IL_0018;
		}

		static SwitchBool()
		{
			SwitchBool.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_100_default;
			__obf_state_100_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchBool>())
				{
					goto __obf_state_100_1;
				}
				goto IL_0052;
			__obf_state_100_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_100_0;
				}
				return;
			__obf_state_100_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchBool>)(new SwitchBoolFormatter()));
				goto IL_0052;
			__obf_state_100_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchBool[]>)(new ArrayFormatter<SwitchBool>()));
				goto IL_00b1;
			__obf_state_100_2:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchBool[]>())
				{
					goto __obf_state_100_4;
				}
				goto IL_00b1;
			__obf_state_100_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_00b1:
				goto __obf_state_100_3;
			IL_0052:
				goto __obf_state_100_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchBool? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchBool? value)
		{
			int num = 30;
			int num2 = default;
			int iD = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 22:
					value.nodeIndex = num2;
					return;
				case 33:
					value._ID = iD;
					goto IL_0129;
				case 53:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0422;
				case 27:
					value._UID = uID;
					goto IL_07f5;
				case 52:
					if (6 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0222;
				case 47:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_07a6;
				case 13:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 39;
						break;
					}
					goto IL_07a6;
				case 5:
					value._UID = uID;
					goto IL_0906;
				case 15:
					b2 = (byte)num3;
					num = ((b != b2) ? 14 : 2);
					break;
				case 37:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SwitchBool)), ((b2)), ((b)));
					return;
				case 26:
					value.nodeIndex = num2;
					return;
				case 29:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0534;
				case 34:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0283;
				case 3:
					if (value != null)
					{
						goto IL_01e1;
					}
					goto IL_0283;
				case 45:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0768;
				case 39:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 28;
						break;
					}
					goto IL_07a6;
				case 19:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 32;
						break;
					}
					goto IL_07a6;
				case 51:
					value = new SwitchBool();
					num = (MemoryPackSerializer.release ? 42 : 18);
					break;
				case 42:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_07f5;
				case 2:
					num = ((value == null) ? 34 : 49);
					break;
				case 48:
					value._grouptag = grouptag;
					goto IL_083d;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_07a6;
				case 20:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0129;
				case 38:
					value._tag = text2;
					goto IL_066a;
				case 14:
					num = ((b > b2) ? 37 : 31);
					break;
				case 21:
					if (3 <= b)
					{
						num = 48;
						break;
					}
					goto IL_083d;
				case 25:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 24:
					if (3 <= b)
					{
						num = 43;
						break;
					}
					goto IL_026b;
				case 4:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_07a6;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 7;
						break;
					}
					goto IL_07a6;
				case 31:
					num = ((value == null) ? 45 : 41);
					break;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 6;
						break;
					}
					goto IL_07a6;
				case 50:
					value._inputPortValues = inputPortValues;
					goto IL_07b2;
				case 10:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 1;
						break;
					}
					goto IL_07a6;
				case 55:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_07a6;
				case 23:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 32:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_07a6;
				case 9:
					value._inputPortValues = inputPortValues;
					goto IL_0222;
				case 16:
					value._ID = iD;
					goto IL_07cd;
				case 35:
					value._name = text;
					goto IL_0277;
				case 46:
					value._name = text;
					goto IL_0534;
				case 49:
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
					goto IL_01e1;
				case 8:
					value._tag = text2;
					goto IL_0422;
				case 40:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_07a6;
				case 54:
					if (4 <= b)
					{
						num = 38;
						break;
					}
					goto IL_066a;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 44;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 15;
					break;
				case 44:
					value = null;
					return;
				case 12:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 18:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0906;
				case 17:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_07cd;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_07a6;
				case 11:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0277;
				case 36:
					if (6 <= b)
					{
						num = 50;
						break;
					}
					goto IL_07b2;
				case 43:
					value._grouptag = grouptag;
					goto IL_026b;
				case 41:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0768;
				case 1:
					{
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						if (b != 5)
						{
							num = 19;
							break;
						}
						goto IL_07a6;
					}
					IL_0422:
					num = 17;
					break;
					IL_07a6:
					num = 3;
					break;
					IL_0768:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 47 : 55);
						break;
					}
					goto IL_07a6;
					IL_0129:
					num = 52;
					break;
					IL_0222:
					num = 23;
					break;
					IL_0277:
					num = 24;
					break;
					IL_07cd:
					num = 36;
					break;
					IL_01e1:
					num = 25;
					break;
					IL_07b2:
					num = 12;
					break;
					IL_0283:
					num = 51;
					break;
					IL_07f5:
					num = 29;
					break;
					IL_0534:
					num = 21;
					break;
					IL_026b:
					num = 53;
					break;
					IL_066a:
					num = 20;
					break;
					IL_083d:
					num = 54;
					break;
					IL_0906:
					num = 11;
					break;
				}
			}
		}
	}
}
