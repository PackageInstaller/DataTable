namespace Game.Base.UniScript.FlowCanvas.Macros
{
	[DoNotList]
	[Game.Base.UniScript.CanvasCore.Design.Icon("MacroIn", false, "")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Defines the Input ports of the Macro.\nTo quickly create ports, you can also Drag&Drop a connection on top of this node!", "")]
	[ProtectedSingleton]
	[MemoryPackable(GenerateType.Object)]
	public class MacroInputNode : FlowNode, IMemoryPackable<MacroInputNode>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MacroInputNodeFormatter : MemoryPackFormatter<MacroInputNode>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MacroInputNode value)
			{
				MacroInputNode.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref MacroInputNode value)
			{
				MacroInputNode.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(MacroInputNode?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public DynamicParameterDefinition def;

			public MacroInputNode <>4__this;

			internal object <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0021;
				IL_0021:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return <>4__this.entryFunctionMap[((DynamicParameterDefinition)(def)).ID]();
				}
				TraceRt.E0((78803430));
				goto IL_0021;
			}
		}

		[fsSerializeAs("inputDefinitions")]
		[MemoryPackOrder(0)]
		public List<DynamicParameterDefinition> inputDefinitions = new List<DynamicParameterDefinition>();

		[NonSerialized]
		public Dictionary<string, FlowHandler> entryActionMap = new Dictionary<string, FlowHandler>(StringComparer.Ordinal);

		[NonSerialized]
		public Dictionary<string, ValueHandlerObject> entryFunctionMap = new Dictionary<string, ValueHandlerObject>(StringComparer.Ordinal);

		public override Alignment2x2 iconAlignment => (Alignment2x2)(0);

		private Macro macro => ((Node)(this)).graph as Macro;

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_018c;
			IL_018c:
			num = 7;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			Dictionary<string, FlowHandler> dictionary2 = default;
			object obj3 = default;
			FlowHandler flowHandler2 = default;
			<>c__DisplayClass7_0 obj = default;
			while (true)
			{
				Dictionary<string, FlowHandler> dictionary;
				object obj2;
				FlowHandler flowHandler;
				switch (num)
				{
				case 5:
					num2 += 1;
					goto IL_0135;
				case 2:
					dictionary = dictionary2;
					obj2 = obj3;
					flowHandler = flowHandler2;
					TraceRt.WS((270346655));
					goto IL_0227;
				case 9:
					obj = new <>c__DisplayClass7_0();
					obj.<>4__this = this;
					obj.def = inputDefinitions[num2];
					num = ((!(((DynamicParameterDefinition)(obj.def)).type == typeof(Flow))) ? 1 : 3);
					continue;
				case 3:
					dictionary = entryActionMap;
					obj2 = ((DynamicParameterDefinition)(obj.def)).ID;
					flowHandler = ((FlowNode)(this)).AddFlowOutput((string)(((DynamicParameterDefinition)(obj.def)).name), (string)(((DynamicParameterDefinition)(obj.def)).ID)).Call;
					if (TraceRt.On)
					{
						flowHandler2 = flowHandler;
						obj3 = obj2;
						dictionary2 = dictionary;
						num = 2;
						continue;
					}
					goto IL_0227;
				case 8:
					dictionary2[(string)obj3] = flowHandler2;
					goto IL_01e1;
				case 7:
					if (inputDefinitions == null)
					{
						return;
					}
					num = 6;
					continue;
				case 6:
					num2 = 0;
					goto IL_0135;
				case 1:
					((FlowNode)(this)).AddValueOutput((string)(((DynamicParameterDefinition)(obj.def)).name), (Type)(((DynamicParameterDefinition)(obj.def)).type), (ValueHandlerObject)(new ValueHandlerObject(obj.<RegisterPorts>b__0)), (string)(((DynamicParameterDefinition)(obj.def)).ID));
					goto IL_01e1;
				case 0:
					{
						if (num2 < inputDefinitions.Count)
						{
							num = 9;
							continue;
						}
						return;
					}
					IL_0135:
					num = 0;
					continue;
					IL_01e1:
					num = 5;
					continue;
					IL_0227:
					flowHandler2 = flowHandler;
					obj3 = obj2;
					dictionary2 = dictionary;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1212876226), (1160713339))));
			goto IL_018c;
		}

		static MacroInputNode()
		{
			MacroInputNode.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_189_default;
			__obf_state_189_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<DynamicParameterDefinition>>)(new ListFormatter<DynamicParameterDefinition>()));
				return;
			__obf_state_189_2:
				if (!MemoryPackFormatterProvider.IsRegistered<MacroInputNode[]>())
				{
					goto __obf_state_189_1;
				}
				goto IL_007a;
			__obf_state_189_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<DynamicParameterDefinition>>())
				{
					goto __obf_state_189_3;
				}
				return;
			__obf_state_189_default:
				if (!MemoryPackFormatterProvider.IsRegistered<MacroInputNode>())
				{
					goto __obf_state_189_7;
				}
				goto IL_0090;
			__obf_state_189_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_189_0;
				}
				goto IL_00ef;
			__obf_state_189_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00ef;
			__obf_state_189_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MacroInputNode>)(new MacroInputNodeFormatter()));
				goto IL_0090;
			__obf_state_189_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<MacroInputNode[]>)(new ArrayFormatter<MacroInputNode>()));
					goto IL_007a;
				}
			IL_00ef:
				goto __obf_state_189_4;
			IL_0090:
				goto __obf_state_189_2;
			IL_007a:
				goto __obf_state_189_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MacroInputNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			ListFormatter.SerializePackable(ref writer, value.inputDefinitions);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref MacroInputNode? value)
		{
			int num = 18;
			List<DynamicParameterDefinition> list = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			string text2 = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					value._tag = text2;
					goto IL_02cf;
				case 10:
					value.inputDefinitions = list;
					return;
				case 0:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0276;
				case 37:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_07f6;
				case 31:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0593;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_0759;
				case 9:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 35;
						break;
					}
					goto IL_077e;
				case 19:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.inputDefinitions;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<DynamicParameterDefinition?>?*)((UIntPtr)(&list)));
					goto IL_0734;
				case 16:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 44;
						break;
					}
					goto IL_077e;
				case 13:
					value._UID = uID;
					goto IL_07f6;
				case 25:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_077e;
				case 26:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0702;
				case 45:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 25;
						break;
					}
					goto IL_077e;
				case 50:
					num = ((value == null) ? 54 : 47);
					break;
				case 12:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_029b;
				case 38:
					value._name = text;
					goto IL_0276;
				case 52:
					value._ID = iD;
					goto IL_0282;
				case 5:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0759;
				case 48:
					if (5 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0282;
				case 36:
					value._UID = uID;
					goto IL_03c4;
				case 4:
					if (value == null)
					{
						goto IL_015e;
					}
					goto IL_0734;
				case 33:
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<DynamicParameterDefinition?>?*)((UIntPtr)(&list)));
					_ = 7;
					goto IL_077e;
				case 53:
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<DynamicParameterDefinition?>?*)((UIntPtr)(&list)));
					if (b != 7)
					{
					}
					goto IL_077e;
				case 20:
					value._ID = iD;
					goto IL_0702;
				case 46:
					value = new MacroInputNode();
					num = (MemoryPackSerializer.release ? 41 : 37);
					break;
				case 24:
					value._grouptag = grouptag;
					goto IL_084c;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 40;
					}
					else
					{
						num = 7;
					}
					break;
				case 11:
					value._name = text;
					goto IL_06f6;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(MacroInputNode)), ((b2)), ((b)));
					return;
				case 43:
					if (7 <= b)
					{
						num = 10;
						break;
					}
					return;
				case 7:
					value = null;
					return;
				case 32:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 55:
					num = ((value != null) ? 19 : 28);
					break;
				case 6:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_066e;
				case 17:
					if (4 <= b)
					{
						num = 8;
						break;
					}
					goto IL_02cf;
				case 41:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_03c4;
				case 28:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ListFormatter.DeserializePackable<DynamicParameterDefinition>(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)));
					goto IL_015e;
				case 3:
					num = ((b <= b2) ? 50 : 14);
					break;
				case 15:
					value.inputDefinitions = list;
					return;
				case 35:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_077e;
				case 30:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.inputDefinitions = list;
					return;
				case 40:
					b2 = (byte)num2;
					num = ((b == b2) ? 55 : 3);
					break;
				case 39:
					value._tag = text2;
					goto IL_029b;
				case 21:
					value._inputPortValues = inputPortValues;
					goto IL_066e;
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 34;
						break;
					}
					goto IL_077e;
				case 29:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_06f6;
				case 42:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_077e;
				case 51:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					goto IL_084c;
				case 27:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 1;
						break;
					}
					goto IL_077e;
				case 34:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 53;
						break;
					}
					goto IL_077e;
				case 54:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					list = null;
					goto IL_036e;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_077e;
				case 44:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_077e;
				case 47:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.inputDefinitions;
					goto IL_036e;
				case 49:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_077e;
				case 23:
					{
						value._grouptag = grouptag;
						goto IL_0593;
					}
					IL_03c4:
					num = 0;
					break;
					IL_036e:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 45 : 16);
						break;
					}
					goto IL_077e;
					IL_0759:
					num = 32;
					break;
					IL_0282:
					num = 6;
					break;
					IL_029b:
					num = 26;
					break;
					IL_0593:
					num = 17;
					break;
					IL_07f6:
					num = 29;
					break;
					IL_0702:
					num = 5;
					break;
					IL_066e:
					num = 43;
					break;
					IL_06f6:
					num = 31;
					break;
					IL_02cf:
					num = 48;
					break;
					IL_0276:
					num = 51;
					break;
					IL_0734:
					num = 30;
					break;
					IL_084c:
					num = 12;
					break;
					IL_077e:
					num = 4;
					break;
					IL_015e:
					num = 46;
					break;
				}
			}
		}
	}
}
