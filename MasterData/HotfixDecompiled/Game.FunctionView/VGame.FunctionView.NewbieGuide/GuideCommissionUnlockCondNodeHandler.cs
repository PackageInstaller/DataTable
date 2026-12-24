namespace VGame.FunctionView.NewbieGuide
{
	public class GuideCommissionUnlockCondNodeHandler : AGuideBoolCondNodeHandler<GuideCommissionUnlockCondNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EvaluateAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideCommissionUnlockCondNode node;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 5 : 4);
					FlowOutput flowOutput2 = default;
					FlowOutput flowOutput5 = default;
					ETTask<bool> eTTask = default;
					object obj8 = default;
					object obj5 = default;
					bool flag = default;
					object obj2 = default;
					object obj4 = default;
					while (true)
					{
						object obj6;
						object obj7;
						string text2;
						FlowOutput flowOutput3;
						switch (num2)
						{
						case 3:
							flowOutput2 = flowOutput5;
							if (flowOutput2 != null)
							{
								num2 = 0;
								continue;
							}
							obj6 = null;
							goto IL_02c5;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b0;
						case 6:
							obj7 = obj8;
							text2 = "true";
							goto IL_02ef;
						case 1:
						{
							FlowOutput flowOutput = flowOutput2;
							Flow flow = this.flow;
							TraceRt.ViewEnter((6601197));
							((FlowOutput)(flowOutput)).Call((flow));
							TraceRt.ViewExit();
							break;
						}
						case 8:
							obj7 = obj8;
							text2 = "false";
							goto IL_02ef;
						default:
							eTTask = ((ETTask<bool>)(GuideCommissionUnlockCondNodeHandler.IsCommissionUnlockGuidePendingAsync((GuideCommissionUnlockCondNode)(node)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_01b0;
						case 11:
							num2 = ((obj5 != null) ? 1 : 7);
							continue;
						case 7:
							if (!flag)
							{
								obj8 = "[新手引导] 条件节点分支({0})引脚未连接，视为执行失败停止图(success=false) 节点:{1}({2})";
								num2 = 8;
							}
							else
							{
								obj8 = "[新手引导] 条件节点分支({0})引脚未连接，视为执行失败停止图(success=false) 节点:{1}({2})";
								num2 = 6;
							}
							continue;
						case 12:
							flowOutput3 = node.FalseOutput;
							goto IL_02b7;
						case 15:
							Log.LogInfo((string)(ZString.Format((string)("[新手引导] 赛事委托解锁条件节点：求值返回时条件图已停止，丢弃结果 result:{0}"), ((flag ? ((byte)1) : ((byte)0))) != 0)));
							break;
						case 0:
						{
							FlowOutput flowOutput4 = flowOutput2;
							TraceRt.ViewEnter((372354599));
							obj6 = ((Port)(flowOutput4)).GetFirstOutputConnection();
							TraceRt.ViewExit();
							goto IL_02c5;
						}
						case 2:
							flowOutput3 = node.TrueOutput;
							goto IL_02b7;
						case 9:
							if (((Graph)(((Node)(node)).graph)).isRunning)
							{
								num2 = ((!flag) ? 12 : 2);
								continue;
							}
							goto IL_00bb;
						case 14:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							if (((Node)(node)).graph != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_00bb;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 10:
							{
								object obj = obj2;
								object obj3 = obj4;
								GuideCommissionUnlockCondNode guideCommissionUnlockCondNode = node;
								TraceRt.ViewEnter((151073644));
								string text = ((Node)(guideCommissionUnlockCondNode)).name;
								TraceRt.ViewExit();
								Log.LogInfo((string)(ZString.Format((string)(obj), (string)(obj3), (string)(text), (string)(node.GetType().Name))));
								Graph graph = ((Node)(node)).graph;
								int num3 = 0;
								TraceRt.ViewEnter((246734025));
								((Graph)(graph)).Stop((((byte)num3)) != 0);
								TraceRt.ViewExit();
								break;
							}
							IL_02c5:
							obj5 = obj6;
							num2 = 11;
							continue;
							IL_00bb:
							num2 = 15;
							continue;
							IL_02b7:
							flowOutput5 = flowOutput3;
							num2 = 3;
							continue;
							IL_02ef:
							obj4 = text2;
							obj2 = obj7;
							num2 = 10;
							continue;
							IL_01b0:
							num2 = 14;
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <IsCommissionUnlockGuidePendingAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GuideCommissionUnlockCondNode node;

			private Scene <clientScene>5__2;

			private ScenarioComponent <scenario>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 15 : 12);
					ETTask<bool> eTTask = default;
					Scene scene = default;
					ref <IsCommissionUnlockGuidePendingAsync>d__2 reference2 = default;
					ref <IsCommissionUnlockGuidePendingAsync>d__2 reference3 = default;
					object obj2 = default;
					while (true)
					{
						ref <IsCommissionUnlockGuidePendingAsync>d__2 reference;
						object obj;
						switch (num2)
						{
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							if (((Entity)(<clientScene>5__2)).IsDisposed)
							{
								goto IL_022c;
							}
							num2 = 5;
							continue;
						case 8:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 2:
							eTTask = ((ETTask<bool>)(((ScenarioComponent)(<scenario>5__3)).EnsureScriptDataAsync((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_00ae;
						case 0:
							if (!((Entity)(<scenario>5__3)).IsDisposed)
							{
								num2 = 3;
								continue;
							}
							goto IL_022c;
						default:
						{
							<clientScene>5__2 = ((Node)(node)).ClientScene();
							Scene scene2 = <clientScene>5__2;
							if (scene2 == null)
							{
								scene = scene2;
								reference2 = ref this;
								num2 = 4;
							}
							else
							{
								scene = scene2;
								reference2 = ref this;
								num2 = 14;
							}
							continue;
						}
						case 6:
							Log.Error((string)("[新手引导] 赛事委托解锁条件节点：ScenarioComponent 不存在"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 7:
							flag = (byte)(0) != 0;
							break;
						case 9:
							Log.Error((string)("[新手引导] 赛事委托解锁条件节点：拉取剧本数据失败"));
							flag = (byte)(0) != 0;
							break;
						case 13:
							num2 = ((!ScenarioComponentSystem.IsCommissionEntranceGuideDone()) ? 2 : 8);
							continue;
						case 14:
							reference = ref reference2;
							obj = ((Entity)(scene)).ScenarioComp();
							goto IL_02f0;
						case 1:
							reference3.<scenario>5__3 = (ScenarioComponent)obj2;
							num2 = ((<scenario>5__3 != null) ? 13 : 6);
							continue;
						case 15:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ae;
						case 11:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 0 : 9);
							continue;
						case 4:
							reference = ref reference2;
							obj = null;
							goto IL_02f0;
						case 5:
							{
								flag = ((ScenarioComponent)(<scenario>5__3)).IsCommissionUnlockPending();
								break;
							}
							IL_022c:
							num2 = 7;
							continue;
							IL_02f0:
							obj2 = obj;
							reference3 = ref reference;
							num2 = 1;
							continue;
							IL_00ae:
							num2 = 11;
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
					<clientScene>5__2 = null;
					<scenario>5__3 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<clientScene>5__2 = null;
				<scenario>5__3 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override void Exec(Flow flow, GuideCommissionUnlockCondNode node)
		{
			((ETTask)(((GuideCommissionUnlockCondNodeHandler)(this)).EvaluateAsync((flow), (GuideCommissionUnlockCondNode)(node)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<EvaluateAsync>d__1))]
		private unsafe ETTask EvaluateAsync(Flow flow, GuideCommissionUnlockCondNode node)
		{
			<EvaluateAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideCommissionUnlockCondNodeHandler.<EvaluateAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<IsCommissionUnlockGuidePendingAsync>d__2))]
		private unsafe static ETTask<bool> IsCommissionUnlockGuidePendingAsync(GuideCommissionUnlockCondNode node)
		{
			<IsCommissionUnlockGuidePendingAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideCommissionUnlockCondNodeHandler.<IsCommissionUnlockGuidePendingAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
