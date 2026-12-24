namespace VGame.FunctionView
{
	public class CheckCharacterStatusNodeHandler : AExecTriggerNodeHandler<CheckCharacterStatusNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CheckCharacterStatusNode flowNode;

			public Flow flow;

			public CheckCharacterStatusNodeHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CheckCharacterStatusNodeHandler checkCharacterStatusNodeHandler = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 10 : 8);
					IStoryDataProvider storyDataProvider = default;
					IPCharacterEnum iPCharacterEnum = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
						{
							FlowOutput elseOutput = flowNode.elseOutput;
							Flow flow2 = this.flow;
							TraceRt.ViewEnter((797895273 ^ 0x3E59543F));
							((FlowOutput)(elseOutput)).Call((flow2));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 7:
							num2 = ((!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((IPCharacterEnum)((int)iPCharacterEnum))) ? 5 : 4);
							break;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								break;
							}
							goto IL_02b6;
						case 1:
							iPCharacterEnum = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition(((int)flowNode.Position));
							goto IL_0292;
						case 6:
						{
							FlowOutput elseOutput2 = flowNode.elseOutput;
							Flow flow4 = this.flow;
							TraceRt.ViewEnter((166090505));
							((FlowOutput)(elseOutput2)).Call((flow4));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 12:
						{
							FlowOutput trueOutput = flowNode.trueOutput;
							Flow flow3 = this.flow;
							TraceRt.ViewEnter((0x4F36A531 ^ 1202478991));
							((FlowOutput)(trueOutput)).Call((flow3));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 0:
							num2 = ((flowNode.Position != (CheckCharacterStatusNode.EPositionSelection)(4)) ? 1 : 2);
							break;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02b6;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
							((ETTask)(eTTask)).GetResult();
							storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
							num2 = ((storyDataProvider != null) ? 0 : 6);
							break;
						case 9:
						{
							FlowOutput falseOutput = flowNode.falseOutput;
							Flow flow = this.flow;
							TraceRt.ViewEnter((84951450));
							((FlowOutput)(falseOutput)).Call((flow));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 2:
							iPCharacterEnum = flowNode.CharacterIP;
							goto IL_0292;
						case 4:
							{
								List<int> list = ((IStoryDataProvider)(storyDataProvider)).GetCharacterStatusByIP((IPCharacterEnum)((int)iPCharacterEnum));
								num2 = (((CheckCharacterStatusNodeHandler)(checkCharacterStatusNodeHandler)).CheckCharacterStatusFromProvider((CheckCharacterStatusNode)(flowNode), (List<int>)(list)) ? 12 : 9);
								break;
							}
							IL_0292:
							num2 = 7;
							break;
							IL_02b6:
							num2 = 11;
							break;
						}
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected override void RegisterCustomPorts(CheckCharacterStatusNode flowNode)
		{
			TraceRt.ViewEnter((375507362));
			FlowOutput trueOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("true"), (string)(""));
			TraceRt.ViewExit();
			flowNode.trueOutput = trueOutput;
			TraceRt.ViewEnter((138946879));
			FlowOutput falseOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("false"), (string)(""));
			TraceRt.ViewExit();
			flowNode.falseOutput = falseOutput;
			TraceRt.ViewEnter((193180936));
			FlowOutput elseOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("else"), (string)(""));
			TraceRt.ViewExit();
			flowNode.elseOutput = elseOutput;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__3))]
		protected unsafe override ETTask ExecAsync(Flow flow, CheckCharacterStatusNode flowNode)
		{
			<ExecAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.flowNode = flowNode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CheckCharacterStatusNodeHandler.<ExecAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override FlowNode GetSimulatedNextNode(CheckCharacterStatusNode flowNode)
		{
			if (flowNode == null)
			{
				return null;
			}
			int num = 4;
			IStoryDataProvider storyDataProvider = default;
			CheckCharacterStatusNodeHandler checkCharacterStatusNodeHandler2 = default;
			IPCharacterEnum iPCharacterEnum = default;
			CheckCharacterStatusNodeHandler checkCharacterStatusNodeHandler = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				CheckCharacterStatusNodeHandler checkCharacterStatusNodeHandler3;
				FlowOutput flowOutput2;
				switch (num)
				{
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 5 : 10);
					break;
				case 1:
					checkCharacterStatusNodeHandler3 = checkCharacterStatusNodeHandler2;
					flowOutput2 = flowNode.trueOutput;
					goto IL_016f;
				case 9:
					checkCharacterStatusNodeHandler3 = checkCharacterStatusNodeHandler2;
					flowOutput2 = flowNode.falseOutput;
					goto IL_016f;
				case 6:
					return ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(flowNode.elseOutput));
				case 3:
					num = ((!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((IPCharacterEnum)((int)iPCharacterEnum))) ? 6 : 7);
					break;
				case 5:
					return ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(flowNode.elseOutput));
				case 0:
					iPCharacterEnum = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition(((int)flowNode.Position));
					goto IL_0066;
				case 7:
				{
					List<int> list = ((IStoryDataProvider)(storyDataProvider)).GetCharacterStatusByIP((IPCharacterEnum)((int)iPCharacterEnum));
					if (!((CheckCharacterStatusNodeHandler)(this)).CheckCharacterStatusFromProvider((CheckCharacterStatusNode)(flowNode), (List<int>)(list)))
					{
						checkCharacterStatusNodeHandler2 = this;
						num = 9;
					}
					else
					{
						checkCharacterStatusNodeHandler2 = this;
						num = 1;
					}
					break;
				}
				case 10:
					num = ((flowNode.Position == (CheckCharacterStatusNode.EPositionSelection)(4)) ? 2 : 0);
					break;
				case 2:
					iPCharacterEnum = flowNode.CharacterIP;
					goto IL_0066;
				case 8:
					{
						return ((ATriggerNodeHandler)(checkCharacterStatusNodeHandler)).GetNextNodeByPort((FlowOutput)(flowOutput));
					}
					IL_0066:
					num = 3;
					break;
					IL_016f:
					flowOutput = flowOutput2;
					checkCharacterStatusNodeHandler = checkCharacterStatusNodeHandler3;
					num = 8;
					break;
				}
			}
		}

		private bool CheckCharacterStatusFromProvider(CheckCharacterStatusNode flowNode, List<int> statusList)
		{
			int num = 3;
			HashSet<int> hashSet = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.Info((string)("[Story][Node]CheckCharacterStatusNode, no status ids specified"));
					return (byte)(0) != 0;
				default:
					num = ((flowNode.StatusIds.Count == 0) ? 1 : 0);
					continue;
				case 0:
				{
					Dictionary<int, bool>[] array = new Dictionary<int, bool>[1];
					array[0] = flowNode.StatusIds;
					Log.Info((string)(ZString.Format((string)("[Story][Node]CheckCharacterStatusNode, order status ids: {0}"), (string)(ZString.Join((string)(","), (array))))));
					hashSet = new HashSet<int>();
					if (statusList != null)
					{
						num = 2;
						continue;
					}
					break;
				}
				case 2:
				{
					List<int>.Enumerator enumerator = statusList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_010b:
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
									goto end_IL_00da;
								}
								int current = enumerator.Current;
								((HashSet<int>)(hashSet)).Add((current));
								goto IL_010b;
								continue;
								end_IL_00da:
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
					break;
				}
				}
				break;
			}
			switch (0)
			{
			default:
			{
				HashSet<int>[] array2 = new HashSet<int>[1];
				array2[0] = hashSet;
				Log.Info((string)(ZString.Format((string)("[Story][Node]CheckCharacterStatusNode, all status ids: {0}"), (string)(ZString.Join((string)(","), (array2))))));
				Dictionary<int, bool>.KeyCollection.Enumerator enumerator2 = flowNode.StatusIds.Keys.GetEnumerator();
				try
				{
					int current2 = default;
					while (true)
					{
						IL_01e9:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								Log.Info((string)(ZString.Format((string)("[Story][Node]CheckCharacterStatusNode, character does not have status {0}"), (current2))));
								return (byte)(0) != 0;
							case 0:
								if (!enumerator2.MoveNext())
								{
									goto end_IL_01cb;
								}
								num = 1;
								continue;
							}
							current2 = enumerator2.Current;
							if (!((HashSet<int>)(hashSet)).Contains((current2)))
							{
								num = 2;
								continue;
							}
							goto IL_01e9;
							continue;
							end_IL_01cb:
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
				return 0 switch
				{
					_ => (byte)(1) != 0, 
				};
			}
			}
		}
	}
}
