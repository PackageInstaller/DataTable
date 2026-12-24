namespace Game.Base.UniScript.FlowCanvas.Macros
{
	[DoNotList]
	[Color("ffe4e1", "eed9a7")]
	[HasRefreshButton]
	[DropReferenceType(typeof(Macro))]
	[MemoryPackable(GenerateType.Object)]
	public class MacroNodeWrapper : FlowNode, IGraphAssignable, IGraphElement, IUpdatable, ILateUpdatable, ISavable, IMemoryPackable<MacroNodeWrapper>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MacroNodeWrapperFormatter : MemoryPackFormatter<MacroNodeWrapper>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MacroNodeWrapper value)
			{
				MacroNodeWrapper.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref MacroNodeWrapper value)
			{
				MacroNodeWrapper.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(MacroNodeWrapper?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass28_0
		{
			public Macro target;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass28_1
		{
			public DynamicParameterDefinition defIn;

			public <>c__DisplayClass28_0 CS$<>8__locals1;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					((Macro)(CS$<>8__locals1.target)).entry.entryActionMap[((DynamicParameterDefinition)(defIn)).ID](f);
					return;
				}
				TraceRt.E0((520317246));
				goto IL_0040;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass28_2
		{
			public DynamicParameterDefinition defOut;

			public <>c__DisplayClass28_0 CS$<>8__locals2;

			internal object <RegisterPorts>b__1()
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
					return ((Macro)(CS$<>8__locals2.target)).exit.exitFunctionMap[((DynamicParameterDefinition)(defOut)).ID]();
				}
				TraceRt.E0((341697971));
				goto IL_0021;
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("_macroId")]
		[JsonPrintToCSharp("_macroLoaded", "GameCfg/Macro/")]
		public int _macroId;

		private Macro _currentInstance;

		public Macro _macroLoaded;

		public string MacroAssetPath => UniScriptPath.GetMacroGraphPath((_macroId), (((byte)(0))) != 0);

		public override string name
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (((MacroNodeWrapper)(this)).macro == null)
						{
							return "No Macro";
						}
						break;
					case 1:
						return ((MacroNodeWrapper)(this)).macro.name;
					}
					num = 1;
				}
			}
		}

		public Macro macro
		{
			get
			{
				return _macroLoaded;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_000b;
				}
				goto IL_005e;
				IL_005e:
				num = 7;
				goto IL_000b;
				IL_000b:
				MacroNodeWrapper macroNodeWrapper2 = default;
				int num3 = default;
				Macro macro2 = default;
				MacroNodeWrapper macroNodeWrapper6 = default;
				MacroNodeWrapper macroNodeWrapper4 = default;
				int num5 = default;
				while (true)
				{
					MacroNodeWrapper macroNodeWrapper5;
					Macro macro;
					MacroNodeWrapper macroNodeWrapper3;
					int num4;
					MacroNodeWrapper macroNodeWrapper;
					int num2;
					switch (num)
					{
					case 9:
						macroNodeWrapper2._macroId = num3;
						return;
					case 2:
						macroNodeWrapper5 = this;
						macro = value;
						if (TraceRt.On)
						{
							macro2 = macro;
							macroNodeWrapper6 = macroNodeWrapper5;
							num = 1;
							continue;
						}
						goto IL_018e;
					case 4:
						macroNodeWrapper3 = macroNodeWrapper4;
						num4 = TraceRt.WI((num5), (51410247));
						goto IL_01a9;
					case 5:
						macroNodeWrapper4._macroId = num5;
						((FlowNode)(this)).GatherPorts();
						return;
					case 7:
						if (_macroLoaded != value)
						{
							num = 2;
							continue;
						}
						return;
					case 6:
						macroNodeWrapper = macroNodeWrapper2;
						num2 = TraceRt.WI((num3), (55119626));
						goto IL_01c6;
					case 10:
						macroNodeWrapper6._macroLoaded = macro2;
						((Graph)(_macroLoaded)).parentGraph = (Graph)(((Node)(this)).graph);
						num = ((value != null) ? 0 : 8);
						continue;
					case 0:
						macroNodeWrapper3 = this;
						num4 = ((Graph)(value)).graphId;
						if (TraceRt.On)
						{
							num5 = num4;
							macroNodeWrapper4 = macroNodeWrapper3;
							num = 4;
							continue;
						}
						goto IL_01a9;
					case 1:
						macroNodeWrapper5 = macroNodeWrapper6;
						macro = macro2;
						TraceRt.WO((macro), (261230152));
						goto IL_018e;
					case 8:
						{
							macroNodeWrapper = this;
							num2 = ExprUtility.Multiply((-1691519837), (0));
							if (TraceRt.On)
							{
								num3 = num2;
								macroNodeWrapper2 = macroNodeWrapper;
								num = 6;
								continue;
							}
							goto IL_01c6;
						}
						IL_01a9:
						num5 = num4;
						macroNodeWrapper4 = macroNodeWrapper3;
						num = 5;
						continue;
						IL_01c6:
						num3 = num2;
						macroNodeWrapper2 = macroNodeWrapper;
						num = 9;
						continue;
						IL_018e:
						macro2 = macro;
						macroNodeWrapper6 = macroNodeWrapper5;
						num = 10;
						continue;
					}
					break;
				}
				TraceRt.E0((259687365));
				goto IL_005e;
			}
		}

		Graph IGraphAssignable.subGraph
		{
			get
			{
				return ((MacroNodeWrapper)(this)).macro;
			}
			set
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
					((MacroNodeWrapper)(this)).macro = (Macro)((Macro)value);
					return;
				}
				TraceRt.E0((58068788));
				goto IL_003a;
			}
		}

		Graph IGraphAssignable.currentInstance
		{
			get
			{
				return _currentInstance;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0073;
				IL_0073:
				num = 0;
				goto IL_0008;
				IL_0008:
				Macro macro = default;
				MacroNodeWrapper macroNodeWrapper = default;
				while (true)
				{
					MacroNodeWrapper macroNodeWrapper2;
					Macro macro2;
					switch (num)
					{
					case 0:
						macroNodeWrapper2 = this;
						macro2 = (Macro)value;
						if (TraceRt.On)
						{
							macro = macro2;
							macroNodeWrapper = macroNodeWrapper2;
							num = 1;
							continue;
						}
						goto IL_0085;
					case 1:
						macroNodeWrapper2 = macroNodeWrapper;
						macro2 = macro;
						TraceRt.WO((macro2), (77713456));
						goto IL_0085;
					case 2:
						{
							macroNodeWrapper._currentInstance = macro;
							return;
						}
						IL_0085:
						macro = macro2;
						macroNodeWrapper = macroNodeWrapper2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((345763236));
				goto IL_0073;
			}
		}

		List<BBMappingParameter> IGraphAssignable.variablesMap
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		BBParameter IGraphAssignable.subGraphParameter => null;

		Dictionary<Graph, Graph> IGraphAssignable.instances
		{
			get
			{
				int num = 0;
				Dictionary<Graph, Graph> dictionary = default;
				Dictionary<Graph, Graph> dictionary2 = default;
				Macro macro = default;
				Macro macro2 = default;
				while (true)
				{
					Dictionary<Graph, Graph> dictionary3;
					Dictionary<Graph, Graph> dictionary4;
					Macro macro3;
					Macro macro4;
					switch (num)
					{
					case 1:
						dictionary3 = dictionary;
						dictionary4 = dictionary2;
						macro3 = macro;
						macro4 = macro2;
						TraceRt.WS((ExprUtility.Xor((-1409558598), (-1214966677))));
						goto IL_006f;
					default:
						dictionary3 = new Dictionary<Graph, Graph>();
						dictionary4 = dictionary3;
						macro3 = _currentInstance;
						macro4 = _currentInstance;
						if (TraceRt.On)
						{
							macro2 = macro4;
							macro = macro3;
							dictionary2 = dictionary4;
							dictionary = dictionary3;
							num = 1;
							break;
						}
						goto IL_006f;
					case 2:
						{
							Dictionary<Graph, Graph> result = dictionary;
							dictionary2[macro] = macro2;
							return result;
						}
						IL_006f:
						macro2 = macro4;
						macro = macro3;
						dictionary2 = dictionary4;
						dictionary = dictionary3;
						num = 2;
						break;
					}
				}
			}
			set
			{
				throw new Exception("Should have not been called");
			}
		}

		public void MakeInstance()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0090;
			IL_0090:
			num = 6;
			goto IL_000b;
			IL_000b:
			MacroNodeWrapper macroNodeWrapper4 = default;
			Macro macro4 = default;
			Macro macro2 = default;
			MacroNodeWrapper macroNodeWrapper2 = default;
			while (true)
			{
				MacroNodeWrapper macroNodeWrapper;
				Macro macro;
				MacroNodeWrapper macroNodeWrapper3;
				Macro macro3;
				switch (num)
				{
				case 1:
					macroNodeWrapper4._currentInstance = macro4;
					macroNodeWrapper = this;
					macro = _currentInstance;
					if (TraceRt.On)
					{
						macro2 = macro;
						macroNodeWrapper2 = macroNodeWrapper;
						num = 2;
						continue;
					}
					goto IL_0149;
				case 6:
					if (_currentInstance == null)
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					if (((MacroNodeWrapper)(this)).macro != null)
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					macroNodeWrapper2._macroLoaded = macro2;
					((FlowNode)(this)).GatherPorts();
					return;
				case 0:
					macroNodeWrapper3 = this;
					macro3 = Graph.Clone((Macro)(((MacroNodeWrapper)(this)).macro), (Graph)(((Node)(this)).graph));
					if (TraceRt.On)
					{
						macro4 = macro3;
						macroNodeWrapper4 = macroNodeWrapper3;
						num = 7;
						continue;
					}
					goto IL_012e;
				case 7:
					macroNodeWrapper3 = macroNodeWrapper4;
					macro3 = macro4;
					TraceRt.WO((macro3), (64123946));
					goto IL_012e;
				case 2:
					{
						macroNodeWrapper = macroNodeWrapper2;
						macro = macro2;
						TraceRt.WO((macro), (399192144));
						goto IL_0149;
					}
					IL_0149:
					macro2 = macro;
					macroNodeWrapper2 = macroNodeWrapper;
					num = 4;
					continue;
					IL_012e:
					macro4 = macro3;
					macroNodeWrapper4 = macroNodeWrapper3;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((378523738));
			goto IL_0090;
		}

		void IUpdatable.Update()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					((Graph)(_currentInstance)).UpdateGraph((((Graph)(((Node)(this)).graph)).deltaTime));
					return;
				case 0:
					if (_currentInstance != null)
					{
						goto IL_0056;
					}
					return;
				}
				break;
				IL_0056:
				num = 2;
			}
			TraceRt.E0((422534662));
			goto IL_001c;
		}

		public void LateUpdate()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((Graph)(_currentInstance)).OnGraphLateUpdate();
					return;
				case 2:
					if (_currentInstance != null)
					{
						goto IL_0047;
					}
					return;
				}
				break;
				IL_0047:
				num = 0;
			}
			TraceRt.E0((275347938));
			goto IL_001c;
		}

		public override void OnValidate(Graph flowGraph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_macroLoaded != null)
					{
						num = 0;
						continue;
					}
					goto IL_0029;
				case 0:
					((Graph)(_macroLoaded)).parentGraph = (Graph)(((Node)(this)).graph);
					((Graph)(_macroLoaded)).Validate();
					goto IL_0029;
				case 3:
					{
						((FlowNode)(this)).OnValidate((Graph)(flowGraph));
						return;
					}
					IL_0029:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((378486535));
			goto IL_0039;
		}

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_0479;
			IL_0479:
			num = 12;
			goto IL_000c;
			IL_000c:
			Dictionary<string, ValueHandlerObject> dictionary2 = default;
			object obj9 = default;
			ValueHandlerObject valueHandlerObject = default;
			<>c__DisplayClass28_1 obj6 = default;
			<>c__DisplayClass28_0 obj3 = default;
			int num3 = default;
			<>c__DisplayClass28_0 obj4 = default;
			Macro target = default;
			<>c__DisplayClass28_0 obj8 = default;
			Dictionary<string, FlowHandler> dictionary = default;
			object obj = default;
			FlowHandler flowHandler = default;
			int num2 = default;
			<>c__DisplayClass28_2 obj2 = default;
			while (true)
			{
				Dictionary<string, ValueHandlerObject> dictionary4;
				object obj11;
				ValueHandlerObject valueHandlerObject2;
				<>c__DisplayClass28_0 obj5;
				Macro macro;
				Dictionary<string, FlowHandler> dictionary3;
				object obj10;
				FlowHandler flowHandler2;
				switch (num)
				{
				case 7:
					dictionary4 = dictionary2;
					obj11 = obj9;
					valueHandlerObject2 = valueHandlerObject;
					TraceRt.WS((ExprUtility.Xor((450078085), (531789463))));
					goto IL_0571;
				case 6:
					obj6 = new <>c__DisplayClass28_1();
					obj6.CS$<>8__locals1 = obj3;
					obj6.defIn = ((Macro)(obj6.CS$<>8__locals1.target)).entry.inputDefinitions[num3];
					num = ((!(((DynamicParameterDefinition)(obj6.defIn)).type == typeof(Flow))) ? 10 : 22);
					continue;
				case 0:
					if (((Macro)(obj3.target)).entry != null)
					{
						num = 16;
						continue;
					}
					return;
				case 21:
					obj4.target = target;
					if (obj3.target != null)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					dictionary2[(string)obj9] = valueHandlerObject;
					goto IL_03d6;
				case 16:
					if (((Macro)(obj3.target)).exit == null)
					{
						return;
					}
					num = 5;
					continue;
				case 3:
					obj5 = obj8;
					macro = ((MacroNodeWrapper)(this)).macro;
					goto IL_054f;
				case 19:
					dictionary3 = dictionary;
					obj10 = obj;
					flowHandler2 = flowHandler;
					TraceRt.WS((ExprUtility.Xor((1628780757), (2091211799))));
					goto IL_0595;
				case 11:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_007d;
				case 10:
					dictionary4 = ((Macro)(obj6.CS$<>8__locals1.target)).entry.entryFunctionMap;
					obj11 = ((DynamicParameterDefinition)(obj6.defIn)).ID;
					valueHandlerObject2 = ((FlowNode)(this)).AddValueInput((string)(((DynamicParameterDefinition)(obj6.defIn)).name), (Type)(((DynamicParameterDefinition)(obj6.defIn)).type), (string)(((DynamicParameterDefinition)(obj6.defIn)).ID)).GetObjectValue;
					if (TraceRt.On)
					{
						valueHandlerObject = valueHandlerObject2;
						obj9 = obj11;
						dictionary2 = dictionary4;
						num = 7;
						continue;
					}
					goto IL_0571;
				case 9:
					if (num2 >= ((Macro)(obj3.target)).exit.outputDefinitions.Count)
					{
						return;
					}
					num = 15;
					continue;
				case 4:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0074;
				case 13:
					((FlowNode)(this)).AddValueOutput((string)(((DynamicParameterDefinition)(obj2.defOut)).name), (Type)(((DynamicParameterDefinition)(obj2.defOut)).type), (ValueHandlerObject)(new ValueHandlerObject(obj2.<RegisterPorts>b__1)), (string)(((DynamicParameterDefinition)(obj2.defOut)).ID));
					goto IL_041f;
				case 14:
					dictionary3 = ((Macro)(obj2.CS$<>8__locals2.target)).exit.exitActionMap;
					obj10 = ((DynamicParameterDefinition)(obj2.defOut)).ID;
					flowHandler2 = ((FlowNode)(this)).AddFlowOutput((string)(((DynamicParameterDefinition)(obj2.defOut)).name), (string)(((DynamicParameterDefinition)(obj2.defOut)).ID)).Call;
					if (TraceRt.On)
					{
						flowHandler = flowHandler2;
						obj = obj10;
						dictionary = dictionary3;
						num = 19;
						continue;
					}
					goto IL_0595;
				case 17:
					num2 = 0;
					goto IL_007d;
				case 18:
					obj5 = obj8;
					macro = _currentInstance;
					goto IL_054f;
				case 8:
					num = ((num3 >= ((Macro)(obj3.target)).entry.inputDefinitions.Count) ? 17 : 6);
					continue;
				case 12:
				{
					obj3 = new <>c__DisplayClass28_0();
					<>c__DisplayClass28_0 obj7 = obj3;
					if (_currentInstance == null)
					{
						obj8 = obj7;
						num = 3;
					}
					else
					{
						obj8 = obj7;
						num = 18;
					}
					continue;
				}
				case 22:
					((FlowNode)(this)).AddFlowInput((string)(((DynamicParameterDefinition)(obj6.defIn)).name), (FlowHandler)(new FlowHandler(obj6.<RegisterPorts>b__0)), (string)(((DynamicParameterDefinition)(obj6.defIn)).ID));
					goto IL_03d6;
				case 5:
					num3 = 0;
					goto IL_0074;
				case 15:
					obj2 = new <>c__DisplayClass28_2();
					obj2.CS$<>8__locals2 = obj3;
					obj2.defOut = ((Macro)(obj2.CS$<>8__locals2.target)).exit.outputDefinitions[num2];
					num = ((!(((DynamicParameterDefinition)(obj2.defOut)).type == typeof(Flow))) ? 13 : 14);
					continue;
				case 20:
					{
						dictionary[(string)obj] = flowHandler;
						goto IL_041f;
					}
					IL_054f:
					target = macro;
					obj4 = obj5;
					num = 21;
					continue;
					IL_03d6:
					num = 4;
					continue;
					IL_041f:
					num = 11;
					continue;
					IL_0074:
					num = 8;
					continue;
					IL_0571:
					valueHandlerObject = valueHandlerObject2;
					obj9 = obj11;
					dictionary2 = dictionary4;
					num = 1;
					continue;
					IL_007d:
					num = 9;
					continue;
					IL_0595:
					flowHandler = flowHandler2;
					obj = obj10;
					dictionary = dictionary3;
					num = 20;
					continue;
				}
				break;
			}
			TraceRt.E0((489907200));
			goto IL_0479;
		}

		public void LoadMacro()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 3;
			goto IL_0008;
			IL_0008:
			MacroNodeWrapper macroNodeWrapper2 = default;
			Macro macro2 = default;
			string text = default;
			while (true)
			{
				MacroNodeWrapper macroNodeWrapper;
				Macro macro;
				switch (num)
				{
				case 3:
					if (!SerializationContext.IsOffline)
					{
						num = 6;
						continue;
					}
					goto IL_00e6;
				case 2:
					macroNodeWrapper2._macroLoaded = macro2;
					if (_macroLoaded == null)
					{
						num = 5;
						continue;
					}
					goto IL_00e6;
				case 4:
					macroNodeWrapper = macroNodeWrapper2;
					macro = macro2;
					TraceRt.WO((macro), (ExprUtility.Multiply((1985532839), (-1642912260))));
					goto IL_012d;
				case 6:
					text = UniScriptPath.GetMacroGraphPath((_macroId), (((byte)(1))) != 0);
					macroNodeWrapper = this;
					macro = SerializeHelper.Deserialize<Macro>((string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (TraceRt.On)
					{
						macro2 = macro;
						macroNodeWrapper2 = macroNodeWrapper;
						num = 4;
						continue;
					}
					goto IL_012d;
				case 5:
					Log.Error((string)(ZString.Format((string)("资源未加载: {0}"), (string)(text))));
					return;
				case 1:
					{
						((Graph)(_macroLoaded)).parentGraph = (Graph)(((Node)(this)).graph);
						return;
					}
					IL_012d:
					macro2 = macro;
					macroNodeWrapper2 = macroNodeWrapper;
					num = 2;
					continue;
					IL_00e6:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((448983771));
			goto IL_002f;
		}

		public void StartMacro()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((Graph)(((MacroNodeWrapper)(this)).macro)).UpdateNodeBBFields();
				((Graph)(((MacroNodeWrapper)(this)).macro)).StartGraph((IUniAgent)(((Graph)(((Node)(this)).graph)).agent), (IBlackboard)(((Graph)(((Node)(this)).graph)).blackboard), (Graph.UpdateMode)(3), (Action<bool>)(null), (ETCancellationToken)(null), (((byte)(0))) != 0);
				return;
			}
			TraceRt.E0((28691323));
			goto IL_0020;
		}

		protected override void NodeBeforeSerialize()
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
				((MacroNodeWrapper)(this)).Save();
				return;
			}
			TraceRt.E0((432931112));
			goto IL_003a;
		}

		protected override void NodeOnAfterDeserialize()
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
				((MacroNodeWrapper)(this)).LoadMacro();
				return;
			}
			TraceRt.E0((145078711));
			goto IL_0029;
		}

		[MemoryPackOnSerializing]
		public void OnBeforeSerialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((MacroNodeWrapper)(this)).Save();
				return;
			}
			TraceRt.E0((18320259));
			goto IL_0020;
		}

		[MemoryPackOnDeserialized]
		public void OnAfterDeserialize()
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
				((MacroNodeWrapper)(this)).LoadMacro();
				return;
			}
			TraceRt.E0((901935204 ^ 0x3BD15DEF));
			goto IL_0029;
		}

		public void Save()
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E0((235887138));
			}
		}

		static MacroNodeWrapper()
		{
			MacroNodeWrapper.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_190_default;
			__obf_state_190_0:
				if (!MemoryPackFormatterProvider.IsRegistered<MacroNodeWrapper[]>())
				{
					goto __obf_state_190_4;
				}
				goto IL_0029;
			__obf_state_190_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MacroNodeWrapper>)(new MacroNodeWrapperFormatter()));
				goto IL_007f;
			__obf_state_190_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MacroNodeWrapper[]>)(new ArrayFormatter<MacroNodeWrapper>()));
				goto IL_0029;
			__obf_state_190_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_190_2;
				}
				return;
			__obf_state_190_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_190_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<MacroNodeWrapper>())
					{
						goto __obf_state_190_5;
					}
					goto IL_007f;
				}
			IL_0029:
				goto __obf_state_190_1;
			IL_007f:
				goto __obf_state_190_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MacroNodeWrapper? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			MacroNodeWrapper? obj = value;
			if (obj != null)
			{
				((MacroNodeWrapper)(obj)).OnBeforeSerialize();
			}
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
			writer.WriteUnmanaged(in value._macroId);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref MacroNodeWrapper? value)
		{
			int num = 47;
			byte b = default;
			int macroId = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int num2 = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			MacroNodeWrapper macroNodeWrapper = default;
			while (true)
			{
				switch (num)
				{
				case 49:
					return;
				case 31:
					num = ((value == null) ? 28 : 26);
					break;
				case 25:
					if (7 <= b)
					{
						num = 38;
						break;
					}
					goto IL_01c3;
				case 23:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_07b7;
				case 56:
					value._macroId = macroId;
					goto IL_01c3;
				case 16:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 19;
						break;
					}
					goto IL_096d;
				case 48:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&macroId)));
					_ = 7;
					goto IL_029f;
				case 17:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 51;
						break;
					}
					goto IL_029f;
				case 21:
					b2 = (byte)num2;
					num = ((b == b2) ? 7 : 22);
					break;
				case 4:
					if ((1) <= b)
					{
						num = 34;
						break;
					}
					goto IL_0808;
				case 12:
					value._name = text;
					goto IL_06fa;
				case 41:
					if (value != null)
					{
						goto IL_010f;
					}
					goto IL_03b0;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 45;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 21;
					break;
				case 18:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value._macroId = macroId;
					goto IL_01c3;
				case 45:
					value = null;
					goto IL_01c3;
				case 11:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					macroId = value._macroId;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&macroId)));
					goto IL_010f;
				case 10:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 40;
						break;
					}
					goto IL_029f;
				case 55:
					value._inputPortValues = inputPortValues;
					goto IL_04d6;
				case 19:
					value._tag = text2;
					goto IL_096d;
				case 53:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_029f;
				case 6:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 54;
						break;
					}
					goto IL_029f;
				case 33:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 50;
						break;
					}
					goto IL_029f;
				case 34:
					value._UID = uID;
					goto IL_0808;
				case 46:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0174;
				case 35:
				{
					MacroNodeWrapper? obj = value;
					if (obj == null)
					{
						macroNodeWrapper = obj;
						num = 49;
					}
					else
					{
						macroNodeWrapper = obj;
						num = 20;
					}
					break;
				}
				case 26:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					macroId = value._macroId;
					goto IL_043c;
				case 44:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_029f;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(MacroNodeWrapper)), ((b2)), ((b)));
					goto IL_01c3;
				case 2:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 13;
						break;
					}
					goto IL_04ec;
				case 43:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_06fa;
				case 29:
					value._ID = iD;
					goto IL_03e4;
				case 36:
					value._grouptag = grouptag;
					goto IL_0174;
				case 57:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_029f;
				case 52:
					value._grouptag = grouptag;
					goto IL_0725;
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_07b7;
				case 1:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_04d6;
				case 28:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					macroId = ExprUtility.Multiply((-1691519837), (0));
					goto IL_043c;
				case 22:
					num = ((b <= b2) ? 31 : 9);
					break;
				case 30:
					value._UID = uID;
					goto IL_090c;
				case 27:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 30;
						break;
					}
					goto IL_090c;
				case 7:
					num = ((value != null) ? 11 : 24);
					break;
				case 13:
					value._tag = text2;
					goto IL_04ec;
				case 15:
					value._name = text;
					goto IL_04a2;
				case 0:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_03e4;
				case 37:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 44;
						break;
					}
					goto IL_029f;
				case 14:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_04a2;
				case 54:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 53;
						break;
					}
					goto IL_029f;
				case 32:
					if (7 <= b)
					{
						num = 56;
						break;
					}
					goto IL_01c3;
				case 5:
					if (5 <= b)
					{
						num = 58;
						break;
					}
					goto IL_0234;
				case 39:
					value = new MacroNodeWrapper();
					num = (MemoryPackSerializer.release ? 4 : 27);
					break;
				case 42:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_029f;
				case 50:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 57;
						break;
					}
					goto IL_029f;
				case 24:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&macroId)));
					goto IL_03b0;
				case 38:
					value._macroId = macroId;
					goto IL_01c3;
				case 51:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&macroId)));
					if (b != 7)
					{
					}
					goto IL_029f;
				case 8:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0725;
				case 58:
					value._ID = iD;
					goto IL_0234;
				case 40:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_029f;
				case 20:
					{
						((MacroNodeWrapper)(macroNodeWrapper)).OnAfterDeserialize();
						return;
					}
					IL_04d6:
					num = 25;
					break;
					IL_0234:
					num = 23;
					break;
					IL_04a2:
					num = 46;
					break;
					IL_029f:
					num = 41;
					break;
					IL_090c:
					num = 14;
					break;
					IL_096d:
					num = 0;
					break;
					IL_0725:
					num = 16;
					break;
					IL_03e4:
					num = 1;
					break;
					IL_010f:
					num = 18;
					break;
					IL_03b0:
					num = 39;
					break;
					IL_04ec:
					num = 5;
					break;
					IL_043c:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 6 : 37);
						break;
					}
					goto IL_029f;
					IL_06fa:
					num = 8;
					break;
					IL_0808:
					num = 43;
					break;
					IL_01c3:
					num = 35;
					break;
					IL_0174:
					num = 2;
					break;
					IL_07b7:
					num = 32;
					break;
				}
			}
		}
	}
}
