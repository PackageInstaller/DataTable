namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("GOTO Label Definition", 1)]
	[Game.Base.UniScript.CanvasCore.Design.Description("A Flow Control Label definition. Can be called with the GOTO node.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/GOTO")]
	[Color("ff5c5c", "eed9a7")]
	[ContextDefinedOutputs(new Type[] { typeof(Flow) })]
	[MemoryPackable(GenerateType.Object)]
	public class GoToLabel : FlowControlNode, IEditorMenuCallbackReceiver, INodeIndexExclude, IMemoryPackable<GoToLabel>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GoToLabelFormatter : MemoryPackFormatter<GoToLabel>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GoToLabel value)
			{
				GoToLabel.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GoToLabel value)
			{
				GoToLabel.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(GoToLabel?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("identifier")]
		[MemoryPackOrder(0)]
		public string identifier = "MY_LABEL";

		public override bool NodeIndexVisible => (byte)(0) != 0;

		[fsHideInInspector]
		public FlowOutput port
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				FlowOutput flowOutput = default;
				GoToLabel goToLabel = default;
				while (true)
				{
					GoToLabel goToLabel2;
					FlowOutput flowOutput2;
					switch (num)
					{
					default:
						goToLabel2 = this;
						flowOutput2 = value;
						if (TraceRt.On)
						{
							flowOutput = flowOutput2;
							goToLabel = goToLabel2;
							num = 0;
							break;
						}
						goto IL_004b;
					case 0:
						goToLabel2 = goToLabel;
						flowOutput2 = flowOutput;
						TraceRt.WO((flowOutput2), (256212265));
						goto IL_004b;
					case 2:
						{
							goToLabel.<port>k__BackingField = flowOutput;
							return;
						}
						IL_004b:
						flowOutput = flowOutput2;
						goToLabel = goToLabel2;
						num = 2;
						break;
					}
				}
			}
		}

		public override string name => ZString.Format((string)("[ {0} ]"), (string)(identifier.ToUpper()));

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((GoToLabel)(this)).port = (FlowOutput)(((FlowNode)(this)).AddFlowOutput((string)(" "), (string)("")));
				return;
			}
			TraceRt.E0((50957598));
			goto IL_002f;
		}

		public override void OnValidate(Graph flowGraph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0046;
			IL_0046:
			num = 4;
			goto IL_0008;
			IL_0008:
			GoToLabel goToLabel2 = default;
			int num3 = default;
			while (true)
			{
				GoToLabel goToLabel;
				int num2;
				switch (num)
				{
				case 3:
					goToLabel = goToLabel2;
					num2 = TraceRt.WI((num3), (ExprUtility.Multiply((1972259371), (-1462763229))));
					goto IL_00b9;
				case 0:
					goToLabel2.nodeIndex = num3;
					return;
				case 4:
					((FlowNode)(this)).OnValidate((Graph)(flowGraph));
					if (nodeIndex != -1)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					{
						goToLabel = this;
						num2 = -1;
						if (TraceRt.On)
						{
							num3 = num2;
							goToLabel2 = goToLabel;
							num = 3;
							continue;
						}
						goto IL_00b9;
					}
					IL_00b9:
					num3 = num2;
					goToLabel2 = goToLabel;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((202571717));
			goto IL_0046;
		}

		static GoToLabel()
		{
			GoToLabel.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_95_default;
			__obf_state_95_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GoToLabel[]>())
				{
					goto __obf_state_95_5;
				}
				goto IL_0026;
			__obf_state_95_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GoToLabel>())
				{
					goto __obf_state_95_0;
				}
				goto IL_0052;
			__obf_state_95_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_95_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_95_4;
				}
				return;
			__obf_state_95_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GoToLabel[]>)(new ArrayFormatter<GoToLabel>()));
				goto IL_0026;
			__obf_state_95_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GoToLabel>)(new GoToLabelFormatter()));
					goto IL_0052;
				}
			IL_0026:
				goto __obf_state_95_2;
			IL_0052:
				goto __obf_state_95_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GoToLabel? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteString(value.identifier);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GoToLabel? value)
		{
			int num = 41;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			string text3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.identifier = text3;
					value.nodeIndex = num2;
					return;
				case 46:
					value.nodeIndex = num2;
					return;
				case 34:
					if (7 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0633;
				case 43:
					value._tag = text2;
					goto IL_08ce;
				case 33:
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 61;
						break;
					}
					goto IL_047e;
				case 18:
					value._inputPortValues = inputPortValues;
					goto IL_053a;
				case 25:
					value.identifier = text3;
					goto IL_052e;
				case 47:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0226;
				case 2:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 30;
						break;
					}
					goto IL_047e;
				case 16:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					text3 = null;
					num2 = 0;
					goto IL_0800;
				case 29:
					value = null;
					return;
				case 53:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_047e;
				case 61:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_047e;
				case 26:
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 53;
						break;
					}
					goto IL_047e;
				case 5:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 57;
						break;
					}
					goto IL_047e;
				case 44:
					if (value == null)
					{
						goto IL_01ad;
					}
					goto IL_063f;
				case 37:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 50;
						break;
					}
					goto IL_047e;
				case 0:
					value = new GoToLabel();
					num = ((!MemoryPackSerializer.release) ? 8 : 32);
					break;
				case 42:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 5;
						break;
					}
					goto IL_047e;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_047e;
				case 7:
					value._inputPortValues = inputPortValues;
					goto IL_0472;
				case 15:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.identifier;
					num2 = value.nodeIndex;
					goto IL_0800;
				case 57:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_047e;
				case 10:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_048a;
				case 51:
					value._tag = text2;
					goto IL_0a44;
				case 58:
					if (5 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0850;
				case 1:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_050c;
				case 8:
					if ((1) <= b)
					{
						num = 56;
						break;
					}
					goto IL_06ff;
				case 56:
					value._UID = uID;
					goto IL_06ff;
				case 22:
					value._grouptag = grouptag;
					goto IL_055f;
				case 17:
					value._name = text;
					goto IL_0226;
				case 4:
					num = ((value == null) ? 36 : 60);
					break;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 29;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 12;
					break;
				case 36:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_01ad;
				case 60:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.identifier;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_063f;
				case 21:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_053a;
				case 35:
					value._UID = uID;
					goto IL_099d;
				case 24:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_047e;
				case 23:
					value.identifier = text3;
					goto IL_0633;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GoToLabel)), ((b2)), ((b)));
					return;
				case 50:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_047e;
				case 45:
					num = ((value == null) ? 16 : 15);
					break;
				case 59:
					value.nodeIndex = num2;
					return;
				case 40:
					value._ID = iD;
					goto IL_0850;
				case 12:
					b2 = (byte)num3;
					num = ((b == b2) ? 4 : 55);
					break;
				case 20:
					value._grouptag = grouptag;
					goto IL_01e5;
				case 54:
					if (8 <= b)
					{
						num = 59;
						break;
					}
					return;
				case 3:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 43;
						break;
					}
					goto IL_08ce;
				case 6:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					goto IL_052e;
				case 38:
					value._ID = iD;
					goto IL_048a;
				case 11:
					value._name = text;
					goto IL_050c;
				case 49:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_047e;
				case 14:
					if (8 <= b)
					{
						num = 46;
						break;
					}
					return;
				case 28:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0472;
				case 32:
					if ((1) <= b)
					{
						num = 35;
						break;
					}
					goto IL_099d;
				case 31:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 52;
						break;
					}
					goto IL_047e;
				case 19:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_055f;
				case 48:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_047e;
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_047e;
				case 55:
					num = ((b > b2) ? 13 : 45);
					break;
				case 27:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 51;
						break;
					}
					goto IL_0a44;
				case 39:
					{
						if (3 <= b)
						{
							num = 20;
							break;
						}
						goto IL_01e5;
					}
					IL_0226:
					num = 19;
					break;
					IL_0472:
					num = 34;
					break;
					IL_052e:
					num = 54;
					break;
					IL_053a:
					num = 6;
					break;
					IL_01e5:
					num = 27;
					break;
					IL_063f:
					num = 9;
					break;
					IL_01ad:
					num = 0;
					break;
					IL_047e:
					num = 44;
					break;
					IL_099d:
					num = 1;
					break;
					IL_0800:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 24 : 37);
						break;
					}
					goto IL_047e;
					IL_08ce:
					num = 58;
					break;
					IL_055f:
					num = 3;
					break;
					IL_06ff:
					num = 47;
					break;
					IL_050c:
					num = 39;
					break;
					IL_0850:
					num = 21;
					break;
					IL_0a44:
					num = 10;
					break;
					IL_0633:
					num = 14;
					break;
					IL_048a:
					num = 28;
					break;
				}
			}
		}
	}
}
