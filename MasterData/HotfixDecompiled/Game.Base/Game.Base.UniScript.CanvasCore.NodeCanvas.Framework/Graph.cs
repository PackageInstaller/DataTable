namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[Serializable]
	[GraphType(EGraphType.Graph)]
	public abstract class Graph : IGraph, ITaskSystem, IfsSerializationCallbackReceiver
	{
		public enum UpdateMode
		{
			NormalUpdate,
			LateUpdate,
			FixedUpdate,
			Manual
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Node, int> <>9__174_0;

			public static Func<FlowNode, string> <>9__180_0;

			public static Func<Node, bool> <>9__225_0;

			public static Func<Node, bool> <>9__226_0;

			public static Func<BBParameter, bool> <>9__229_0;

			internal int <UpdateNodeIDs>b__174_0(Node n)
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
					return ((Node)(n)).priority * -1;
				}
				TraceRt.E0((20269074));
				goto IL_0021;
			}

			internal string <WaitPrepareTimeout>b__180_0(FlowNode n)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_004c;
				IL_004c:
				num = 0;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 0:
						if (n != null)
						{
							goto IL_0054;
						}
						return null;
					case 2:
						return ((Node)(n)).name;
					}
					break;
					IL_0054:
					num = 2;
				}
				TraceRt.E0((371576052));
				goto IL_004c;
			}

			internal bool <GetRootNodes>b__225_0(Node n)
			{
				return ((Node)(n)).inConnections.Count == 0;
			}

			internal bool <GetLeafNodes>b__226_0(Node n)
			{
				return ((Node)(n)).outConnections.Count == 0;
			}

			internal bool <GetDefinedParameters>b__229_0(BBParameter p)
			{
				return ((p != null) ? 0 : 1) switch
				{
					1 => (byte)(0) != 0, 
					_ => ((BBParameter)(p)).isDefined, 
				};
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass237_0
		{
			public Stack<HierarchyTree.Element> stack;

			public HierarchyTree.Element parentElement;

			internal void <CollectSubElements>b__0(object o)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_000b;
				}
				goto IL_007a;
				IL_007a:
				num = 3;
				goto IL_000b;
				IL_000b:
				Stack<HierarchyTree.Element> stack = default;
				HierarchyTree.Element element2 = default;
				HierarchyTree.Element element = default;
				while (true)
				{
					Stack<HierarchyTree.Element> stack2;
					HierarchyTree.Element element3;
					switch (num)
					{
					case 3:
						if (o is ISerializationCollectable)
						{
							num = 6;
							continue;
						}
						return;
					case 2:
						stack.Push(element2);
						return;
					case 4:
						stack2 = this.stack;
						element3 = element;
						if (TraceRt.On)
						{
							element2 = element3;
							stack = stack2;
							num = 0;
							continue;
						}
						goto IL_00f5;
					case 0:
						stack2 = stack;
						element3 = element2;
						TraceRt.WS((132393604));
						goto IL_00f5;
					case 5:
						((HierarchyTree.Element)(this.stack.Peek())).AddChild((HierarchyTree.Element)(element));
						goto IL_0072;
					case 6:
						{
							element = new HierarchyTree.Element(o);
							if (this.stack.Count > 0)
							{
								num = 5;
								continue;
							}
							goto IL_0072;
						}
						IL_0072:
						num = 4;
						continue;
						IL_00f5:
						element2 = element3;
						stack = stack2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((221913758));
				goto IL_007a;
			}

			internal void <CollectSubElements>b__1(object o, fsData d)
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0024;
				IL_0024:
				num = 1;
				goto IL_0008;
				IL_0008:
				<>c__DisplayClass237_0 obj2 = default;
				Stack<HierarchyTree.Element> stack2 = default;
				while (true)
				{
					<>c__DisplayClass237_0 obj;
					Stack<HierarchyTree.Element> stack;
					switch (num)
					{
					case 0:
						obj2.parentElement = stack2.Pop();
						return;
					case 1:
						if (o is ISerializationCollectable)
						{
							num = 4;
							continue;
						}
						return;
					case 2:
						obj = obj2;
						stack = stack2;
						TraceRt.WS((151932586));
						goto IL_00a5;
					case 4:
						{
							obj = this;
							stack = this.stack;
							if (TraceRt.On)
							{
								stack2 = stack;
								obj2 = obj;
								num = 2;
								continue;
							}
							goto IL_00a5;
						}
						IL_00a5:
						stack2 = stack;
						obj2 = obj;
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E0((432366350));
				goto IL_0024;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass243_0
		{
			public Node node;

			internal bool <RemoveNode>b__0(Node n)
			{
				return n.GetType() == node.GetType();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PrepareGraph>d__179 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Graph <>4__this;

			public bool loadFromCache;

			public IUniAgent newAgent;

			public IBlackboard newParentBlackboard;

			private int <prepareRound>5__2;

			private StartEvent <startNode>5__3;

			private List<Node>.Enumerator <>7__wrap3;

			private Node <t>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Graph graph = <>4__this;
				bool flag;
				try
				{
					ETTask eTTask3 = default;
					int num2;
					switch (num)
					{
					default:
					{
						num2 = 0;
						Graph graph7 = default;
						ETTask eTTask2 = default;
						ref <PrepareGraph>d__179 reference2 = default;
						Graph graph5 = default;
						int num6 = default;
						int num10 = default;
						Graph graph11 = default;
						Graph graph9 = default;
						int num8 = default;
						int num11 = default;
						Graph graph3 = default;
						int num4 = default;
						while (true)
						{
							Graph graph6;
							ETTask eTTask;
							ref <PrepareGraph>d__179 reference;
							Graph graph4;
							int num5;
							Graph graph10;
							int num9;
							Graph graph8;
							int num7;
							Graph graph2;
							int num3;
							switch (num2)
							{
							case 5:
								graph6 = graph7;
								eTTask = eTTask2;
								TraceRt.WO((eTTask), (10680051));
								goto IL_02f8;
							case 4:
								((Graph)(graph)).Initialize((IUniAgent)(newAgent), (IBlackboard)(newParentBlackboard), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								goto IL_029c;
							case 13:
								((Graph)(graph)).UpdateReferences((IUniAgent)(newAgent), (IBlackboard)(newParentBlackboard), (((byte)(0))) != 0);
								goto IL_029c;
							case 1:
								reference = ref reference2;
								graph4 = graph5;
								num5 = TraceRt.WI((num6), (364727334));
								goto IL_033a;
							default:
								graph10 = graph;
								num9 = (loadFromCache ? 1 : 0);
								if (TraceRt.On)
								{
									num10 = num9;
									graph11 = graph10;
									num2 = 11;
									continue;
								}
								goto IL_02b8;
							case 10:
								graph11.loadFromCache = (byte)num10 != 0;
								num2 = (((Graph)(graph)).hasInitialized ? 13 : 4);
								continue;
							case 3:
								graph9._tryFinishPrepareTicket = num8;
								reference = ref this;
								graph4 = graph;
								num11 = graph._prepareRound + ExprUtility.Xor((-2097817526), (-2097817525));
								num5 = num11;
								if (TraceRt.On)
								{
									num6 = num5;
									graph5 = graph4;
									reference2 = ref reference;
									num2 = 1;
									continue;
								}
								goto IL_033a;
							case 11:
								graph10 = graph11;
								num9 = TraceRt.WI((num10), (ExprUtility.Add((372201336), (-246116377))));
								goto IL_02b8;
							case 9:
								graph8 = graph9;
								num7 = TraceRt.WI((num8), (460182331));
								goto IL_0318;
							case 8:
								graph2 = graph3;
								num3 = TraceRt.WI((num4), (444206294));
								goto IL_02d8;
							case 6:
								break;
							case 7:
								graph7._prepareFinishTcs = eTTask2;
								graph8 = graph;
								num7 = 0;
								if (TraceRt.On)
								{
									num8 = num7;
									graph9 = graph8;
									num2 = 9;
									continue;
								}
								goto IL_0318;
							case 2:
								graph3.isPreparing = (byte)num4 != 0;
								graph6 = graph;
								eTTask = ETTask.Create((((byte)(1))) != 0);
								if (TraceRt.On)
								{
									eTTask2 = eTTask;
									graph7 = graph6;
									num2 = 5;
									continue;
								}
								goto IL_02f8;
							case 12:
								{
									graph2 = graph;
									num3 = 1;
									if (TraceRt.On)
									{
										num4 = num3;
										graph3 = graph2;
										num2 = 8;
										continue;
									}
									goto IL_02d8;
								}
								IL_033a:
								num6 = num5;
								graph5 = graph4;
								reference2 = ref reference;
								num2 = 6;
								continue;
								IL_02d8:
								num4 = num3;
								graph3 = graph2;
								num2 = 2;
								continue;
								IL_0318:
								num8 = num7;
								graph9 = graph8;
								num2 = 3;
								continue;
								IL_029c:
								num2 = 12;
								continue;
								IL_02f8:
								eTTask2 = eTTask;
								graph7 = graph6;
								num2 = 7;
								continue;
								IL_02b8:
								num10 = num9;
								graph11 = graph10;
								num2 = 10;
								continue;
							}
							break;
						}
						ref <PrepareGraph>d__179 reference3 = ref reference2;
						graph5._prepareRound = num6;
						reference3.<prepareRound>5__2 = num11;
						<startNode>5__3 = null;
						<>7__wrap3 = ((Graph)(graph)).allNodes.GetEnumerator();
						goto case 0;
					}
					case 0:
					{
						try
						{
							if (num != 0)
							{
								goto IL_03b4;
							}
							num2 = 2;
							goto IL_0359;
							IL_0359:
							FlowNode flowNode = default;
							StartEvent startEvent = default;
							while (true)
							{
								switch (num2)
								{
								case 8:
									eTTask3 = ((ETTask)(((FlowNode)(flowNode)).OnBeforeGraphPrepare())).GetAwaiter();
									if (!((ETTask)(eTTask3)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_0471;
								case 7:
									if (!<>7__wrap3.MoveNext())
									{
										goto end_IL_0359;
									}
									num2 = 5;
									continue;
								case 2:
									eTTask3 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0471;
								case 4:
									<startNode>5__3 = startEvent;
									goto IL_04e4;
								default:
									<t>5__5 = <>7__wrap3.Current;
									flowNode = <t>5__5 as FlowNode;
									if (flowNode != null)
									{
										num2 = 8;
										continue;
									}
									goto IL_04b9;
								case 1:
									num = (<>1__state = 0);
									<>u__1 = eTTask3;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask3)), ref *(Graph.<PrepareGraph>d__179*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								case 3:
									((ETTask)(eTTask3)).GetResult();
									goto IL_04b9;
								case 6:
									<t>5__5 = null;
									break;
								case 0:
									{
										startEvent = <t>5__5 as StartEvent;
										if (startEvent != null)
										{
											num2 = 4;
											continue;
										}
										goto IL_04e4;
									}
									IL_0471:
									num2 = 3;
									continue;
									IL_04b9:
									num2 = 0;
									continue;
									IL_04e4:
									num2 = 6;
									continue;
								}
								goto IL_03b4;
								continue;
								end_IL_0359:
								break;
							}
							goto end_IL_034d;
							IL_03b4:
							num2 = 7;
							goto IL_0359;
							end_IL_034d:;
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									((IDisposable)<>7__wrap3/*cast due to constrained. prefix*/).Dispose();
									break;
								default:
									if (num < 0)
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
						}
						num2 = 4;
						ETCancellationToken eTCancellationToken2 = default;
						Graph graph13 = default;
						while (true)
						{
							Graph graph12;
							ETCancellationToken eTCancellationToken;
							switch (num2)
							{
							default:
								<>7__wrap3 = default;
								if (Singleton<TimerComponent>.Instance == null)
								{
									num2 = 2;
									continue;
								}
								goto IL_05d2;
							case 3:
								graph12 = graph;
								eTCancellationToken = new ETCancellationToken();
								if (TraceRt.On)
								{
									eTCancellationToken2 = eTCancellationToken;
									graph13 = graph12;
									num2 = 1;
									continue;
								}
								goto IL_0610;
							case 2:
								ET.Game.AddSingleton<TimerComponent>();
								goto IL_05d2;
							case 0:
								break;
							case 1:
								{
									graph12 = graph13;
									eTCancellationToken = eTCancellationToken2;
									TraceRt.WO((eTCancellationToken), (287682013));
									goto IL_0610;
								}
								IL_05d2:
								num2 = 3;
								continue;
								IL_0610:
								eTCancellationToken2 = eTCancellationToken;
								graph13 = graph12;
								num2 = 0;
								continue;
							}
							break;
						}
						graph13._prepareTimeoutCancel = eTCancellationToken2;
						((ETTask)(((Graph)(graph)).WaitPrepareTimeout((<prepareRound>5__2), (ETCancellationToken)(graph._prepareTimeoutCancel)))).Coroutine();
						goto case 1;
					}
					case 1:
						try
						{
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								case 3:
									eTTask3 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_06b0;
								case 6:
									eTTask3 = ((ETTask)(graph._prepareFinishTcs)).GetAwaiter();
									if (!((ETTask)(eTTask3)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_06b0;
								case 0:
									num = (<>1__state = 1);
									<>u__1 = eTTask3;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask3)), ref *(Graph.<PrepareGraph>d__179*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								default:
									num2 = ((num != (1)) ? 4 : 3);
									continue;
								case 5:
									((StartEvent)(<startNode>5__3)).OnPostGraphPrepare();
									goto IL_0685;
								case 4:
									if (<startNode>5__3 != null)
									{
										num2 = 5;
										continue;
									}
									goto IL_0685;
								case 1:
									{
										((ETTask)(eTTask3)).GetResult();
										break;
									}
									IL_0685:
									num2 = 6;
									continue;
									IL_06b0:
									num2 = 1;
									continue;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
							{
								Exception ex2 = ex;
								Log.Error((string)(ZString.Format((string)("[Graph]PrepareGraph exception: {0}"), (Exception)(ex2))));
								break;
							}
							}
						}
						finally
						{
							num2 = 3;
							Graph graph17 = default;
							object obj2 = default;
							Graph graph19 = default;
							object obj4 = default;
							Graph graph14 = default;
							int num12 = default;
							ETCancellationToken eTCancellationToken3 = default;
							while (true)
							{
								Graph graph16;
								object obj;
								Graph graph15;
								int num13;
								Graph graph18;
								object obj3;
								switch (num2)
								{
								case 9:
									graph16 = graph17;
									obj = obj2;
									TraceRt.WO((obj), (129791720));
									goto IL_0936;
								case 1:
									graph19._prepareFinishTcs = (ETTask)obj4;
									goto end_IL_07a7;
								case 8:
									graph16 = graph;
									obj = null;
									if (TraceRt.On)
									{
										obj2 = obj;
										graph17 = graph16;
										num2 = 9;
										continue;
									}
									goto IL_0936;
								case 10:
									graph15 = graph14;
									num13 = TraceRt.WI((num12), (ExprUtility.Xor((-388132580), (-337866881))));
									goto IL_08fa;
								case 5:
									((ETCancellationToken)(eTCancellationToken3)).Cancel();
									goto case 0;
								case 7:
									graph18 = graph19;
									obj3 = obj4;
									TraceRt.WO((obj3), (175826279));
									break;
								case 2:
									graph15 = graph;
									num13 = 0;
									if (TraceRt.On)
									{
										num12 = num13;
										graph14 = graph15;
										num2 = 10;
										continue;
									}
									goto IL_08fa;
								case 4:
									graph17._prepareTimeoutCancel = (ETCancellationToken)obj2;
									graph18 = graph;
									obj3 = null;
									if (TraceRt.On)
									{
										obj4 = obj3;
										graph19 = graph18;
										num2 = 7;
										continue;
									}
									break;
								case 0:
									num2 = 8;
									continue;
								default:
									if (num < 0)
									{
										num2 = 2;
										continue;
									}
									goto end_IL_07a7;
								case 6:
									{
										graph14.isPreparing = (byte)num12 != 0;
										ETCancellationToken prepareTimeoutCancel = graph._prepareTimeoutCancel;
										if (prepareTimeoutCancel == null)
										{
											eTCancellationToken3 = prepareTimeoutCancel;
											num2 = 0;
										}
										else
										{
											eTCancellationToken3 = prepareTimeoutCancel;
											num2 = 5;
										}
										continue;
									}
									IL_08fa:
									num12 = num13;
									graph14 = graph15;
									num2 = 6;
									continue;
									IL_0936:
									obj2 = obj;
									graph17 = graph16;
									num2 = 4;
									continue;
								}
								obj4 = obj3;
								graph19 = graph18;
								num2 = 1;
								continue;
								end_IL_07a7:
								break;
							}
						}
						switch (0)
						{
						}
						<>7__wrap3 = ((Graph)(graph)).allNodes.GetEnumerator();
						break;
					case 2:
						break;
					}
					try
					{
						num2 = 6;
						FlowNode flowNode2 = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								flowNode2 = <>7__wrap3.Current as FlowNode;
								if (flowNode2 != null)
								{
									num2 = 3;
									continue;
								}
								goto IL_0aad;
							case 4:
								eTTask3 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_09f3;
							case 3:
								eTTask3 = ((ETTask)(((FlowNode)(flowNode2)).OnAfterGraphPrepare())).GetAwaiter();
								if (!((ETTask)(eTTask3)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_09f3;
							default:
								if (num == 2)
								{
									num2 = 4;
									continue;
								}
								goto IL_0aad;
							case 5:
								num = (<>1__state = 2);
								<>u__1 = eTTask3;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask3)), ref *(Graph.<PrepareGraph>d__179*)((UIntPtr)Unsafe.AsPointer(ref this)));
								return;
							case 1:
								if (<>7__wrap3.MoveNext())
								{
									num2 = 2;
									continue;
								}
								break;
							case 0:
								{
									((ETTask)(eTTask3)).GetResult();
									goto IL_0aad;
								}
								IL_09f3:
								num2 = 0;
								continue;
								IL_0aad:
								num2 = 1;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)<>7__wrap3/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
					num2 = 2;
					Graph graph20 = default;
					int num14 = default;
					while (true)
					{
						Graph graph21;
						int num15;
						switch (num2)
						{
						case 0:
							graph21 = graph20;
							num15 = TraceRt.WI((num14), (1614949309 ^ 0x60ADFCD7));
							goto IL_0b9d;
						default:
							<>7__wrap3 = default;
							graph21 = graph;
							num15 = ExprUtility.Xor((-2097817526), (-2097817525));
							if (TraceRt.On)
							{
								num14 = num15;
								graph20 = graph21;
								num2 = 0;
								continue;
							}
							goto IL_0b9d;
						case 1:
							{
								graph20.isPrepared = (byte)num14 != 0;
								((Graph)(graph)).PrintPrepareInfo();
								flag = ((Graph)(graph)).GetPrepareSuccess();
								break;
							}
							IL_0b9d:
							num14 = num15;
							graph20 = graph21;
							num2 = 1;
							continue;
						}
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<startNode>5__3 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<startNode>5__3 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PrepareNode>d__184 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public FlowNode node;

			public Graph <>4__this;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Graph graph = <>4__this;
				bool flag2;
				try
				{
					int num2 = ((num == 0) ? 5 : 0);
					ETTask<bool> eTTask = default;
					AFlowNodeHandler aFlowNodeHandler = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
							flag2 = ((ETTask<bool>)(eTTask)).GetResult();
							break;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ec;
						case 11:
							((Graph)(graph)).OnNodePrepareStart((FlowNode)(node));
							((Graph)(graph)).OnNodePrepareEnd((FlowNode)(node));
							goto IL_01d4;
						case 1:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(Graph.<PrepareNode>d__184*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 13:
							aFlowNodeHandler = ((Node)(node)).GetHandler<AFlowNodeHandler>();
							num2 = ((aFlowNodeHandler == null) ? 9 : 8);
							continue;
						case 8:
							num2 = (graph.isPreparing ? 7 : 2);
							continue;
						case 9:
							if (graph.isPreparing)
							{
								num2 = 14;
								continue;
							}
							goto IL_01d4;
						case 14:
							if (node is Finish)
							{
								num2 = 11;
								continue;
							}
							goto IL_01d4;
						case 2:
							eTTask = ((ETTask<bool>)(((AFlowNodeHandler)(aFlowNodeHandler)).Prepare((flow), (FlowNode)(node)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_011a;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011a;
						case 12:
							flag2 = (byte)(1) != 0;
							break;
						default:
							num2 = ((num != (1)) ? 13 : 4);
							continue;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(Graph.<PrepareNode>d__184*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 7:
							((Graph)(graph)).OnNodePrepareStart((FlowNode)(node));
							eTTask = ((ETTask<bool>)(((AFlowNodeHandler)(aFlowNodeHandler)).Prepare((flow), (FlowNode)(node)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01ec;
						case 6:
							{
								bool flag = ((ETTask<bool>)(eTTask)).GetResult();
								((Graph)(graph)).OnNodePrepareEnd((FlowNode)(node));
								flag2 = flag;
								break;
							}
							IL_01ec:
							num2 = 6;
							continue;
							IL_011a:
							num2 = 10;
							continue;
							IL_01d4:
							num2 = 12;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag2 ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TryFinishPrepare>d__187 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Graph <>4__this;

			private int <ticket>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Graph graph = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 5);
					ETTask eTTask = default;
					int num4 = default;
					int num3 = default;
					Graph graph2 = default;
					ref <TryFinishPrepare>d__187 reference2 = default;
					while (true)
					{
						ref <TryFinishPrepare>d__187 reference3;
						Graph graph3;
						int num5;
						switch (num2)
						{
						case 8:
							((ETTask)(eTTask)).GetResult();
							if (<ticket>5__2 != graph._tryFinishPrepareTicket)
							{
								goto end_IL_0037;
							}
							num2 = 3;
							continue;
						case 0:
							if (((HashSet<FlowNode>)(graph.PreparingNodes)).Count == 0)
							{
								num2 = 4;
								continue;
							}
							goto end_IL_0037;
						default:
							reference3 = ref this;
							graph3 = graph;
							num4 = graph._tryFinishPrepareTicket + (1);
							num5 = num4;
							if (TraceRt.On)
							{
								num3 = num5;
								graph2 = graph3;
								reference2 = ref reference3;
								num2 = 1;
								continue;
							}
							break;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(Graph.<TryFinishPrepare>d__187*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 4:
							((Graph)(graph)).FinishPrepareInternal();
							goto end_IL_0037;
						case 1:
							reference3 = ref reference2;
							graph3 = graph2;
							num5 = TraceRt.WI((num3), (1523676544 ^ 0x5FBA19C7));
							break;
						case 3:
							if (!graph.isPreparing)
							{
								goto end_IL_0037;
							}
							num2 = 0;
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014e;
						case 7:
							{
								ref <TryFinishPrepare>d__187 reference = ref reference2;
								graph2._tryFinishPrepareTicket = num3;
								reference.<ticket>5__2 = num4;
								eTTask = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitFramesAsync((3), (ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_014e;
							}
							IL_014e:
							num2 = 8;
							continue;
						}
						num3 = num5;
						graph2 = graph3;
						reference2 = ref reference3;
						num2 = 7;
						continue;
						end_IL_0037:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitPrepareTimeout>d__180 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ETCancellationToken cancelToken;

			public int round;

			public Graph <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Graph graph = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 2);
					ETTask eTTask = default;
					object obj = default;
					int num3 = default;
					object obj2 = default;
					int num4 = default;
					object obj3 = default;
					HashSet<FlowNode> hashSet = default;
					Func<FlowNode, string> func = default;
					while (true)
					{
						object obj4;
						int num5;
						object obj5;
						int num6;
						object obj6;
						HashSet<FlowNode> hashSet2;
						Func<FlowNode, string> func2;
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c4;
						case 1:
							((ETTask)(eTTask)).GetResult();
							if (!((ETCancellationToken)(cancelToken)).IsCancel())
							{
								num2 = 3;
								continue;
							}
							break;
						case 3:
							if (round != graph._prepareRound)
							{
								break;
							}
							num2 = 6;
							continue;
						case 0:
							obj4 = obj;
							num5 = num3;
							obj5 = obj2;
							num6 = num4;
							obj6 = obj3;
							hashSet2 = hashSet;
							func2 = (<>c.<>9__180_0 = (FlowNode n) =>
							{
								int num7;
								if (TraceRt.On)
								{
									num7 = 1;
									goto IL_0008;
								}
								goto IL_004c;
								IL_004c:
								num7 = 0;
								goto IL_0008;
								IL_0008:
								while (true)
								{
									switch (num7)
									{
									case 0:
										if (n != null)
										{
											goto IL_0054;
										}
										return (string)null;
									case 2:
										return ((Node)(n)).name;
									}
									break;
									IL_0054:
									num7 = 2;
								}
								TraceRt.E0((371576052));
								goto IL_004c;
							});
							goto IL_0219;
						case 6:
							obj4 = "[Graph]PrepareGraph timeout storyId: {0} graph: {1} 未结束prepare的节点({2}): {3}";
							num5 = ((Graph)(graph)).StoryIdForLog;
							obj5 = graph.name;
							num6 = ((HashSet<FlowNode>)(graph.PreparingNodes)).Count;
							obj6 = ", ";
							hashSet2 = graph.PreparingNodes;
							func2 = <>c.<>9__180_0;
							if (func2 == null)
							{
								func = func2;
								hashSet = hashSet2;
								obj3 = obj6;
								num4 = num6;
								obj2 = obj5;
								num3 = num5;
								obj = obj4;
								num2 = 0;
								continue;
							}
							goto IL_0219;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(Graph.<WaitPrepareTimeout>d__180*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						default:
							Log.Info((string)("[Graph]PrepareGraph wait timeout begin"));
							eTTask = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitAsync((10000), (ETCancellationToken)(cancelToken), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_00c4;
						case 4:
							{
								Log.Error((string)(ZString.Format((string)(obj), (num3), (string)(obj2), (num4), (string)(string.Join((string)obj3, ((IEnumerable<FlowNode>)(hashSet)).Select((Func<FlowNode, string>)(func)))))));
								((Graph)(graph)).FinishPrepareInternal();
								break;
							}
							IL_00c4:
							num2 = 1;
							continue;
							IL_0219:
							func = func2;
							hashSet = hashSet2;
							obj3 = obj6;
							num4 = num6;
							obj2 = obj5;
							num3 = num5;
							obj = obj4;
							num2 = 4;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[fsSerializeAs("name")]
		[MemoryPackOrder(-100)]
		public string name;

		[fsSerializeAs("id")]
		[MemoryPackOrder(-20)]
		public int _graphId;

		[fsSerializeAs("graphCurIndex")]
		[MemoryPackOrder(-10)]
		[fsHideInInspector]
		public int _graphCurIndex;

		[fsSerializeAs("nodeCurIndex")]
		[MemoryPackOrder(-9)]
		[fsHideInInspector]
		public int _nodeCurIndex;

		[fsSerializeAs("graphSource")]
		[MemoryPackOrder(-99)]
		public GraphSource _graphSource = new GraphSource();

		private bool _haltSerialization;

		[NonSerialized]
		private bool haltForUndo;

		[NonSerialized]
		public object undoObject;

		[NonSerialized]
		public ETCancellationToken cancellationToken;

		[NonSerialized]
		private ETTask _prepareFinishTcs;

		[NonSerialized]
		private ETCancellationToken _prepareTimeoutCancel;

		[NonSerialized]
		private int _prepareRound;

		[NonSerialized]
		private int _tryFinishPrepareTicket;

		[NonSerialized]
		public bool loadFromCache;

		public Func<string[]> GetAllGroupName;

		[NonSerialized]
		public IGraphAssignable ParentAssignable;

		[NonSerialized]
		public List<EGraphType> extraType = new List<EGraphType>();

		private int idCounter;

		private readonly Dictionary<GraphEventDef, HashSet<Action<FlowNode>>> _eventDict1 = new Dictionary<GraphEventDef, HashSet<Action<FlowNode>>>();

		public static bool NodeMenuTypeFilterOn = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[NonSerialized]
		internal bool _pendingPostDeserialize;

		[NonSerialized]
		private bool _pendingValidate;

		[CompilerGenerated]
		private Action<bool> m_onFinish;

		private static List<Graph> _runningGraphs;

		public static Func<object, bool> breakpointHandler;

		public BlackboardSource defaultBB = new BlackboardSource();

		[NonSerialized]
		public bool isPreparing;

		[NonSerialized]
		public bool isPrepared;

		public const int PrepareMaxTime = 10000;

		public readonly HashSet<FlowNode> PreparingNodes = new HashSet<FlowNode>();

		public readonly List<FlowNode> PreparedNodes = new List<FlowNode>();

		private List<Node> parsed = new List<Node>();

		public virtual string Name => name;

		public int graphId
		{
			get
			{
				return _graphId;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 2;
				goto IL_0008;
				IL_0008:
				Graph graph = default;
				int num2 = default;
				while (true)
				{
					Graph graph2;
					int num3;
					switch (num)
					{
					case 1:
						graph2 = graph;
						num3 = TraceRt.WI((num2), (202360753));
						goto IL_007a;
					case 2:
						graph2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							graph = graph2;
							num = 1;
							continue;
						}
						goto IL_007a;
					case 3:
						{
							graph._graphId = num2;
							return;
						}
						IL_007a:
						num2 = num3;
						graph = graph2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E1((32839565), (value));
				goto IL_0020;
			}
		}

		public virtual bool UseBinary => (byte)(1) != 0;

		public virtual string NodeGroup => null;

		private bool hasInitialized
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				Graph graph = default;
				int num2 = default;
				while (true)
				{
					Graph graph2;
					int num3;
					switch (num)
					{
					case 2:
						graph2 = graph;
						num3 = TraceRt.WI((num2), (429561638));
						goto IL_004a;
					default:
						graph2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							graph = graph2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 0:
						{
							graph.<hasInitialized>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						graph = graph2;
						num = 0;
						break;
					}
				}
			}
		}

		private HierarchyTree.Element flatMetaGraph
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				Graph graph = default;
				HierarchyTree.Element element = default;
				while (true)
				{
					Graph graph2;
					HierarchyTree.Element element2;
					switch (num)
					{
					case 2:
						graph2 = graph;
						element2 = element;
						TraceRt.WO((element2), (966219));
						goto IL_0051;
					default:
						graph2 = this;
						element2 = value;
						if (TraceRt.On)
						{
							element = element2;
							graph = graph2;
							num = 2;
							break;
						}
						goto IL_0051;
					case 1:
						{
							graph.<flatMetaGraph>k__BackingField = element;
							return;
						}
						IL_0051:
						element = element2;
						graph = graph2;
						num = 1;
						break;
					}
				}
			}
		}

		private HierarchyTree.Element fullMetaGraph
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				Graph graph = default;
				HierarchyTree.Element element = default;
				while (true)
				{
					Graph graph2;
					HierarchyTree.Element element2;
					switch (num)
					{
					case 2:
						graph2 = graph;
						element2 = element;
						TraceRt.WO((element2), (838962863 ^ 0x2EB67B83));
						goto IL_0051;
					default:
						graph2 = this;
						element2 = value;
						if (TraceRt.On)
						{
							element = element2;
							graph = graph2;
							num = 2;
							break;
						}
						goto IL_0051;
					case 1:
						{
							graph.<fullMetaGraph>k__BackingField = element;
							return;
						}
						IL_0051:
						element = element2;
						graph = graph2;
						num = 1;
						break;
					}
				}
			}
		}

		private HierarchyTree.Element nestedMetaGraph
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				HierarchyTree.Element element = default;
				Graph graph = default;
				while (true)
				{
					Graph graph2;
					HierarchyTree.Element element2;
					switch (num)
					{
					default:
						graph2 = this;
						element2 = value;
						if (TraceRt.On)
						{
							element = element2;
							graph = graph2;
							num = 2;
							break;
						}
						goto IL_0051;
					case 2:
						graph2 = graph;
						element2 = element;
						TraceRt.WO((element2), (138206605));
						goto IL_0051;
					case 1:
						{
							graph.<nestedMetaGraph>k__BackingField = element;
							return;
						}
						IL_0051:
						element = element2;
						graph = graph2;
						num = 1;
						break;
					}
				}
			}
		}

		public abstract Type baseNodeType { get; }

		public abstract bool requiresAgent { get; }

		public abstract bool requiresPrimeNode { get; }

		public abstract bool isTree { get; }

		public abstract PlanarDirection flowDirection { get; }

		public abstract bool allowBlackboardOverrides { get; }

		public abstract bool canAcceptVariableDrops { get; }

		public GraphSource graphSource
		{
			get
			{
				return _graphSource;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0066;
				IL_0066:
				num = 0;
				goto IL_0008;
				IL_0008:
				Graph graph = default;
				GraphSource graphSource = default;
				while (true)
				{
					Graph graph2;
					GraphSource graphSource2;
					switch (num)
					{
					case 1:
						graph2 = graph;
						graphSource2 = graphSource;
						TraceRt.WO((graphSource2), (135936398));
						goto IL_0080;
					case 0:
						graph2 = this;
						graphSource2 = value;
						if (TraceRt.On)
						{
							graphSource = graphSource2;
							graph = graph2;
							num = 1;
							continue;
						}
						goto IL_0080;
					case 2:
						{
							graph._graphSource = graphSource;
							return;
						}
						IL_0080:
						graphSource = graphSource2;
						graph = graph2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((81144501));
				goto IL_0066;
			}
		}

		public List<Node> allNodes
		{
			get
			{
				return ((GraphSource)(((Graph)(this)).graphSource)).nodes;
			}
			set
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
					((GraphSource)(((Graph)(this)).graphSource)).nodes = (List<Node>)(value);
					return;
				}
				TraceRt.E0((337715472));
				goto IL_0032;
			}
		}

		public BlackboardSource localBlackboard
		{
			get
			{
				return ((GraphSource)(((Graph)(this)).graphSource)).localBlackboard;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0038;
				IL_0038:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					((GraphSource)(((Graph)(this)).graphSource)).localBlackboard = (BlackboardSource)(value);
					return;
				}
				TraceRt.E0((ExprUtility.Multiply((1347342059), (-1901654109))));
				goto IL_0038;
			}
		}

		private List<Task> allTasks => ((GraphSource)(((Graph)(this)).graphSource)).allTasks;

		private List<BBParameter> allParameters => ((GraphSource)(((Graph)(this)).graphSource)).allParameters;

		public List<Connection> allConnections => ((GraphSource)(((Graph)(this)).graphSource)).connections;

		public Graph rootGraph
		{
			get
			{
				Graph graph = default;
								goto __obf_state_227_default;
				__obf_state_227_1:
					graph = ((Graph)(graph)).parentGraph;
					goto IL_0043;
				__obf_state_227_default:
					graph = this;
					goto IL_0043;
				__obf_state_227_0:
					{
						if (((Graph)(graph)).parentGraph != null)
						{
							goto __obf_state_227_1;
						}
						return graph;
					}
				IL_0043:
					goto __obf_state_227_0;


			}
		}

		public bool serializationHalted => _haltSerialization;

		public static IEnumerable<Graph> runningGraphs => _runningGraphs;

		public Graph parentGraph
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				Graph graph2 = default;
				Graph graph = default;
				while (true)
				{
					Graph graph3;
					Graph graph4;
					switch (num)
					{
					default:
						graph3 = this;
						graph4 = value;
						if (TraceRt.On)
						{
							graph2 = graph4;
							graph = graph3;
							num = 1;
							break;
						}
						goto IL_005a;
					case 1:
						graph3 = graph;
						graph4 = graph2;
						TraceRt.WO((graph4), (ExprUtility.Xor((1759463338), (1938229963))));
						goto IL_005a;
					case 2:
						{
							graph.<parentGraph>k__BackingField = graph2;
							return;
						}
						IL_005a:
						graph2 = graph4;
						graph = graph3;
						num = 2;
						break;
					}
				}
			}
		}

		public FP elapsedTime
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				FP fP = default;
				Graph graph = default;
				while (true)
				{
					Graph graph2;
					FP fP2;
					switch (num)
					{
					default:
						graph2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							graph = graph2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 2:
						graph2 = graph;
						fP2 = __TraceHelpers.W_FP((fP), (428472530));
						goto IL_0050;
					case 0:
						{
							graph.<elapsedTime>k__BackingField = fP;
							return;
						}
						IL_0050:
						fP = fP2;
						graph = graph2;
						num = 0;
						break;
					}
				}
			}
		}

		public FP deltaTime
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				Graph graph = default;
				FP fP = default;
				while (true)
				{
					Graph graph2;
					FP fP2;
					switch (num)
					{
					case 0:
						graph2 = graph;
						fP2 = __TraceHelpers.W_FP((fP), (507299689));
						goto IL_004a;
					default:
						graph2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							graph = graph2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 1:
						{
							graph.<deltaTime>k__BackingField = fP;
							return;
						}
						IL_004a:
						fP = fP2;
						graph = graph2;
						num = 1;
						break;
					}
				}
			}
		}

		public EngineRuntime engine
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				EngineRuntime engineRuntime = default;
				Graph graph = default;
				while (true)
				{
					Graph graph2;
					EngineRuntime engineRuntime2;
					switch (num)
					{
					default:
						graph2 = this;
						engineRuntime2 = value;
						if (TraceRt.On)
						{
							engineRuntime = engineRuntime2;
							graph = graph2;
							num = 0;
							break;
						}
						goto IL_005a;
					case 0:
						graph2 = graph;
						engineRuntime2 = engineRuntime;
						TraceRt.WO((engineRuntime2), (ExprUtility.Xor((-286241430), (-243971253))));
						goto IL_005a;
					case 1:
						{
							graph.<engine>k__BackingField = engineRuntime;
							return;
						}
						IL_005a:
						engineRuntime = engineRuntime2;
						graph = graph2;
						num = 1;
						break;
					}
				}
			}
		}

		public bool isRunning
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				int num2 = default;
				Graph graph = default;
				while (true)
				{
					Graph graph2;
					int num3;
					switch (num)
					{
					default:
						graph2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							graph = graph2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 1:
						graph2 = graph;
						num3 = TraceRt.WI((num2), (41497574));
						goto IL_0050;
					case 0:
						{
							graph.<isRunning>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						graph = graph2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool isPaused
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				Graph graph = default;
				int num2 = default;
				while (true)
				{
					Graph graph2;
					int num3;
					switch (num)
					{
					case 0:
						graph2 = graph;
						num3 = TraceRt.WI((num2), (426532238));
						goto IL_0050;
					default:
						graph2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							graph = graph2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 2:
						{
							graph.<isPaused>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						graph = graph2;
						num = 2;
						break;
					}
				}
			}
		}

		public UpdateMode updateMode
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				Graph graph = default;
				int num2 = default;
				while (true)
				{
					Graph graph2;
					int num3;
					switch (num)
					{
					case 1:
						graph2 = graph;
						num3 = TraceRt.WI((num2), (334229108));
						goto IL_0050;
					default:
						graph2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							graph = graph2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 0:
						{
							graph.<updateMode>k__BackingField = (UpdateMode)num2;
							return;
						}
						IL_0050:
						num2 = num3;
						graph = graph2;
						num = 0;
						break;
					}
				}
			}
		}

		public Node primeNode
		{
			get
			{
								goto __obf_state_228_default;
				__obf_state_228_default:
					if (((Graph)(this)).allNodes.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_228_0;
					}
					goto IL_002a;
				__obf_state_228_0:
					if (!((Node)(((Graph)(this)).allNodes[ExprUtility.Multiply((-1691519837), (0))])).allowAsPrime)
					{
						goto IL_002a;
					}
					goto __obf_state_228_2;
				__obf_state_228_2:
					{
						return ((Graph)(this)).allNodes[0];
					}
				IL_002a:
					return null;


			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_000b;
				}
				goto IL_0052;
				IL_0052:
				num = 3;
				goto IL_000b;
				IL_000b:
				List<Node> list = default;
				int num2 = default;
				Node node = default;
				List<Node> list3 = default;
				Node node3 = default;
				while (true)
				{
					List<Node> list4;
					int num3;
					Node node4;
					List<Node> list2;
					Node node2;
					switch (num)
					{
					case 1:
						list4 = list;
						num3 = num2;
						node4 = node;
						TraceRt.WS((481749398));
						goto IL_0244;
					case 10:
						if (((Graph)(this)).allNodes.Contains(value) && value != null)
						{
							num = 6;
							continue;
						}
						return;
					case 9:
						((Node)(value)).Reset((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						goto IL_018d;
					case 5:
						if (((Graph)(this)).isRunning)
						{
							num = 0;
							continue;
						}
						goto IL_018d;
					case 6:
						if (((Node)(value)).allowAsPrime)
						{
							num = 5;
							continue;
						}
						return;
					case 0:
						if (((Graph)(this)).primeNode != null)
						{
							num = 7;
							continue;
						}
						goto IL_0151;
					case 8:
						list3.Remove(node3);
						list4 = ((Graph)(this)).allNodes;
						num3 = 0;
						node4 = value;
						if (TraceRt.On)
						{
							node = node4;
							num2 = num3;
							list = list4;
							num = 1;
							continue;
						}
						goto IL_0244;
					case 3:
						if (((Graph)(this)).primeNode != value)
						{
							num = 10;
							continue;
						}
						return;
					case 4:
						list2 = ((Graph)(this)).allNodes;
						node2 = value;
						if (TraceRt.On)
						{
							node3 = node2;
							list3 = list2;
							num = 12;
							continue;
						}
						goto IL_0227;
					case 12:
						list2 = list3;
						node2 = node3;
						TraceRt.WS((238289669));
						goto IL_0227;
					case 7:
						((Node)(((Graph)(this)).primeNode)).Reset((((byte)(1))) != 0);
						goto IL_0151;
					case 11:
						{
							list.Insert(num2, node);
							((Graph)(this)).UpdateNodeIDs((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							return;
						}
						IL_0244:
						node = node4;
						num2 = num3;
						list = list4;
						num = 11;
						continue;
						IL_0227:
						node3 = node2;
						list3 = list2;
						num = 8;
						continue;
						IL_018d:
						num = 4;
						continue;
						IL_0151:
						num = 9;
						continue;
					}
					break;
				}
				TraceRt.E0((9428245));
				goto IL_0052;
			}
		}

		public IUniAgent agent
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 0;
				Graph graph = default;
				IUniAgent uniAgent = default;
				while (true)
				{
					Graph graph2;
					IUniAgent uniAgent2;
					switch (num)
					{
					case 2:
						graph2 = graph;
						uniAgent2 = uniAgent;
						TraceRt.WO((uniAgent2), (ExprUtility.Xor((-49642965), (-84718237))));
						goto IL_005a;
					default:
						graph2 = this;
						uniAgent2 = value;
						if (TraceRt.On)
						{
							uniAgent = uniAgent2;
							graph = graph2;
							num = 2;
							break;
						}
						goto IL_005a;
					case 1:
						{
							graph.<agent>k__BackingField = uniAgent;
							return;
						}
						IL_005a:
						uniAgent = uniAgent2;
						graph = graph2;
						num = 1;
						break;
					}
				}
			}
		}

		public IBlackboard blackboard => ((Graph)(this)).localBlackboard;

		public IBlackboard parentBlackboard
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 0;
				Graph graph = default;
				IBlackboard blackboard = default;
				while (true)
				{
					Graph graph2;
					IBlackboard blackboard2;
					switch (num)
					{
					case 1:
						graph2 = graph;
						blackboard2 = blackboard;
						TraceRt.WO((blackboard2), (108172920));
						goto IL_004b;
					default:
						graph2 = this;
						blackboard2 = value;
						if (TraceRt.On)
						{
							blackboard = blackboard2;
							graph = graph2;
							num = 1;
							break;
						}
						goto IL_004b;
					case 2:
						{
							graph.<parentBlackboard>k__BackingField = blackboard;
							return;
						}
						IL_004b:
						blackboard = blackboard2;
						graph = graph2;
						num = 2;
						break;
					}
				}
			}
		}

		protected virtual int StoryIdForLog => 0;

		public event Action<bool> onFinish
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				Action<bool> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onFinish;
						break;
					case 0:
					{
						Action<bool> action = action2;
						Action<bool> value2 = (Action<bool>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onFinish, value2, action);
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
				Action<bool> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onFinish;
						break;
					case 1:
					{
						Action<bool> action = action2;
						Action<bool> value2 = (Action<bool>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onFinish, value2, action);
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

		public int NextNodeIndex()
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
			Graph graph = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				Graph graph2;
				int num4;
				switch (num)
				{
				case 0:
					graph2 = graph;
					num4 = TraceRt.WI((num2), (318395198));
					goto IL_0095;
				case 1:
					graph2 = this;
					num3 = _nodeCurIndex + (1);
					num4 = num3;
					if (TraceRt.On)
					{
						num2 = num4;
						graph = graph2;
						num = 0;
						continue;
					}
					goto IL_0095;
				case 3:
					{
						graph._nodeCurIndex = num2;
						return num3;
					}
					IL_0095:
					num2 = num4;
					graph = graph2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((344166671));
			goto IL_0039;
		}

		public void EnsureNodeIndexAtLeast(int value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002c;
			IL_002c:
			num = 4;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			Graph graph = default;
			while (true)
			{
				Graph graph2;
				int num3;
				switch (num)
				{
				case 4:
					if (value > _nodeCurIndex)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					graph2 = this;
					num3 = value;
					if (TraceRt.On)
					{
						num2 = num3;
						graph = graph2;
						num = 3;
						continue;
					}
					goto IL_0097;
				case 3:
					graph2 = graph;
					num3 = TraceRt.WI((num2), (223759228));
					goto IL_0097;
				case 2:
					{
						graph._nodeCurIndex = num2;
						return;
					}
					IL_0097:
					num2 = num3;
					graph = graph2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((472965225), (value));
			goto IL_002c;
		}

		public int NextCutsceneIndex()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0064;
			IL_0064:
			num = 1;
			goto IL_000b;
			IL_000b:
			Graph graph = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				Graph graph2;
				int num4;
				switch (num)
				{
				case 0:
					graph2 = graph;
					num4 = TraceRt.WI((num2), (389126845));
					goto IL_00ad;
				case 1:
					graph2 = this;
					num3 = _graphCurIndex + ExprUtility.Xor((-2097817526), (-2097817525));
					num4 = num3;
					if (TraceRt.On)
					{
						num2 = num4;
						graph = graph2;
						num = 0;
						continue;
					}
					goto IL_00ad;
				case 3:
					{
						graph._graphCurIndex = num2;
						return num3;
					}
					IL_00ad:
					num2 = num4;
					graph = graph2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1333300612), (1553838151))));
			goto IL_0064;
		}

		public void EnsureCutsceneIndexAtLeast(int value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0045;
			IL_0045:
			num = 2;
			goto IL_0008;
			IL_0008:
			Graph graph2 = default;
			int num3 = default;
			while (true)
			{
				Graph graph;
				int num2;
				switch (num)
				{
				case 4:
					graph = graph2;
					num2 = TraceRt.WI((num3), (9530676));
					goto IL_00a9;
				case 0:
					graph = this;
					num2 = value;
					if (TraceRt.On)
					{
						num3 = num2;
						graph2 = graph;
						num = 4;
						continue;
					}
					goto IL_00a9;
				case 3:
					graph2._graphCurIndex = num3;
					return;
				case 2:
					{
						if (value > _graphCurIndex)
						{
							num = 0;
							continue;
						}
						return;
					}
					IL_00a9:
					num3 = num2;
					graph2 = graph;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Multiply((-930574769), (-155340533))), (value));
			goto IL_0045;
		}

		protected void OnEnable()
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
				((Graph)(this)).Validate();
				((Graph)(this)).OnGraphObjectEnable();
				return;
			}
			TraceRt.E0((391599542));
			goto IL_0040;
		}

		protected void OnDisable()
		{
			((Graph)(this)).OnGraphObjectDisable();
		}

		protected void OnDestroy()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_005f;
			IL_005f:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (Threader.applicationIsPlaying)
					{
						num = 0;
						continue;
					}
					goto IL_0070;
				case 0:
					((Graph)(this)).Stop((((byte)(1))) != 0);
					goto IL_0070;
				case 3:
					{
						((Graph)(this)).OnGraphObjectDestroy();
						return;
					}
					IL_0070:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1441251655), (-802923753))));
			goto IL_005f;
		}

		protected void OnValidate()
		{
		}

		protected void Reset()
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
				((Graph)(this)).OnGraphValidate();
				return;
			}
			TraceRt.E0((383899225));
			goto IL_0020;
		}

		public int GetInstanceID()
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
			int num3 = default;
			int num2 = default;
			Graph graph = default;
			while (true)
			{
				Graph graph2;
				int num4;
				switch (num)
				{
				case 0:
					graph2 = this;
					num3 = idCounter + ExprUtility.Xor((-2097817526), (-2097817525));
					num4 = num3;
					if (TraceRt.On)
					{
						num2 = num4;
						graph = graph2;
						num = 3;
						continue;
					}
					goto IL_009e;
				case 3:
					graph2 = graph;
					num4 = TraceRt.WI((num2), (158693919));
					goto IL_009e;
				case 2:
					{
						graph.idCounter = num2;
						return num3;
					}
					IL_009e:
					num2 = num4;
					graph = graph2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((493674026));
			goto IL_0020;
		}

		public static bool IsNodeVisibleInGroup(IGraph graph, Type nodeType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0112;
			IL_0112:
			num = 8;
			goto IL_000b;
			IL_000b:
			NodeGroupAttribute nodeGroupAttribute = default;
			Graph graph2 = default;
			object obj4 = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				object obj5;
				switch (num)
				{
				case 4:
					nodeGroupAttribute = ((Type)(nodeType)).RTGetAttribute<NodeGroupAttribute>((((byte)(1))) != 0);
					if (nodeGroupAttribute != null)
					{
						num = 1;
						continue;
					}
					goto IL_00c2;
				case 0:
					return (byte)(1) != 0;
				case 7:
				{
					string text = nodeGroupAttribute.group;
					Graph obj6 = graph as Graph;
					if (obj6 == null)
					{
						graph2 = obj6;
						obj4 = text;
						num = 9;
					}
					else
					{
						graph2 = obj6;
						obj4 = text;
						num = 5;
					}
					continue;
				}
				case 9:
					obj3 = obj4;
					obj5 = null;
					goto IL_014e;
				case 1:
					if (!string.IsNullOrEmpty(nodeGroupAttribute.group))
					{
						num = 7;
						continue;
					}
					goto IL_00c2;
				case 8:
					num = ((nodeType == null) ? 0 : 4);
					continue;
				case 5:
					obj3 = obj4;
					obj5 = ((Graph)(graph2)).NodeGroup;
					goto IL_014e;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					{
						return (string)obj == (string)obj2;
					}
					IL_00c2:
					num = 2;
					continue;
					IL_014e:
					obj2 = obj5;
					obj = obj3;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((171189833));
			goto IL_0112;
		}

		public virtual bool IsNodeVisibleInMenu(Type nodeType)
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
				return Graph.IsNodeVisibleInGroup((IGraph)(this), (Type)(nodeType));
			}
			TraceRt.E0((418732627));
			goto IL_0020;
		}

		public static bool IsNodeVisibleInMenu(IGraph graph, Type nodeType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003e;
			IL_003e:
			num = 2;
			goto IL_0008;
			IL_0008:
			Graph graph2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					graph2 = graph as Graph;
					num = ((graph2 != null) ? 1 : 3);
					continue;
				case 1:
					return ((Graph)(graph2)).IsNodeVisibleInMenu((Type)(nodeType));
				case 3:
					return Graph.IsNodeVisibleInGroup((IGraph)(graph), (Type)(nodeType));
				}
				break;
			}
			TraceRt.E0((144849241));
			goto IL_003e;
		}

		public virtual bool ContainsGraphType(Type nodeType)
		{
			int num = 3;
			Type type = default;
			EGraphType eGraphType = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 10:
					type = GetType();
					num = ((eGraphType == EGraphType.Graph) ? 1 : 15);
					break;
				case 13:
					num = (nodeType.IsDefined(typeof(GraphType), (byte)(0) != 0) ? 12 : 11);
					break;
				case 0:
					if (type.IsDefined(typeof(GraphType), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0))
					{
						num = 9;
						break;
					}
					goto IL_01ef;
				case 11:
					nodeType = nodeType.BaseType;
					goto IL_0244;
				case 12:
					eGraphType = ((GraphType)((GraphType)Attribute.GetCustomAttribute(nodeType, typeof(GraphType)))).value;
					goto IL_016f;
				default:
					eGraphType = (EGraphType)(0);
					goto IL_0244;
				case 7:
					if (!(nodeType != null))
					{
						goto IL_016f;
					}
					goto IL_01fa;
				case 2:
					num = ((!(type != typeof(Graph))) ? 4 : 0);
					break;
				case 9:
				{
					GraphType graphType = (GraphType)Attribute.GetCustomAttribute(type, typeof(GraphType));
					if (eGraphType == ((GraphType)(graphType)).value)
					{
						num = 5;
						break;
					}
					goto IL_01ef;
				}
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 15:
					if (extraType.Contains(eGraphType))
					{
						num = 6;
						break;
					}
					goto IL_0134;
				case 8:
					if (!(nodeType != typeof(Node)))
					{
						num = 7;
						break;
					}
					goto IL_01fa;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 14:
					type = type.BaseType;
					goto IL_0134;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_0134:
					num = 2;
					break;
					IL_01ef:
					num = 14;
					break;
					IL_01fa:
					num = 13;
					break;
					IL_016f:
					num = 10;
					break;
					IL_0244:
					num = 8;
					break;
				}
			}
		}

		[MemoryPackOnSerializing]
		public virtual void OnBeforeSerialize()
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
				((Graph)(this)).UpdateNodeIDs((((byte)(1))) != 0);
				((GraphSource)(((Graph)(this)).graphSource)).Pack((Graph)(this));
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((-257096607), (-1278493106))));
			goto IL_0021;
		}

		public static void RestorePendingDraftStrips()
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
				GraphSource.RestorePendingDraftStrips();
				return;
			}
			TraceRt.E0((137762785));
			goto IL_0029;
		}

		public void OnAfterDeserialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0088;
			IL_0088:
			num = 8;
			goto IL_000b;
			IL_000b:
			Graph graph9 = default;
			int num8 = default;
			SerializationContext.SerializationFrame serializationFrame = default;
			Graph graph10 = default;
			List<object> list3 = default;
			Graph graph = default;
			int num2 = default;
			Graph graph3 = default;
			int num3 = default;
			List<object> list = default;
			Graph graph2 = default;
			Graph graph6 = default;
			int num5 = default;
			while (true)
			{
				List<object> list4;
				Graph graph11;
				Graph graph12;
				int num9;
				Graph graph8;
				int num7;
				switch (num)
				{
				case 4:
					graph9._pendingPostDeserialize = (byte)num8 != 0;
					list4 = serializationFrame.DeferredGraphs;
					graph11 = this;
					if (TraceRt.On)
					{
						graph10 = graph11;
						list3 = list4;
						num = 5;
						continue;
					}
					goto IL_0192;
				case 1:
					if (serializationFrame.DeferGraphPostDeserialize)
					{
						num = 2;
						continue;
					}
					goto IL_0153;
				case 5:
					list4 = list3;
					graph11 = graph10;
					TraceRt.WS((211077594));
					goto IL_0192;
				case 0:
					graph12 = graph;
					num9 = TraceRt.WI((num2), (257269204));
					goto IL_01b0;
				case 8:
					serializationFrame = SerializationContext.Current;
					if (serializationFrame != null)
					{
						num = 1;
						continue;
					}
					goto IL_0153;
				case 10:
					graph12 = this;
					num9 = 0;
					if (TraceRt.On)
					{
						num2 = num9;
						graph = graph12;
						num = 0;
						continue;
					}
					goto IL_01b0;
				case 7:
					list3.Add(graph10);
					return;
				case 2:
					graph8 = this;
					num7 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num8 = num7;
						graph9 = graph8;
						num = 9;
						continue;
					}
					goto IL_0176;
				case 9:
					graph8 = graph9;
					num7 = TraceRt.WI((num8), (385722795));
					goto IL_0176;
				case 3:
					{
						graph._pendingPostDeserialize = (byte)num2 != 0;
						try
						{
							num = 3;
							while (true)
							{
								Graph graph5;
								int num4;
								List<object> list2;
								Graph graph4;
								switch (num)
								{
								case 4:
									if (!serializationFrame.SkipGraphValidate)
									{
										num = 7;
										continue;
									}
									return;
								case 2:
									graph5 = graph3;
									num4 = TraceRt.WI((num3), (294969471));
									goto IL_02ca;
								case 0:
									list2 = list;
									graph4 = graph2;
									TraceRt.WS((1628487922 ^ 0x73DF08BB));
									break;
								case 7:
									graph5 = this;
									num4 = 1;
									if (TraceRt.On)
									{
										num3 = num4;
										graph3 = graph5;
										num = 2;
										continue;
									}
									goto IL_02ca;
								default:
									((Graph)(this)).Reconstruct();
									num = ((serializationFrame == null) ? 6 : 4);
									continue;
								case 1:
									graph3._pendingValidate = (byte)num3 != 0;
									list2 = serializationFrame.PendingValidateGraphs;
									graph4 = this;
									if (TraceRt.On)
									{
										graph2 = graph4;
										list = list2;
										num = 0;
										continue;
									}
									break;
								case 5:
									list.Add(graph2);
									return;
								case 6:
									{
										((Graph)(this)).Validate();
										return;
									}
									IL_02ca:
									num3 = num4;
									graph3 = graph5;
									num = 1;
									continue;
								}
								graph2 = graph4;
								list = list2;
								num = 5;
							}
						}
						catch (Exception ex)
						{
							num = 2;
							while (true)
							{
								Graph graph7;
								int num6;
								switch (num)
								{
								case 1:
									graph7 = graph6;
									num6 = TraceRt.WI((num5), (3235981));
									goto IL_0370;
								default:
									Game.Base.UniScript.CanvasCore.Services.Logger.LogException((Exception)(ex), (string)("Serialization"), (this));
									graph7 = this;
									num6 = 1;
									if (TraceRt.On)
									{
										num5 = num6;
										graph6 = graph7;
										num = 1;
										break;
									}
									goto IL_0370;
								case 0:
									{
										graph6._haltSerialization = (byte)num5 != 0;
										return;
									}
									IL_0370:
									num5 = num6;
									graph6 = graph7;
									num = 0;
									break;
								}
							}
						}
					}
					IL_0192:
					graph10 = graph11;
					list3 = list4;
					num = 7;
					continue;
					IL_0176:
					num8 = num7;
					graph9 = graph8;
					num = 4;
					continue;
					IL_0153:
					num = 10;
					continue;
					IL_01b0:
					num2 = num9;
					graph = graph12;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((506043108));
			goto IL_0088;
		}

		public static void ValidateDeferred(List<object> graphs)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_01a0;
			IL_01a0:
			switch (0)
			{
			}
			if (graphs.Count > 0)
			{
				num = 2;
				goto IL_0008;
			}
			return;
			IL_0008:
			Graph graph = default;
			int num2 = default;
			List<object> list = default;
			Graph graph2 = default;
			int num3 = default;
			while (true)
			{
				List<object> list2;
				int num5;
				switch (num)
				{
				case 2:
				{
					int num6 = graphs.Count - (1);
					graph = (Graph)graphs[num6];
					list2 = graphs;
					num5 = num6;
					if (TraceRt.On)
					{
						num2 = num5;
						list = list2;
						num = 0;
						continue;
					}
					goto IL_00b8;
				}
				default:
					TraceRt.E0((287209971));
					break;
				case 0:
					list2 = list;
					num5 = num2;
					TraceRt.WS((449752079 ^ 0xB31083));
					goto IL_00b8;
				case 1:
					{
						list.RemoveAt(num2);
						if (!graph._pendingValidate)
						{
							break;
						}
						try
						{
							switch (0)
							{
							default:
								((Graph)(graph)).Validate();
								break;
							}
						}
						catch (Exception ex)
						{
							num = 1;
							while (true)
							{
								Graph graph3;
								int num4;
								switch (num)
								{
								case 2:
									graph3 = graph2;
									num4 = TraceRt.WI((num3), (392870192));
									goto IL_015f;
								default:
									Game.Base.UniScript.CanvasCore.Services.Logger.LogException((Exception)(ex), (string)("Serialization"), (graph));
									graph3 = graph;
									num4 = 1;
									if (TraceRt.On)
									{
										num3 = num4;
										graph2 = graph3;
										num = 2;
										continue;
									}
									goto IL_015f;
								case 0:
									{
										graph2._haltSerialization = (byte)num3 != 0;
										break;
									}
									IL_015f:
									num3 = num4;
									graph2 = graph3;
									num = 0;
									continue;
								}
								break;
							}
						}
						break;
					}
					IL_00b8:
					num2 = num5;
					list = list2;
					num = 1;
					continue;
				}
				break;
			}
			goto IL_01a0;
		}

		public void Reconstruct()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00c9;
			IL_00c9:
			num = 4;
			goto IL_0008;
			IL_0008:
			Graph graph3 = default;
			GraphSource graphSource2 = default;
			int num2 = default;
			Graph graph = default;
			while (true)
			{
				Graph graph2;
				GraphSource graphSource;
				Graph graph4;
				int num3;
				switch (num)
				{
				case 3:
					graph2 = graph3;
					graphSource = graphSource2;
					TraceRt.WO((graphSource), (306633488));
					goto IL_00e1;
				case 1:
					graph3._graphSource = graphSource2;
					graph4 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						graph = graph4;
						num = 2;
						continue;
					}
					goto IL_00fc;
				case 2:
					graph4 = graph;
					num3 = TraceRt.WI((num2), (120226445));
					goto IL_00fc;
				case 4:
					((Graph)(this)).ConnectNodes();
					graph2 = this;
					graphSource = ((GraphSource)(((Graph)(this)).graphSource)).Unpack((Graph)(this));
					if (TraceRt.On)
					{
						graphSource2 = graphSource;
						graph3 = graph2;
						num = 3;
						continue;
					}
					goto IL_00e1;
				case 0:
					{
						graph._haltSerialization = (byte)num2 != 0;
						return;
					}
					IL_00e1:
					graphSource2 = graphSource;
					graph3 = graph2;
					num = 1;
					continue;
					IL_00fc:
					num2 = num3;
					graph = graph4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((420685532));
			goto IL_00c9;
		}

		public void ExecutePostDeserialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0081;
			IL_0081:
			num = 1;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			Graph graph = default;
			while (true)
			{
				Graph graph2;
				int num3;
				switch (num)
				{
				case 0:
					graph2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						graph = graph2;
						num = 4;
						continue;
					}
					goto IL_009a;
				case 1:
					if (!_pendingPostDeserialize)
					{
						return;
					}
					num = 0;
					continue;
				case 4:
					graph2 = graph;
					num3 = TraceRt.WI((num2), (11289618));
					goto IL_009a;
				case 2:
					{
						graph._pendingPostDeserialize = (byte)num2 != 0;
						((Graph)(this)).OnAfterDeserialize();
						return;
					}
					IL_009a:
					num2 = num3;
					graph = graph2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((273771848));
			goto IL_0081;
		}

		[MemoryPackOnDeserialized]
		public void OnAfterMemoryPackDeserialize()
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E0((390613242));
			}
			try
			{
				int num;
				if (SerializeHelper.UseBinary)
				{
					num = 1;
					goto IL_0045;
				}
				goto IL_0074;
				IL_0074:
				num = 0;
				goto IL_0045;
				IL_0045:
				switch (num)
				{
				case 0:
					((Graph)(this)).OnAfterDeserialize();
					return;
				}
				((Graph)(this)).UseBinary;
				goto IL_0074;
			}
			catch (Exception ex)
			{
				int num = 2;
				Graph graph = default;
				int num2 = default;
				while (true)
				{
					Graph graph2;
					int num3;
					switch (num)
					{
					case 1:
						graph2 = graph;
						num3 = TraceRt.WI((num2), (531219960));
						goto IL_00fd;
					default:
						Game.Base.UniScript.CanvasCore.Services.Logger.LogException((Exception)(ex), (string)("Serialization"), (this));
						graph2 = this;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (TraceRt.On)
						{
							num2 = num3;
							graph = graph2;
							num = 1;
							break;
						}
						goto IL_00fd;
					case 0:
						{
							graph._haltSerialization = (byte)num2 != 0;
							return;
						}
						IL_00fd:
						num2 = num3;
						graph = graph2;
						num = 0;
						break;
					}
				}
			}
		}

		public string Serialize(bool pretyJson = false, bool releaseMode = false)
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
				return JSONSerializer.Serialize((Type)(GetType()), (this), ((pretyJson ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0, ((releaseMode ? ((byte)1) : ((byte)0))) != 0);
			}
			TraceRt.E2((213003603), (pretyJson ? 1 : 0), (releaseMode ? 1 : 0));
			goto IL_003a;
		}

		public bool HasServersCmdNode()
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
			{
				List<Node>.Enumerator enumerator = ((Graph)(this)).allNodes.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0096:
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								return (byte)(1) != 0;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_005c;
							}
							if (enumerator.Current is IStoryServersCmdNode)
							{
								num = 1;
								continue;
							}
							goto IL_0096;
							continue;
							end_IL_005c:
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
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
			TraceRt.E0((513892524));
			goto IL_003a;
		}

		public List<StoryServersCmdData> GetServersCmdNodes()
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
			IStoryServersCmdNode storyServersCmdNode = default;
			StoryServersCmdData storyServersCmdData = default;
			List<StoryServersCmdData> list2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Graph)(this)).HasServersCmdNode())
					{
						goto IL_0024;
					}
					return null;
				case 2:
				{
					List<StoryServersCmdData> list = new List<StoryServersCmdData>();
					List<Node>.Enumerator enumerator = ((Graph)(this)).allNodes.GetEnumerator();
					try
					{
						while (true)
						{
							num = 4;
							while (true)
							{
								List<StoryServersCmdData> list3;
								StoryServersCmdData storyServersCmdData2;
								switch (num)
								{
								default:
									storyServersCmdNode = enumerator.Current as IStoryServersCmdNode;
									if (storyServersCmdNode != null)
									{
										num = 3;
										continue;
									}
									break;
								case 3:
									list3 = list;
									storyServersCmdData2 = ((IStoryServersCmdNode)(storyServersCmdNode)).GetCmdData();
									if (TraceRt.On)
									{
										storyServersCmdData = storyServersCmdData2;
										list2 = list3;
										num = 2;
										continue;
									}
									goto IL_0125;
								case 4:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return list;
								case 2:
									list3 = list2;
									storyServersCmdData2 = storyServersCmdData;
									TraceRt.WS((287211471 ^ 0x18996083));
									goto IL_0125;
								case 0:
									{
										list2.Add(storyServersCmdData);
										break;
									}
									IL_0125:
									storyServersCmdData = storyServersCmdData2;
									list2 = list3;
									num = 0;
									continue;
								}
								break;
							}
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
				}
				}
				break;
				IL_0024:
				num = 2;
			}
			TraceRt.E0((130377214));
			goto IL_001c;
		}

		public List<int> GetDynamicOption()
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
				List<int> list = new List<int>();
				List<Node>.Enumerator enumerator = ((Graph)(this)).allNodes.GetEnumerator();
				try
				{
					IStoryDynamicOptionNode storyDynamicOptionNode = default;
					while (true)
					{
						IL_0090:
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0071;
								}
								num = 1;
								continue;
							case 0:
								((IStoryDynamicOptionNode)(storyDynamicOptionNode)).GatherDynamicPoolID((List<int>)(list));
								break;
							default:
								storyDynamicOptionNode = enumerator.Current as IStoryDynamicOptionNode;
								if (storyDynamicOptionNode != null)
								{
									num = 0;
									continue;
								}
								break;
							}
							goto IL_0090;
							continue;
							end_IL_0071:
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
				switch (0)
				{
				default:
					if (list.Count != 0)
					{
						return list;
					}
					return null;
				}
			}
			}
			TraceRt.E0((ExprUtility.Xor((2050408497), (1926322063))));
			goto IL_0020;
		}

		public bool Deserialize(bool validate)
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E1((291002626), (validate ? 1 : 0));
			}
			try
			{
								goto __obf_state_229_default;
				__obf_state_229_1:
					((Graph)(this)).Validate();
					goto IL_007f;
				__obf_state_229_default:
					((Graph)(this)).Reconstruct();
					if (validate)
					{
						goto __obf_state_229_1;
					}
					goto IL_007f;
				__obf_state_229_2:
					{
						return (byte)(1) != 0;
					}
				IL_007f:
					goto __obf_state_229_2;


			}
			catch (Exception ex)
			{
				int num = 0;
				Graph graph = default;
				int num2 = default;
				while (true)
				{
					Graph graph2;
					int num3;
					switch (num)
					{
					case 2:
						graph2 = graph;
						num3 = TraceRt.WI((num2), (16039124));
						goto IL_010b;
					default:
						Game.Base.UniScript.CanvasCore.Services.Logger.LogException((Exception)(ex), (string)("Serialization"), (this));
						graph2 = this;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (TraceRt.On)
						{
							num2 = num3;
							graph = graph2;
							num = 2;
							break;
						}
						goto IL_010b;
					case 1:
						{
							graph._haltSerialization = (byte)num2 != 0;
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_010b:
						num2 = num3;
						graph = graph2;
						num = 1;
						break;
					}
				}
			}
		}

		public GraphSource GetGraphSource()
		{
			return _graphSource;
		}

		public GraphSource GetGraphSourceMetaDataCopy()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((GraphSource)(new GraphSource())).SetMetaData((GraphSource)(((Graph)(this)).graphSource));
			}
			TraceRt.E0((521060211));
			goto IL_002f;
		}

		public void SetGraphSourceMetaData(GraphSource source)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((GraphSource)(((Graph)(this)).graphSource)).SetMetaData((GraphSource)(source));
				return;
			}
			TraceRt.E0((ExprUtility.Add((-22359350), (164911799))));
			goto IL_0038;
		}

		public string SerializeLocalBlackboard()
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
				return JSONSerializer.Serialize((Type)(typeof(BlackboardSource)), (((Graph)(this)).localBlackboard), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			}
			TraceRt.E0((251751023));
			goto IL_0020;
		}

		public bool DeserializeLocalBlackboard(string json)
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
				((Graph)(this)).localBlackboard = (BlackboardSource)(JSONSerializer.TryDeserializeOverwrite((BlackboardSource)(((Graph)(this)).localBlackboard), (string)(json)));
				((IBlackboard)(defaultBB)).OverwriteFrom((IBlackboard)(((Graph)(this)).localBlackboard), (((byte)(1))) != 0);
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
			TraceRt.E0((303434493));
			goto IL_0018;
		}

		public static T Clone<T>(T graph, Graph parentGraph) where T : Graph
		{
			if (TraceRt.On)
			{
				TraceRt.E0((311285413));
			}
			((Graph)(graph)).parentGraph = (Graph)(parentGraph);
			return graph;
		}

		public void Validate()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0083;
			IL_0083:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num3 = default;
			Graph graph2 = default;
			while (true)
			{
				Graph graph;
				int num2;
				switch (num)
				{
				case 2:
					graph = this;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						graph2 = graph;
						num = 3;
						continue;
					}
					goto IL_00b3;
				case 1:
				{
					graph2._pendingValidate = (byte)num3 != 0;
					int num4 = ExprUtility.Multiply((-1691519837), (0));
					while (true)
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
							{
								int num5 = 0;
								while (true)
								{
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 2:
											if (num5 < ((Graph)(this)).allTasks.Count)
											{
												try
												{
													switch (0)
													{
													default:
														((Task)(((Graph)(this)).allTasks[num5])).Validate((ITaskSystem)(this));
														break;
													}
												}
												catch (Exception ex2)
												{
													switch (0)
													{
													default:
														Game.Base.UniScript.CanvasCore.Services.Logger.LogException((Exception)(ex2), (string)("Validation"), (((Graph)(this)).allTasks[num5]));
														break;
													}
												}
												num = 1;
											}
											else
											{
												num = 0;
											}
											continue;
										case 0:
											((Graph)(this)).OnGraphValidate();
											((IBlackboard)(defaultBB)).OverwriteFrom((IBlackboard)(((Graph)(this)).localBlackboard), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
											return;
										}
										break;
									}
									num5 += 1;
								}
							}
							case 2:
								if (num4 < ((Graph)(this)).allNodes.Count)
								{
									try
									{
										switch (0)
										{
										default:
											((Node)(((Graph)(this)).allNodes[num4])).Validate((Graph)(this));
											break;
										}
									}
									catch (Exception ex)
									{
										switch (0)
										{
										default:
											Game.Base.UniScript.CanvasCore.Services.Logger.LogException((Exception)(ex), (string)("Validation"), (((Graph)(this)).allNodes[num4]));
											break;
										}
									}
									num = 1;
								}
								else
								{
									num = 0;
								}
								continue;
							}
							break;
						}
						num4 += 1;
					}
				}
				case 3:
					{
						graph = graph2;
						num2 = TraceRt.WI((num3), (267404789));
						goto IL_00b3;
					}
					IL_00b3:
					num3 = num2;
					graph2 = graph;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((136471982));
			goto IL_0083;
		}

		public static void HitBreakpoint(object element)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0024;
			IL_0024:
			num = 2;
			goto IL_0008;
			IL_0008:
			Func<object, bool> func2 = default;
			while (true)
			{
				int num2;
				int num3;
				switch (num)
				{
				case 4:
					num2 = 0;
					goto IL_008c;
				case 3:
					num2 = (func2(element) ? 1 : 0);
					goto IL_008c;
				case 2:
				{
					Func<object, bool> func = breakpointHandler;
					if (func == null)
					{
						func2 = func;
						num = 4;
					}
					else
					{
						func2 = func;
						num = 3;
					}
					continue;
				}
				case 1:
					return;
					IL_008c:
					num3 = num2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((326731732));
			goto IL_0024;
		}

		public T Agent<T>() where T : class
		{
			return ((Graph)(this)).agent as T;
		}

		public void UpdateReferences(IUniAgent newAgent, IBlackboard newParentBlackboard, bool force = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0194;
			IL_0194:
			num = 9;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 9:
					num = ((((Graph)(this)).agent == newAgent) ? 2 : 0);
					continue;
				case 1:
					((BlackboardSource)(((Graph)(this)).localBlackboard)).parent = (IBlackboard)(null);
					goto IL_00d1;
				case 8:
					if (((Graph)(this)).allowBlackboardOverrides)
					{
						num = 4;
						continue;
					}
					goto IL_019f;
				case 7:
					((Graph)(this)).UpdateNodeBBFields();
					((ITaskSystem)(this)).UpdateTasksOwner();
					return;
				case 6:
					if (((uint)num3 | (force ? 1u : 0u)) != 0)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					num2 = 1;
					goto IL_01aa;
				case 3:
					((Graph)(this)).agent = (IUniAgent)(newAgent);
					((Graph)(this)).parentBlackboard = (IBlackboard)(newParentBlackboard);
					if (newParentBlackboard != ((Graph)(this)).localBlackboard)
					{
						num = 8;
						continue;
					}
					goto IL_019f;
				case 4:
					((BlackboardSource)(((Graph)(this)).localBlackboard)).parent = (IBlackboard)(newParentBlackboard);
					goto IL_00d1;
				case 2:
					{
						num2 = ((((((Graph)(this)).parentBlackboard == newParentBlackboard) ? 1 : 0) == 0) ? 1 : 0);
						goto IL_01aa;
					}
					IL_01aa:
					num3 = num2;
					num = 6;
					continue;
					IL_00d1:
					num = 7;
					continue;
					IL_019f:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Add((1906193756), (-1636299961))), (force ? 1 : 0));
			goto IL_0194;
		}

		public void UpdateNodeBBFields()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00c7;
			IL_00c7:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 >= ((Graph)(this)).allParameters.Count)
					{
						return;
					}
					num = 1;
					continue;
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00bc;
				case 1:
					{
						((BBParameter)(((Graph)(this)).allParameters[num2])).bb = (IBlackboard)(((Graph)(this)).blackboard);
						num2 += 1;
						goto IL_00bc;
					}
					IL_00bc:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((368705672));
			goto IL_00c7;
		}

		void ITaskSystem.UpdateTasksOwner()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_003f;
			IL_003f:
			num = 3;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= ((Graph)(this)).allTasks.Count)
					{
						return;
					}
					num = 2;
					continue;
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0020;
				case 2:
					{
						((Task)(((Graph)(this)).allTasks[num2])).SetOwnerSystem((ITaskSystem)(this));
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0020;
					}
					IL_0020:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((322238574));
			goto IL_003f;
		}

		public unsafe void UpdateNodeIDs(bool alsoReorderList)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00ee;
			IL_00ee:
			num = 8;
			goto IL_000b;
			IL_000b:
			Func<Node, int> func = default;
			List<Node> list = default;
			List<Node> list8 = default;
			List<Node> list3 = default;
			List<Node> list5 = default;
			List<Node> list4 = default;
			while (true)
			{
				List<Node> list9;
				Func<Node, int> func2;
				List<Node> list10;
				switch (num)
				{
				case 4:
					list9 = ((Graph)(this)).allNodes;
					func2 = <>c.<>9__174_0;
					if (func2 == null)
					{
						func = func2;
						list = list9;
						num = 3;
						continue;
					}
					goto IL_016d;
				case 0:
					((Graph)(this)).AssignNodeID((Node)(((Graph)(this)).primeNode), ref *(List<Node>*)((UIntPtr)Unsafe.AsPointer(ref parsed)));
					goto IL_010f;
				case 5:
					list8.Clear();
					if (((Graph)(this)).primeNode != null)
					{
						num = 0;
						continue;
					}
					goto IL_010f;
				case 2:
					list10 = list8;
					TraceRt.WS((461408902));
					goto IL_0152;
				case 3:
					list9 = list;
					func2 = (<>c.<>9__174_0 = (Node n) =>
					{
						int num2;
						if (TraceRt.On)
						{
							num2 = 0;
							goto IL_0008;
						}
						goto IL_0021;
						IL_0021:
						num2 = 1;
						goto IL_0008;
						IL_0008:
						switch (num2)
						{
						case 1:
							return ((Node)(n)).priority * -1;
						}
						TraceRt.E0((20269074));
						goto IL_0021;
					});
					goto IL_016d;
				case 1:
					list10 = parsed;
					if (TraceRt.On)
					{
						list8 = list10;
						num = 2;
						continue;
					}
					goto IL_0152;
				case 8:
					if (((Graph)(this)).allNodes.Count == 0)
					{
						return;
					}
					num = 1;
					continue;
				case 7:
					{
						using (IEnumerator<Node> enumerator = ((IEnumerable<Node>)(list)).OrderBy((Func<Node, int>)(func)).GetEnumerator())
						{
							while (true)
							{
								IL_01cb:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0198;
									}
									Node current = enumerator.Current;
									((Graph)(this)).AssignNodeID((Node)(current), ref *(List<Node>*)((UIntPtr)Unsafe.AsPointer(ref parsed)));
									goto IL_01cb;
									continue;
									end_IL_0198:
									break;
								}
								break;
							}
						}
						if (!alsoReorderList)
						{
							return;
						}
						num = 3;
						while (true)
						{
							List<Node> list6;
							List<Node> list7;
							List<Node> list2;
							switch (num)
							{
							case 1:
								list3.Clear();
								list6 = ((Graph)(this)).allNodes;
								list7 = parsed;
								if (TraceRt.On)
								{
									list5 = list7;
									list4 = list6;
									num = 2;
									continue;
								}
								break;
							default:
								list2 = ((Graph)(this)).allNodes;
								if (TraceRt.On)
								{
									list3 = list2;
									num = 0;
									continue;
								}
								goto IL_02a1;
							case 2:
								list6 = list4;
								list7 = list5;
								TraceRt.WS((490603028));
								break;
							case 4:
								list4.AddRange(list5);
								return;
							case 0:
								{
									list2 = list3;
									TraceRt.WS((116549910));
									goto IL_02a1;
								}
								IL_02a1:
								list3 = list2;
								num = 1;
								continue;
							}
							list5 = list7;
							list4 = list6;
							num = 4;
						}
					}
					IL_016d:
					func = func2;
					list = list9;
					num = 7;
					continue;
					IL_010f:
					num = 4;
					continue;
					IL_0152:
					list8 = list10;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Multiply((405254385), (1887574366))), (alsoReorderList ? 1 : 0));
			goto IL_00ee;
		}

		private unsafe void AssignNodeID(Node node, ref List<Node> parsedList)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_0094;
			IL_0094:
			num = 4;
			goto IL_000b;
			IL_000b:
			List<Node> list = default;
			Node node3 = default;
			int num2 = default;
			Node node4 = default;
			while (true)
			{
				object obj;
				Node node2;
				switch (num)
				{
				case 1:
					list.Add(node3);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_014c;
				case 6:
					obj = list;
					node2 = node3;
					TraceRt.WS((0x158411FE ^ 334539659));
					goto IL_0183;
				case 0:
					((Graph)(this)).AssignNodeID((Node)(node4), ref *(List<Node>*)((UIntPtr)Unsafe.AsPointer(ref parsedList)));
					goto IL_005c;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_014c;
				case 4:
					if (!parsedList.Contains(node))
					{
						num = 3;
						continue;
					}
					return;
				case 7:
					node4 = ((Connection)(((Node)(node)).outConnections[num2])).targetNode;
					if (node4 != null)
					{
						num = 0;
						continue;
					}
					goto IL_005c;
				case 5:
					if (num2 < ((Node)(node)).outConnections.Count)
					{
						num = 7;
						continue;
					}
					return;
				case 3:
					{
						((Node)(node)).ID = (parsedList.Count);
						obj = parsedList;
						node2 = node;
						if (TraceRt.On)
						{
							node3 = node2;
							list = (List<Node>)obj;
							num = 6;
							continue;
						}
						goto IL_0183;
					}
					IL_0183:
					node3 = node2;
					list = (List<Node>)obj;
					num = 1;
					continue;
					IL_014c:
					num = 5;
					continue;
					IL_005c:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((279080146));
			goto IL_0094;
		}

		public void Initialize(IUniAgent newAgent, IBlackboard newParentBlackboard, bool preInitializeSubGraphs)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00e7;
			IL_00e7:
			num = 2;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					((Graph)(this)).PreInitializeSubGraphs();
					goto IL_0026;
				case 2:
					Log.Assert(((Threader.applicationIsPlaying ? ((byte)1) : ((byte)0))) != 0, (string)("Initialize should have been called in play mode only."));
					Log.Assert(((((((Graph)(this)).hasInitialized ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0, (string)("Graph is already initialized."));
					((Graph)(this)).UpdateReferences((IUniAgent)(newAgent), (IBlackboard)(newParentBlackboard), (((byte)(0))) != 0);
					((Graph)(this)).OnGraphInitialize();
					if (preInitializeSubGraphs)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 1:
					{
						((Graph)(this)).hasInitialized = (((byte)(1))) != 0;
						return;
					}
					IL_0026:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Multiply((442988861), (-984546254))), (preInitializeSubGraphs ? 1 : 0));
			goto IL_00e7;
		}

		private void PreInitializeSubGraphs()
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
			{
				using IEnumerator<IGraphAssignable> enumerator = ((IEnumerable)(((Graph)(this)).allNodes)).OfType<IGraphAssignable>().GetEnumerator();
				Graph graph = default;
				while (true)
				{
					num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							graph = ((IGraphAssignable)(enumerator.Current)).CheckInstance();
							if (graph != null)
							{
								num = 1;
								continue;
							}
							break;
						case 0:
							if (enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							return;
						case 1:
							((Graph)(graph)).Initialize((IUniAgent)(((Graph)(this)).agent), (IBlackboard)(((IBlackboard)(((Graph)(this)).blackboard)).parent), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							break;
						}
						break;
					}
				}
			}
			}
			TraceRt.E0((48936854));
			goto IL_003a;
		}

		public unsafe void StartGraph(IUniAgent newAgent, IBlackboard newParentBlackboard, UpdateMode newUpdateMode, Action<bool> callback = null, ETCancellationToken cancelToken = null, bool loadFromCache = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 29;
				goto IL_000c;
			}
			goto IL_0522;
			IL_0522:
			num = 41;
			goto IL_000c;
			IL_000c:
			Graph graph9 = default;
			ETCancellationToken eTCancellationToken5 = default;
			Graph graph2 = default;
			Action<bool> action2 = default;
			Graph graph3 = default;
			int num2 = default;
			AFlowNodeHandler aFlowNodeHandler = default;
			int num5 = default;
			int num4 = default;
			List<Graph> list2 = default;
			Graph graph8 = default;
			List<Graph> list4 = default;
			Graph graph6 = default;
			ETCancellationToken eTCancellationToken2 = default;
			AFlowNodeHandler aFlowNodeHandler2 = default;
			ETCancellationToken eTCancellationToken4 = default;
			while (true)
			{
				Graph graph10;
				ETCancellationToken eTCancellationToken6;
				Graph graph;
				Action<bool> action;
				List<Graph> list;
				Graph graph7;
				Graph graph4;
				int num3;
				List<Graph> list3;
				Graph graph5;
				ETCancellationToken eTCancellationToken;
				switch (num)
				{
				case 7:
					graph10 = graph9;
					eTCancellationToken6 = eTCancellationToken5;
					TraceRt.WO((eTCancellationToken6), (98415837));
					goto IL_074d;
				case 27:
					graph2.m_onFinish = action2;
					goto IL_0492;
				case 8:
					if (((Graph)(this)).primeNode == null)
					{
						num = 5;
						continue;
					}
					goto IL_04d1;
				case 2:
					graph3.loadFromCache = (byte)num2 != 0;
					num = (((Graph)(this)).hasInitialized ? 17 : 19);
					continue;
				case 19:
					((Graph)(this)).Initialize((IUniAgent)(newAgent), (IBlackboard)(newParentBlackboard), (((byte)(0))) != 0);
					goto IL_0650;
				case 37:
					((AFlowNodeHandler)(aFlowNodeHandler)).OnPostGraphStarted((Node)(((Graph)(this)).allNodes[num5]));
					goto IL_0171;
				case 22:
					graph = graph2;
					action = action2;
					TraceRt.WO((action), (ExprUtility.Xor((164714323), (356902979))));
					goto IL_06d5;
				case 0:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_041e;
				case 25:
					list = list2;
					graph7 = graph8;
					TraceRt.WS((16574904));
					goto IL_0711;
				case 26:
					list = _runningGraphs;
					graph7 = this;
					if (TraceRt.On)
					{
						graph8 = graph7;
						list2 = list;
						num = 25;
						continue;
					}
					goto IL_0711;
				case 34:
					graph4 = graph3;
					num3 = TraceRt.WI((num2), (154089545));
					goto IL_06b5;
				case 13:
					list3 = list4;
					TraceRt.WO((list3), (226410621));
					goto IL_06f3;
				case 20:
					if (((Graph)(this)).requiresAgent)
					{
						return;
					}
					goto IL_0574;
				case 21:
					if (num5 < ((Graph)(this)).allNodes.Count)
					{
						num = 23;
						continue;
					}
					return;
				case 39:
					((Graph)(this)).Resume();
					return;
				case 40:
					graph6.cancellationToken = eTCancellationToken2;
					goto IL_04fb;
				case 15:
					graph5 = this;
					eTCancellationToken = new ETCancellationToken();
					if (TraceRt.On)
					{
						eTCancellationToken2 = eTCancellationToken;
						graph6 = graph5;
						num = 35;
						continue;
					}
					goto IL_076d;
				case 3:
					((AFlowNodeHandler)(aFlowNodeHandler2)).OnGraphStarted((Node)(((Graph)(this)).allNodes[num4]));
					goto IL_0266;
				case 17:
					((Graph)(this)).UpdateReferences((IUniAgent)(newAgent), (IBlackboard)(newParentBlackboard), (((byte)(0))) != 0);
					goto IL_0650;
				case 38:
					((ETCancellationToken)(eTCancellationToken4)).Cancel();
					goto case 30;
				case 4:
					if (((Graph)(this)).isRunning)
					{
						num = 36;
						continue;
					}
					goto IL_02c6;
				case 36:
					if (!((Graph)(this)).isPaused)
					{
						return;
					}
					goto IL_02c6;
				case 23:
					((Node)(((Graph)(this)).allNodes[num5])).OnPostGraphStarted();
					if (((Node)(((Graph)(this)).allNodes[num5])).TryGetHandler(out *(AFlowNodeHandler*)((UIntPtr)(&aFlowNodeHandler))))
					{
						num = 37;
						continue;
					}
					goto IL_0171;
				case 33:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0556;
				case 6:
					if (((Graph)(this)).isPaused)
					{
						num = 39;
						continue;
					}
					goto IL_0507;
				case 16:
					num5 = 0;
					goto IL_0556;
				case 28:
					((Node)(((Graph)(this)).allNodes[num4])).OnGraphStarted();
					if (((Node)(((Graph)(this)).allNodes[num4])).TryGetHandler(out *(AFlowNodeHandler*)((UIntPtr)(&aFlowNodeHandler2))))
					{
						num = 3;
						continue;
					}
					goto IL_0266;
				case 14:
					num = ((num4 < ((Graph)(this)).allNodes.Count) ? 28 : 16);
					continue;
				case 41:
					if (newAgent == null)
					{
						num = 20;
						continue;
					}
					goto IL_0574;
				case 30:
					num = ((cancelToken == null) ? 15 : 1);
					continue;
				case 1:
					graph10 = this;
					eTCancellationToken6 = cancelToken;
					if (TraceRt.On)
					{
						eTCancellationToken5 = eTCancellationToken6;
						graph9 = graph10;
						num = 7;
						continue;
					}
					goto IL_074d;
				case 9:
					_runningGraphs = list4;
					goto IL_03e1;
				case 31:
					((Graph)(this)).updateMode = (Graph.UpdateMode)((int)newUpdateMode);
					((Graph)(this)).OnGraphStarted();
					num4 = 0;
					goto IL_041e;
				case 24:
					graph4 = this;
					num3 = (loadFromCache ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num3;
						graph3 = graph4;
						num = 34;
						continue;
					}
					goto IL_06b5;
				case 18:
					list3 = new List<Graph>();
					if (TraceRt.On)
					{
						list4 = list3;
						num = 13;
						continue;
					}
					goto IL_06f3;
				case 32:
					graph9.cancellationToken = eTCancellationToken5;
					goto IL_04fb;
				case 10:
				{
					list2.Add(graph8);
					((Graph)(this)).elapsedTime = ((FP)(ExprUtility.Multiply((-1691519837), (0))));
					((Graph)(this)).isRunning = (((byte)(1))) != 0;
					((Graph)(this)).isPaused = (((byte)(0))) != 0;
					ETCancellationToken eTCancellationToken3 = cancellationToken;
					if (eTCancellationToken3 == null)
					{
						eTCancellationToken4 = eTCancellationToken3;
						num = 30;
					}
					else
					{
						eTCancellationToken4 = eTCancellationToken3;
						num = 38;
					}
					continue;
				}
				case 12:
					if (((Graph)(this)).isRunning)
					{
						num = 6;
						continue;
					}
					goto IL_0507;
				case 5:
					if (((Graph)(this)).requiresPrimeNode)
					{
						return;
					}
					goto IL_04d1;
				case 35:
					graph5 = graph6;
					eTCancellationToken = eTCancellationToken2;
					TraceRt.WO((eTCancellationToken), (502161305));
					goto IL_076d;
				case 11:
					{
						graph = this;
						action = callback;
						if (TraceRt.On)
						{
							action2 = action;
							graph2 = graph;
							num = 22;
							continue;
						}
						goto IL_06d5;
					}
					IL_06b5:
					num2 = num3;
					graph3 = graph4;
					num = 2;
					continue;
					IL_04d1:
					num = 4;
					continue;
					IL_0711:
					graph8 = graph7;
					list2 = list;
					num = 10;
					continue;
					IL_041e:
					num = 14;
					continue;
					IL_06d5:
					action2 = action;
					graph2 = graph;
					num = 27;
					continue;
					IL_0171:
					num = 33;
					continue;
					IL_0507:
					if (_runningGraphs == null)
					{
						num = 18;
						continue;
					}
					goto IL_03e1;
					IL_0650:
					if (callback != null)
					{
						num = 11;
						continue;
					}
					goto IL_0492;
					IL_03e1:
					num = 26;
					continue;
					IL_0556:
					num = 21;
					continue;
					IL_02c6:
					num = 24;
					continue;
					IL_0492:
					num = 12;
					continue;
					IL_0266:
					num = 0;
					continue;
					IL_076d:
					eTCancellationToken2 = eTCancellationToken;
					graph6 = graph5;
					num = 40;
					continue;
					IL_04fb:
					num = 31;
					continue;
					IL_074d:
					eTCancellationToken5 = eTCancellationToken6;
					graph9 = graph10;
					num = 32;
					continue;
					IL_0574:
					num = 8;
					continue;
					IL_06f3:
					list4 = list3;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E1((100065803), (loadFromCache ? 1 : 0));
			goto IL_0522;
		}

		[AsyncStateMachine(typeof(<PrepareGraph>d__179))]
		public unsafe ETTask<bool> PrepareGraph(IUniAgent newAgent, IBlackboard newParentBlackboard, UpdateMode newUpdateMode, bool loadFromCache = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0034;
			IL_0034:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				<PrepareGraph>d__179 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				obj.<>4__this = this;
				obj.newAgent = newAgent;
				obj.newParentBlackboard = newParentBlackboard;
				obj.loadFromCache = loadFromCache;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(Graph.<PrepareGraph>d__179*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E1((518456639), (loadFromCache ? 1 : 0));
			goto IL_0034;
		}

		[AsyncStateMachine(typeof(<WaitPrepareTimeout>d__180))]
		private unsafe ETTask WaitPrepareTimeout(int round, ETCancellationToken cancelToken)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				<WaitPrepareTimeout>d__180 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.round = round;
				obj.cancelToken = cancelToken;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(Graph.<WaitPrepareTimeout>d__180*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E1((69316338), (round));
			goto IL_0039;
		}

		private void FinishPrepareInternal()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00b8;
			IL_00b8:
			num = 1;
			goto IL_0008;
			IL_0008:
			int num3 = default;
			Graph graph2 = default;
			ETTask prepareFinishTcs = default;
			while (true)
			{
				Graph graph;
				int num2;
				switch (num)
				{
				case 5:
					graph = this;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						graph2 = graph;
						num = 3;
						continue;
					}
					goto IL_00db;
				case 4:
					graph2.isPreparing = (byte)num3 != 0;
					prepareFinishTcs = _prepareFinishTcs;
					if (prepareFinishTcs != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((ETTask)(prepareFinishTcs)).SetResult();
					return;
				case 3:
					graph = graph2;
					num2 = TraceRt.WI((num3), (487458702));
					goto IL_00db;
				case 1:
					{
						if (isPreparing)
						{
							num = 5;
							continue;
						}
						return;
					}
					IL_00db:
					num3 = num2;
					graph2 = graph;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((402077749));
			goto IL_00b8;
		}

		[AsyncStateMachine(typeof(<PrepareNode>d__184))]
		public unsafe ETTask<bool> PrepareNode(Flow flow, FlowNode node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				<PrepareNode>d__184 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				obj.<>4__this = this;
				obj.flow = flow;
				obj.node = node;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(Graph.<PrepareNode>d__184*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((ExprUtility.Multiply((-804094979), (1170790975))));
			goto IL_0038;
		}

		public void OnNodePrepareStart(FlowNode node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0074;
			IL_0074:
			num = 0;
			goto IL_0008;
			IL_0008:
			FlowNode flowNode = default;
			HashSet<FlowNode> hashSet = default;
			while (true)
			{
				HashSet<FlowNode> hashSet2;
				FlowNode flowNode2;
				switch (num)
				{
				case 0:
					Log.LogInfo((string)("<color=yellow>[Graph]OnNodePrepareStart {0}</color>"), (string)(((Node)(node)).name));
					hashSet2 = PreparingNodes;
					flowNode2 = node;
					if (TraceRt.On)
					{
						flowNode = flowNode2;
						hashSet = hashSet2;
						num = 2;
						continue;
					}
					goto IL_00aa;
				case 2:
					hashSet2 = hashSet;
					flowNode2 = flowNode;
					TraceRt.WS((170199878));
					goto IL_00aa;
				case 1:
					{
						((HashSet<FlowNode>)(hashSet)).Add((FlowNode)(flowNode));
						return;
					}
					IL_00aa:
					flowNode = flowNode2;
					hashSet = hashSet2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-188665133), (-1200547792))));
			goto IL_0074;
		}

		public void OnNodePrepareEnd(FlowNode node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0060;
			IL_0060:
			num = 1;
			goto IL_000b;
			IL_000b:
			List<FlowNode> list = default;
			FlowNode flowNode = default;
			HashSet<FlowNode> hashSet2 = default;
			FlowNode flowNode3 = default;
			while (true)
			{
				List<FlowNode> list2;
				FlowNode flowNode4;
				HashSet<FlowNode> hashSet;
				FlowNode flowNode2;
				switch (num)
				{
				case 7:
					list2 = list;
					flowNode4 = flowNode;
					TraceRt.WS((ExprUtility.Multiply((-933675919), (588606087))));
					goto IL_017c;
				case 8:
					if (((FlowNode)(node)).blockOnPrepare)
					{
						num = 5;
						continue;
					}
					goto IL_0126;
				case 2:
					((HashSet<FlowNode>)(hashSet2)).Remove((FlowNode)(flowNode3));
					if (isPreparing)
					{
						num = 8;
						continue;
					}
					goto IL_0126;
				case 6:
					list2 = PreparedNodes;
					flowNode4 = node;
					if (TraceRt.On)
					{
						flowNode = flowNode4;
						list = list2;
						num = 7;
						continue;
					}
					goto IL_017c;
				case 5:
					((ETTask)(((Graph)(this)).TryFinishPrepare())).Coroutine();
					goto IL_0126;
				case 4:
					hashSet = hashSet2;
					flowNode2 = flowNode3;
					TraceRt.WS((452564003));
					goto IL_0161;
				case 1:
					Log.LogInfo((string)("<color=yellow>[Graph]OnNodePrepareEnd {0}</color>"), (string)(((Node)(node)).name));
					hashSet = PreparingNodes;
					flowNode2 = node;
					if (TraceRt.On)
					{
						flowNode3 = flowNode2;
						hashSet2 = hashSet;
						num = 4;
						continue;
					}
					goto IL_0161;
				case 3:
					{
						list.Add(flowNode);
						return;
					}
					IL_017c:
					flowNode = flowNode4;
					list = list2;
					num = 3;
					continue;
					IL_0161:
					flowNode3 = flowNode2;
					hashSet2 = hashSet;
					num = 2;
					continue;
					IL_0126:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1956940449), (-1736463353))));
			goto IL_0060;
		}

		[AsyncStateMachine(typeof(<TryFinishPrepare>d__187))]
		private unsafe ETTask TryFinishPrepare()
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
				<TryFinishPrepare>d__187 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(Graph.<TryFinishPrepare>d__187*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((100440523));
			goto IL_0018;
		}

		public bool GetPrepareSuccess()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = (isPrepared ? 0 : 3);
					continue;
				case 0:
				{
					List<FlowNode>.Enumerator enumerator = PreparedNodes.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00b8:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									return (byte)(0) != 0;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0094;
								}
								if (enumerator.Current is IFinishNode)
								{
									num = 1;
									continue;
								}
								goto IL_00b8;
								continue;
								end_IL_0094:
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
					return 0 switch
					{
						_ => (byte)(1) != 0, 
					};
				}
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((647916525), (1255239906))));
			goto IL_0028;
		}

		public unsafe void PrintPrepareInfo()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_004c;
			IL_004c:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				Log.Info((string)("<color=yellow>[Graph] 打印prepare信息</color>"));
				Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
				((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("<color=yellow>[Graph]"));
				List<FlowNode>.Enumerator enumerator = PreparedNodes.GetEnumerator();
				try
				{
					while (true)
					{
						IL_00f0:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0096;
								}
								num = 0;
								continue;
							}
							FlowNode current = enumerator.Current;
							Node node = current;
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->AppendFormat((string)("nodename: {0} blockOnPrepare: {1}\n"), (string)(((Node)(node)).name), ((((FlowNode)(current)).blockOnPrepare ? ((byte)1) : ((byte)0))) != 0);
							goto IL_00f0;
							continue;
							end_IL_0096:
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
				switch (0)
				{
				}
				((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("</color>"));
				Log.Info((string)(utf16ValueStringBuilder.ToString()));
				Log.Info((string)("<color=yellow>[Graph] 打印prepare信息完毕</color>"));
				return;
			}
			}
			TraceRt.E0((ExprUtility.Multiply((710417701), (-1495394742))));
			goto IL_004c;
		}

		public void Stop(bool success = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 19;
				goto IL_000c;
			}
			goto IL_009a;
			IL_009a:
			num = 13;
			goto IL_000c;
			IL_000c:
			int num3 = default;
			Graph graph3 = default;
			object obj = default;
			List<Graph> list = default;
			Graph graph = default;
			int num2 = default;
			Node node = default;
			int num4 = default;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				Graph graph4;
				object obj2;
				List<Graph> list2;
				Graph graph2;
				switch (num)
				{
				case 12:
					num = ((num3 < ((Graph)(this)).allNodes.Count) ? 1 : 10);
					continue;
				case 5:
					num3 = 0;
					goto IL_00be;
				case 6:
					graph4 = graph3;
					obj2 = obj;
					TraceRt.WO((obj2), (266440642));
					goto IL_0437;
				case 10:
					((Graph)(this)).OnGraphStoped();
					((IBlackboard)(((Graph)(this)).localBlackboard)).OverwriteFrom((IBlackboard)(defaultBB), (((byte)(1))) != 0);
					((Graph)(this)).isRunning = (((byte)(0))) != 0;
					((Graph)(this)).isPaused = (((byte)(0))) != 0;
					if (this.m_onFinish != null)
					{
						num = 20;
						continue;
					}
					goto IL_03b8;
				case 3:
					num = 21;
					continue;
				case 11:
					list.Remove(graph);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0332;
				case 4:
					node = ((Graph)(this)).allNodes[num2];
					if (node is IGraphAssignable)
					{
						num = 9;
						continue;
					}
					goto IL_02c1;
				case 22:
					num4 = 0;
					goto IL_029d;
				case 20:
					this.m_onFinish(success);
					graph4 = this;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						graph3 = graph4;
						num = 6;
						continue;
					}
					goto IL_0437;
				case 13:
					if (((Graph)(this)).isRunning)
					{
						num = 22;
						continue;
					}
					return;
				case 2:
					list2 = list;
					graph2 = graph;
					TraceRt.WS((314188701));
					goto IL_0417;
				case 9:
					((IGraphAssignable)(node as IGraphAssignable)).TryStopSubGraph();
					goto IL_02c1;
				case 17:
					((Node)(((Graph)(this)).allNodes[num4])).OnPreGraphStoped();
					num4 += 1;
					goto IL_029d;
				case 8:
					num = ((num4 >= ((Graph)(this)).allNodes.Count) ? 0 : 17);
					continue;
				case 0:
				{
					ETCancellationToken eTCancellationToken2 = cancellationToken;
					if (eTCancellationToken2 == null)
					{
						eTCancellationToken = eTCancellationToken2;
						num = 3;
					}
					else
					{
						eTCancellationToken = eTCancellationToken2;
						num = 18;
					}
					continue;
				}
				case 15:
					graph3.m_onFinish = (Action<bool>)obj;
					goto IL_03b8;
				case 16:
					((Node)(node)).Reset((((byte)(0))) != 0);
					((Node)(node)).OnGraphStoped();
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0332;
				case 21:
					list2 = _runningGraphs;
					graph2 = this;
					if (TraceRt.On)
					{
						graph = graph2;
						list = list2;
						num = 2;
						continue;
					}
					goto IL_0417;
				case 1:
					((Node)(((Graph)(this)).allNodes[num3])).OnPostGraphStoped();
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00be;
				case 18:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 3;
				case 7:
					num = ((num2 < ((Graph)(this)).allNodes.Count) ? 4 : 5);
					continue;
				case 14:
					{
						((Graph)(this)).elapsedTime = ((FP)(0));
						return;
					}
					IL_0332:
					num = 7;
					continue;
					IL_03b8:
					num = 14;
					continue;
					IL_0417:
					graph = graph2;
					list = list2;
					num = 11;
					continue;
					IL_0437:
					obj = obj2;
					graph3 = graph4;
					num = 15;
					continue;
					IL_029d:
					num = 8;
					continue;
					IL_00be:
					num = 12;
					continue;
					IL_02c1:
					num = 16;
					continue;
				}
				break;
			}
			TraceRt.E1((369785829), (success ? 1 : 0));
			goto IL_009a;
		}

		public void Pause()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0187;
			IL_0187:
			num = 1;
			goto IL_000b;
			IL_000b:
			Node node = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (((Graph)(this)).isPaused)
					{
						return;
					}
					num = 6;
					continue;
				case 0:
					((IGraphAssignable)(node as IGraphAssignable)).TryPauseSubGraph();
					goto IL_008f;
				case 4:
					node = ((Graph)(this)).allNodes[num2];
					if (node is IGraphAssignable)
					{
						num = 0;
						continue;
					}
					goto IL_008f;
				case 7:
					((Node)(node)).OnGraphPaused();
					num2 += 1;
					goto IL_0156;
				case 6:
					((Graph)(this)).isRunning = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((Graph)(this)).isPaused = (((byte)(1))) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0156;
				case 1:
					if (!((Graph)(this)).isRunning)
					{
						return;
					}
					num = 8;
					continue;
				case 3:
					num = ((num2 >= ((Graph)(this)).allNodes.Count) ? 5 : 4);
					continue;
				case 5:
					{
						((Graph)(this)).OnGraphPaused();
						return;
					}
					IL_008f:
					num = 7;
					continue;
					IL_0156:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((426729484));
			goto IL_0187;
		}

		public void Resume()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_004d;
			IL_004d:
			num = 5;
			goto IL_0008;
			IL_0008:
			Node node = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					node = ((Graph)(this)).allNodes[num2];
					if (node is IGraphAssignable)
					{
						num = 3;
						continue;
					}
					goto IL_0055;
				case 7:
					((Node)(node)).OnGraphUnpaused();
					num2 += 1;
					goto IL_003d;
				case 5:
					if (!((Graph)(this)).isRunning)
					{
						return;
					}
					num = 6;
					continue;
				case 4:
					((Graph)(this)).isRunning = (((byte)(1))) != 0;
					((Graph)(this)).isPaused = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((Graph)(this)).OnGraphUnpaused();
					num2 = 0;
					goto IL_003d;
				case 3:
					((IGraphAssignable)(node as IGraphAssignable)).TryResumeSubGraph();
					goto IL_0055;
				case 1:
					if (num2 < ((Graph)(this)).allNodes.Count)
					{
						num = 0;
						continue;
					}
					return;
				case 6:
					{
						if (!((Graph)(this)).isPaused)
						{
							return;
						}
						num = 4;
						continue;
					}
					IL_003d:
					num = 1;
					continue;
					IL_0055:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((1948438792 ^ 0x6580E887));
			goto IL_004d;
		}

		public void Restart()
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
				((Graph)(this)).Stop((((byte)(1))) != 0);
				((Graph)(this)).StartGraph((IUniAgent)(((Graph)(this)).agent), (IBlackboard)(((Graph)(this)).blackboard), (Graph.UpdateMode)((int)((Graph)(this)).updateMode), (Action<bool>)(this.m_onFinish), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			}
			TraceRt.E0((196683777));
			goto IL_0029;
		}

		public void UpdateGraph(FP deltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00d9;
			IL_00d9:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((Graph)(this)).deltaTime = (deltaTime);
					((Graph)(this)).elapsedTime = ((((Graph)(this)).elapsedTime) + (deltaTime));
					((Graph)(this)).OnGraphUpdate();
					return;
				case 1:
					if (((Graph)(this)).isPaused)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					if (((Graph)(this)).isRunning)
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
			}
			int num2 = 314958922;
			long serializedValue = deltaTime._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_00d9;
		}

		public virtual object OnDerivedDataSerialization()
		{
			return null;
		}

		public virtual void OnDerivedDataDeserialization(object data)
		{
		}

		protected virtual void OnGraphInitialize()
		{
		}

		protected virtual void OnGraphStarted()
		{
		}

		protected virtual void OnGraphUpdate()
		{
		}

		public virtual void OnGraphLateUpdate()
		{
		}

		protected virtual void OnGraphStoped()
		{
		}

		protected virtual void OnGraphPaused()
		{
		}

		protected virtual void OnGraphUnpaused()
		{
		}

		protected virtual void OnGraphObjectEnable()
		{
		}

		protected virtual void OnGraphObjectDisable()
		{
		}

		protected virtual void OnGraphObjectDestroy()
		{
		}

		protected virtual void OnGraphValidate()
		{
		}

		public void SendEvent(string name, object value, object sender)
		{
		}

		public void SendEvent<T>(string name, T value, object sender)
		{
		}

		public static void SendGlobalEvent(string name, object value, object sender)
		{
		}

		public static void SendGlobalEvent<T>(string name, T value, object sender)
		{
		}

		public void RegisterEvent(GraphEventDef evt, Action<FlowNode> listener)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00a6;
			IL_00a6:
			num = 4;
			goto IL_0008;
			IL_0008:
			Dictionary<GraphEventDef, HashSet<Action<FlowNode>>> dictionary2 = default;
			int num3 = default;
			HashSet<Action<FlowNode>> hashSet4 = default;
			HashSet<Action<FlowNode>> value = default;
			Action<FlowNode> action = default;
			HashSet<Action<FlowNode>> hashSet = default;
			while (true)
			{
				Dictionary<GraphEventDef, HashSet<Action<FlowNode>>> dictionary;
				int num2;
				HashSet<Action<FlowNode>> hashSet3;
				HashSet<Action<FlowNode>> hashSet2;
				Action<FlowNode> action2;
				switch (num)
				{
				case 2:
					dictionary2[(GraphEventDef)num3] = hashSet4;
					goto IL_0084;
				case 3:
					value = new HashSet<Action<FlowNode>>();
					dictionary = _eventDict1;
					num2 = (int)evt;
					hashSet3 = value;
					if (TraceRt.On)
					{
						hashSet4 = hashSet3;
						num3 = num2;
						dictionary2 = dictionary;
						num = 1;
						continue;
					}
					goto IL_0104;
				case 4:
					if (!_eventDict1.TryGetValue(evt, out value))
					{
						num = 3;
						continue;
					}
					goto IL_0084;
				case 7:
					hashSet2 = value;
					action2 = listener;
					if (TraceRt.On)
					{
						action = action2;
						hashSet = hashSet2;
						num = 6;
						continue;
					}
					goto IL_0122;
				case 1:
					dictionary = dictionary2;
					num2 = num3;
					hashSet3 = hashSet4;
					TraceRt.WS((90351201));
					goto IL_0104;
				case 6:
					hashSet2 = hashSet;
					action2 = action;
					TraceRt.WS((ExprUtility.Multiply((-1345360403), (845371839))));
					goto IL_0122;
				case 0:
					{
						((HashSet<Action<FlowNode>>)(hashSet)).Add((Action<FlowNode>)(action));
						return;
					}
					IL_0104:
					hashSet4 = hashSet3;
					num3 = num2;
					dictionary2 = dictionary;
					num = 2;
					continue;
					IL_0122:
					action = action2;
					hashSet = hashSet2;
					num = 0;
					continue;
					IL_0084:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((160085389));
			goto IL_00a6;
		}

		public void UnRegisterEvent(GraphEventDef evt, Action<FlowNode> listener)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0051;
			IL_0051:
			num = 4;
			goto IL_0008;
			IL_0008:
			HashSet<Action<FlowNode>> value = default;
			HashSet<Action<FlowNode>> hashSet = default;
			Action<FlowNode> action = default;
			while (true)
			{
				HashSet<Action<FlowNode>> hashSet2;
				Action<FlowNode> action2;
				switch (num)
				{
				case 4:
					if (!_eventDict1.TryGetValue(evt, out value))
					{
						return;
					}
					num = 1;
					continue;
				case 0:
					hashSet2 = hashSet;
					action2 = action;
					TraceRt.WS((236204711));
					goto IL_0095;
				case 1:
					hashSet2 = value;
					action2 = listener;
					if (TraceRt.On)
					{
						action = action2;
						hashSet = hashSet2;
						num = 0;
						continue;
					}
					goto IL_0095;
				case 3:
					{
						((HashSet<Action<FlowNode>>)(hashSet)).Remove((Action<FlowNode>)(action));
						return;
					}
					IL_0095:
					action = action2;
					hashSet = hashSet2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((437072452));
			goto IL_0051;
		}

		public unsafe void SendEvent(GraphEventDef evt, FlowNode sender)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0060;
			IL_0060:
			num = 1;
			goto IL_0008;
			IL_0008:
			HashSet<Action<FlowNode>> value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_eventDict1.TryGetValue(evt, out value))
					{
						goto IL_001c;
					}
					return;
				case 2:
				{
					HashSet<Action<FlowNode>>.Enumerator enumerator = value.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (((HashSet<Action<FlowNode>>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								}
								break;
							}
							((HashSet<Action<FlowNode>>.Enumerator*)((nint)(&enumerator)))->Current(sender);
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
				}
				}
				break;
				IL_001c:
				num = 2;
			}
			TraceRt.E0((231420932));
			goto IL_0060;
		}

		public void ConnectNodes()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0025;
			IL_0025:
			num = 1;
			goto IL_0008;
			IL_0008:
			Connection current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Graph)(this)).graphSource != null)
					{
						goto IL_003e;
					}
					return;
				case 2:
				{
					List<Connection>.Enumerator enumerator = ((GraphSource)(((Graph)(this)).graphSource)).connections.GetEnumerator();
					try
					{
						while (true)
						{
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									return;
								case 4:
									((Connection)(current)).targetNode = (Node)(((Graph)(this)).GetNodeWithID((current.targetNodeID)));
									break;
								case 1:
									((Connection)(current)).sourceNode = (Node)(((Graph)(this)).GetNodeWithID((current.sourceNodeID)));
									goto IL_00f3;
								default:
									current = enumerator.Current;
									if (current.sourceNodeID != -1)
									{
										num = 1;
										continue;
									}
									goto IL_00f3;
								case 0:
									{
										if (current.targetNodeID != -1)
										{
											num = 4;
											continue;
										}
										break;
									}
									IL_00f3:
									num = 0;
									continue;
								}
								break;
							}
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
				}
				}
				break;
				IL_003e:
				num = 2;
			}
			TraceRt.E0((480579163));
			goto IL_0025;
		}

		public IEnumerable<BBParameter> GetAllParameters()
		{
			return ((Graph)(this)).allParameters;
		}

		public IEnumerable<Connection> GetAllConnections()
		{
			return ((Graph)(this)).allConnections;
		}

		public IEnumerable<T> GetAllTasksOfType<T>() where T : Task
		{
			return ((Graph)(this)).allTasks.OfType<T>();
		}

		public Node GetNodeWithID(int searchID)
		{
			int num2 = default;
			Node node2 = default;
			Node node = default;
						goto __obf_state_230_default;
			__obf_state_230_6:
				if (((Graph)(this)).allNodes == null)
				{
					goto IL_00f6;
				}
				goto __obf_state_230_3;
			__obf_state_230_4:
				num2 += 1;
				goto IL_011a;
			__obf_state_230_3:
				if (searchID < ((Graph)(this)).allNodes.Count)
				{
					goto __obf_state_230_9;
				}
				goto IL_00ce;
			__obf_state_230_5:
				if (((Node)(node2)).ID == searchID)
				{
					return node2;
				}
				goto IL_004b;
			__obf_state_230_7:
				num2 = 0;
				goto IL_011a;
			__obf_state_230_0:
				node2 = ((Graph)(this)).allNodes[num2];
				if (node2 != null)
				{
					goto __obf_state_230_5;
				}
				goto IL_004b;
			__obf_state_230_9:
				node = ((Graph)(this)).allNodes[searchID];
				if (node != null)
				{
					goto __obf_state_230_2;
				}
				goto IL_00ce;
			__obf_state_230_2:
				if (((Node)(node)).ID == searchID)
				{
					return node;
				}
				goto IL_00ce;
			__obf_state_230_default:
				if (searchID >= 0)
				{
					goto __obf_state_230_6;
				}
				goto IL_00f6;
			__obf_state_230_8:
				{
					if (num2 < ((Graph)(this)).allNodes.Count)
					{
						goto __obf_state_230_0;
					}
					return null;
				}
			IL_004b:
				goto __obf_state_230_4;
			IL_00f6:
				return null;
			IL_00ce:
				goto __obf_state_230_7;
			IL_011a:
				goto __obf_state_230_8;


		}

		public Node GetNodeWithUID(string searchUID)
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
			{
				List<Node>.Enumerator enumerator = ((Graph)(this)).allNodes.GetEnumerator();
				try
				{
					Node current = default;
					while (true)
					{
						IL_00ae:
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0062;
								}
								num = 0;
								continue;
							case 1:
								return current;
							}
							current = enumerator.Current;
							if (((Node)(current)).UID == searchUID)
							{
								num = 1;
								continue;
							}
							goto IL_00ae;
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
			TraceRt.E0((319679892));
			goto IL_002f;
		}

		public IEnumerable<T> GetAllNodesOfType<T>() where T : Node
		{
			return ((Graph)(this)).allNodes.OfType<T>();
		}

		public T GetNodeWithTag<T>(string tagName) where T : Node
		{
			return ((Graph)(this)).allNodes.OfType<T>().FirstOrDefault((T n) => ((Node)(n)).tag == tagName);
		}

		public IEnumerable<T> GetNodesWithTag<T>(string tagName) where T : Node
		{
			return from n in ((Graph)(this)).allNodes.OfType<T>()
				where ((Node)(n)).tag == tagName
				select n;
		}

		public IEnumerable<T> GetAllTagedNodes<T>() where T : Node
		{
			return from n in ((Graph)(this)).allNodes.OfType<T>()
				where (string.IsNullOrEmpty(((Node)(n)).tag) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))
				select n;
		}

		public IEnumerable<Node> GetRootNodes()
		{
			int num = 0;
			List<Node> list = default;
			Func<Node, bool> func = default;
			while (true)
			{
				List<Node> list2;
				Func<Node, bool> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__225_0 = (Node n) => ((Node)(n)).inConnections.Count == 0);
					goto IL_005c;
				default:
					list2 = ((Graph)(this)).allNodes;
					func2 = <>c.<>9__225_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_005c;
				case 2:
					{
						return ((IEnumerable<Node>)(list)).Where((Func<Node, bool>)(func));
					}
					IL_005c:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public IEnumerable<Node> GetLeafNodes()
		{
			int num = 0;
			List<Node> list = default;
			Func<Node, bool> func = default;
			while (true)
			{
				List<Node> list2;
				Func<Node, bool> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__226_0 = (Node n) => ((Node)(n)).outConnections.Count == 0);
					goto IL_005c;
				default:
					list2 = ((Graph)(this)).allNodes;
					func2 = <>c.<>9__226_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_005c;
				case 1:
					{
						return ((IEnumerable<Node>)(list)).Where((Func<Node, bool>)(func));
					}
					IL_005c:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public IEnumerable<T> GetAllNestedGraphs<T>(bool recursive) where T : Graph
		{
			if (TraceRt.On)
			{
				TraceRt.E1((377511146), (recursive ? 1 : 0));
			}
			List<T> list = new List<T>();
			foreach (IGraphAssignable item2 in ((IEnumerable)(((Graph)(this)).allNodes)).OfType<IGraphAssignable>())
			{
				if (!(((IGraphAssignable)(item2)).subGraph is T))
				{
					continue;
				}
				T item = (T)((IGraphAssignable)(item2)).subGraph;
				if (TraceRt.On)
				{
					TraceRt.WS((326724105 ^ 0xC480EFF));
				}
				list.Add(item);
				if (recursive)
				{
					IEnumerable<T> allNestedGraphs = ((IGraphAssignable)(item2)).subGraph.GetAllNestedGraphs<T>(recursive);
					if (TraceRt.On)
					{
						TraceRt.WS((ExprUtility.Add((1696567196), (-1342351289))));
					}
					list.AddRange(allNestedGraphs);
				}
			}
			return list.Distinct();
		}

		public IEnumerable<Graph> GetAllInstancedNestedGraphs()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0043;
			IL_0043:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				List<Graph> list = new List<Graph>();
				using IEnumerator<IGraphAssignable> enumerator = ((IEnumerable)(((Graph)(this)).allNodes)).OfType<IGraphAssignable>().GetEnumerator();
				Dictionary<Graph, Graph>.ValueCollection values = default;
				IGraphAssignable current2 = default;
				Dictionary<Graph, Graph>.ValueCollection valueCollection = default;
				List<Graph> list2 = default;
				List<Graph> list4 = default;
				IEnumerable<Graph> enumerable2 = default;
				while (true)
				{
					switch (0)
					{
					}
					if (enumerator.MoveNext())
					{
						num = 2;
						while (true)
						{
							List<Graph> list5;
							Dictionary<Graph, Graph>.ValueCollection valueCollection2;
							switch (num)
							{
							case 1:
								values = ((IGraphAssignable)(current2)).instances.Values;
								list5 = list;
								valueCollection2 = values;
								if (TraceRt.On)
								{
									valueCollection = valueCollection2;
									list2 = list5;
									num = 3;
									continue;
								}
								goto IL_0107;
							case 3:
								list5 = list2;
								valueCollection2 = valueCollection;
								TraceRt.WS((266078026));
								goto IL_0107;
							default:
								current2 = enumerator.Current;
								if (((IGraphAssignable)(current2)).instances != null)
								{
									num = 1;
									continue;
								}
								break;
							case 0:
								{
									list2.AddRange(valueCollection);
									Dictionary<Graph, Graph>.ValueCollection.Enumerator enumerator2 = values.GetEnumerator();
									try
									{
										while (true)
										{
											IL_01a5:
											num = 0;
											while (true)
											{
												List<Graph> list3;
												IEnumerable<Graph> enumerable;
												switch (num)
												{
												case 0:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_0131;
													}
													num = 2;
													continue;
												case 1:
													goto IL_0155;
												case 3:
													list3 = list4;
													enumerable = enumerable2;
													TraceRt.WS((0x6BACCD33 ^ 1627794627));
													break;
												default:
												{
													Graph current = enumerator2.Current;
													list3 = list;
													enumerable = ((Graph)(current)).GetAllInstancedNestedGraphs();
													if (TraceRt.On)
													{
														enumerable2 = enumerable;
														list4 = list3;
														num = 3;
														continue;
													}
													break;
												}
												}
												enumerable2 = enumerable;
												list4 = list3;
												num = 1;
												continue;
												IL_0155:
												list4.AddRange(enumerable2);
												goto IL_01a5;
												continue;
												end_IL_0131:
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
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									break;
								}
								IL_0107:
								valueCollection = valueCollection2;
								list2 = list5;
								num = 0;
								continue;
							}
							break;
						}
						continue;
					}
					return list;
				}
			}
			}
			TraceRt.E0((174279361));
			goto IL_0043;
		}

		public IEnumerable<BBParameter> GetDefinedParameters()
		{
			int num = 1;
			Func<BBParameter, bool> func = default;
			List<BBParameter> list = default;
			while (true)
			{
				List<BBParameter> list2;
				Func<BBParameter, bool> func2;
				switch (num)
				{
				default:
					list2 = ((Graph)(this)).allParameters;
					func2 = <>c.<>9__229_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_005c;
				case 2:
					list2 = list;
					func2 = (<>c.<>9__229_0 = (BBParameter p) => ((p != null) ? 0 : 1) switch
					{
						1 => (byte)(0) != 0, 
						_ => ((BBParameter)(p)).isDefined, 
					});
					goto IL_005c;
				case 0:
					{
						return ((IEnumerable<BBParameter>)(list)).Where((Func<BBParameter, bool>)(func));
					}
					IL_005c:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public void PromoteMissingParametersToVariables(IBlackboard bb)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				using IEnumerator<BBParameter> enumerator = ((Graph)(this)).GetDefinedParameters().GetEnumerator();
				BBParameter current = default;
				while (true)
				{
					num = 1;
					while (true)
					{
						switch (num)
						{
						case 3:
							((BBParameter)(current)).PromoteToVariable((IBlackboard)(bb));
							break;
						case 0:
							if (!((BBParameter)(current)).isPresumedDynamic)
							{
								num = 3;
								continue;
							}
							break;
						default:
							current = enumerator.Current;
							if (((BBParameter)(current)).varRef == null)
							{
								num = 0;
								continue;
							}
							break;
						case 1:
							if (enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							return;
						}
						break;
					}
				}
			}
			}
			TraceRt.E0((67716369));
			goto IL_0029;
		}

		public static Graph GetElementGraph(object obj)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 7:
					return ((Task)(obj as Task)).ownerSystem as Graph;
				default:
					num = ((!(obj is Graph)) ? 6 : 1);
					break;
				case 3:
					return ((Node)(obj as Node)).graph;
				case 5:
					if (obj is Task)
					{
						num = 7;
						break;
					}
					return null;
				case 1:
					return (Graph)obj;
				case 4:
					return ((Connection)(obj as Connection)).graph;
				case 6:
					num = ((!(obj is Node)) ? 2 : 3);
					break;
				case 2:
					num = ((!(obj is Connection)) ? 5 : 4);
					break;
				}
			}
		}

		public unsafe HierarchyTree.Element GetFlatMetaGraph()
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0009;
			}
			goto IL_00e5;
			IL_00e5:
			num = 3;
			goto IL_0009;
			IL_0009:
			int num2 = default;
			HierarchyTree.Element element = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((num2 < ((Graph)(this)).allNodes.Count) ? 4 : 1);
					continue;
				case 2:
					element = new HierarchyTree.Element(this);
					num3 = 0;
					num2 = 0;
					goto IL_003a;
				case 3:
					num = ((((Graph)(this)).flatMetaGraph != null) ? 0 : 2);
					continue;
				case 0:
					return ((Graph)(this)).flatMetaGraph;
				case 4:
					((HierarchyTree.Element)(element)).AddChild((HierarchyTree.Element)(Graph.GetTreeNodeElement((Node)(((Graph)(this)).allNodes[num2]), (((byte)(0))) != 0, ref *(int*)((UIntPtr)(&num3)))));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_003a;
				case 1:
					{
						HierarchyTree.Element result;
						((Graph)(this)).flatMetaGraph = (HierarchyTree.Element)(result = element);
						return result;
					}
					IL_003a:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((527709054));
			goto IL_00e5;
		}

		public unsafe HierarchyTree.Element GetFullMetaGraph()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_018d;
			IL_018d:
			num = 6;
			goto IL_000c;
			IL_000c:
			HierarchyTree.Element element = default;
			Node node = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((HierarchyTree.Element)(element)).AddChild((HierarchyTree.Element)(Graph.GetTreeNodeElement((Node)(node), (((byte)(1))) != 0, ref *(int*)((UIntPtr)(&num3)))));
					goto IL_0199;
				case 9:
					node = ((Graph)(this)).allNodes[num2];
					if (((Node)(node)).ID > num3)
					{
						num = 0;
						continue;
					}
					goto IL_0199;
				case 7:
					element = new HierarchyTree.Element(this);
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (((Graph)(this)).primeNode != null)
					{
						num = 1;
						continue;
					}
					goto IL_0181;
				case 11:
					num = ((num2 >= ((Graph)(this)).allNodes.Count) ? 10 : 9);
					continue;
				case 4:
					return ((Graph)(this)).fullMetaGraph;
				case 5:
					num2 = 0;
					goto IL_0051;
				case 0:
					if (((Node)(node)).inConnections.Count == 0)
					{
						num = 2;
						continue;
					}
					goto IL_0199;
				case 1:
					((HierarchyTree.Element)(element)).AddChild((HierarchyTree.Element)(Graph.GetTreeNodeElement((Node)(((Graph)(this)).primeNode), (((byte)(1))) != 0, ref *(int*)((UIntPtr)(&num3)))));
					goto IL_0181;
				case 6:
					num = ((((Graph)(this)).fullMetaGraph == null) ? 7 : 4);
					continue;
				case 8:
					num2 += 1;
					goto IL_0051;
				case 10:
					{
						HierarchyTree.Element result;
						((Graph)(this)).fullMetaGraph = (HierarchyTree.Element)(result = element);
						return result;
					}
					IL_0181:
					num = 5;
					continue;
					IL_0051:
					num = 11;
					continue;
					IL_0199:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((473449804));
			goto IL_018d;
		}

		public HierarchyTree.Element GetNestedMetaGraph()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0068;
			IL_0068:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Graph)(this)).nestedMetaGraph == null) ? 3 : 2);
					continue;
				case 2:
					return ((Graph)(this)).nestedMetaGraph;
				case 3:
				{
					HierarchyTree.Element element = new HierarchyTree.Element(this);
					Graph.DigNestedGraphs((Graph)(this), (HierarchyTree.Element)(element));
					HierarchyTree.Element result;
					((Graph)(this)).nestedMetaGraph = (HierarchyTree.Element)(result = element);
					return result;
				}
				}
				break;
			}
			TraceRt.E0((239152270));
			goto IL_0068;
		}

		private static void DigNestedGraphs(Graph currentGraph, HierarchyTree.Element currentElement)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_007a;
			IL_007a:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			IGraphAssignable graphAssignable = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num2 >= ((Graph)(currentGraph)).allNodes.Count)
					{
						return;
					}
					num = 0;
					continue;
				case 4:
					Graph.DigNestedGraphs((Graph)(((IGraphAssignable)(graphAssignable)).subGraph), (HierarchyTree.Element)(((HierarchyTree.Element)(currentElement)).AddChild((HierarchyTree.Element)(new HierarchyTree.Element(graphAssignable)))));
					goto IL_011a;
				case 3:
					num2 = 0;
					goto IL_002f;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_002f;
				case 2:
					if (((IGraphAssignable)(graphAssignable)).subGraph != null)
					{
						num = 4;
						continue;
					}
					goto IL_011a;
				case 0:
					{
						graphAssignable = ((Graph)(currentGraph)).allNodes[num2] as IGraphAssignable;
						if (graphAssignable != null)
						{
							num = 2;
							continue;
						}
						goto IL_011a;
					}
					IL_011a:
					num = 1;
					continue;
					IL_002f:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((296154976));
			goto IL_007a;
		}

		private unsafe static HierarchyTree.Element GetTreeNodeElement(Node node, bool recurse, ref int lastID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0009;
			}
			goto IL_00c9;
			IL_00c9:
			num = 5;
			goto IL_0009;
			IL_0009:
			int num2 = default;
			Node node2 = default;
			HierarchyTree.Element element = default;
			HierarchyTree.Element element2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0032;
				case 0:
					node2 = ((Connection)(((Node)(node)).outConnections[num2])).targetNode;
					if (((Node)(node2)).ID > ((Node)(node)).ID)
					{
						num = 1;
						continue;
					}
					goto IL_00b1;
				case 5:
					element = Graph.CollectSubElements((IGraphElement)(node));
					num2 = 0;
					goto IL_0032;
				case 7:
					element2 = Graph.CollectSubElements((IGraphElement)(((Node)(node)).outConnections[num2]));
					((HierarchyTree.Element)(element)).AddChild((HierarchyTree.Element)(element2));
					if (recurse)
					{
						num = 0;
						continue;
					}
					goto IL_00b1;
				case 1:
					((HierarchyTree.Element)(element2)).AddChild((HierarchyTree.Element)(Graph.GetTreeNodeElement((Node)(node2), ((recurse ? ((byte)1) : ((byte)0))) != 0, ref *(int*)((UIntPtr)Unsafe.AsPointer(ref lastID)))));
					goto IL_00b1;
				case 3:
					num = ((num2 >= ((Node)(node)).outConnections.Count) ? 6 : 7);
					continue;
				case 6:
					{
						lastID = ((Node)(node)).ID;
						return element;
					}
					IL_0032:
					num = 3;
					continue;
					IL_00b1:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((253859783), (recurse ? 1 : 0));
			goto IL_00c9;
		}

		private static HierarchyTree.Element CollectSubElements(IGraphElement obj)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				<>c__DisplayClass237_0 CS$<>8__locals8 = new <>c__DisplayClass237_0();
				CS$<>8__locals8.parentElement = null;
				CS$<>8__locals8.stack = new Stack<HierarchyTree.Element>();
				JSONSerializer.SerializeAndExecuteNoCycles((Type)(obj.GetType()), (obj), (Action<object>)((Action<object>)((object o) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_000b;
					}
					goto IL_007a;
					IL_007a:
					num2 = 3;
					goto IL_000b;
					IL_000b:
					Stack<HierarchyTree.Element> stack = default;
					HierarchyTree.Element element2 = default;
					HierarchyTree.Element element = default;
					while (true)
					{
						Stack<HierarchyTree.Element> stack2;
						HierarchyTree.Element element3;
						switch (num2)
						{
						case 3:
							if (o is ISerializationCollectable)
							{
								num2 = 6;
								continue;
							}
							return;
						case 2:
							stack.Push(element2);
							return;
						case 4:
							stack2 = CS$<>8__locals8.stack;
							element3 = element;
							if (TraceRt.On)
							{
								element2 = element3;
								stack = stack2;
								num2 = 0;
								continue;
							}
							goto IL_00f5;
						case 0:
							stack2 = stack;
							element3 = element2;
							TraceRt.WS((132393604));
							goto IL_00f5;
						case 5:
							((HierarchyTree.Element)(CS$<>8__locals8.stack.Peek())).AddChild((HierarchyTree.Element)(element));
							goto IL_0072;
						case 6:
							{
								element = new HierarchyTree.Element(o);
								if (CS$<>8__locals8.stack.Count > 0)
								{
									num2 = 5;
									continue;
								}
								goto IL_0072;
							}
							IL_0072:
							num2 = 4;
							continue;
							IL_00f5:
							element2 = element3;
							stack = stack2;
							num2 = 2;
							continue;
						}
						break;
					}
					TraceRt.E0((221913758));
					goto IL_007a;
				})), (Action<object, fsData>)((Action<object, fsData>)((object o, fsData d) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 3;
						goto IL_0008;
					}
					goto IL_0024;
					IL_0024:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					<>c__DisplayClass237_0 obj3 = default;
					Stack<HierarchyTree.Element> stack2 = default;
					while (true)
					{
						<>c__DisplayClass237_0 obj2;
						Stack<HierarchyTree.Element> stack;
						switch (num2)
						{
						case 0:
							obj3.parentElement = stack2.Pop();
							return;
						case 1:
							if (o is ISerializationCollectable)
							{
								num2 = 4;
								continue;
							}
							return;
						case 2:
							obj2 = obj3;
							stack = stack2;
							TraceRt.WS((151932586));
							goto IL_00a5;
						case 4:
							{
								obj2 = CS$<>8__locals8;
								stack = CS$<>8__locals8.stack;
								if (TraceRt.On)
								{
									stack2 = stack;
									obj3 = obj2;
									num2 = 2;
									continue;
								}
								goto IL_00a5;
							}
							IL_00a5:
							stack2 = stack;
							obj3 = obj2;
							num2 = 0;
							continue;
						}
						break;
					}
					TraceRt.E0((432366350));
					goto IL_0024;
				})));
				return CS$<>8__locals8.parentElement;
			}
			}
			TraceRt.E0((489067161));
			goto IL_0037;
		}

		public IGraphElement GetTaskParentElement(Task targetTask)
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
			HierarchyTree.Element element = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					element = ((HierarchyTree.Element)(((Graph)(this)).GetFlatMetaGraph())).FindReferenceElement((targetTask));
					if (element != null)
					{
						goto IL_0074;
					}
					return null;
				case 2:
					return ((HierarchyTree.Element)(element)).GetFirstParentReferenceOfType<IGraphElement>();
				}
				break;
				IL_0074:
				num = 2;
			}
			TraceRt.E0((ExprUtility.Xor((1167665335), (1540110435))));
			goto IL_001c;
		}

		public IGraphElement GetParameterParentElement(BBParameter targetParameter)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			HierarchyTree.Element element = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					element = ((HierarchyTree.Element)(((Graph)(this)).GetFlatMetaGraph())).FindReferenceElement((targetParameter));
					if (element != null)
					{
						goto IL_002c;
					}
					return null;
				case 2:
					return ((HierarchyTree.Element)(element)).GetFirstParentReferenceOfType<IGraphElement>();
				}
				break;
				IL_002c:
				num = 2;
			}
			TraceRt.E0((257900748));
			goto IL_001c;
		}

		public static IEnumerable<Task> GetTasksInElement(IGraphElement target)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				List<Task> result = new List<Task>();
				JSONSerializer.SerializeAndExecuteNoCycles((Type)(target.GetType()), (target), (Action<object, fsData>)((Action<object, fsData>)((object o, fsData d) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_000b;
					}
					goto IL_002f;
					IL_002f:
					num2 = 0;
					goto IL_000b;
					IL_000b:
					List<Task> list = default;
					Task task = default;
					while (true)
					{
						List<Task> list2;
						Task task2;
						switch (num2)
						{
						case 3:
							list2 = list;
							task2 = task;
							TraceRt.WS((373535721));
							goto IL_00a8;
						case 2:
							list2 = result;
							task2 = (Task)o;
							if (TraceRt.On)
							{
								task = task2;
								list = list2;
								num2 = 3;
								continue;
							}
							goto IL_00a8;
						case 0:
							if (o is Task)
							{
								num2 = 2;
								continue;
							}
							return;
						case 4:
							{
								list.Add(task);
								return;
							}
							IL_00a8:
							task = task2;
							list = list2;
							num2 = 4;
							continue;
						}
						break;
					}
					TraceRt.E0((219012084));
					goto IL_002f;
				})));
				return result;
			}
			}
			TraceRt.E0((263945299));
			goto IL_0037;
		}

		public static IEnumerable<BBParameter> GetParametersInElement(IGraphElement target)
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
			{
				List<BBParameter> result = new List<BBParameter>();
				JSONSerializer.SerializeAndExecuteNoCycles((Type)(target.GetType()), (target), (Action<object, fsData>)((Action<object, fsData>)((object o, fsData d) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 2;
						goto IL_0008;
					}
					goto IL_006d;
					IL_006d:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					BBParameter bBParameter2 = default;
					List<BBParameter> list2 = default;
					while (true)
					{
						List<BBParameter> list;
						BBParameter bBParameter;
						switch (num2)
						{
						case 3:
							list = result;
							bBParameter = (BBParameter)o;
							if (TraceRt.On)
							{
								bBParameter2 = bBParameter;
								list2 = list;
								num2 = 0;
								continue;
							}
							goto IL_00a5;
						case 4:
							list2.Add(bBParameter2);
							return;
						case 1:
							if (o is BBParameter)
							{
								num2 = 3;
								continue;
							}
							return;
						case 0:
							{
								list = list2;
								bBParameter = bBParameter2;
								TraceRt.WS((378614345));
								goto IL_00a5;
							}
							IL_00a5:
							bBParameter2 = bBParameter;
							list2 = list;
							num2 = 4;
							continue;
						}
						break;
					}
					TraceRt.E0((259327147));
					goto IL_006d;
				})));
				return result;
			}
			}
			TraceRt.E0((120369607));
			goto IL_003a;
		}

		public virtual void OnAddNode()
		{
		}

		public void RemoveNode(Node node, bool recordUndo = true, bool force = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_045a;
			IL_045a:
			num = 14;
			goto IL_000c;
			IL_000c:
			<>c__DisplayClass243_0 obj = default;
			int num4 = default;
			int num2 = default;
			Node node4 = default;
			List<Node> list2 = default;
			Node node3 = default;
			while (true)
			{
				List<Node> list;
				Node node2;
				switch (num)
				{
				case 14:
					obj = new <>c__DisplayClass243_0();
					obj.node = node;
					if (!force)
					{
						num = 6;
						continue;
					}
					goto IL_04be;
				case 7:
				{
					int num3 = num4;
					num4 = num3 - (1);
					num = ((num3 > 0) ? 3 : 1);
					continue;
				}
				case 1:
					num2 = ((Node)(obj.node)).outConnections.Count;
					goto IL_04b2;
				case 12:
					if (((Graph)(this)).isTree)
					{
						num = 2;
						continue;
					}
					goto IL_04ca;
				case 10:
					if (((Node)(obj.node)).outConnections.Count == ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 21;
						continue;
					}
					goto IL_04ca;
				case 8:
					if (!Application.isPlaying)
					{
						num = 12;
						continue;
					}
					goto IL_04ca;
				case 20:
					((Graph)(this)).RemoveConnection((Connection)(((Node)(obj.node)).outConnections[ExprUtility.Multiply((-1691519837), (0))]), (((byte)(1))) != 0);
					((Connection)(((Node)(obj.node)).inConnections[0])).SetTargetNode((Node)(node4), (-1));
					goto IL_04ca;
				case 5:
					((Node)(obj.node)).OnDestroy();
					num4 = ((Node)(obj.node)).inConnections.Count;
					goto IL_038b;
				case 13:
					list = list2;
					node2 = node3;
					TraceRt.WS((291121474));
					goto IL_053b;
				case 6:
					if (((Type)(obj.node.GetType())).RTIsDefined<ProtectedSingletonAttribute>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
					{
						num = 18;
						continue;
					}
					goto IL_04be;
				case 21:
					node4 = ((Connection)(((Node)(obj.node)).outConnections[0])).targetNode;
					if (node4 != ((Connection)(((Node)(obj.node)).inConnections[ExprUtility.Multiply((-1691519837), (0))])).sourceNode)
					{
						num = 20;
						continue;
					}
					goto IL_04ca;
				case 2:
					if (((Node)(obj.node)).inConnections.Count == (1))
					{
						num = 10;
						continue;
					}
					goto IL_04ca;
				case 18:
					if (((IEnumerable<Node>)(((IEnumerable<Node>)(((Graph)(this)).allNodes)).Where((Func<Node, bool>)(new Func<Node, bool>(obj.<RemoveNode>b__0))))).Count() == (1))
					{
						return;
					}
					goto IL_04be;
				case 16:
					list2.Remove(node3);
					if (obj.node == ((Graph)(this)).primeNode)
					{
						num = 15;
						continue;
					}
					goto IL_04d6;
				case 3:
					((Graph)(this)).RemoveConnection((Connection)(((Node)(obj.node)).inConnections[num4]), (((byte)(1))) != 0);
					goto IL_038b;
				case 15:
					((Graph)(this)).primeNode = (Node)(((Graph)(this)).GetNodeWithID((ExprUtility.Add((((Node)(((Graph)(this)).primeNode)).ID), (1)))));
					goto IL_04d6;
				case 19:
					if (((Graph)(this)).allNodes.Contains(obj.node))
					{
						num = 8;
						continue;
					}
					return;
				case 0:
				{
					int num5 = num2;
					num2 = num5 - (1);
					num = ((num5 <= ExprUtility.Multiply((-1691519837), (0))) ? 17 : 11);
					continue;
				}
				case 17:
					list = ((Graph)(this)).allNodes;
					node2 = obj.node;
					if (TraceRt.On)
					{
						node3 = node2;
						list2 = list;
						num = 13;
						continue;
					}
					goto IL_053b;
				case 11:
					((Graph)(this)).RemoveConnection((Connection)(((Node)(obj.node)).outConnections[num2]), (((byte)(1))) != 0);
					goto IL_04b2;
				case 9:
					{
						((Graph)(this)).UpdateNodeIDs((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_04be:
					num = 19;
					continue;
					IL_04d6:
					num = 9;
					continue;
					IL_04ca:
					num = 5;
					continue;
					IL_04b2:
					num = 0;
					continue;
					IL_053b:
					node3 = node2;
					list2 = list;
					num = 16;
					continue;
					IL_038b:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E2((512957733), (recordUndo ? 1 : 0), (force ? 1 : 0));
			goto IL_045a;
		}

		public void AttachNode(Node node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_007f;
			IL_007f:
			num = 1;
			goto IL_000b;
			IL_000b:
			List<Connection> list6 = default;
			List<Node> list = default;
			Node node2 = default;
			List<Connection> list4 = default;
			while (true)
			{
				List<Connection> list5;
				List<Node> list2;
				Node node3;
				List<Connection> list3;
				switch (num)
				{
				case 5:
					list5 = list6;
					TraceRt.WS((423357222));
					goto IL_0113;
				case 3:
					list2 = list;
					node3 = node2;
					TraceRt.WS((479734235));
					goto IL_012e;
				case 0:
					list6.Clear();
					list2 = ((Graph)(this)).allNodes;
					node3 = node;
					if (TraceRt.On)
					{
						node2 = node3;
						list = list2;
						num = 3;
						continue;
					}
					goto IL_012e;
				case 7:
					list4.Clear();
					list5 = ((Node)(node)).outConnections;
					if (TraceRt.On)
					{
						list6 = list5;
						num = 5;
						continue;
					}
					goto IL_0113;
				case 1:
					list3 = ((Node)(node)).inConnections;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 4;
						continue;
					}
					goto IL_00fb;
				case 4:
					list3 = list4;
					TraceRt.WS((366657143));
					goto IL_00fb;
				case 6:
					{
						list.Add(node2);
						((Node)(node)).graph = (Graph)(this);
						BBParameter.SetBBFields((node), (IBlackboard)(((Graph)(this)).blackboard));
						using (IEnumerator<Task> enumerator = Graph.GetTasksInElement((IGraphElement)(node)).GetEnumerator())
						{
							while (true)
							{
								IL_019b:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0181;
										}
										num = 0;
										continue;
									}
									((Task)(enumerator.Current)).Validate((ITaskSystem)(this));
									goto IL_019b;
									continue;
									end_IL_0181:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						}
						((Node)(node)).Validate((Graph)(this));
						((Graph)(this)).UpdateNodeIDs((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_012e:
					node2 = node3;
					list = list2;
					num = 6;
					continue;
					IL_00fb:
					list4 = list3;
					num = 7;
					continue;
					IL_0113:
					list6 = list5;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((123119730));
			goto IL_007f;
		}

		public void RemoveConnection(Connection connection, bool recordUndo = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0080;
			IL_0080:
			num = 1;
			goto IL_0008;
			IL_0008:
			List<Connection> list = default;
			Connection connection2 = default;
			Connection connection3 = default;
			List<Connection> list2 = default;
			while (true)
			{
				List<Connection> list3;
				Connection connection4;
				List<Connection> list4;
				Connection connection5;
				switch (num)
				{
				case 6:
					list3 = list;
					connection4 = connection2;
					TraceRt.WS((76845597));
					goto IL_01d9;
				case 0:
					((Connection)(connection)).Reset((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0174;
				case 4:
					((Connection)(connection)).OnDestroy();
					((Node)(((Connection)(connection)).sourceNode)).OnChildDisconnected((((Node)(((Connection)(connection)).sourceNode)).outConnections.IndexOf(connection)));
					((Node)(((Connection)(connection)).targetNode)).OnParentDisconnected((((Node)(((Connection)(connection)).targetNode)).inConnections.IndexOf(connection)));
					list4 = ((Node)(((Connection)(connection)).sourceNode)).outConnections;
					connection5 = connection;
					if (TraceRt.On)
					{
						connection3 = connection5;
						list2 = list4;
						num = 5;
						continue;
					}
					goto IL_01be;
				case 1:
					if (Threader.applicationIsPlaying)
					{
						num = 0;
						continue;
					}
					goto IL_0174;
				case 5:
					list4 = list2;
					connection5 = connection3;
					TraceRt.WS((287566782));
					goto IL_01be;
				case 2:
					list2.Remove(connection3);
					list3 = ((Node)(((Connection)(connection)).targetNode)).inConnections;
					connection4 = connection;
					if (TraceRt.On)
					{
						connection2 = connection4;
						list = list3;
						num = 6;
						continue;
					}
					goto IL_01d9;
				case 7:
					{
						list.Remove(connection2);
						((Graph)(this)).UpdateNodeIDs((((byte)(0))) != 0);
						return;
					}
					IL_0174:
					num = 4;
					continue;
					IL_01d9:
					connection2 = connection4;
					list = list3;
					num = 7;
					continue;
					IL_01be:
					connection3 = connection5;
					list2 = list4;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Multiply((1117356541), (-419076750))), (recordUndo ? 1 : 0));
			goto IL_0080;
		}

		public virtual string GetDebugString()
		{
			int num = 1;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = ZString.Format((string)("{0}({1})"), (string)(name), (((Graph)(this)).graphId));
					if (((Graph)(this)).parentGraph != null)
					{
						break;
					}
					return text;
				case 0:
					return ZString.Concat((string)(((Graph)(((Graph)(this)).parentGraph)).GetDebugString()), (string)(" -> "), (string)(text));
				}
				num = 0;
			}
		}
	}
}
