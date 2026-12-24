namespace Game.Base.UniScript.FlowCanvas
{
	[Serializable]
	[GraphInfo(packageName = "FlowCanvas", docsURL = "https://flowcanvas.paradoxnotion.com/documentation/", resourcesURL = "https://flowcanvas.paradoxnotion.com/downloads/", forumsURL = "https://flowcanvas.paradoxnotion.com/forums-page/")]
	public abstract class FlowGraph : Graph
	{
		private List<IUpdatable> updatableNodes;

		private List<ILateUpdatable> lateUpdatableNodes;

		private List<MacroNodeWrapper> macroWrappers;

		private Dictionary<string, IInvokable> functions;

		private List<(FlowNode, IFlowHandlerUpdatable)> flowHandlerUpdatableNodes = new List<(FlowNode, IFlowHandlerUpdatable)>();

		public override Type baseNodeType => typeof(FlowNode);

		public override bool allowBlackboardOverrides => (byte)(1) != 0;

		public override bool requiresAgent => (byte)(0) != 0;

		public override bool requiresPrimeNode => (byte)(0) != 0;

		public override bool isTree => (byte)(0) != 0;

		public sealed override PlanarDirection flowDirection => (PlanarDirection)2;

		public override bool canAcceptVariableDrops => (byte)(1) != 0;

		public T CallFunction<T>(string name, params object[] args)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((151084592));
			}
			return (T)((FlowGraph)(this)).CallFunction((string)(name), (args));
		}

		public object CallFunction(string name, params object[] args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0065;
			IL_0065:
			num = 0;
			goto IL_0008;
			IL_0008:
			IInvokable value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.Assert(((((Graph)(this)).isRunning ? ((byte)1) : ((byte)0))) != 0, (string)("Trying to Execute Function but graph is not running"));
					value = null;
					if (functions.TryGetValue(name, out value))
					{
						goto IL_0075;
					}
					return null;
				case 1:
					return ((IInvokable)(value)).Invoke((args));
				}
				break;
				IL_0075:
				num = 1;
			}
			TraceRt.E0((176582338));
			goto IL_0065;
		}

		public void CallFunctionAsync(string name, Action<object> callback, params object[] args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			IInvokable value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.Assert(((((Graph)(this)).isRunning ? ((byte)1) : ((byte)0))) != 0, (string)("Trying to Execute Function but graph is not running"));
					value = null;
					if (functions.TryGetValue(name, out value))
					{
						goto IL_005b;
					}
					return;
				case 0:
					((IInvokable)(value)).InvokeAsync((Action<object>)(callback), (args));
					return;
				}
				break;
				IL_005b:
				num = 0;
			}
			TraceRt.E0((ExprUtility.Multiply((2001044141), (-157625025))));
			goto IL_001c;
		}

		protected override void OnGraphValidate()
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
				((Graph)(this)).OnGraphValidate();
				((FlowGraph)(this)).InitSecondPass();
				return;
			}
			TraceRt.E0((295496864));
			goto IL_002f;
		}

		protected unsafe override void OnGraphInitialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000c;
			}
			goto IL_0164;
			IL_0164:
			num = 16;
			goto IL_000c;
			IL_000c:
			FlowGraph flowGraph6 = default;
			List<ILateUpdatable> list4 = default;
			List<MacroNodeWrapper> list7 = default;
			FlowGraph flowGraph7 = default;
			FlowGraph flowGraph2 = default;
			List<IUpdatable> list2 = default;
			List<(FlowNode, IFlowHandlerUpdatable)> list13 = default;
			(FlowNode, IFlowHandlerUpdatable) tuple2 = default;
			int num2 = default;
			List<ILateUpdatable> list6 = default;
			ILateUpdatable lateUpdatable2 = default;
			List<IUpdatable> list11 = default;
			IUpdatable updatable = default;
			Node node = default;
			FlowGraph flowGraph4 = default;
			Dictionary<string, IInvokable> dictionary4 = default;
			IInvokable invokable = default;
			object obj = default;
			Dictionary<string, IInvokable> dictionary = default;
			MacroNodeWrapper macroNodeWrapper2 = default;
			List<MacroNodeWrapper> list10 = default;
			MacroNodeWrapper macroNodeWrapper3 = default;
			FlowNode flowNode = default;
			IFlowHandlerUpdatable flowHandlerUpdatable = default;
			AFlowNodeHandler aFlowNodeHandler = default;
			while (true)
			{
				FlowGraph flowGraph8;
				List<MacroNodeWrapper> list8;
				FlowGraph flowGraph;
				List<IUpdatable> list;
				List<ILateUpdatable> list5;
				ILateUpdatable lateUpdatable;
				FlowGraph flowGraph3;
				Dictionary<string, IInvokable> dictionary3;
				Dictionary<string, IInvokable> dictionary2;
				object obj2;
				IInvokable invokable2;
				List<IUpdatable> list14;
				IUpdatable updatable2;
				FlowGraph flowGraph5;
				List<ILateUpdatable> list3;
				List<MacroNodeWrapper> list9;
				MacroNodeWrapper macroNodeWrapper;
				List<(FlowNode, IFlowHandlerUpdatable)> list12;
				(FlowNode, IFlowHandlerUpdatable) tuple;
				switch (num)
				{
				case 23:
					flowGraph6.lateUpdatableNodes = list4;
					flowGraph8 = this;
					list8 = new List<MacroNodeWrapper>();
					if (TraceRt.On)
					{
						list7 = list8;
						flowGraph7 = flowGraph8;
						num = 6;
						continue;
					}
					goto IL_051e;
				case 17:
					flowGraph = flowGraph2;
					list = list2;
					TraceRt.WO((list), (64218441));
					goto IL_04de;
				case 28:
					list13.Add(tuple2);
					goto IL_0181;
				case 15:
					num2 += 1;
					goto IL_0130;
				case 29:
					list6.Add(lateUpdatable2);
					goto IL_04c2;
				case 25:
					list11.Add(updatable);
					goto IL_0300;
				case 21:
					list5 = lateUpdatableNodes;
					lateUpdatable = (ILateUpdatable)node;
					if (TraceRt.On)
					{
						lateUpdatable2 = lateUpdatable;
						list6 = list5;
						num = 9;
						continue;
					}
					goto IL_059e;
				case 12:
					flowGraph3 = flowGraph4;
					dictionary3 = dictionary4;
					TraceRt.WO((dictionary3), (406048034));
					goto IL_053e;
				case 24:
				{
					IInvokable invokable3 = (IInvokable)node;
					dictionary2 = functions;
					obj2 = ((IInvokable)(invokable3)).GetInvocationID();
					invokable2 = invokable3;
					if (TraceRt.On)
					{
						invokable = invokable2;
						obj = obj2;
						dictionary = dictionary2;
						num = 22;
						continue;
					}
					goto IL_05c0;
				}
				case 10:
					num = ((num2 < ((Graph)(this)).allNodes.Count) ? 31 : 27);
					continue;
				case 26:
					list14 = updatableNodes;
					updatable2 = (IUpdatable)node;
					if (TraceRt.On)
					{
						updatable = updatable2;
						list11 = list14;
						num = 18;
						continue;
					}
					goto IL_057e;
				case 3:
					if (node is IUpdatable)
					{
						num = 26;
						continue;
					}
					goto IL_0300;
				case 9:
					list5 = list6;
					lateUpdatable = lateUpdatable2;
					TraceRt.WS((17629700));
					goto IL_059e;
				case 2:
					flowGraph7.macroWrappers = list7;
					flowGraph3 = this;
					dictionary3 = new Dictionary<string, IInvokable>(StringComparer.Ordinal);
					if (TraceRt.On)
					{
						dictionary4 = dictionary3;
						flowGraph4 = flowGraph3;
						num = 12;
						continue;
					}
					goto IL_053e;
				case 18:
					list14 = list11;
					updatable2 = updatable;
					TraceRt.WS((176357688));
					goto IL_057e;
				case 4:
					flowGraph5 = flowGraph6;
					list3 = list4;
					TraceRt.WO((list3), (142262826));
					goto IL_04fe;
				case 22:
					dictionary2 = dictionary;
					obj2 = obj;
					invokable2 = invokable;
					TraceRt.WS((0x77FD3862 ^ 1811459643));
					goto IL_05c0;
				case 6:
					flowGraph8 = flowGraph7;
					list8 = list7;
					TraceRt.WO((list8), (219604866));
					goto IL_051e;
				case 14:
					macroNodeWrapper2 = (MacroNodeWrapper)node;
					if (((MacroNodeWrapper)(macroNodeWrapper2)).macro != null)
					{
						num = 30;
						continue;
					}
					goto IL_01cd;
				case 5:
					list9 = list10;
					macroNodeWrapper = macroNodeWrapper3;
					TraceRt.WS((2010358740 ^ 0x684B7E8F));
					goto IL_055e;
				case 0:
					list12 = flowHandlerUpdatableNodes;
					tuple = (flowNode, flowHandlerUpdatable);
					if (TraceRt.On)
					{
						tuple2 = tuple;
						list13 = list12;
						num = 1;
						continue;
					}
					goto IL_05e2;
				case 1:
					list12 = list13;
					tuple = tuple2;
					TraceRt.WS((193680886));
					goto IL_05e2;
				case 35:
					flowNode = node as FlowNode;
					if (flowNode != null)
					{
						num = 7;
						continue;
					}
					goto IL_0181;
				case 32:
					flowGraph4.functions = dictionary4;
					num2 = 0;
					goto IL_0130;
				case 11:
					if (node is IInvokable)
					{
						num = 24;
						continue;
					}
					goto IL_014a;
				case 33:
					list10.Add(macroNodeWrapper3);
					((MacroNodeWrapper)(macroNodeWrapper2)).MakeInstance();
					goto IL_01cd;
				case 34:
					flowHandlerUpdatable = aFlowNodeHandler as IFlowHandlerUpdatable;
					if (flowHandlerUpdatable != null)
					{
						num = 0;
						continue;
					}
					goto IL_0181;
				case 30:
					list9 = macroWrappers;
					macroNodeWrapper = macroNodeWrapper2;
					if (TraceRt.On)
					{
						macroNodeWrapper3 = macroNodeWrapper;
						list10 = list9;
						num = 5;
						continue;
					}
					goto IL_055e;
				case 20:
					dictionary[(string)obj] = invokable;
					goto IL_014a;
				case 7:
					if (((Node)(flowNode)).TryGetHandler(out *(AFlowNodeHandler*)((UIntPtr)(&aFlowNodeHandler))))
					{
						num = 34;
						continue;
					}
					goto IL_0181;
				case 31:
					node = ((Graph)(this)).allNodes[num2];
					if (node is MacroNodeWrapper)
					{
						num = 14;
						continue;
					}
					goto IL_01cd;
				case 19:
					flowGraph2.updatableNodes = list2;
					flowGraph5 = this;
					list3 = new List<ILateUpdatable>();
					if (TraceRt.On)
					{
						list4 = list3;
						flowGraph6 = flowGraph5;
						num = 4;
						continue;
					}
					goto IL_04fe;
				case 16:
					flowGraph = this;
					list = new List<IUpdatable>();
					if (TraceRt.On)
					{
						list2 = list;
						flowGraph2 = flowGraph;
						num = 17;
						continue;
					}
					goto IL_04de;
				case 13:
					if (node is ILateUpdatable)
					{
						num = 21;
						continue;
					}
					goto IL_04c2;
				case 27:
					{
						((FlowGraph)(this)).InitSecondPass();
						return;
					}
					IL_05c0:
					invokable = invokable2;
					obj = obj2;
					dictionary = dictionary2;
					num = 20;
					continue;
					IL_053e:
					dictionary4 = dictionary3;
					flowGraph4 = flowGraph3;
					num = 32;
					continue;
					IL_051e:
					list7 = list8;
					flowGraph7 = flowGraph8;
					num = 2;
					continue;
					IL_059e:
					lateUpdatable2 = lateUpdatable;
					list6 = list5;
					num = 29;
					continue;
					IL_0300:
					num = 13;
					continue;
					IL_014a:
					num = 35;
					continue;
					IL_04c2:
					num = 11;
					continue;
					IL_05e2:
					tuple2 = tuple;
					list13 = list12;
					num = 28;
					continue;
					IL_055e:
					macroNodeWrapper3 = macroNodeWrapper;
					list10 = list9;
					num = 33;
					continue;
					IL_01cd:
					num = 3;
					continue;
					IL_04fe:
					list4 = list3;
					flowGraph6 = flowGraph5;
					num = 23;
					continue;
					IL_0130:
					num = 10;
					continue;
					IL_0181:
					num = 15;
					continue;
					IL_057e:
					updatable = updatable2;
					list11 = list14;
					num = 25;
					continue;
					IL_04de:
					list2 = list;
					flowGraph2 = flowGraph;
					num = 19;
					continue;
				}
				break;
			}
			TraceRt.E0((240881632));
			goto IL_0164;
		}

		private void InitSecondPass()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00e1;
			IL_00e1:
			num = 0;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_003e;
				case 1:
					num2 += 1;
					goto IL_003e;
				case 5:
					if (((Graph)(this)).allNodes[num2] is FlowNode)
					{
						num = 2;
						continue;
					}
					goto IL_00ca;
				case 3:
					if (num2 < ((Graph)(this)).allNodes.Count)
					{
						num = 5;
						continue;
					}
					return;
				case 2:
					{
						((FlowNode)((FlowNode)((Graph)(this)).allNodes[num2])).BindPorts();
						goto IL_00ca;
					}
					IL_003e:
					num = 3;
					continue;
					IL_00ca:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1789952271), (-1793410673))));
			goto IL_00e1;
		}

		protected override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00a0;
			IL_00a0:
			num = 1;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			MacroNodeWrapper macroNodeWrapper = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += 1;
					goto IL_00e3;
				case 1:
					num2 = 0;
					goto IL_00e3;
				case 4:
					macroNodeWrapper = macroWrappers[num2];
					if (((MacroNodeWrapper)(macroNodeWrapper)).macro != null)
					{
						num = 5;
						continue;
					}
					goto IL_00cb;
				case 3:
					if (num2 < macroWrappers.Count)
					{
						num = 4;
						continue;
					}
					return;
				case 5:
					{
						((MacroNodeWrapper)(macroNodeWrapper)).StartMacro();
						goto IL_00cb;
					}
					IL_00e3:
					num = 3;
					continue;
					IL_00cb:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1645766294), (-2092563637))));
			goto IL_00a0;
		}

		protected override void OnGraphUpdate()
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0158;
			IL_0158:
			num = 8;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
				{
					(FlowNode, IFlowHandlerUpdatable) tuple = flowHandlerUpdatableNodes[num3];
					var (flowNode, _) = tuple;
					((IFlowHandlerUpdatable)(tuple.Item2)).Update((Node)(flowNode));
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0113;
				}
				case 10:
					if (num3 >= flowHandlerUpdatableNodes.Count)
					{
						return;
					}
					num = 7;
					continue;
				case 9:
					if (updatableNodes.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					goto IL_0142;
				case 2:
					if (flowHandlerUpdatableNodes.Count > 0)
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					num3 = 0;
					goto IL_0113;
				case 4:
					if (flowHandlerUpdatableNodes != null)
					{
						num = 2;
						continue;
					}
					return;
				case 8:
					if (updatableNodes != null)
					{
						num = 9;
						continue;
					}
					goto IL_0142;
				case 3:
					num2 = 0;
					goto IL_0042;
				case 1:
					((IUpdatable)(updatableNodes[num2])).Update();
					num2 += 1;
					goto IL_0042;
				case 0:
					{
						if (num2 < updatableNodes.Count)
						{
							num = 1;
							continue;
						}
						goto IL_0142;
					}
					IL_0042:
					num = 0;
					continue;
					IL_0142:
					num = 4;
					continue;
					IL_0113:
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((2055144081), (-369220665))));
			goto IL_0158;
		}

		public override void OnGraphLateUpdate()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0087;
			IL_0087:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (lateUpdatableNodes != null)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					num2 = 0;
					goto IL_00e8;
				case 1:
					if (lateUpdatableNodes.Count > 0)
					{
						num = 2;
						continue;
					}
					return;
				case 5:
					if (num2 < lateUpdatableNodes.Count)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					{
						((ILateUpdatable)(lateUpdatableNodes[num2])).LateUpdate();
						num2 += 1;
						goto IL_00e8;
					}
					IL_00e8:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((99294867));
			goto IL_0087;
		}

		protected override void OnGraphStoped()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0052;
			IL_0052:
			num = 6;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			MacroNodeWrapper macroNodeWrapper = default;
			Node node = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num2 >= ((Graph)(this)).allNodes.Count)
					{
						return;
					}
					num = 0;
					continue;
				case 6:
					num2 = 0;
					goto IL_00c7;
				case 3:
					((Graph)(((MacroNodeWrapper)(macroNodeWrapper)).macro)).Stop((((byte)(1))) != 0);
					goto IL_0134;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00c7;
				case 0:
					node = ((Graph)(this)).allNodes[num2];
					if (node is MacroNodeWrapper)
					{
						num = 2;
						continue;
					}
					goto IL_0134;
				case 2:
					{
						macroNodeWrapper = (MacroNodeWrapper)node;
						if (((MacroNodeWrapper)(macroNodeWrapper)).macro != null)
						{
							num = 3;
							continue;
						}
						goto IL_0134;
					}
					IL_00c7:
					num = 5;
					continue;
					IL_0134:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1321495320), (1480861319))));
			goto IL_0052;
		}
	}
}
