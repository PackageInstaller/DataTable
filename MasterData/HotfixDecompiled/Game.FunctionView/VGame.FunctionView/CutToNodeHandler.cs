namespace VGame.FunctionView
{
	public class CutToNodeHandler : AExecTriggerNodeHandler<CutToNode>, ICloseAbleHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Close>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CutToNodeHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CutToNodeHandler cutToNodeHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							Log.Info((string)("[CutToNodeHandler] Close"));
							eTTask = ((ETTask)(((ICutToStrategy)(((CutToNodeHandler)(cutToNodeHandler)).GetStrategy((CutToNodeType)((int)cutToNodeHandler._catchNode.cutToType)))).AfterTransition((CutToNode)(cutToNodeHandler._catchNode)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0055;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0055;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0055:
							num2 = 3;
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
		private struct <CloseImmediately>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CutToNodeHandler <>4__this;

			public CutToNode cacheNode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CutToNodeHandler cutToNodeHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							num2 = ((num != (1)) ? 2 : 3);
							continue;
						case 6:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((CutToNodeHandler)(cutToNodeHandler)).Close((AGlobalScriptBase)(cacheNode), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0201;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ExprUtility.Add((1943620627), (-1943618627))), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00b2;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b2;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0201;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b2:
							num2 = 6;
							continue;
							IL_0201:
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
		private struct <ClosePreviousNode>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CutToNode _catchNode;

			private IEnumerator<BinderConnection> <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<>7__wrap1 = ((Port)(_catchNode.input)).GetPortConnections().GetEnumerator();
					}
					try
					{
						if (num != 0)
						{
							goto IL_0133;
						}
						int num2 = 1;
						goto IL_0074;
						IL_0074:
						FlowNode flowNode = default;
						AFlowNodeHandler aFlowNodeHandler = default;
						ICloseAbleHandler closeAbleHandler = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
							{
								FlowNode flowNode2 = flowNode;
								TraceRt.ViewEnter((131548190));
								((Node)(flowNode2)).TryGetHandler(out *(AFlowNodeHandler*)((UIntPtr)(&aFlowNodeHandler)));
								TraceRt.ViewExit();
								closeAbleHandler = aFlowNodeHandler as ICloseAbleHandler;
								if (closeAbleHandler != null)
								{
									num2 = 5;
									continue;
								}
								break;
							}
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 6:
								((ETTask)(eTTask)).GetResult();
								break;
							case 4:
								if (<>7__wrap1.MoveNext())
								{
									num2 = 2;
									continue;
								}
								goto end_IL_0074;
							default:
								flowNode = ((Connection)(<>7__wrap1.Current)).sourceNode as FlowNode;
								if (flowNode != null)
								{
									num2 = 0;
									continue;
								}
								break;
							case 5:
								eTTask = ((ETTask)(((ICloseAbleHandler)(closeAbleHandler)).Close((AGlobalScriptBase)(_catchNode), (0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_013f;
							case 1:
								{
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_013f;
								}
								IL_013f:
								num2 = 6;
								continue;
							}
							goto IL_0133;
							continue;
							end_IL_0074:
							break;
						}
						goto end_IL_006b;
						IL_0133:
						num2 = 4;
						goto IL_0074;
						end_IL_006b:;
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								<>7__wrap1.Dispose();
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								if (<>7__wrap1 != null)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap1 = null;
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <ExecAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CutToNode node;

			public Flow flow;

			public CutToNodeHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CutToNodeHandler cutToNodeHandler = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 12, 
						2 => 1, 
						3 => 22, 
						0 => 11, 
						_ => 24, 
					};
					ICutToStrategy cutToStrategy = default;
					PhoneStrategy phoneStrategy = default;
					ETTask eTTask = default;
					string text = default;
					string text2 = default;
					Scene scene = default;
					Variable<string> variable2 = default;
					Variable<string> variable = default;
					while (true)
					{
						switch (num2)
						{
						case 19:
							cutToNodeHandler._catchNode = node;
							cutToStrategy = ((CutToNodeHandler)(cutToNodeHandler)).GetStrategy((CutToNodeType)((int)cutToNodeHandler._catchNode.cutToType));
							((EventDispatcherComponent)(((Entity)(((Node)(cutToNodeHandler._catchNode)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CallNodeEnd>)(new Action<Evt_CallNodeEnd>(cutToNodeHandler.OnCallBack)), (((byte)(0))) != 0);
							phoneStrategy = cutToStrategy as PhoneStrategy;
							num2 = ((phoneStrategy != null) ? 27 : 14);
							break;
						case 16:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 14:
							eTTask = ((ETTask)(((ICutToStrategy)(cutToStrategy)).BeforeTransition((CutToNode)(cutToNodeHandler._catchNode)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								break;
							}
							goto IL_0682;
						case 13:
							((ETTask)(eTTask)).GetResult();
							goto IL_05a9;
						case 27:
							text = "LeagueRigisterPanel";
							text2 = "FullScreenVideoPanel";
							if (((ValueInput<string>)(cutToNodeHandler._catchNode.lastPanelName)).value != null)
							{
								num2 = 8;
								break;
							}
							goto IL_02f6;
						case 21:
							((ETTask)(eTTask)).GetResult();
							goto IL_05a9;
						case 15:
						{
							FlowOutput output = node.output;
							Flow flow = this.flow;
							TraceRt.ViewEnter((81193156));
							((FlowOutput)(output)).Call((flow));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 18:
							if (((ValueInput<string>)(cutToNodeHandler._catchNode.nextPanelName)).value != null)
							{
								num2 = 3;
								break;
							}
							goto IL_05b5;
						case 4:
						{
							UIPostProcessComponent uIPostProcessComponent = UIPostProcessComponentSystem.GetOrAdd((Scene)(scene));
							cutToNodeHandler._catchNode.curVolumnId = ((UIPostProcessComponent)(uIPostProcessComponent)).AddVolume((VolumeAssetPathType)(1), (string)(null), ((FP)(0)), (default));
							goto IL_0123;
						}
						case 20:
							((ETTask)(eTTask)).GetResult();
							DialogueUtil.SetCutToNodeDelayExecutionCallback((Action<ICutToNodeBase, AGlobalScriptBase, int>)(new Action<ICutToNodeBase, AGlobalScriptBase, int>(cutToNodeHandler.OnCloseCallBack)), (ICutToNodeBase)(cutToNodeHandler._catchNode), (0));
							scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							if (scene != null)
							{
								num2 = 26;
								break;
							}
							goto IL_0123;
						case 9:
							text = ((Variable<string>)(variable2)).value;
							goto IL_02f6;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0369;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0381;
						case 10:
							eTTask = ((ETTask)(((PhoneStrategy)(phoneStrategy)).BeforeTransition((CutToNode)(cutToNodeHandler._catchNode), (string)(text), (string)(text2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_0369;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							((ETTask)(((CutToNodeHandler)(cutToNodeHandler)).CloseImmediately((CutToNode)(cutToNodeHandler._catchNode)))).Coroutine();
							goto end_IL_0037;
						case 22:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0326;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							variable = ((IBlackboard)(((Node)(cutToNodeHandler._catchNode)).graphBlackboard)).GetVariable<string>((string)(((ValueInput<string>)(cutToNodeHandler._catchNode.nextPanelName)).value));
							if (variable != null)
							{
								num2 = 6;
								break;
							}
							goto IL_05b5;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0682;
						case 23:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((CutToNodeHandler)(cutToNodeHandler)).ClosePreviousNode((CutToNode)(cutToNodeHandler._catchNode)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 16;
								break;
							}
							goto IL_0326;
						case 8:
							variable2 = ((IBlackboard)(((Node)(cutToNodeHandler._catchNode)).graphBlackboard)).GetVariable<string>((string)(((ValueInput<string>)(cutToNodeHandler._catchNode.lastPanelName)).value));
							if (variable2 != null)
							{
								num2 = 9;
								break;
							}
							goto IL_02f6;
						case 25:
						{
							FlowOutput output2 = cutToNodeHandler._catchNode.output;
							Flow flow2 = this.flow;
							TraceRt.ViewEnter((306291276));
							((FlowOutput)(output2)).Call((flow2));
							TraceRt.ViewExit();
							if (!CutToNodeHandler.IsDelayCloseUntilNextCutscene((CutToNodeType)((int)cutToNodeHandler._catchNode.cutToType)))
							{
								num2 = 5;
								break;
							}
							goto end_IL_0037;
						}
						case 6:
							text2 = ((Variable<string>)(variable)).value;
							goto IL_05b5;
						case 2:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 26:
							if (cutToNodeHandler._catchNode.openHackEffect)
							{
								num2 = 4;
								break;
							}
							goto IL_0123;
						default:
							num2 = (((FlowNode)(node)).isPreparing ? 15 : 19);
							break;
						case 17:
							{
								eTTask = ((ETTask)(((CutToNodeHandler)(cutToNodeHandler)).OnExec())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									break;
								}
								goto IL_0381;
							}
							IL_05b5:
							num2 = 10;
							break;
							IL_02f6:
							num2 = 18;
							break;
							IL_05a9:
							num2 = 17;
							break;
							IL_0326:
							num2 = 20;
							break;
							IL_0381:
							num2 = 23;
							break;
							IL_0369:
							num2 = 13;
							break;
							IL_0123:
							num2 = 25;
							break;
							IL_0682:
							num2 = 21;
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

		[CompilerGenerated]
		private sealed class <LoadNextSceneAsync>d__19 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <LoadNextSceneAsync>d__19(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 2;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((num2 != (1)) ? 4 : 3);
						break;
					case 0:
						<>1__state = -1;
						<>2__current = null;
						<>1__state = 1;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					default:
						num2 = <>1__state;
						num = ((num2 != 0) ? 1 : 0);
						break;
					case 4:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 3:
						<>1__state = -1;
						return (byte)(0) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnExec>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private unsafe void MoveNext()
			{
				try
				{
					switch (0)
					{
					default:
						DialogueUtil.TryCallPreCutToNodeExecution((AGlobalScriptBase)(null));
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

		[CompilerGenerated]
		private sealed class <UnloadCurrentSceneAsync>d__18 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <UnloadCurrentSceneAsync>d__18(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 4;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((num2 == (1)) ? 0 : 3);
						break;
					default:
						num2 = <>1__state;
						num = ((num2 == 0) ? 2 : 1);
						break;
					case 3:
						return (byte)(0) != 0;
					case 2:
						<>1__state = -1;
						<>2__current = null;
						<>1__state = 1;
						return (byte)(1) != 0;
					case 0:
						<>1__state = -1;
						return (byte)(0) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		private CutToNode _catchNode;

		private Dictionary<CutToNodeType, ICutToStrategy> _strategies;

		private Dictionary<CutToNodeType, ICutToStrategy> Strategies
		{
			get
			{
								goto __obf_state_171_default;
				__obf_state_171_1:
					((CutToNodeHandler)(this)).InitializeStrategies();
					goto IL_001a;
				__obf_state_171_default:
					if (_strategies == null)
					{
						goto __obf_state_171_1;
					}
					goto IL_001a;
				__obf_state_171_0:
					{
						return _strategies;
					}
				IL_001a:
					goto __obf_state_171_0;


			}
		}

		protected override void RegisterCustomPorts(CutToNode flowNode)
		{
			CutToNode cutToNode = flowNode;
			CutToNode cutToNode2 = flowNode;
			ValueHandler<int> valueHandler = () => flowNode.curVolumnId;
			TraceRt.ViewEnter((525580486));
			ValueOutput<int> valueOutput = ((FlowNode)(cutToNode2)).AddValueOutput((string)("valueOut"), (ValueHandler<int>)(valueHandler), (string)(""));
			TraceRt.ViewExit();
			cutToNode.valueOutput = valueOutput;
			CutToNode cutToNode3 = flowNode;
			CutToNode cutToNode4 = flowNode;
			TraceRt.ViewEnter((287322297));
			ValueInput<string> lastPanelName = ((FlowNode)(cutToNode4)).AddValueInput<string>((string)("ValueLast"), (string)(""));
			TraceRt.ViewExit();
			cutToNode3.lastPanelName = lastPanelName;
			CutToNode cutToNode5 = flowNode;
			CutToNode cutToNode6 = flowNode;
			TraceRt.ViewEnter((256358440));
			ValueInput<string> nextPanelName = ((FlowNode)(cutToNode6)).AddValueInput<string>((string)("ValueNext"), (string)(""));
			TraceRt.ViewExit();
			cutToNode5.nextPanelName = nextPanelName;
		}

		public override void OnGraphStarted(CutToNode flowNode)
		{
			flowNode.eventDispatcherComp = ((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<EventDispatcherComponent>();
		}

		public override void OnGraphStoped(CutToNode flowNode)
		{
			int num = 0;
			BinderConnection binderConnection = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					FlowInput input = flowNode.input;
					TraceRt.ViewEnter((409919114));
					BinderConnection binderConnection2 = ((Port)(input)).GetFirstInputConnection();
					TraceRt.ViewExit();
					binderConnection = binderConnection2;
					if (binderConnection == null)
					{
						return;
					}
					break;
				}
				case 1:
				{
					DialogueNode dialogueNode = ((Connection)(binderConnection)).targetNode as DialogueNode;
					DialogueNode dialogueNode2 = ((ATriggerNodeHandler)(this)).GetOutputNode<DialogueNode>((FlowOutput)(flowNode.output));
					((CutToNodeHandler)(this)).OnNodeFinish((DialogueNode)(dialogueNode), (FlowNode)(dialogueNode2));
					return;
				}
				}
				num = 1;
			}
		}

		private void OnNodeFinish(DialogueNode flowNode, FlowNode nextNode = null)
		{
			int num = 3;
			object obj13 = default;
			object obj9 = default;
			object obj8 = default;
			object obj5 = default;
			object obj7 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			while (true)
			{
				object obj12;
				object obj14;
				object obj10;
				object obj11;
				string text;
				switch (num)
				{
				case 4:
					obj12 = obj13;
					obj14 = null;
					goto IL_00d9;
				case 2:
					obj10 = obj9;
					obj11 = obj8;
					TraceRt.ViewEnter((453623128));
					text = ((Node)(nextNode)).name;
					TraceRt.ViewExit();
					goto IL_0104;
				default:
					if (flowNode == null)
					{
						obj13 = "OnNodeFinish flowNode:{0} -> {1}";
						num = 4;
					}
					else
					{
						obj13 = "OnNodeFinish flowNode:{0} -> {1}";
						num = 6;
					}
					break;
				case 5:
					obj10 = obj9;
					obj11 = obj8;
					text = "NULL";
					goto IL_0104;
				case 6:
					obj12 = obj13;
					TraceRt.ViewEnter((ExprUtility.Xor((1145716730), (1514405355))));
					obj14 = ((Node)(flowNode)).name;
					TraceRt.ViewExit();
					goto IL_00d9;
				case 0:
				{
					object obj4 = obj5;
					object obj6 = obj7;
					if (nextNode == null)
					{
						obj8 = obj6;
						obj9 = obj4;
						num = 5;
					}
					else
					{
						obj8 = obj6;
						obj9 = obj4;
						num = 2;
					}
					break;
				}
				case 1:
					{
						Log.LogInfo((string)(obj), (string)(obj2), (string)(obj3));
						return;
					}
					IL_0104:
					obj3 = text;
					obj2 = obj11;
					obj = obj10;
					num = 1;
					break;
					IL_00d9:
					obj7 = obj14;
					obj5 = obj12;
					num = 0;
					break;
				}
			}
		}

		private void InitializeStrategies()
		{
			_strategies = new Dictionary<CutToNodeType, ICutToStrategy>
			{
				[(CutToNodeType)2] = new ColorStrategy(Color.white),
				[(CutToNodeType)(1)] = new ColorStrategy(Color.black),
				[(CutToNodeType)ExprUtility.Multiply((-1691519837), (0))] = new DefaultStrategy(),
				[(CutToNodeType)3] = new AnimateStrategy((ScreenTransitionStyle)ExprUtility.Multiply((-1691519837), (0))),
				[(CutToNodeType)(4)] = new LoadingStrategy("ScheduleTransitionPanel"),
				[(CutToNodeType)5] = new ColorStrategy(Color.white),
				[(CutToNodeType)6] = new ColorStrategy(Color.black),
				[(CutToNodeType)7] = new PhoneStrategy("PhoneDeskBgPanel")
			};
		}

		private ICutToStrategy GetStrategy(CutToNodeType type)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((CutToNodeHandler)(this)).Strategies[(CutToNodeType)ExprUtility.Multiply((-1691519837), (0))];
				}
				if (!((CutToNodeHandler)(this)).Strategies.TryGetValue(type, out var value))
				{
					num = 1;
					continue;
				}
				return value;
			}
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__10))]
		protected unsafe override ETTask ExecAsync(Flow flow, CutToNode node)
		{
			<ExecAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CutToNodeHandler.<ExecAsync>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool IsDelayCloseUntilNextCutscene(CutToNodeType type)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return type == (CutToNodeType)6;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((type == (CutToNodeType)5) ? 0 : 2);
			}
		}

		[AsyncStateMachine(typeof(<CloseImmediately>d__12))]
		private unsafe ETTask CloseImmediately(CutToNode cacheNode)
		{
			<CloseImmediately>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.cacheNode = cacheNode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CutToNodeHandler.<CloseImmediately>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnCloseCallBack(ICutToNodeBase _catchNode, AGlobalScriptBase callNode, int param)
		{
			((ETTask)(((CutToNodeHandler)(this)).Close((AGlobalScriptBase)(callNode), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnExec>d__14))]
		public unsafe ETTask OnExec()
		{
			<OnExec>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CutToNodeHandler.<OnExec>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Close>d__15))]
		public unsafe ETTask Close(AGlobalScriptBase caller, int param = 0)
		{
			<Close>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CutToNodeHandler.<Close>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ClosePreviousNode>d__16))]
		private unsafe ETTask ClosePreviousNode(CutToNode _catchNode)
		{
			<ClosePreviousNode>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj._catchNode = _catchNode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CutToNodeHandler.<ClosePreviousNode>d__16*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnCallBack(Evt_CallNodeEnd evt)
		{
		}

		[IteratorStateMachine(typeof(<UnloadCurrentSceneAsync>d__18))]
		private IEnumerator UnloadCurrentSceneAsync(CutToNodeType node)
		{
			return new <UnloadCurrentSceneAsync>d__18(0);
		}

		[IteratorStateMachine(typeof(<LoadNextSceneAsync>d__19))]
		private IEnumerator LoadNextSceneAsync(CutToNodeType node)
		{
			return new <LoadNextSceneAsync>d__19(0);
		}
	}
}
