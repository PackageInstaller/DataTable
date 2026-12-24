namespace Game.Base.UniScript.FlowCanvas
{
	public class FSM : Graph
	{
		public enum TransitionCallMode
		{
			Normal,
			Stacked,
			Clean
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<IUpdatable, bool> <>9__44_0;

			public static Func<Node, bool> <>9__49_0;

			public static Func<Node, string> <>9__49_1;

			internal bool <OnGraphUpdate>b__44_0(IUpdatable n)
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
					return ((IGraphElement)(n)).status == (Status)2;
				}
				TraceRt.E0((28376833));
				goto IL_0018;
			}

			internal bool <GetStateNames>b__49_0(Node n)
			{
				return n is FSMState;
			}

			internal string <GetStateNames>b__49_1(Node n)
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
					return ((Node)(n)).name;
				}
				TraceRt.E0((254648137));
				goto IL_0020;
			}
		}

		private List<IUpdatable> updatableNodes;

		private Stack<FSMState> stateStack;

		private bool enterStartStateFlag;

		[CompilerGenerated]
		private Action<IState> m_onStateEnter;

		[CompilerGenerated]
		private Action<IState> m_onStateUpdate;

		[CompilerGenerated]
		private Action<IState> m_onStateExit;

		[CompilerGenerated]
		private Action<IState> m_onStateTransition;

		public FSMState currentState
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				FSMState fSMState = default;
				FSM fSM = default;
				while (true)
				{
					FSM fSM2;
					FSMState fSMState2;
					switch (num)
					{
					default:
						fSM2 = this;
						fSMState2 = value;
						if (TraceRt.On)
						{
							fSMState = fSMState2;
							fSM = fSM2;
							num = 0;
							break;
						}
						goto IL_004b;
					case 0:
						fSM2 = fSM;
						fSMState2 = fSMState;
						TraceRt.WO((fSMState2), (314781384));
						goto IL_004b;
					case 2:
						{
							fSM.<currentState>k__BackingField = fSMState;
							return;
						}
						IL_004b:
						fSMState = fSMState2;
						fSM = fSM2;
						num = 2;
						break;
					}
				}
			}
		}

		public FSMState previousState
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				FSM fSM = default;
				FSMState fSMState = default;
				while (true)
				{
					FSM fSM2;
					FSMState fSMState2;
					switch (num)
					{
					case 0:
						fSM2 = fSM;
						fSMState2 = fSMState;
						TraceRt.WO((fSMState2), (419481810));
						goto IL_004b;
					default:
						fSM2 = this;
						fSMState2 = value;
						if (TraceRt.On)
						{
							fSMState = fSMState2;
							fSM = fSM2;
							num = 0;
							break;
						}
						goto IL_004b;
					case 1:
						{
							fSM.<previousState>k__BackingField = fSMState;
							return;
						}
						IL_004b:
						fSMState = fSMState2;
						fSM = fSM2;
						num = 1;
						break;
					}
				}
			}
		}

		public string currentStateName
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (((FSM)(this)).currentState == null)
						{
							return null;
						}
						break;
					case 1:
						return ((Node)(((FSM)(this)).currentState)).name;
					}
					num = 1;
				}
			}
		}

		public string previousStateName
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (((FSM)(this)).previousState == null)
						{
							return null;
						}
						break;
					case 1:
						return ((Node)(((FSM)(this)).previousState)).name;
					}
					num = 1;
				}
			}
		}

		public override Type baseNodeType => typeof(FSMNode);

		public override bool requiresAgent => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public override bool requiresPrimeNode => (byte)(1) != 0;

		public override bool isTree => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public override bool allowBlackboardOverrides => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public sealed override bool canAcceptVariableDrops => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public sealed override PlanarDirection flowDirection => (PlanarDirection)2;

		public event Action<IState> onStateEnter
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				Action<IState> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onStateEnter;
						break;
					case 0:
					{
						Action<IState> action = action2;
						Action<IState> value2 = (Action<IState>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onStateEnter, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 0;
				Action<IState> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onStateEnter;
						break;
					case 1:
					{
						Action<IState> action = action2;
						Action<IState> value2 = (Action<IState>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onStateEnter, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
		}

		public event Action<IState> onStateUpdate
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action<IState> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						Action<IState> action2 = action;
						Action<IState> value2 = (Action<IState>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange(ref this.m_onStateUpdate, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_onStateUpdate;
						break;
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				Action<IState> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onStateUpdate;
						break;
					case 0:
					{
						Action<IState> action = action2;
						Action<IState> value2 = (Action<IState>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onStateUpdate, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
		}

		public event Action<IState> onStateExit
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				Action<IState> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onStateExit;
						break;
					case 0:
					{
						Action<IState> action = action2;
						Action<IState> value2 = (Action<IState>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onStateExit, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 0;
				Action<IState> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onStateExit;
						break;
					case 1:
					{
						Action<IState> action = action2;
						Action<IState> value2 = (Action<IState>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onStateExit, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
		}

		public event Action<IState> onStateTransition
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action<IState> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onStateTransition;
						break;
					case 1:
					{
						Action<IState> action = action2;
						Action<IState> value2 = (Action<IState>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onStateTransition, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				Action<IState> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onStateTransition;
						break;
					case 0:
					{
						Action<IState> action = action2;
						Action<IState> value2 = (Action<IState>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onStateTransition, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
		}

		protected override void OnGraphInitialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_012e;
			IL_012e:
			num = 8;
			goto IL_000b;
			IL_000b:
			FSM fSM = default;
			List<IUpdatable> list = default;
			int num2 = default;
			IUpdatable updatable2 = default;
			List<IUpdatable> list4 = default;
			while (true)
			{
				FSM fSM2;
				List<IUpdatable> list2;
				List<IUpdatable> list3;
				IUpdatable updatable;
				switch (num)
				{
				case 9:
					fSM2 = fSM;
					list2 = list;
					TraceRt.WO((list2), (ExprUtility.Add((-631604237), (646915517))));
					goto IL_018e;
				case 1:
					list3 = updatableNodes;
					updatable = (IUpdatable)((Graph)(this)).allNodes[num2];
					if (TraceRt.On)
					{
						updatable2 = updatable;
						list4 = list3;
						num = 4;
						continue;
					}
					goto IL_01aa;
				case 5:
					if (((Graph)(this)).allNodes[num2] is IUpdatable)
					{
						num = 1;
						continue;
					}
					goto IL_004f;
				case 2:
					list4.Add(updatable2);
					goto IL_004f;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00fa;
				case 8:
					fSM2 = this;
					list2 = new List<IUpdatable>();
					if (TraceRt.On)
					{
						list = list2;
						fSM = fSM2;
						num = 9;
						continue;
					}
					goto IL_018e;
				case 7:
					fSM.updatableNodes = list;
					num2 = 0;
					goto IL_00fa;
				case 4:
					list3 = list4;
					updatable = updatable2;
					TraceRt.WS((209563330));
					goto IL_01aa;
				case 6:
					{
						if (num2 < ((Graph)(this)).allNodes.Count)
						{
							num = 5;
							continue;
						}
						return;
					}
					IL_018e:
					list = list2;
					fSM = fSM2;
					num = 7;
					continue;
					IL_01aa:
					updatable2 = updatable;
					list4 = list3;
					num = 2;
					continue;
					IL_00fa:
					num = 6;
					continue;
					IL_004f:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((415928558));
			goto IL_012e;
		}

		protected override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00b4;
			IL_00b4:
			num = 3;
			goto IL_000b;
			IL_000b:
			FSM fSM = default;
			int num2 = default;
			FSM fSM3 = default;
			Stack<FSMState> stack2 = default;
			while (true)
			{
				FSM fSM4;
				int num3;
				FSM fSM2;
				Stack<FSMState> stack;
				switch (num)
				{
				case 2:
					fSM4 = fSM;
					num3 = TraceRt.WI((num2), (292725990));
					goto IL_00fe;
				case 4:
					fSM2 = fSM3;
					stack = stack2;
					TraceRt.WO((stack), (ExprUtility.Add((22578924), (471274727))));
					goto IL_00e3;
				case 5:
					fSM3.stateStack = stack2;
					fSM4 = this;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num3;
						fSM = fSM4;
						num = 2;
						continue;
					}
					goto IL_00fe;
				case 3:
					fSM2 = this;
					stack = new Stack<FSMState>();
					if (TraceRt.On)
					{
						stack2 = stack;
						fSM3 = fSM2;
						num = 4;
						continue;
					}
					goto IL_00e3;
				case 0:
					{
						fSM.enterStartStateFlag = (byte)num2 != 0;
						return;
					}
					IL_00fe:
					num2 = num3;
					fSM = fSM4;
					num = 0;
					continue;
					IL_00e3:
					stack2 = stack;
					fSM3 = fSM2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((0x6B4B49E4 ^ 1698380271));
			goto IL_00b4;
		}

		protected override void OnGraphUpdate()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0409;
			IL_0409:
			num = 21;
			goto IL_000b;
			IL_000b:
			Stack<FSMState> stack = default;
			int num2 = default;
			List<IUpdatable> list2 = default;
			Func<IUpdatable, bool> func2 = default;
			int num3 = default;
			FSM fSM = default;
			while (true)
			{
				Stack<FSMState> stack2;
				List<IUpdatable> list;
				Func<IUpdatable, bool> func;
				FSM fSM2;
				int num4;
				switch (num)
				{
				case 26:
					if (((FSM)(this)).currentState == null)
					{
						num = 25;
						continue;
					}
					return;
				case 14:
					num = ((stateStack.Count <= 0) ? 15 : 4);
					continue;
				case 24:
				{
					FSMState fSMState = stack.Pop();
					((FSM)(this)).EnterState((FSMState)(fSMState), (FSM.TransitionCallMode)(0));
					return;
				}
				case 25:
					((Graph)(this)).Stop((((byte)(0))) != 0);
					return;
				case 5:
					stack2 = stack;
					TraceRt.WS((ExprUtility.Add((-357422473), (522898205))));
					goto IL_04eb;
				case 23:
					((Graph)(this)).Stop((((byte)(0))) != 0);
					return;
				case 17:
					if (((Node)(((FSM)(this)).currentState)).status != (Status)2)
					{
						num = 27;
						continue;
					}
					goto IL_02cb;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0301;
				case 12:
					num = ((((FSM)(this)).currentState == null) ? 6 : 18);
					continue;
				case 13:
					((Graph)(this)).Stop((((byte)(1))) != 0);
					return;
				case 8:
					((IUpdatable)(updatableNodes[num2])).Update();
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0301;
				case 18:
					((Node)(((FSM)(this)).currentState)).Execute((IUniAgent)(((Graph)(this)).agent), (IBlackboard)(((Graph)(this)).blackboard));
					if (this.m_onStateUpdate != null)
					{
						num = 9;
						continue;
					}
					goto IL_029d;
				case 3:
					if (!((IEnumerable<IUpdatable>)(list2)).Any((Func<IUpdatable, bool>)(func2)))
					{
						num = 13;
						continue;
					}
					goto IL_02cb;
				case 11:
					num = ((((FSM)(this)).currentState == null) ? 23 : 17);
					continue;
				case 21:
					if (enterStartStateFlag)
					{
						num = 22;
						continue;
					}
					goto IL_01c4;
				case 20:
					if (((FSM)(this)).currentState != null)
					{
						num = 2;
						continue;
					}
					goto IL_02cb;
				case 16:
					list = list2;
					func = (<>c.<>9__44_0 = (IUpdatable n) =>
					{
						int num5;
						if (TraceRt.On)
						{
							num5 = 1;
							goto IL_0008;
						}
						goto IL_0018;
						IL_0018:
						num5 = 0;
						goto IL_0008;
						IL_0008:
						switch (num5)
						{
						case 0:
							return ((IGraphElement)(n)).status == (Status)2;
						}
						TraceRt.E0((28376833));
						goto IL_0018;
					});
					goto IL_0507;
				case 4:
					stack2 = stateStack;
					if (TraceRt.On)
					{
						stack = stack2;
						num = 5;
						continue;
					}
					goto IL_04eb;
				case 22:
					fSM2 = this;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num4;
						fSM = fSM2;
						num = 1;
						continue;
					}
					goto IL_04d0;
				case 1:
					fSM2 = fSM;
					num4 = TraceRt.WI((num3), (ExprUtility.Add((1044489306), (-817678825))));
					goto IL_04d0;
				case 10:
					fSM.enterStartStateFlag = (byte)num3 != 0;
					((FSM)(this)).EnterState((FSMState)((FSMState)((Graph)(this)).primeNode), (FSM.TransitionCallMode)(ExprUtility.Multiply((-1691519837), (0))));
					goto IL_01c4;
				case 15:
					list = updatableNodes;
					func = <>c.<>9__44_0;
					if (func == null)
					{
						func2 = func;
						list2 = list;
						num = 16;
						continue;
					}
					goto IL_0507;
				case 27:
					if (((Node)(((FSM)(this)).currentState)).outConnections.Count == 0)
					{
						num = 14;
						continue;
					}
					goto IL_02cb;
				case 7:
					this.m_onStateUpdate(((FSM)(this)).currentState);
					goto IL_029d;
				case 9:
					if (((Node)(((FSM)(this)).currentState)).status == (Status)2)
					{
						num = 7;
						continue;
					}
					goto IL_029d;
				case 6:
					((Graph)(this)).Stop((((byte)(0))) != 0);
					return;
				case 19:
					{
						num = ((num2 >= updatableNodes.Count) ? 12 : 8);
						continue;
					}
					IL_0301:
					num = 19;
					continue;
					IL_04d0:
					num3 = num4;
					fSM = fSM2;
					num = 10;
					continue;
					IL_0507:
					func2 = func;
					list2 = list;
					num = 3;
					continue;
					IL_02cb:
					num = 26;
					continue;
					IL_01c4:
					num = 20;
					continue;
					IL_04eb:
					stack = stack2;
					num = 24;
					continue;
					IL_029d:
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((105650197));
			goto IL_0409;
		}

		protected override void OnGraphStoped()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_006d;
			IL_006d:
			num = 5;
			goto IL_000b;
			IL_000b:
			FSM fSM = default;
			object obj = default;
			while (true)
			{
				FSM fSM2;
				object obj2;
				switch (num)
				{
				case 6:
					fSM2 = fSM;
					obj2 = obj;
					TraceRt.WO((obj2), (447326856));
					goto IL_0102;
				case 4:
					((FSM)(this)).previousState = (FSMState)(null);
					((FSM)(this)).currentState = (FSMState)(null);
					fSM2 = this;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						fSM = fSM2;
						num = 6;
						continue;
					}
					goto IL_0102;
				case 3:
					this.m_onStateExit(((FSM)(this)).currentState);
					goto IL_002f;
				case 0:
					if (this.m_onStateExit != null)
					{
						num = 3;
						continue;
					}
					goto IL_002f;
				case 5:
					if (((FSM)(this)).currentState != null)
					{
						num = 0;
						continue;
					}
					goto IL_002f;
				case 1:
					{
						fSM.stateStack = (Stack<FSMState>)obj;
						return;
					}
					IL_0102:
					obj = obj2;
					fSM = fSM2;
					num = 1;
					continue;
					IL_002f:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((254504509));
			goto IL_006d;
		}

		public bool EnterState(FSMState newState, TransitionCallMode callMode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 17;
				goto IL_000b;
			}
			goto IL_00e0;
			IL_00e0:
			num = 11;
			goto IL_000b;
			IL_000b:
			FSMState fSMState2 = default;
			Stack<FSMState> stack4 = default;
			Stack<FSMState> stack2 = default;
			while (true)
			{
				Stack<FSMState> stack3;
				FSMState fSMState;
				Stack<FSMState> stack;
				switch (num)
				{
				case 15:
					if (this.m_onStateExit != null)
					{
						num = 21;
						continue;
					}
					goto IL_0170;
				case 3:
					if (((FSM)(this)).currentState != null)
					{
						num = 7;
						continue;
					}
					goto IL_01c9;
				case 19:
					if (callMode == (TransitionCallMode)2)
					{
						num = 1;
						continue;
					}
					goto IL_0100;
				case 22:
					stack3 = stateStack;
					fSMState = ((FSM)(this)).currentState;
					if (TraceRt.On)
					{
						fSMState2 = fSMState;
						stack4 = stack3;
						num = 5;
						continue;
					}
					goto IL_0361;
				case 0:
					((FSM)(this)).currentState = (FSMState)(newState);
					if (this.m_onStateTransition != null)
					{
						num = 4;
						continue;
					}
					goto IL_0202;
				case 10:
					stack = stack2;
					TraceRt.WS((303022476));
					goto IL_037a;
				case 6:
					((Node)(((FSM)(this)).currentState)).Reset((((byte)(0))) != 0);
					if (callMode == (TransitionCallMode)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 22;
						continue;
					}
					goto IL_02fe;
				case 11:
					if (((Graph)(this)).isRunning)
					{
						num = ((newState != null) ? 20 : 18);
					}
					else
					{
						num = 2;
					}
					continue;
				case 14:
					stack2.Clear();
					goto IL_0100;
				case 12:
					stack4.Push(fSMState2);
					_ = stateStack.Count;
					_ = 5;
					goto IL_02fe;
				case 4:
					this.m_onStateTransition(((FSM)(this)).currentState);
					goto IL_0202;
				case 5:
					stack3 = stack4;
					fSMState = fSMState2;
					TraceRt.WS((394385836));
					goto IL_0361;
				case 21:
					this.m_onStateExit(((FSM)(this)).currentState);
					goto IL_0170;
				case 18:
					return (byte)(0) != 0;
				case 7:
					if (((FSM)(this)).currentState.tag != 0)
					{
						num = 13;
						continue;
					}
					goto IL_01c9;
				case 9:
					this.m_onStateEnter(((FSM)(this)).currentState);
					goto IL_01f7;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					if (((FSM)(this)).currentState != null)
					{
						num = 15;
						continue;
					}
					goto IL_02fe;
				case 16:
					if (this.m_onStateEnter != null)
					{
						num = 9;
						continue;
					}
					goto IL_01f7;
				case 13:
					((FSM)(this)).previousState = (FSMState)(((FSM)(this)).currentState);
					goto IL_01c9;
				case 1:
					stack = stateStack;
					if (TraceRt.On)
					{
						stack2 = stack;
						num = 10;
						continue;
					}
					goto IL_037a;
				case 8:
					{
						((Node)(((FSM)(this)).currentState)).Execute((IUniAgent)(((Graph)(this)).agent), (IBlackboard)(((Graph)(this)).blackboard));
						return (byte)(1) != 0;
					}
					IL_0170:
					num = 6;
					continue;
					IL_0202:
					num = 16;
					continue;
					IL_01f7:
					num = 8;
					continue;
					IL_01c9:
					num = 0;
					continue;
					IL_0361:
					fSMState2 = fSMState;
					stack4 = stack3;
					num = 12;
					continue;
					IL_0100:
					num = 3;
					continue;
					IL_02fe:
					num = 19;
					continue;
					IL_037a:
					stack2 = stack;
					num = 14;
					continue;
				}
				break;
			}
			TraceRt.E0((0x2AE7B41B ^ 793307267));
			goto IL_00e0;
		}

		public virtual void OnStateEnter()
		{
		}

		public FSMState TriggerState(string stateName, TransitionCallMode callMode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_003c;
			IL_003c:
			num = 0;
			goto IL_0008;
			IL_0008:
			FSMState fSMState = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((FSM)(this)).EnterState((FSMState)(fSMState), (FSM.TransitionCallMode)((int)callMode));
					return fSMState;
				case 0:
					fSMState = ((FSM)(this)).GetStateWithName((string)(stateName));
					if (fSMState != null)
					{
						goto IL_006f;
					}
					return null;
				}
				break;
				IL_006f:
				num = 1;
			}
			TraceRt.E0((901786698 ^ 0x30D5204B));
			goto IL_003c;
		}

		public string[] GetStateNames()
		{
			int num = 2;
			List<Node> list2 = default;
			IEnumerable<Node> enumerable = default;
			Func<Node, bool> func3 = default;
			Func<Node, string> func = default;
			while (true)
			{
				List<Node> list;
				Func<Node, bool> func2;
				IEnumerable<Node> enumerable2;
				Func<Node, string> func4;
				switch (num)
				{
				case 4:
					list = list2;
					func2 = (<>c.<>9__49_0 = (Node n) => n is FSMState);
					goto IL_0099;
				case 1:
					enumerable2 = enumerable;
					func4 = (<>c.<>9__49_1 = (Node n) =>
					{
						int num2;
						if (TraceRt.On)
						{
							num2 = 1;
							goto IL_0008;
						}
						goto IL_0020;
						IL_0020:
						num2 = 0;
						goto IL_0008;
						IL_0008:
						switch (num2)
						{
						case 0:
							return ((Node)(n)).name;
						}
						TraceRt.E0((254648137));
						goto IL_0020;
					});
					goto IL_00b4;
				case 3:
					enumerable2 = ((IEnumerable<Node>)(list2)).Where((Func<Node, bool>)(func3));
					func4 = <>c.<>9__49_1;
					if (func4 == null)
					{
						func = func4;
						enumerable = enumerable2;
						num = 1;
						break;
					}
					goto IL_00b4;
				default:
					list = ((Graph)(this)).allNodes;
					func2 = <>c.<>9__49_0;
					if (func2 == null)
					{
						func3 = func2;
						list2 = list;
						num = 4;
						break;
					}
					goto IL_0099;
				case 0:
					{
						return ((IEnumerable<string>)(((IEnumerable<Node>)(enumerable)).Select((Func<Node, string>)(func)))).ToArray();
					}
					IL_0099:
					func3 = func2;
					list2 = list;
					num = 3;
					break;
					IL_00b4:
					func = func4;
					enumerable = enumerable2;
					num = 0;
					break;
				}
			}
		}

		public FSMState GetStateWithName(string name)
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
			{
				List<Node>.Enumerator enumerator = ((Graph)(this)).allNodes.GetEnumerator();
				try
				{
					FSMState fSMState = default;
					while (true)
					{
						IL_00ad:
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								fSMState = enumerator.Current as FSMState;
								if (fSMState != null)
								{
									num = 3;
									continue;
								}
								break;
							case 2:
								return fSMState;
							case 3:
								if (((Node)(fSMState)).name == name)
								{
									num = 2;
									continue;
								}
								break;
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0062;
								}
								num = 0;
								continue;
							}
							goto IL_00ad;
							continue;
							end_IL_0062:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				return null;
			}
			}
			TraceRt.E0((29140779));
			goto IL_0020;
		}

		public FSMState TriggerState(int stateTag, TransitionCallMode callMode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0047;
			IL_0047:
			num = 1;
			goto IL_0008;
			IL_0008:
			FSMState fSMState = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					fSMState = ((FSM)(this)).GetStateWithStateTag((stateTag));
					if (fSMState != null)
					{
						goto IL_001c;
					}
					return null;
				case 2:
					((FSM)(this)).EnterState((FSMState)(fSMState), (FSM.TransitionCallMode)((int)callMode));
					return fSMState;
				}
				break;
				IL_001c:
				num = 2;
			}
			TraceRt.E1((405131706), (stateTag));
			goto IL_0047;
		}

		public FSMState GetStateWithStateTag(int stateTag)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003b;
			IL_003b:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<Node>.Enumerator enumerator = ((Graph)(this)).allNodes.GetEnumerator();
				try
				{
					FSMState fSMState = default;
					while (true)
					{
						IL_00b5:
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_005d;
							default:
								fSMState = enumerator.Current as FSMState;
								if (fSMState != null)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								if (fSMState.tag == stateTag)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								return fSMState;
							}
							goto IL_00b5;
							continue;
							end_IL_005d:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				return null;
			}
			}
			TraceRt.E1((151931694), (stateTag));
			goto IL_003b;
		}

		public FSMState PeekStack()
		{
						goto __obf_state_74_default;
			__obf_state_74_default:
				if (stateStack != null)
				{
					goto __obf_state_74_0;
				}
				goto IL_003c;
			__obf_state_74_0:
				if (stateStack.Count > 0)
				{
					goto __obf_state_74_1;
				}
				goto IL_003c;
			__obf_state_74_1:
				{
					return stateStack.Peek();
				}
			IL_003c:
				return null;


		}
	}
}
