namespace Game.Base.UniScript.FlowCanvas.Macros
{
	[DoNotList]
	[Game.Base.UniScript.CanvasCore.Design.Icon("MacroOut", false, "")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Defines the Output ports of the Macro.\nTo quickly create ports, you can also Drag&Drop a connection on top of this node!", "")]
	[ProtectedSingleton]
	[MemoryPackable(GenerateType.Object)]
	public class MacroOutputNode : FlowNode, IMemoryPackable<MacroOutputNode>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MacroOutputNodeFormatter : MemoryPackFormatter<MacroOutputNode>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MacroOutputNode value)
			{
				MacroOutputNode.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref MacroOutputNode value)
			{
				MacroOutputNode.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(MacroOutputNode?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public DynamicParameterDefinition def;

			public MacroOutputNode <>4__this;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003a;
				IL_003a:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					<>4__this.exitActionMap[((DynamicParameterDefinition)(def)).ID](f);
					return;
				}
				TraceRt.E0((203115693));
				goto IL_003a;
			}
		}

		[fsSerializeAs("outputDefinitions")]
		[MemoryPackOrder(0)]
		public List<DynamicParameterDefinition> outputDefinitions = new List<DynamicParameterDefinition>();

		[NonSerialized]
		public Dictionary<string, FlowHandler> exitActionMap = new Dictionary<string, FlowHandler>(StringComparer.Ordinal);

		[NonSerialized]
		public Dictionary<string, ValueHandlerObject> exitFunctionMap = new Dictionary<string, ValueHandlerObject>(StringComparer.Ordinal);

		public override Alignment2x2 iconAlignment => (Alignment2x2)(0);

		private Macro macro => ((Node)(this)).graph as Macro;

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_014f;
			IL_014f:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			Dictionary<string, ValueHandlerObject> dictionary2 = default;
			object obj3 = default;
			ValueHandlerObject valueHandlerObject2 = default;
			<>c__DisplayClass7_0 obj = default;
			while (true)
			{
				Dictionary<string, ValueHandlerObject> dictionary;
				object obj2;
				ValueHandlerObject valueHandlerObject;
				switch (num)
				{
				case 9:
					num2 += 1;
					goto IL_00b2;
				case 4:
					dictionary = dictionary2;
					obj2 = obj3;
					valueHandlerObject = valueHandlerObject2;
					TraceRt.WS((384300886));
					goto IL_020d;
				case 6:
					if (num2 >= outputDefinitions.Count)
					{
						return;
					}
					num = 8;
					continue;
				case 2:
					num2 = 0;
					goto IL_00b2;
				case 1:
					dictionary2[(string)obj3] = valueHandlerObject2;
					goto IL_00dd;
				case 3:
					if (outputDefinitions != null)
					{
						num = 2;
						continue;
					}
					return;
				case 8:
					obj = new <>c__DisplayClass7_0();
					obj.<>4__this = this;
					obj.def = outputDefinitions[num2];
					num = ((((DynamicParameterDefinition)(obj.def)).type == typeof(Flow)) ? 0 : 5);
					continue;
				case 5:
					dictionary = exitFunctionMap;
					obj2 = ((DynamicParameterDefinition)(obj.def)).ID;
					valueHandlerObject = ((FlowNode)(this)).AddValueInput((string)(((DynamicParameterDefinition)(obj.def)).name), (Type)(((DynamicParameterDefinition)(obj.def)).type), (string)(((DynamicParameterDefinition)(obj.def)).ID)).GetObjectValue;
					if (TraceRt.On)
					{
						valueHandlerObject2 = valueHandlerObject;
						obj3 = obj2;
						dictionary2 = dictionary;
						num = 4;
						continue;
					}
					goto IL_020d;
				case 0:
					{
						((FlowNode)(this)).AddFlowInput((string)(((DynamicParameterDefinition)(obj.def)).name), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(((DynamicParameterDefinition)(obj.def)).ID));
						goto IL_00dd;
					}
					IL_00b2:
					num = 6;
					continue;
					IL_020d:
					valueHandlerObject2 = valueHandlerObject;
					obj3 = obj2;
					dictionary2 = dictionary;
					num = 1;
					continue;
					IL_00dd:
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((497949820));
			goto IL_014f;
		}

		static MacroOutputNode()
		{
			MacroOutputNode.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_191_default;
			__obf_state_191_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<DynamicParameterDefinition>>)(new ListFormatter<DynamicParameterDefinition>()));
				return;
			__obf_state_191_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_191_0;
				}
				goto IL_00bf;
			__obf_state_191_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00bf;
			__obf_state_191_1:
				if (!MemoryPackFormatterProvider.IsRegistered<MacroOutputNode[]>())
				{
					goto __obf_state_191_2;
				}
				goto IL_00e6;
			__obf_state_191_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MacroOutputNode[]>)(new ArrayFormatter<MacroOutputNode>()));
				goto IL_00e6;
			__obf_state_191_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<DynamicParameterDefinition>>())
				{
					goto __obf_state_191_6;
				}
				return;
			__obf_state_191_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MacroOutputNode>)(new MacroOutputNodeFormatter()));
				goto IL_00ca;
			__obf_state_191_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<MacroOutputNode>())
					{
						goto __obf_state_191_5;
					}
					goto IL_00ca;
				}
			IL_00ca:
				goto __obf_state_191_1;
			IL_00bf:
				goto __obf_state_191_4;
			IL_00e6:
				goto __obf_state_191_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MacroOutputNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			ListFormatter.SerializePackable(ref writer, value.outputDefinitions);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref MacroOutputNode? value)
		{
			int num = 34;
			byte b = default;
			byte b2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			List<DynamicParameterDefinition> list = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_018d;
				case 55:
					value = null;
					return;
				case 53:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 48;
						break;
					}
					goto IL_033c;
				case 18:
					num = ((b > b2) ? 11 : 47);
					break;
				case 45:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0199;
				case 7:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0559;
				case 38:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					list = null;
					goto IL_051e;
				case 15:
					value._tag = text2;
					goto IL_0490;
				case 32:
					value.outputDefinitions = list;
					return;
				case 50:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 53;
						break;
					}
					goto IL_033c;
				case 37:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ListFormatter.DeserializePackable<DynamicParameterDefinition>(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)));
					goto IL_0541;
				case 22:
					value._name = text;
					goto IL_0324;
				case 11:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(MacroOutputNode)), ((b2)), ((b)));
					return;
				case 17:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 0;
						break;
					}
					goto IL_033c;
				case 39:
					if (7 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 36:
					value._UID = uID;
					goto IL_0280;
				case 12:
					value._grouptag = grouptag;
					goto IL_028c;
				case 28:
					if (value != null)
					{
						goto IL_03fd;
					}
					goto IL_0541;
				case 44:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 51;
						break;
					}
					goto IL_033c;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_0559;
				case 48:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_033c;
				case 2:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_028c;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 21;
						break;
					}
					goto IL_033c;
				case 49:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_0744;
				case 40:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_07e0;
				case 4:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.outputDefinitions;
					goto IL_051e;
				case 3:
					b2 = (byte)num2;
					num = ((b != b2) ? 18 : 41);
					break;
				case 52:
					value._inputPortValues = inputPortValues;
					goto IL_07e0;
				case 42:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 50;
						break;
					}
					goto IL_033c;
				case 0:
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<DynamicParameterDefinition?>?*)((UIntPtr)(&list)));
					if (b != 7)
					{
					}
					goto IL_033c;
				case 9:
					value._tag = text2;
					goto IL_02b0;
				case 20:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_033c;
				case 23:
					if (4 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0490;
				case 10:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.outputDefinitions;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<DynamicParameterDefinition?>?*)((UIntPtr)(&list)));
					goto IL_03fd;
				case 54:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_08cc;
				case 43:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.outputDefinitions = list;
					return;
				case 25:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_08fd;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 55;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 3;
					break;
				case 46:
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<DynamicParameterDefinition?>?*)((UIntPtr)(&list)));
					_ = 7;
					goto IL_033c;
				case 31:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0324;
				case 16:
					value = new MacroOutputNode();
					num = ((!MemoryPackSerializer.release) ? 35 : 49);
					break;
				case 51:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_033c;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_033c;
				case 29:
					value._grouptag = grouptag;
					goto IL_08fd;
				case 41:
					num = ((value != null) ? 10 : 37);
					break;
				case 30:
					value._ID = iD;
					goto IL_08cc;
				case 21:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 8;
						break;
					}
					goto IL_033c;
				case 33:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_02b0;
				case 35:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 36;
						break;
					}
					goto IL_0280;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_033c;
				case 47:
					num = ((value == null) ? 38 : 4);
					break;
				case 6:
					value._name = text;
					goto IL_0199;
				case 1:
					value._ID = iD;
					goto IL_018d;
				case 27:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 24:
					value._UID = uID;
					goto IL_0744;
				case 19:
					{
						value.outputDefinitions = list;
						return;
					}
					IL_03fd:
					num = 43;
					break;
					IL_028c:
					num = 33;
					break;
					IL_0280:
					num = 45;
					break;
					IL_033c:
					num = 28;
					break;
					IL_0199:
					num = 25;
					break;
					IL_0324:
					num = 2;
					break;
					IL_0541:
					num = 16;
					break;
					IL_08fd:
					num = 23;
					break;
					IL_08cc:
					num = 7;
					break;
					IL_0490:
					num = 13;
					break;
					IL_02b0:
					num = 54;
					break;
					IL_051e:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 20 : 44);
						break;
					}
					goto IL_033c;
					IL_07e0:
					num = 39;
					break;
					IL_0744:
					num = 31;
					break;
					IL_018d:
					num = 40;
					break;
					IL_0559:
					num = 27;
					break;
				}
			}
		}
	}
}
