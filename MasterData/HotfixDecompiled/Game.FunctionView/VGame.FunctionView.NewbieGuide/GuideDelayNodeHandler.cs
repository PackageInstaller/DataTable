namespace VGame.FunctionView.NewbieGuide
{
	public class GuideDelayNodeHandler : AGuideFlowNodeHandler<GuideDelayNode>
	{
		private sealed class PreWaitInfo
		{
			public bool Arrived;

			private bool _released;

			private System.Action _release;

			public void Bind(System.Action release)
			{
				_release = release;
			}

			public void Release()
			{
				int num = 3;
				System.Action action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						_released = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						System.Action release = _release;
						if (release == null)
						{
							action = release;
							num = 2;
						}
						else
						{
							action = release;
							num = 1;
						}
						break;
					}
					case 2:
						return;
					default:
						if (_released)
						{
							return;
						}
						num = 0;
						break;
					case 1:
						action();
						return;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public GuideDelayNode node;

			internal bool <PreRegisterWait>b__0(Evt_UIOpenTweenFinished evt)
			{
				return evt.PanelName == node.PanelName;
			}

			internal bool <PreRegisterWait>b__1(Evt_UICloseTweenFinished evt)
			{
				return evt.PanelName == node.PanelName;
			}

			internal bool <PreRegisterWait>b__2(Evt_UIOpenTweenFinished evt)
			{
				return evt.ViewResName == node.PanelName;
			}

			internal bool <PreRegisterWait>b__3(Evt_UICloseTweenFinished evt)
			{
				return evt.ViewResName == node.PanelName;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public GuideDelayNode node;

			internal bool <WaitUIOrTimeoutAsync>b__0(Evt_UIOpenTweenFinished evt)
			{
				return evt.PanelName == node.PanelName;
			}

			internal bool <WaitUIOrTimeoutAsync>b__1(Evt_UICloseTweenFinished evt)
			{
				return evt.PanelName == node.PanelName;
			}

			internal bool <WaitUIOrTimeoutAsync>b__2(Evt_UIOpenTweenFinished evt)
			{
				return evt.ViewResName == node.PanelName;
			}

			internal bool <WaitUIOrTimeoutAsync>b__3(Evt_UICloseTweenFinished evt)
			{
				return evt.ViewResName == node.PanelName;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass9_0<T> where T : struct
		{
			public bool settled;

			public bool eventArrived;

			public ETTask tcs;

			public Func<T, bool> match;

			public Action<bool> settle;

			internal void <WaitEventOrTimeoutAsync>b__0(bool arrived)
			{
				if (!settled)
				{
					settled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					eventArrived = arrived;
					((ETTask)(tcs)).SetResult();
				}
			}

			internal void <WaitEventOrTimeoutAsync>b__2()
			{
				settle((byte)(0) != 0);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideDelayNode node;

			public Flow flow;

			public GuideDelayNodeHandler <>4__this;

			private int <waitMs>5__2;

			private bool <eventArrived>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuideDelayNodeHandler guideDelayNodeHandler = <>4__this;
				try
				{
					ETTask eTTask = default;
					int num2;
					ref <ExecAsync>d__6 reference2 = default;
					ref <ExecAsync>d__6 reference3 = default;
					int num4 = default;
					switch (num)
					{
					default:
						num2 = 7;
						goto IL_0037;
					case 0:
						num2 = 8;
						goto IL_0037;
					case 1:
					case 2:
						try
						{
							num2 = 3;
							ETTask<bool> eTTask2 = default;
							while (true)
							{
								switch (num2)
								{
								case 9:
									eTTask2 = ((ETTask<bool>)(GuideDelayNodeHandler.WaitUIOrTimeoutAsync((GuideDelayNode)(node), (<waitMs>5__2)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask2)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_0304;
								case 8:
									((ETTask)(eTTask)).GetResult();
									break;
								case 0:
									eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((<waitMs>5__2), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_0310;
								default:
									num2 = ((num == (1)) ? 5 : 10);
									continue;
								case 1:
									eTTask2 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0304;
								case 2:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 5:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0310;
								case 7:
									num2 = ((node.WaitType != EGuideDelayWaitType.None) ? 9 : 0);
									continue;
								case 10:
									num2 = ((num != 2) ? 7 : 1);
									continue;
								case 6:
								{
									bool flag = ((ETTask<bool>)(eTTask2)).GetResult();
									<eventArrived>5__3 = flag;
									break;
								}
								case 4:
									{
										num = (<>1__state = 2);
										<>u__1 = eTTask2;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
										return;
									}
									IL_0304:
									num2 = 6;
									continue;
									IL_0310:
									num2 = 8;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 2;
										continue;
									}
									break;
								case 1:
									((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).RecoverLayerOption();
									break;
								case 2:
									if (!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).CanLayerBlockOption)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						num2 = 3;
						break;
					case 3:
						{
							num2 = 1;
							break;
						}
						IL_0037:
						while (true)
						{
							ref <ExecAsync>d__6 reference;
							int num3;
							switch (num2)
							{
							case 4:
								if (node.WaitMs <= ExprUtility.Multiply((-1691519837), (0)))
								{
									reference2 = ref this;
									num2 = 3;
								}
								else
								{
									reference2 = ref this;
									num2 = 0;
								}
								continue;
							case 8:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00a9;
							default:
								node.cachedFlow = flow;
								num2 = (GuideDelayNodeHandler.ConsumePreWait((GuideDelayNode)(node)) ? 5 : 4);
								continue;
							case 6:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 5:
								Log.Info((string)(ZString.Format((string)("[新手引导] 延时节点：等待事件已提前到达，直接推进 类型:{0} 面板:{1}"), (EGuideDelayWaitType)((int)node.WaitType), (string)(node.PanelName))));
								eTTask = ((ETTask)(((AGuideFlowNodeHandler<GuideDelayNode>)(guideDelayNodeHandler)).CompleteAsync((flow), (GuideDelayNode)(node)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_00a9;
							case 1:
								((ETTask)(eTTask)).GetResult();
								goto end_IL_0037;
							case 2:
								reference3.<waitMs>5__2 = num4;
								((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).BanLayerOption((ExprUtility.Divide((<waitMs>5__2), (474423589))));
								<eventArrived>5__3 = (byte)(0) != 0;
								break;
							case 0:
								reference = ref reference2;
								num3 = node.WaitMs;
								goto IL_0257;
							case 3:
								{
									reference = ref reference2;
									num3 = 1;
									goto IL_0257;
								}
								IL_0257:
								num4 = num3;
								reference3 = ref reference;
								num2 = 2;
								continue;
								IL_00a9:
								num2 = 1;
								continue;
							}
							goto case 1;
							continue;
							end_IL_0037:
							break;
						}
						goto end_IL_002b;
					}
					while (true)
					{
						switch (num2)
						{
						case 6:
							if (!<eventArrived>5__3)
							{
								num2 = 4;
								continue;
							}
							goto IL_05f6;
						case 2:
							eTTask = ((ETTask)(((AGuideFlowNodeHandler<GuideDelayNode>)(guideDelayNodeHandler)).CompleteAsync((flow), (GuideDelayNode)(node)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_05a6;
						default:
							if (node.WaitType != EGuideDelayWaitType.None)
							{
								num2 = 6;
								continue;
							}
							goto IL_05f6;
						case 5:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05a6;
						case 4:
							Log.Warning((string)(ZString.Format((string)("[新手引导] 延时节点：超时兜底推进（事件未到达）类型:{0} 面板:{1} 超时:{2}ms"), (EGuideDelayWaitType)((int)node.WaitType), (string)(node.PanelName), (<waitMs>5__2))));
							goto IL_05f6;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_05f6:
							num2 = 2;
							continue;
							IL_05a6:
							num2 = 0;
							continue;
						}
						break;
					}
					end_IL_002b:;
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
		private struct <ImmediateFalse>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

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
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0046;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0046;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_0046:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RunTimeout>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int waitMs;

			public ETCancellationToken token;

			public System.Action settle;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0107;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((waitMs), (ETCancellationToken)(token), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0107;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								settle();
								break;
							}
							IL_0107:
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
		private struct <WaitEventOrTimeoutAsync>d__9<T> : IAsyncStateMachine where T : struct
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Func<T, bool> match;

			public int waitMs;

			private <>c__DisplayClass9_0<T> <>8__1;

			private ETCancellationToken <timeoutToken>5__2;

			private EventDispatcherComponent <dispatcher>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				bool flag;
				try
				{
					if (num != 0)
					{
						<>8__1 = new <>c__DisplayClass9_0<T>();
						<>8__1.match = match;
						<>8__1.settled = (byte)(0) != 0;
						<>8__1.eventArrived = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						<>8__1.tcs = ETTask.Create((((byte)(0))) != 0);
						<>8__1.settle = (bool arrived) =>
						{
							if (!<>8__1.settled)
							{
								<>8__1.settled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								<>8__1.eventArrived = arrived;
								((ETTask)(<>8__1.tcs)).SetResult();
							}
						};
						<timeoutToken>5__2 = new ETCancellationToken();
						<dispatcher>5__3 = YIUIComponent.EventDispatcher;
						<dispatcher>5__3?.RegisterEvent<T>(OnTrigger, (byte)(0) != 0);
					}
					try
					{
						ETTask awaiter;
						if (num != 0)
						{
							((ETTask)(GuideDelayNodeHandler.RunTimeout((waitMs), (System.Action)((System.Action)(() =>
							{
								<>8__1.settle((byte)(0) != 0);
							})), (ETCancellationToken)(<timeoutToken>5__2)))).Coroutine();
							awaiter = ((ETTask)(<>8__1.tcs)).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						else
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
						}
						((ETTask)(awaiter)).GetResult();
					}
					finally
					{
						if (num < ExprUtility.Multiply((-1691519837), (0)))
						{
							((ETCancellationToken)(<timeoutToken>5__2)).Cancel();
							<dispatcher>5__3?.UnRegisterEvent<T>(OnTrigger);
						}
					}
					flag = <>8__1.eventArrived;
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					<>8__1 = null;
					<timeoutToken>5__2 = null;
					<dispatcher>5__3 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = -2;
				<>8__1 = null;
				<timeoutToken>5__2 = null;
				<dispatcher>5__3 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
				void OnTrigger(T evt)
				{
					if (((<>c__DisplayClass9_0<T>)(object)this).match(evt))
					{
						((<>c__DisplayClass9_0<T>)(object)this).settle((byte)(1) != 0);
					}
				}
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

		public void PreRegisterWait(GuideDelayNode node)
		{
			int num = 2;
			<>c__DisplayClass1_0 obj = default;
			PreWaitInfo preWaitInfo = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (obj.node.WaitType == EGuideDelayWaitType.None)
					{
						return;
					}
					num = 7;
					break;
				case 7:
				{
					GuideDelayNodeHandler.ReleasePreWait((GuideDelayNode)(obj.node));
					EGuideDelayWaitType waitType = obj.node.WaitType;
					switch (waitType - (1))
					{
					case EGuideDelayWaitType.WaitUIClose:
						num = 4;
						goto end_IL_0009;
					case EGuideDelayWaitType.WaitViewOpen:
						num = 0;
						goto end_IL_0009;
					case EGuideDelayWaitType.None:
						num = 5;
						goto end_IL_0009;
					case EGuideDelayWaitType.WaitUIOpen:
						num = 6;
						goto end_IL_0009;
					}
					preWaitInfo = null;
					goto IL_013e;
				}
				case 6:
					preWaitInfo = GuideDelayNodeHandler.SubscribePreWait<Evt_UICloseTweenFinished>((GuideDelayNode)(obj.node), (Func<Evt_UICloseTweenFinished, bool>)(new Func<Evt_UICloseTweenFinished, bool>(obj.<PreRegisterWait>b__1)));
					goto IL_013e;
				case 0:
					preWaitInfo = GuideDelayNodeHandler.SubscribePreWait<Evt_UICloseTweenFinished>((GuideDelayNode)(obj.node), (Func<Evt_UICloseTweenFinished, bool>)(new Func<Evt_UICloseTweenFinished, bool>(obj.<PreRegisterWait>b__3)));
					goto IL_013e;
				case 4:
					preWaitInfo = GuideDelayNodeHandler.SubscribePreWait<Evt_UIOpenTweenFinished>((GuideDelayNode)(obj.node), (Func<Evt_UIOpenTweenFinished, bool>)(new Func<Evt_UIOpenTweenFinished, bool>(obj.<PreRegisterWait>b__2)));
					goto IL_013e;
				case 5:
					preWaitInfo = GuideDelayNodeHandler.SubscribePreWait<Evt_UIOpenTweenFinished>((GuideDelayNode)(obj.node), (Func<Evt_UIOpenTweenFinished, bool>)(new Func<Evt_UIOpenTweenFinished, bool>(obj.<PreRegisterWait>b__0)));
					goto IL_013e;
				default:
					obj = new <>c__DisplayClass1_0();
					obj.node = node;
					if (obj.node != null)
					{
						num = 3;
						break;
					}
					return;
				case 1:
					{
						PreWaitInfo preWaitState = preWaitInfo;
						obj.node.PreWaitState = preWaitState;
						return;
					}
					IL_013e:
					num = 1;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		private static PreWaitInfo SubscribePreWait<T>(GuideDelayNode node, Func<T, bool> match) where T : struct
		{
			EventDispatcherComponent dispatcher = YIUIComponent.EventDispatcher;
			if (dispatcher == null)
			{
				return null;
			}
			PreWaitInfo info = new PreWaitInfo();
			dispatcher.RegisterEvent<T>(OnTrigger, (byte)(0) != 0);
			((GuideDelayNodeHandler.PreWaitInfo)(info)).Bind((System.Action)((System.Action)(() =>
			{
				dispatcher.UnRegisterEvent<T>(OnTrigger);
				if (node.PreWaitState == info)
				{
					node.PreWaitState = null;
				}
			})));
			return info;
			void OnTrigger(T evt)
			{
				if (match(evt))
				{
					info.Arrived = (byte)(1) != 0;
				}
			}
		}

		private static void ReleasePreWait(GuideDelayNode node)
		{
			int num = 2;
			PreWaitInfo preWaitInfo = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 1;
					continue;
				case 0:
					((GuideDelayNodeHandler.PreWaitInfo)(preWaitInfo)).Release();
					goto case 3;
				case 1:
					node.PreWaitState = null;
					return;
				}
				PreWaitInfo obj = node.PreWaitState as PreWaitInfo;
				if (obj == null)
				{
					preWaitInfo = obj;
					num = 3;
				}
				else
				{
					preWaitInfo = obj;
					num = 0;
				}
			}
		}

		private static bool ConsumePreWait(GuideDelayNode node)
		{
			int num = 1;
			PreWaitInfo preWaitInfo = default;
			while (true)
			{
				switch (num)
				{
				default:
					preWaitInfo = node.PreWaitState as PreWaitInfo;
					num = ((preWaitInfo == null) ? 0 : 2);
					break;
				case 0:
					return (byte)(0) != 0;
				case 2:
				{
					bool arrived = preWaitInfo.Arrived;
					GuideDelayNodeHandler.ReleasePreWait((GuideDelayNode)(node));
					return arrived;
				}
				}
			}
		}

		public override void OnGraphStoped(GuideDelayNode node)
		{
			if (node != null)
			{
				switch (0)
				{
				}
				GuideDelayNodeHandler.ReleasePreWait((GuideDelayNode)(node));
			}
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__6))]
		protected unsafe override ETTask ExecAsync(Flow flow, GuideDelayNode node)
		{
			<ExecAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideDelayNodeHandler.<ExecAsync>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static ETTask<bool> WaitUIOrTimeoutAsync(GuideDelayNode node, int waitMs)
		{
			int num = 0;
			<>c__DisplayClass7_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return GuideDelayNodeHandler.WaitEventOrTimeoutAsync<Evt_UICloseTweenFinished>((waitMs), (Func<Evt_UICloseTweenFinished, bool>)(new Func<Evt_UICloseTweenFinished, bool>(obj.<WaitUIOrTimeoutAsync>b__3)));
				case 1:
					return GuideDelayNodeHandler.WaitEventOrTimeoutAsync<Evt_UICloseTweenFinished>((waitMs), (Func<Evt_UICloseTweenFinished, bool>)(new Func<Evt_UICloseTweenFinished, bool>(obj.<WaitUIOrTimeoutAsync>b__1)));
				case 2:
					return GuideDelayNodeHandler.ImmediateFalse();
				case 5:
					return GuideDelayNodeHandler.WaitEventOrTimeoutAsync<Evt_UIOpenTweenFinished>((waitMs), (Func<Evt_UIOpenTweenFinished, bool>)(new Func<Evt_UIOpenTweenFinished, bool>(obj.<WaitUIOrTimeoutAsync>b__0)));
				case 4:
					return GuideDelayNodeHandler.WaitEventOrTimeoutAsync<Evt_UIOpenTweenFinished>((waitMs), (Func<Evt_UIOpenTweenFinished, bool>)(new Func<Evt_UIOpenTweenFinished, bool>(obj.<WaitUIOrTimeoutAsync>b__2)));
				}
				obj = new <>c__DisplayClass7_0();
				obj.node = node;
				EGuideDelayWaitType waitType = obj.node.WaitType;
				num = (waitType - (1)) switch
				{
					EGuideDelayWaitType.WaitViewOpen => 3, 
					EGuideDelayWaitType.WaitUIClose => 4, 
					EGuideDelayWaitType.WaitUIOpen => 1, 
					EGuideDelayWaitType.None => 5, 
					_ => 2, 
				};
			}
		}

		[AsyncStateMachine(typeof(<ImmediateFalse>d__8))]
		private unsafe static ETTask<bool> ImmediateFalse()
		{
			<ImmediateFalse>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideDelayNodeHandler.<ImmediateFalse>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WaitEventOrTimeoutAsync>d__9<>))]
		private unsafe static ETTask<bool> WaitEventOrTimeoutAsync<T>(int waitMs, Func<T, bool> match) where T : struct
		{
			<WaitEventOrTimeoutAsync>d__9<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.waitMs = waitMs;
			stateMachine.match = match;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RunTimeout>d__10))]
		private unsafe static ETTask RunTimeout(int waitMs, System.Action settle, ETCancellationToken token)
		{
			<RunTimeout>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.waitMs = waitMs;
			obj.settle = settle;
			obj.token = token;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideDelayNodeHandler.<RunTimeout>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
