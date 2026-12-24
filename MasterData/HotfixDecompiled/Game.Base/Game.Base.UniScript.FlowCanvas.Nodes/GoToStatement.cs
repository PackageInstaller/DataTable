namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[DoNotList]
	[Game.Base.UniScript.CanvasCore.Design.Description("Routes the Flow to the target GOTO label.", "")]
	[ContextDefinedInputs(new Type[] { typeof(Flow) })]
	[MemoryPackable(GenerateType.Object)]
	public class GoToStatement : FlowControlNode, IHaveNodeReference, IGraphElement, IMemoryPackable<GoToStatement>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GoToStatementFormatter : MemoryPackFormatter<GoToStatement>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GoToStatement value)
			{
				GoToStatement.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GoToStatement value)
			{
				GoToStatement.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(GoToStatement?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_targetLabelUID")]
		[MemoryPackOrder(0)]
		public NodeReference<GoToLabel> _targetLabel;

		INodeReference IHaveNodeReference.targetReference => _targetLabel;

		private GoToLabel target
		{
			get
			{
				int num = 1;
				NodeReference<GoToLabel> nodeReference = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return null;
					case 2:
						return ((NodeReference<GoToLabel>)(nodeReference)).Get((Graph)(((Node)(this)).graph));
					}
					NodeReference<GoToLabel> targetLabel = _targetLabel;
					if (targetLabel == null)
					{
						nodeReference = targetLabel;
						num = 0;
					}
					else
					{
						nodeReference = targetLabel;
						num = 2;
					}
				}
			}
		}

		public override string name
		{
			get
			{
				int num = 0;
				object obj4 = default;
				object obj = default;
				object obj2 = default;
				while (true)
				{
					object obj3;
					string text;
					switch (num)
					{
					case 2:
						obj3 = obj4;
						text = "NONE";
						goto IL_0067;
					case 3:
						obj3 = obj4;
						text = ((GoToStatement)(this)).target.ToString();
						goto IL_0067;
					case 1:
						{
							return ZString.Format((string)(obj), (string)(obj2));
						}
						IL_0067:
						obj2 = text;
						obj = obj3;
						num = 1;
						continue;
					}
					if (((GoToStatement)(this)).target == null)
					{
						obj4 = "GOTO {0}";
						num = 2;
					}
					else
					{
						obj4 = "GOTO {0}";
						num = 3;
					}
				}
			}
		}

		public void SetTarget(GoToLabel newTarget)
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
			GoToStatement goToStatement = default;
			NodeReference<GoToLabel> nodeReference = default;
			while (true)
			{
				GoToStatement goToStatement2;
				NodeReference<GoToLabel> nodeReference2;
				switch (num)
				{
				case 2:
					goToStatement2 = goToStatement;
					nodeReference2 = nodeReference;
					TraceRt.WO((nodeReference2), (ExprUtility.Multiply((-750385259), (911701242))));
					goto IL_009d;
				case 3:
					goToStatement2 = this;
					nodeReference2 = new NodeReference<GoToLabel>(newTarget);
					if (TraceRt.On)
					{
						nodeReference = nodeReference2;
						goToStatement = goToStatement2;
						num = 2;
						continue;
					}
					goto IL_009d;
				case 1:
					{
						goToStatement._targetLabel = nodeReference;
						return;
					}
					IL_009d:
					nodeReference = nodeReference2;
					goToStatement = goToStatement2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-383902203), (1563328111))));
			goto IL_004b;
		}

		protected override void RegisterPorts()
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
				((FlowNode)(this)).AddFlowInput((string)(" "), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 2;
						goto IL_0008;
					}
					goto IL_0034;
					IL_0034:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (((GoToStatement)(this)).target != null)
							{
								goto IL_003c;
							}
							return;
						case 0:
							((FlowOutput)(((GoToLabel)(((GoToStatement)(this)).target)).port)).Call((f));
							return;
						}
						break;
						IL_003c:
						num2 = 0;
					}
					TraceRt.E0((196766813));
					goto IL_0034;
				})), (string)(""));
				return;
			}
			TraceRt.E0((139445031));
			goto IL_0029;
		}

		static GoToStatement()
		{
			GoToStatement.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_96_default;
			__obf_state_96_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GoToStatement>)(new GoToStatementFormatter()));
				goto IL_004f;
			__obf_state_96_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GoToStatement[]>())
				{
					goto __obf_state_96_3;
				}
				goto IL_0026;
			__obf_state_96_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GoToStatement[]>)(new ArrayFormatter<GoToStatement>()));
				goto IL_0026;
			__obf_state_96_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GoToStatement>())
				{
					goto __obf_state_96_4;
				}
				goto IL_004f;
			__obf_state_96_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_96_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_96_1;
					}
					return;
				}
			IL_0026:
				goto __obf_state_96_5;
			IL_004f:
				goto __obf_state_96_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GoToStatement? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WritePackable(in value._targetLabel);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GoToStatement? value)
		{
			int num = 55;
			NodeReference<GoToLabel> targetLabel = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int iD = default;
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
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(NodeReference<GoToLabel>?*)((UIntPtr)(&targetLabel)));
					if (b != 7)
					{
						num = 60;
						break;
					}
					goto IL_01a6;
				case 17:
					if (8 <= b)
					{
						num = 52;
						break;
					}
					return;
				case 46:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 28;
						break;
					}
					goto IL_01a6;
				case 60:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_01a6;
				case 22:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					targetLabel = value._targetLabel;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(NodeReference<GoToLabel>?*)((UIntPtr)(&targetLabel)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0117;
				case 13:
					if ((1) <= b)
					{
						num = 49;
						break;
					}
					goto IL_05c0;
				case 7:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_08c5;
				case 8:
					value = new GoToStatement();
					num = (MemoryPackSerializer.release ? 13 : 45);
					break;
				case 40:
					if (8 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 12:
					if (6 <= b)
					{
						num = 0;
						break;
					}
					goto IL_087e;
				case 39:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					targetLabel = value._targetLabel;
					num2 = value.nodeIndex;
					goto IL_040a;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_01a6;
				case 11:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 56;
						break;
					}
					goto IL_01a6;
				case 25:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 47;
						break;
					}
					goto IL_01a6;
				case 58:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_06e3;
				case 36:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 51;
						break;
					}
					goto IL_01a6;
				case 18:
					value._ID = iD;
					goto IL_0430;
				case 4:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0655;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(NodeReference<GoToLabel>?*)((UIntPtr)(&targetLabel)));
					if (b != 7)
					{
						num = 31;
						break;
					}
					goto IL_01a6;
				case 34:
					value._UID = uID;
					goto IL_0649;
				case 2:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					targetLabel = null;
					num2 = 0;
					goto IL_040a;
				case 27:
					num = ((value != null) ? 22 : 42);
					break;
				case 14:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_09d5;
				case 47:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 30;
						break;
					}
					goto IL_01a6;
				case 6:
					value._ID = iD;
					goto IL_09d5;
				case 44:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_04b5;
				case 35:
					num = ((b <= b2) ? 50 : 37);
					break;
				case 26:
					value._inputPortValues = inputPortValues;
					goto IL_091a;
				case 59:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_01a6;
				case 61:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_083a;
				case 32:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0817;
				case 5:
					value._tag = text2;
					goto IL_0123;
				case 56:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 54;
						break;
					}
					goto IL_01a6;
				case 19:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_076c;
				case 49:
					value._UID = uID;
					goto IL_05c0;
				case 52:
					value.nodeIndex = num2;
					return;
				case 3:
					if (5 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0430;
				case 24:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0123;
				case 45:
					if ((1) <= b)
					{
						num = 34;
						break;
					}
					goto IL_0649;
				case 10:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 59;
						break;
					}
					goto IL_01a6;
				case 0:
					value._inputPortValues = inputPortValues;
					goto IL_087e;
				case 50:
					num = ((value == null) ? 2 : 39);
					break;
				case 54:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_01a6;
				case 15:
					value.nodeIndex = num2;
					return;
				case 48:
					value._name = text;
					goto IL_0655;
				case 9:
					value._tag = text2;
					goto IL_04b5;
				case 16:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value._targetLabel = targetLabel;
					value.nodeIndex = num2;
					return;
				case 43:
					value._targetLabel = targetLabel;
					goto IL_083a;
				case 51:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_01a6;
				case 1:
					value._targetLabel = targetLabel;
					goto IL_0817;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 33;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 41;
					break;
				case 41:
					b2 = (byte)num3;
					num = ((b == b2) ? 27 : 35);
					break;
				case 53:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 29;
						break;
					}
					goto IL_01a6;
				case 38:
					if (value != null)
					{
						goto IL_0117;
					}
					goto IL_08b9;
				case 23:
					value._grouptag = grouptag;
					goto IL_08c5;
				case 20:
					value._name = text;
					goto IL_06e3;
				case 57:
					if (6 <= b)
					{
						num = 26;
						break;
					}
					goto IL_091a;
				case 33:
					value = null;
					return;
				case 37:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GoToStatement)), ((b2)), ((b)));
					return;
				case 42:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					targetLabel = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<NodeReference<GoToLabel>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_08b9;
				case 21:
					value._grouptag = grouptag;
					goto IL_076c;
				case 30:
					{
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						if (b != 5)
						{
							num = 53;
							break;
						}
						goto IL_01a6;
					}
					IL_0649:
					num = 58;
					break;
					IL_08b9:
					num = 8;
					break;
					IL_0655:
					num = 19;
					break;
					IL_0430:
					num = 57;
					break;
					IL_06e3:
					num = 7;
					break;
					IL_08c5:
					num = 24;
					break;
					IL_076c:
					num = 44;
					break;
					IL_0123:
					num = 14;
					break;
					IL_040a:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 36);
						break;
					}
					goto IL_01a6;
					IL_0817:
					num = 17;
					break;
					IL_01a6:
					num = 38;
					break;
					IL_083a:
					num = 40;
					break;
					IL_05c0:
					num = 4;
					break;
					IL_091a:
					num = 61;
					break;
					IL_0117:
					num = 16;
					break;
					IL_04b5:
					num = 3;
					break;
					IL_087e:
					num = 32;
					break;
					IL_09d5:
					num = 12;
					break;
				}
			}
		}
	}
}
