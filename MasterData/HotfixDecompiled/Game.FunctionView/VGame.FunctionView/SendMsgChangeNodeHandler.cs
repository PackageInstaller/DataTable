namespace VGame.FunctionView
{
	public class SendMsgChangeNodeHandler : AExecTriggerNodeHandler<SendMsgChangeNode>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public SendMsgChangeNodeHandler <>4__this;

			public SendMsgChangeNode node;

			internal void <ExecAsync>b__0(Evt_MsgChangeSeen evt)
			{
				((SendMsgChangeNodeHandler)(<>4__this)).OnSeen((SendMsgChangeNode)(node), (evt));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SendMsgChangeNodeHandler <>4__this;

			public SendMsgChangeNode node;

			public Flow flow;

			private <>c__DisplayClass1_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SendMsgChangeNodeHandler sendMsgChangeNodeHandler = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 21, 
						2 => 9, 
						1 => 19, 
						_ => 12, 
					};
					EventDispatcherComponent eventDispatcherComponent2 = default;
					ETTask eTTask = default;
					ET.EventSystem eventSystem2 = default;
					Scene scene2 = default;
					ref Evt_MsgChange reference2 = default;
					ET.EventSystem eventSystem6 = default;
					Scene scene6 = default;
					ref Evt_MsgChange reference5 = default;
					long changeMsgId = default;
					Evt_MsgChange evt_MsgChange = default;
					ulong result = default;
					ref Evt_MsgChange reference4 = default;
					Scene scene4 = default;
					ET.EventSystem eventSystem4 = default;
					ETTask<bool> eTTask2 = default;
					ET.EventSystem eventSystem8 = default;
					Scene scene8 = default;
					ref Evt_MsgChange reference6 = default;
					PhoneTxt newMsg = default;
					while (true)
					{
						ET.EventSystem eventSystem;
						Scene scene;
						ref Evt_MsgChange reference;
						PhoneTxt phoneTxt;
						ET.EventSystem eventSystem3;
						Scene scene3;
						ref Evt_MsgChange reference3;
						long num3;
						switch (num2)
						{
						case 14:
						{
							<>8__1.node._onMsgChangeSeenHandler = (Evt_MsgChangeSeen evt) =>
							{
								((SendMsgChangeNodeHandler)(<>8__1.<>4__this)).OnSeen((SendMsgChangeNode)(<>8__1.node), (evt));
							};
							EventDispatcherComponent eventDispatcherComponent = YIUIComponent.EventDispatcher;
							if (eventDispatcherComponent == null)
							{
								eventDispatcherComponent2 = eventDispatcherComponent;
								num2 = 3;
							}
							else
							{
								eventDispatcherComponent2 = eventDispatcherComponent;
								num2 = 16;
							}
							continue;
						}
						case 13:
							((ETTask)(eTTask)).GetResult();
							break;
						case 20:
						{
							eventSystem = eventSystem2;
							scene = scene2;
							reference = ref reference2;
							string text = Lang.GetPhoneText((<>8__1.node.changeTextId), (((byte)(0))) != 0);
							TraceRt.ViewEnter((25150933));
							phoneTxt = (PhoneTxt)(string)(text);
							TraceRt.ViewExit();
							goto IL_06e1;
						}
						case 16:
							((EventDispatcherComponent)(eventDispatcherComponent2)).RegisterEvent((Action<Evt_MsgChangeSeen>)(<>8__1.node._onMsgChangeSeenHandler), (((byte)(0))) != 0);
							goto case 3;
						case 19:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0475;
						case 23:
						{
							ET.EventSystem eventSystem5 = eventSystem6;
							Scene scene5 = scene6;
							reference5.ChangeMsgId = (ulong)changeMsgId;
							if (!Lang.IsPhoneTextPureString((<>8__1.node.changeTextId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))
							{
								reference2 = ref evt_MsgChange;
								scene2 = scene5;
								eventSystem2 = eventSystem5;
								num2 = 20;
							}
							else
							{
								reference2 = ref evt_MsgChange;
								scene2 = scene5;
								eventSystem2 = eventSystem5;
								num2 = 24;
							}
							continue;
						}
						case 24:
						{
							eventSystem = eventSystem2;
							scene = scene2;
							reference = ref reference2;
							int changeTextId = <>8__1.node.changeTextId;
							TraceRt.ViewEnter((0x17A52265 ^ 458098071));
							phoneTxt = (PhoneTxt)(changeTextId);
							TraceRt.ViewExit();
							goto IL_06e1;
						}
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							num2 = 4;
							continue;
						case 17:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 18:
							((SendMsgChangeNodeHandler)(sendMsgChangeNodeHandler)).ContinueFromExternal((SendMsgChangeNode)(<>8__1.node));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0475;
						case 11:
						{
							ET.EventSystem eventSystem9 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							evt_MsgChange = default;
							if (!ulong.TryParse(<>8__1.node.changeMsgId, out result))
							{
								reference4 = ref evt_MsgChange;
								scene4 = clientScene;
								eventSystem4 = eventSystem9;
								num2 = 10;
							}
							else
							{
								reference4 = ref evt_MsgChange;
								scene4 = clientScene;
								eventSystem4 = eventSystem9;
								num2 = 0;
							}
							continue;
						}
						case 6:
						{
							LogicTimerComponent logicTimerComponent = ET.Singleton<LogicTimerComponent>.Instance;
							FP fP = (<>8__1.node.delay);
							TraceRt.ViewEnter((0x26341688 ^ 952009351));
							ETTask<bool> eTTask3 = ((LogicTimerComponent)(logicTimerComponent)).WaitAsync((fP), (ETCancellationToken)(null));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask<bool>)(eTTask3)).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0340;
						}
						case 22:
							((ETTask<bool>)(eTTask2)).GetResult();
							goto IL_02a0;
						default:
							<>8__1 = new <>c__DisplayClass1_0();
							<>8__1.<>4__this = <>4__this;
							<>8__1.node = node;
							if (((FlowNode)(<>8__1.node)).isPreparing)
							{
								break;
							}
							num2 = 15;
							continue;
						case 7:
							((SendMsgChangeNodeHandler)(sendMsgChangeNodeHandler)).WaitTimeoutAsync((SendMsgChangeNode)(<>8__1.node), (<>8__1.node.maxWaitSeconds));
							goto IL_05b8;
						case 5:
						{
							ET.EventSystem eventSystem7 = eventSystem8;
							Scene scene7 = scene8;
							reference6.NewMsg = newMsg;
							evt_MsgChange.NeedConfirmSeen = <>8__1.node.waitSeeChange;
							Evt_MsgChange evt_MsgChange2 = evt_MsgChange;
							TraceRt.ViewEnter((197564947));
							((ET.EventSystem)(eventSystem7)).Publish((Scene)(scene7), (evt_MsgChange2));
							TraceRt.ViewExit();
							num2 = ((!SendMsgChangeNodeHandler.WaitExternalContinue((SendMsgChangeNode)(<>8__1.node))) ? 18 : 14);
							continue;
						}
						case 15:
							<>8__1.node.cachedFlow = flow;
							if (<>8__1.node.delay > 0)
							{
								num2 = 6;
								continue;
							}
							goto IL_02a0;
						case 10:
							eventSystem3 = eventSystem4;
							scene3 = scene4;
							reference3 = ref reference4;
							num3 = 0;
							goto IL_06a9;
						case 4:
							if (<>8__1.node.maxWaitSeconds > 0)
							{
								num2 = 7;
								continue;
							}
							goto IL_05b8;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 0:
							eventSystem3 = eventSystem4;
							scene3 = scene4;
							reference3 = ref reference4;
							num3 = (long)result;
							goto IL_06a9;
						case 21:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0340;
						case 25:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_0228;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0228;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0228:
							num2 = 2;
							continue;
							IL_06a9:
							changeMsgId = num3;
							reference5 = ref reference3;
							scene6 = scene3;
							eventSystem6 = eventSystem3;
							num2 = 23;
							continue;
							IL_05b8:
							num2 = 25;
							continue;
							IL_0475:
							num2 = 13;
							continue;
							IL_02a0:
							num2 = 11;
							continue;
							IL_0340:
							num2 = 22;
							continue;
							IL_06e1:
							newMsg = phoneTxt;
							reference6 = ref reference;
							scene8 = scene;
							eventSystem8 = eventSystem;
							num2 = 5;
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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
		private struct <WaitTimeoutAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public int seconds;

			public SendMsgChangeNode node;

			public SendMsgChangeNodeHandler <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SendMsgChangeNodeHandler sendMsgChangeNodeHandler = <>4__this;
				try
				{
					switch (0)
					{
					default:
					{
						int num2;
						try
						{
							num2 = ((num == 0) ? 1 : 3);
							ETTask<bool> awaiter = default;
							while (true)
							{
								switch (num2)
								{
								case 1:
									awaiter = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0144;
								case 0:
									num = (<>1__state = 0);
									<>u__1 = awaiter;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								default:
								{
									LogicTimerComponent logicTimerComponent = ET.Singleton<LogicTimerComponent>.Instance;
									FP fP = (seconds);
									TraceRt.ViewEnter((91112280));
									ETTask<bool> eTTask = ((LogicTimerComponent)(logicTimerComponent)).WaitAsync((fP), (ETCancellationToken)(null));
									TraceRt.ViewExit();
									awaiter = ((ETTask<bool>)(eTTask)).GetAwaiter();
									if (!((ETTask<bool>)(awaiter)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_0144;
								}
								case 2:
									{
										((ETTask<bool>)(awaiter)).GetResult();
										break;
									}
									IL_0144:
									num2 = 2;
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
								Log.LogWarning((string)("[变更信息] 等待计时异常：{0}"), (string)(ex2.Message));
								break;
							}
							}
							break;
						}
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (node != null)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								if (node._onMsgChangeSeenHandler == null)
								{
									break;
								}
								num2 = 0;
								continue;
							case 0:
								Log.LogWarning((string)("[变更信息] 等玩家看到超时({0}s)，自动继续。消息ID:{1}"), (seconds), (string)(node.changeMsgId));
								((SendMsgChangeNodeHandler)(sendMsgChangeNodeHandler)).ContinueFromExternal((SendMsgChangeNode)(node));
								break;
							}
							break;
						}
						break;
					}
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception exception = ex3;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public override void OnGraphStoped(SendMsgChangeNode flowNode)
		{
			SendMsgChangeNodeHandler.UnRegisterSeen((SendMsgChangeNode)(flowNode));
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__1))]
		protected unsafe override ETTask ExecAsync(Flow flow, SendMsgChangeNode node)
		{
			<ExecAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SendMsgChangeNodeHandler.<ExecAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool WaitExternalContinue(SendMsgChangeNode node)
		{
			return node.waitSeeChange;
		}

		private void ContinueFromExternal(SendMsgChangeNode node)
		{
			int num = 2;
			FlowOutput flowOutput2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
				{
					FlowOutput flowOutput = flowOutput2;
					Flow cachedFlow = node.cachedFlow;
					TraceRt.ViewEnter((ExprUtility.Xor((-1534554161), (-1282752381))));
					((FlowOutput)(flowOutput)).Call((cachedFlow));
					TraceRt.ViewExit();
					return;
				}
				}
				SendMsgChangeNodeHandler.UnRegisterSeen((SendMsgChangeNode)(node));
				FlowOutput output = node.output;
				if (output == null)
				{
					flowOutput2 = output;
					num = 0;
				}
				else
				{
					flowOutput2 = output;
					num = 1;
				}
			}
		}

		private void OnSeen(SendMsgChangeNode node, Evt_MsgChangeSeen evt)
		{
			ulong result = default;
						goto __obf_state_237_default;
			__obf_state_237_default:
				if (!ulong.TryParse(node.changeMsgId, out result))
				{
					return;
				}
				goto __obf_state_237_0;
			__obf_state_237_0:
				if (evt.MsgId != result)
				{
					return;
				}
				goto __obf_state_237_1;
			__obf_state_237_1:
				Log.LogInfo((string)("[变更信息] 玩家已经看到消息ID:{0}"), (string)(node.changeMsgId));
				((SendMsgChangeNodeHandler)(this)).ContinueFromExternal((SendMsgChangeNode)(node));
				return;


		}

		[AsyncStateMachine(typeof(<WaitTimeoutAsync>d__5))]
		private void WaitTimeoutAsync(SendMsgChangeNode node, int seconds)
		{
			<WaitTimeoutAsync>d__5 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.node = node;
			stateMachine.seconds = seconds;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		private static void UnRegisterSeen(SendMsgChangeNode node)
		{
			if (node == null)
			{
				return;
			}
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (node._onMsgChangeSeenHandler != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 4;
					}
					break;
				}
				case 2:
					num = 0;
					break;
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_MsgChangeSeen>)(node._onMsgChangeSeenHandler));
					goto case 2;
				case 0:
					node._onMsgChangeSeenHandler = null;
					return;
				}
			}
		}
	}
}
