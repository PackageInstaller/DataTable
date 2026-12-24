namespace Game.Base.UniScript.FlowCanvas.Macros
{
	[MemoryPackable(GenerateType.Object)]
	public class Macro : FlowGraph, IMemoryPackable<Macro>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MacroFormatter : MemoryPackFormatter<Macro>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Macro value)
			{
				Macro.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Macro value)
			{
				Macro.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Macro?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass12_0
		{
			public DynamicParameterDefinition def;

			internal bool <AddInputDefinition>b__0(DynamicParameterDefinition d)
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
					return ((DynamicParameterDefinition)(d)).ID == ((DynamicParameterDefinition)(def)).ID;
				}
				TraceRt.E0((103288844));
				goto IL_003a;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			public DynamicParameterDefinition def;

			internal bool <AddOutputDefinition>b__0(DynamicParameterDefinition d)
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
					return ((DynamicParameterDefinition)(d)).ID == ((DynamicParameterDefinition)(def)).ID;
				}
				TraceRt.E0((148420249));
				goto IL_003a;
			}
		}

		[NonSerialized]
		public static readonly string MacroPath;

		private MacroInputNode _entry;

		private MacroOutputNode _exit;

		public override bool allowBlackboardOverrides => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public MacroInputNode entry
		{
			get
			{
				int num = 0;
				MacroInputNode macroInputNode = default;
				Macro macro = default;
				while (true)
				{
					Macro macro2;
					MacroInputNode macroInputNode2;
					switch (num)
					{
					case 3:
						macro2 = this;
						macroInputNode2 = ((IEnumerable<MacroInputNode>)(((IEnumerable)(((Graph)(this)).allNodes)).OfType<MacroInputNode>())).FirstOrDefault();
						if (TraceRt.On)
						{
							macroInputNode = macroInputNode2;
							macro = macro2;
							num = 2;
							break;
						}
						goto IL_009d;
					case 4:
						macro._entry = macroInputNode;
						goto IL_0053;
					case 2:
						macro2 = macro;
						macroInputNode2 = macroInputNode;
						TraceRt.WO((macroInputNode2), (347358603));
						goto IL_009d;
					default:
						if (_entry == null)
						{
							num = 3;
							break;
						}
						goto IL_0053;
					case 1:
						{
							return _entry;
						}
						IL_009d:
						macroInputNode = macroInputNode2;
						macro = macro2;
						num = 4;
						break;
						IL_0053:
						num = 1;
						break;
					}
				}
			}
		}

		public MacroOutputNode exit
		{
			get
			{
				int num = 3;
				Macro macro2 = default;
				MacroOutputNode macroOutputNode2 = default;
				while (true)
				{
					Macro macro;
					MacroOutputNode macroOutputNode;
					switch (num)
					{
					default:
						if (_exit == null)
						{
							num = 4;
							break;
						}
						goto IL_0034;
					case 2:
						macro2._exit = macroOutputNode2;
						goto IL_0034;
					case 4:
						macro = this;
						macroOutputNode = ((IEnumerable<MacroOutputNode>)(((IEnumerable)(((Graph)(this)).allNodes)).OfType<MacroOutputNode>())).FirstOrDefault();
						if (TraceRt.On)
						{
							macroOutputNode2 = macroOutputNode;
							macro2 = macro;
							num = 1;
							break;
						}
						goto IL_0097;
					case 1:
						macro = macro2;
						macroOutputNode = macroOutputNode2;
						TraceRt.WO((macroOutputNode), (98062732));
						goto IL_0097;
					case 0:
						{
							return _exit;
						}
						IL_0034:
						num = 0;
						break;
						IL_0097:
						macroOutputNode2 = macroOutputNode;
						macro2 = macro;
						num = 2;
						break;
					}
				}
			}
		}

		public override bool UseBinary => (byte)(1) != 0;

		protected override void OnGraphValidate()
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_014a;
			IL_014a:
			num = 1;
			goto IL_000b;
			IL_000b:
			Macro macro7 = default;
			MacroInputNode macroInputNode2 = default;
			Macro macro5 = default;
			object obj4 = default;
			Macro macro = default;
			MacroOutputNode macroOutputNode = default;
			Macro macro3 = default;
			object obj2 = default;
			while (true)
			{
				Macro macro6;
				MacroInputNode macroInputNode;
				Macro macro4;
				object obj3;
				Macro macro8;
				MacroOutputNode macroOutputNode2;
				Macro macro2;
				object obj;
				switch (num)
				{
				case 4:
					macro6 = macro7;
					macroInputNode = macroInputNode2;
					TraceRt.WO((macroInputNode), (ExprUtility.Multiply((2085811759), (-1661700405))));
					goto IL_01b1;
				case 0:
					macro4 = macro5;
					obj3 = obj4;
					TraceRt.WO((obj3), (335484464));
					goto IL_0194;
				case 9:
					macro8 = macro;
					macroOutputNode2 = macroOutputNode;
					TraceRt.WO((macroOutputNode2), (419673970));
					goto IL_01cf;
				case 8:
					macro7._entry = macroInputNode2;
					macro8 = this;
					macroOutputNode2 = ((Macro)(this)).exit;
					if (TraceRt.On)
					{
						macroOutputNode = macroOutputNode2;
						macro = macro8;
						num = 9;
						continue;
					}
					goto IL_01cf;
				case 5:
					macro3._entry = (MacroInputNode)obj2;
					macro4 = this;
					obj3 = null;
					if (TraceRt.On)
					{
						obj4 = obj3;
						macro5 = macro4;
						num = 0;
						continue;
					}
					goto IL_0194;
				case 3:
					macro2 = macro3;
					obj = obj2;
					TraceRt.WO((obj), (290745895));
					goto IL_0179;
				case 2:
					macro5._exit = (MacroOutputNode)obj4;
					macro6 = this;
					macroInputNode = ((Macro)(this)).entry;
					if (TraceRt.On)
					{
						macroInputNode2 = macroInputNode;
						macro7 = macro6;
						num = 4;
						continue;
					}
					goto IL_01b1;
				case 1:
					((FlowGraph)(this)).OnGraphValidate();
					macro2 = this;
					obj = null;
					if (TraceRt.On)
					{
						obj2 = obj;
						macro3 = macro2;
						num = 3;
						continue;
					}
					goto IL_0179;
				case 7:
					{
						macro._exit = macroOutputNode;
						return;
					}
					IL_0194:
					obj4 = obj3;
					macro5 = macro4;
					num = 2;
					continue;
					IL_0179:
					obj2 = obj;
					macro3 = macro2;
					num = 5;
					continue;
					IL_01b1:
					macroInputNode2 = macroInputNode;
					macro7 = macro6;
					num = 8;
					continue;
					IL_01cf:
					macroOutputNode = macroOutputNode2;
					macro = macro8;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-877848634), (-1014053413))));
			goto IL_014a;
		}

		public Port AddInputDefinition(DynamicParameterDefinition def)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00ce;
			IL_00ce:
			num = 4;
			goto IL_0008;
			IL_0008:
			List<DynamicParameterDefinition> list = default;
			DynamicParameterDefinition dynamicParameterDefinition = default;
			<>c__DisplayClass12_0 obj = default;
			while (true)
			{
				List<DynamicParameterDefinition> list2;
				DynamicParameterDefinition dynamicParameterDefinition2;
				switch (num)
				{
				case 0:
					list2 = list;
					dynamicParameterDefinition2 = dynamicParameterDefinition;
					TraceRt.WS((214715214));
					goto IL_0128;
				case 1:
					list2 = ((Macro)(this)).entry.inputDefinitions;
					dynamicParameterDefinition2 = obj.def;
					if (TraceRt.On)
					{
						dynamicParameterDefinition = dynamicParameterDefinition2;
						list = list2;
						num = 0;
						continue;
					}
					goto IL_0128;
				case 4:
					obj = new <>c__DisplayClass12_0();
					obj.def = def;
					if (((Macro)(this)).entry.inputDefinitions.Find(obj.<AddInputDefinition>b__0) == null)
					{
						num = 1;
						continue;
					}
					return null;
				case 2:
					{
						list.Add(dynamicParameterDefinition);
						((FlowNode)(((Macro)(this)).entry)).GatherPorts();
						return ((FlowNode)(((Macro)(this)).entry)).GetOutputPort((string)(((DynamicParameterDefinition)(obj.def)).ID));
					}
					IL_0128:
					dynamicParameterDefinition = dynamicParameterDefinition2;
					list = list2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((351829476));
			goto IL_00ce;
		}

		public Port AddOutputDefinition(DynamicParameterDefinition def)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0084;
			IL_0084:
			num = 3;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass13_0 obj = default;
			List<DynamicParameterDefinition> list2 = default;
			DynamicParameterDefinition dynamicParameterDefinition2 = default;
			while (true)
			{
				List<DynamicParameterDefinition> list;
				DynamicParameterDefinition dynamicParameterDefinition;
				switch (num)
				{
				case 3:
					obj = new <>c__DisplayClass13_0();
					obj.def = def;
					if (((Macro)(this)).exit.outputDefinitions.Find(obj.<AddOutputDefinition>b__0) == null)
					{
						num = 2;
						continue;
					}
					return null;
				case 0:
					list = list2;
					dynamicParameterDefinition = dynamicParameterDefinition2;
					TraceRt.WS((2367886));
					goto IL_0122;
				case 4:
					list2.Add(dynamicParameterDefinition2);
					((FlowNode)(((Macro)(this)).exit)).GatherPorts();
					return ((FlowNode)(((Macro)(this)).exit)).GetInputPort((string)(((DynamicParameterDefinition)(obj.def)).ID));
				case 2:
					{
						list = ((Macro)(this)).exit.outputDefinitions;
						dynamicParameterDefinition = obj.def;
						if (TraceRt.On)
						{
							dynamicParameterDefinition2 = dynamicParameterDefinition;
							list2 = list;
							num = 0;
							continue;
						}
						goto IL_0122;
					}
					IL_0122:
					dynamicParameterDefinition2 = dynamicParameterDefinition;
					list2 = list;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((389947471));
			goto IL_0084;
		}

		public void SetValueInput<T>(string name, T value)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((13248191));
			}
			DynamicParameterDefinition dynamicParameterDefinition = ((IEnumerable<DynamicParameterDefinition>)(((Macro)(this)).entry.inputDefinitions)).FirstOrDefault((Func<DynamicParameterDefinition, bool>)((Func<DynamicParameterDefinition, bool>)((DynamicParameterDefinition d) => (((DynamicParameterDefinition)(d)).name == name) ? (((DynamicParameterDefinition)(d)).type == typeof(T)) : ((byte)(0) != 0))));
			if (dynamicParameterDefinition != null)
			{
				Dictionary<string, ValueHandlerObject> entryFunctionMap = ((Macro)(this)).entry.entryFunctionMap;
				string key = ((DynamicParameterDefinition)(dynamicParameterDefinition)).ID;
				ValueHandlerObject value2 = () => value;
				if (TraceRt.On)
				{
					TraceRt.WS((54475168));
				}
				entryFunctionMap[key] = value2;
			}
		}

		public void CallFlowInput(string name)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 0;
			goto IL_0008;
			IL_0008:
			DynamicParameterDefinition dynamicParameterDefinition = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					dynamicParameterDefinition = ((IEnumerable<DynamicParameterDefinition>)(((Macro)(this)).entry.inputDefinitions)).FirstOrDefault((Func<DynamicParameterDefinition, bool>)((Func<DynamicParameterDefinition, bool>)((DynamicParameterDefinition d) =>
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 1:
								return ((DynamicParameterDefinition)(d)).type == typeof(Flow);
							default:
								num2 = ((!(((DynamicParameterDefinition)(d)).name == name)) ? 0 : 1);
								break;
							case 0:
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							}
						}
					})));
					if (dynamicParameterDefinition != null)
					{
						goto IL_0079;
					}
					return;
				case 1:
					((Macro)(this)).entry.entryActionMap[((DynamicParameterDefinition)(dynamicParameterDefinition)).ID](default);
					return;
				}
				break;
				IL_0079:
				num = 1;
			}
			TraceRt.E0((333084242));
			goto IL_001c;
		}

		public T GetValueOutput<T>(string name)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((52421229));
			}
			DynamicParameterDefinition dynamicParameterDefinition = ((IEnumerable<DynamicParameterDefinition>)(((Macro)(this)).exit.outputDefinitions)).FirstOrDefault((Func<DynamicParameterDefinition, bool>)((Func<DynamicParameterDefinition, bool>)((DynamicParameterDefinition d) => (((DynamicParameterDefinition)(d)).name == name) ? (((DynamicParameterDefinition)(d)).type == typeof(T)) : ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0))));
			if (dynamicParameterDefinition == null)
			{
				return default;
			}
			return (T)((Macro)(this)).exit.exitFunctionMap[((DynamicParameterDefinition)(dynamicParameterDefinition)).ID]();
		}

		static Macro()
		{
			MacroPath = GameCfgPath.Key((string)("Macro")) + "/";
			Macro.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_188_default;
			__obf_state_188_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Macro[]>())
				{
					goto __obf_state_188_3;
				}
				return;
			__obf_state_188_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Macro>)(new MacroFormatter()));
				goto IL_005b;
			__obf_state_188_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Macro>())
				{
					goto __obf_state_188_1;
				}
				goto IL_005b;
			__obf_state_188_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Macro[]>)(new ArrayFormatter<Macro>()));
					return;
				}
			IL_005b:
				goto __obf_state_188_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Macro? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			Macro? obj = value;
			if (obj != null)
			{
				((Graph)(obj)).OnBeforeSerialize();
			}
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value.name);
			writer.WritePackable(in value._graphSource);
			writer.WriteUnmanaged(in value._graphId, in value._graphCurIndex, in value._nodeCurIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Macro? value)
		{
			int num = 38;
			byte b = default;
			int nodeCurIndex = default;
			int num2 = default;
			GraphSource graphSource = default;
			int graphCurIndex = default;
			byte b2 = default;
			Macro macro = default;
			int num3 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 42:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_034a;
				case 43:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					if (b != 5)
					{
					}
					goto IL_0595;
				case 40:
					value._graphId = num2;
					goto IL_0154;
				case 2:
					text = value.name;
					graphSource = value._graphSource;
					num2 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					goto IL_0585;
				case 0:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0387;
				case 3:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_0595;
				case 32:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					if (b != 4)
					{
						num = 43;
						break;
					}
					goto IL_0595;
				case 13:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0313;
				case 17:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					_ = 5;
					goto IL_0595;
				case 16:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_0712;
				case 46:
					value.name = text;
					goto IL_00f1;
				case 37:
					num = ((value != null) ? 36 : 4);
					break;
				case 28:
					value._graphCurIndex = graphCurIndex;
					goto IL_03d2;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_0595;
				case 20:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_0595;
				case 30:
					if (3 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0154;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					if (b != 4)
					{
						num = 17;
						break;
					}
					goto IL_0595;
				case 14:
					value = new Macro();
					num = (MemoryPackSerializer.release ? 42 : 6);
					break;
				case 8:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_03ea;
				case 15:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_00fd;
				case 18:
					value._graphCurIndex = graphCurIndex;
					goto IL_0387;
				case 11:
					num = ((b <= b2) ? 24 : 26);
					break;
				case 24:
					num = ((value != null) ? 2 : 35);
					break;
				case 21:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_0712;
				case 45:
				{
					Macro? obj = value;
					if (obj == null)
					{
						macro = obj;
						num = 29;
					}
					else
					{
						macro = obj;
						num = 34;
					}
					break;
				}
				case 29:
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 5 : 5);
						num = 25;
					}
					else
					{
						num = 12;
					}
					break;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_0595;
				case 33:
					value._graphId = num2;
					goto IL_0313;
				case 9:
					value.name = text;
					goto IL_034a;
				case 41:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					if (b != 2)
					{
						num = 44;
						break;
					}
					goto IL_0595;
				case 19:
					if (value != null)
					{
						goto IL_02ef;
					}
					goto IL_06d0;
				case 1:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0712;
				case 39:
					value._graphSource = graphSource;
					goto IL_03ea;
				case 4:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					graphSource = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<GraphSource>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&graphCurIndex)), out *(int*)((UIntPtr)(&nodeCurIndex)));
					goto IL_06d0;
				case 25:
					b2 = (byte)num3;
					num = ((b != b2) ? 11 : 37);
					break;
				case 10:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_03d2;
				case 12:
					value = null;
					goto IL_0712;
				case 36:
					text = value.name;
					graphSource = value._graphSource;
					num2 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					goto IL_02ef;
				case 5:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0712;
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Macro)), ((b2)), ((b)));
					goto IL_0712;
				case 6:
					if ((1) <= b)
					{
						num = 46;
						break;
					}
					goto IL_00f1;
				case 23:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_0595;
				case 35:
					text = null;
					graphSource = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					graphCurIndex = 0;
					nodeCurIndex = 0;
					goto IL_0585;
				case 31:
					value._graphSource = graphSource;
					goto IL_00fd;
				case 27:
					value.name = text;
					value._graphSource = graphSource;
					value._graphId = num2;
					value._graphCurIndex = graphCurIndex;
					value._nodeCurIndex = nodeCurIndex;
					goto IL_0712;
				case 34:
					{
						((Graph)(macro)).OnAfterMemoryPackDeserialize();
						return;
					}
					IL_0387:
					num = 1;
					break;
					IL_0585:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 23 : 20);
						break;
					}
					goto IL_0595;
					IL_02ef:
					num = 27;
					break;
					IL_06d0:
					num = 14;
					break;
					IL_03d2:
					num = 5;
					break;
					IL_0595:
					num = 19;
					break;
					IL_00f1:
					num = 15;
					break;
					IL_0712:
					num = 45;
					break;
					IL_034a:
					num = 8;
					break;
					IL_0313:
					num = 10;
					break;
					IL_00fd:
					num = 13;
					break;
					IL_03ea:
					num = 30;
					break;
					IL_0154:
					num = 0;
					break;
				}
			}
		}
	}
}
