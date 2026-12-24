namespace VGame.FunctionView
{
	public class LuckyMomentNodeHandler : AExecTriggerNodeHandler<LuckyMomentNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LuckyMomentNodeHandler <>4__this;

			public LuckyMomentNode node;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LuckyMomentNodeHandler luckyMomentNodeHandler = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 8);
					ETTask eTTask = default;
					Variable<bool> variable2 = default;
					int num4 = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 2:
						{
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene3 = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<string, string, string> evt_ShowUIPanel3 = new Evt_ShowUIPanel<string, string, string>
							{
								PanelName = "LuckyMomentPanel",
								p1 = Lang.GetText((luckyMomentNodeHandler.cachedNode.Content), (((byte)(0))) != 0),
								p2 = Lang.GetText((luckyMomentNodeHandler.cachedNode.Option1), (((byte)(0))) != 0),
								p3 = Lang.GetText((luckyMomentNodeHandler.cachedNode.Option2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)
							};
							TraceRt.ViewEnter((66633542));
							((ET.EventSystem)(eventSystem3)).Publish((Scene)(clientScene3), (evt_ShowUIPanel3));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 5:
							((ETTask)(eTTask)).GetResult();
							num2 = ((luckyMomentNodeHandler.cachedNode.Stage != ELuckyMomentStage.Join) ? 6 : 2);
							continue;
						case 4:
							num3 = (((Variable<bool>)(variable2)).value ? 1 : 0);
							break;
						case 3:
							num3 = 0;
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018e;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
						{
							bool p = (byte)num4 != 0;
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<LiveRoomData, bool> evt_ShowUIPanel2 = new Evt_ShowUIPanel<LiveRoomData, bool>
							{
								PanelName = "LiveRoomPanel",
								p1 = luckyMomentNodeHandler.cachedNode.Data,
								p2 = p
							};
							TraceRt.ViewEnter((130034224));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(clientScene2), (evt_ShowUIPanel2));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_018e;
						}
						case 6:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<string, string> evt_ShowUIPanel = new Evt_ShowUIPanel<string, string>
							{
								PanelName = "LuckyMomentPanel",
								p1 = Lang.GetText((luckyMomentNodeHandler.cachedNode.Content), (((byte)(0))) != 0),
								p2 = Lang.GetText((luckyMomentNodeHandler.cachedNode.Option3), (((byte)(0))) != 0)
							};
							TraceRt.ViewEnter((237592707));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						default:
							{
								luckyMomentNodeHandler.cachedNode = node;
								luckyMomentNodeHandler.cachedNode.cachedFlow = flow;
								EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Node)(luckyMomentNodeHandler.cachedNode)).ClientScene())).GetComponent<EventDispatcherComponent>();
								((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnUIClose>)(new Action<Evt_OnUIClose>(luckyMomentNodeHandler.OnCallBack)), (((byte)(0))) != 0);
								((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnLuckyMomentBtn>)(new Action<Evt_OnLuckyMomentBtn>(luckyMomentNodeHandler.OnClickOption)), (((byte)(0))) != 0);
								((LuckyMomentNode)(luckyMomentNodeHandler.cachedNode)).ApplyPreloadedAssets();
								Variable<bool> variable = ((IBlackboard)(((Node)(luckyMomentNodeHandler.cachedNode)).graphBlackboard)).GetVariable<bool>((string)("IsSubLiveRoom"));
								if (variable == null)
								{
									variable2 = variable;
									num2 = 3;
								}
								else
								{
									variable2 = variable;
									num2 = 4;
								}
								continue;
							}
							IL_018e:
							num2 = 5;
							continue;
						}
						num4 = num3;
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
		private struct <OnOpenTransition>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 5 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
						{
							ET.EventSystem eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene4 = YIUIComponent.ClientScene;
							Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
							{
								PanelName = "CommonTransitionPanel"
							};
							TraceRt.ViewEnter((17371009));
							((ET.EventSystem)(eventSystem4)).Publish((Scene)(clientScene4), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((500), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00fe;
						}
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c2;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 1);
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fe;
						case 0:
						{
							((ETTask)(eTTask)).GetResult();
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_CloseUIPanelWithOutTween evt_CloseUIPanelWithOutTween = new Evt_CloseUIPanelWithOutTween
							{
								PanelName = "LuckyMomentPanel"
							};
							TraceRt.ViewEnter((229628));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_CloseUIPanelWithOutTween));
							TraceRt.ViewExit();
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene3 = YIUIComponent.ClientScene;
							Evt_CloseUIPanelWithOutTween evt_CloseUIPanelWithOutTween2 = new Evt_CloseUIPanelWithOutTween
							{
								PanelName = "LiveRoomPanel"
							};
							TraceRt.ViewEnter((5740744));
							((ET.EventSystem)(eventSystem3)).Publish((Scene)(clientScene3), (evt_CloseUIPanelWithOutTween2));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((1200), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01c2;
						}
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
								{
									PanelName = "CommonTransitionPanel"
								};
								TraceRt.ViewEnter((0x59307000 ^ 1610499527));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseUIPanel));
								TraceRt.ViewExit();
								break;
							}
							IL_00fe:
							num2 = 0;
							continue;
							IL_01c2:
							num2 = 7;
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
		private struct <Prepare>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LuckyMomentNode flowNode;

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
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ed;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00ed;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (((FlowNode)(flowNode)).isPreparing ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
								break;
							}
							IL_00ed:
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
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private LuckyMomentNode cachedNode;

		public override void OnNodePreload(LuckyMomentNode flowNode, List<string> lstRes)
		{
			((ATriggerNodeHandler<LuckyMomentNode>)(this)).OnNodePreload((LuckyMomentNode)(flowNode), (List<string>)(lstRes));
			LiveRoomNodeHandler.GatherResources((LiveRoomData)(flowNode.Data), (List<string>)(lstRes));
		}

		[AsyncStateMachine(typeof(<Prepare>d__2))]
		public unsafe override ETTask<bool> Prepare(Flow flow, LuckyMomentNode flowNode)
		{
			<Prepare>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.flowNode = flowNode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(LuckyMomentNodeHandler.<Prepare>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__3))]
		protected unsafe override ETTask ExecAsync(Flow flow, LuckyMomentNode node)
		{
			<ExecAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LuckyMomentNodeHandler.<ExecAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnCallBack(Evt_OnUIClose evt)
		{
			int num = 5;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent;
				switch (num)
				{
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent5)).UnRegisterEvent((Action<Evt_OnLuckyMomentBtn>)(new Action<Evt_OnLuckyMomentBtn>(OnClickOption)));
					goto case 1;
				case 4:
				{
					EventDispatcherComponent eventDispatcherComponent6 = ((Entity)(((Node)(cachedNode)).ClientScene())).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent6 == null)
					{
						eventDispatcherComponent7 = eventDispatcherComponent6;
						eventDispatcherComponent2 = eventDispatcherComponent6;
						num = 3;
					}
					else
					{
						eventDispatcherComponent7 = eventDispatcherComponent6;
						eventDispatcherComponent2 = eventDispatcherComponent6;
						num = 6;
					}
					break;
				}
				case 6:
					eventDispatcherComponent = eventDispatcherComponent2;
					((EventDispatcherComponent)(eventDispatcherComponent7)).UnRegisterEvent((Action<Evt_OnUIClose>)(new Action<Evt_OnUIClose>(OnCallBack)));
					goto IL_00e2;
				case 1:
					num = 2;
					break;
				default:
					if (!(evt.PanelName != "LuckyMomentPanel"))
					{
						num = 4;
						break;
					}
					return;
				case 7:
				{
					EventDispatcherComponent eventDispatcherComponent3 = eventDispatcherComponent4;
					if (eventDispatcherComponent3 == null)
					{
						eventDispatcherComponent5 = eventDispatcherComponent3;
						num = 1;
					}
					else
					{
						eventDispatcherComponent5 = eventDispatcherComponent3;
						num = 0;
					}
					break;
				}
				case 3:
					eventDispatcherComponent = eventDispatcherComponent2;
					goto IL_00e2;
				case 2:
					{
						FlowOutput output = cachedNode.output;
						Flow cachedFlow = cachedNode.cachedFlow;
						TraceRt.ViewEnter((35719278));
						((FlowOutput)(output)).Call((cachedFlow));
						TraceRt.ViewExit();
						return;
					}
					IL_00e2:
					eventDispatcherComponent4 = eventDispatcherComponent;
					num = 7;
					break;
				}
			}
		}

		private void OnClickOption(Evt_OnLuckyMomentBtn evt)
		{
			int num = 6;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent4;
				switch (num)
				{
				case 2:
					num = 5;
					break;
				case 7:
					eventDispatcherComponent4 = eventDispatcherComponent5;
					((EventDispatcherComponent)(eventDispatcherComponent6)).UnRegisterEvent((Action<Evt_OnUIClose>)(new Action<Evt_OnUIClose>(OnCallBack)));
					goto IL_01a0;
				case 0:
				{
					EventDispatcherComponent eventDispatcherComponent7 = ((Entity)(((Node)(cachedNode)).ClientScene())).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent7 == null)
					{
						eventDispatcherComponent6 = eventDispatcherComponent7;
						eventDispatcherComponent5 = eventDispatcherComponent7;
						num = 3;
					}
					else
					{
						eventDispatcherComponent6 = eventDispatcherComponent7;
						eventDispatcherComponent5 = eventDispatcherComponent7;
						num = 7;
					}
					break;
				}
				case 9:
					if (cachedNode.ClickOptionFlag)
					{
						return;
					}
					num = 10;
					break;
				case 5:
				{
					FlowOutput output = cachedNode.output;
					Flow cachedFlow = cachedNode.cachedFlow;
					TraceRt.ViewEnter((240488049));
					((FlowOutput)(output)).Call((cachedFlow));
					TraceRt.ViewExit();
					goto IL_003d;
				}
				case 10:
					cachedNode.ClickOptionFlag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((ETTask)(((LuckyMomentNodeHandler)(this)).OnOpenTransition())).Coroutine();
					goto IL_003d;
				case 3:
					eventDispatcherComponent4 = eventDispatcherComponent5;
					goto IL_01a0;
				default:
					num = ((!cachedNode.LastNode) ? 0 : 9);
					break;
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent3)).UnRegisterEvent((Action<Evt_OnLuckyMomentBtn>)(new Action<Evt_OnLuckyMomentBtn>(OnClickOption)));
					goto case 2;
				case 8:
				{
					EventDispatcherComponent eventDispatcherComponent = eventDispatcherComponent2;
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent3 = eventDispatcherComponent;
						num = 2;
					}
					else
					{
						eventDispatcherComponent3 = eventDispatcherComponent;
						num = 4;
					}
					break;
				}
				case 1:
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_SendBulletComment
						{
							Content = evt.Content
						}));
						return;
					}
					IL_01a0:
					eventDispatcherComponent2 = eventDispatcherComponent4;
					num = 8;
					break;
					IL_003d:
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpenTransition>d__6))]
		private unsafe ETTask OnOpenTransition()
		{
			<OnOpenTransition>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LuckyMomentNodeHandler.<OnOpenTransition>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
