namespace VGame.Battle.API
{
	[Event(SceneType.Client)]
	public class SwitchSystemDomainEvent : EventWithRes<Evt_SwitchSystemDomain>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<Dispatch>b__1>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass3_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass3_0 obj = <>4__this;
					try
					{
						int num2 = ((num == 0) ? 3 : 1);
						IInteractionBlockScope interactionBlockScope2 = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								interactionBlockScope2.Dispose();
								break;
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SwitchSystemDomainEvent.<>c__DisplayClass3_0.<<Dispatch>b__1>d*)((UIntPtr)Unsafe.AsPointer(ref this)));
								return;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0146;
							case 5:
								break;
							default:
								obj.loadingHandled = (byte)(1) != 0;
								eTTask = ((ETTask)(((EventWithRes<Evt_SwitchSystemDomain>)(obj.<>4__this)).HideLoading((Scene)(obj.clientScene), (obj.evt), (obj.loadingOptions)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0146;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									IInteractionBlockScope interactionBlockScope = obj.block;
									if (interactionBlockScope == null)
									{
										interactionBlockScope2 = interactionBlockScope;
										num2 = 5;
									}
									else
									{
										interactionBlockScope2 = interactionBlockScope;
										num2 = 4;
									}
									continue;
								}
								IL_0146:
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
						<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

			public SwitchSystemDomainEvent <>4__this;

			public Scene clientScene;

			public Evt_SwitchSystemDomain evt;

			public LoadingOptions loadingOptions;

			public bool loadingHandled;

			public IInteractionBlockScope block;

			internal ETTask <Dispatch>b__0()
			{
				return ((EventWithRes<Evt_SwitchSystemDomain>)(<>4__this)).ShowLoading((Scene)(clientScene), (evt), (loadingOptions));
			}

			[AsyncStateMachine(typeof(<<Dispatch>b__1>d))]
			internal unsafe ETTask <Dispatch>b__1()
			{
				<<Dispatch>b__1>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SwitchSystemDomainEvent.<>c__DisplayClass3_0.<<Dispatch>b__1>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Dispatch>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public SwitchSystemDomainEvent <>4__this;

			public Scene clientScene;

			public Evt_SwitchSystemDomain evt;

			public IInteractionBlockScope block;

			private <>c__DisplayClass3_0 <>8__1;

			private object <>u__1;

			private object <>7__wrap1;

			private int <>7__wrap2;

			private bool <>7__wrap3;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SwitchSystemDomainEvent switchSystemDomainEvent = <>4__this;
				bool flag;
				try
				{
					ETTask eTTask2 = default;
					ETTask<bool> eTTask = default;
					object obj2 = default;
					int num2;
					switch (num)
					{
					default:
						num2 = 4;
						goto IL_0037;
					case 0:
						num2 = 1;
						goto IL_0037;
					case 1:
					case 2:
					case 3:
					case 4:
					case 5:
					case 6:
					case 7:
					case 8:
					case 9:
					case 10:
						try
						{
							num2 = 12;
							while (true)
							{
								bool flag2;
								switch (num2)
								{
								case 18:
									num = (<>1__state = 1);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SwitchSystemDomainEvent.<Dispatch>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								case 3:
									num = (<>1__state = 2);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(SwitchSystemDomainEvent.<Dispatch>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								case 10:
									num = (<>1__state = 6);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SwitchSystemDomainEvent.<Dispatch>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								case 28:
									((ETTask)(eTTask2)).GetResult();
									eTTask2 = ((ETTask)(((EventWithRes<Evt_SwitchSystemDomain>)(switchSystemDomainEvent)).LoadDependentResources((Scene)(<>8__1.clientScene), (<>8__1.evt)))).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 9;
										continue;
									}
									goto IL_0a55;
								case 9:
									num = (<>1__state = 4);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SwitchSystemDomainEvent.<Dispatch>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								case 15:
									((ETTask)(eTTask2)).GetResult();
									flag2 = switchSystemDomainEvent._domainContext.IsNextDomainReentered;
									if (flag2)
									{
										num2 = 35;
										continue;
									}
									goto IL_07c8;
								case 33:
									flag2 = (((ETTask<bool>)(eTTask)).GetResult() ? 1 : 0) == 0;
									goto IL_07c8;
								case 4:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0971;
								case 19:
									((ETTask)(eTTask2)).GetResult();
									if (!switchSystemDomainEvent._domainContext.IsNextDomainReentered)
									{
										num2 = 31;
										continue;
									}
									goto IL_08c2;
								case 11:
									((ETTask)(eTTask2)).GetResult();
									break;
								case 8:
									num = (<>1__state = 3);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SwitchSystemDomainEvent.<Dispatch>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								case 13:
									((ETTask)(eTTask2)).GetResult();
									eTTask2 = ((ETTask)(((ISystemDomainSwitchPipeline)(switchSystemDomainEvent._domainPipeline)).PreloadNextDomainResources())).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 32;
										continue;
									}
									goto IL_0478;
								case 21:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0582;
								case 16:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_041d;
								case 26:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0355;
								case 2:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_07e0;
								case 5:
									eTTask2 = ((ETTask)(((SwitchSystemDomainEvent)(switchSystemDomainEvent)).UnloadResources((Scene)(<>8__1.clientScene), (<>8__1.evt)))).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 8;
										continue;
									}
									goto IL_07e0;
								case 24:
									num = (<>1__state = 5);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SwitchSystemDomainEvent.<Dispatch>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								case 31:
									eTTask = ((ETTask<bool>)(((ISystemDomainSwitchPipeline)(switchSystemDomainEvent._domainPipeline)).ExitPrevDomain())).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 36;
										continue;
									}
									goto IL_0971;
								case 17:
									num = (<>1__state = 7);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SwitchSystemDomainEvent.<Dispatch>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								case 1:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0478;
								case 27:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_08ce;
								case 22:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0576;
								case 14:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0697;
								case 30:
									((ETTask)(eTTask2)).GetResult();
									eTTask2 = ((ETTask)(((EventWithRes<Evt_SwitchSystemDomain>)(switchSystemDomainEvent)).LoadDependentResources4((Scene)(<>8__1.clientScene), (<>8__1.evt)))).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 17;
										continue;
									}
									goto IL_041d;
								case 36:
									num = (<>1__state = 9);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(SwitchSystemDomainEvent.<Dispatch>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								case 32:
									num = (<>1__state = 8);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SwitchSystemDomainEvent.<Dispatch>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								case 25:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0a55;
								case 23:
									((ETTask<bool>)(eTTask)).GetResult();
									goto IL_08c2;
								case 6:
									num = (<>1__state = ExprUtility.Add((-201418147), (201418157)));
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SwitchSystemDomainEvent.<Dispatch>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								case 37:
									eTTask2 = ((ETTask)(((ISystemDomainSwitchPipeline)(switchSystemDomainEvent._domainPipeline)).BeginExitPrevDomain((Func<ETTask>)((Func<ETTask>)(() => ((EventWithRes<Evt_SwitchSystemDomain>)(<>8__1.<>4__this)).ShowLoading((Scene)(<>8__1.clientScene), (<>8__1.evt), (<>8__1.loadingOptions))))))).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 18;
										continue;
									}
									goto IL_08ce;
								case 0:
									((ISystemDomainSwitchPipeline)(switchSystemDomainEvent._domainPipeline)).SwitchDomainType();
									eTTask2 = ((ETTask)(((ISystemDomainSwitchPipeline)(switchSystemDomainEvent._domainPipeline)).EnterNextDomain((Func<ETTask>)((Func<ETTask>)([AsyncStateMachine(typeof(<>c__DisplayClass3_0.<<Dispatch>b__1>d))] () =>
									{
										<>c__DisplayClass3_0.<<Dispatch>b__1>d obj4 = default;
										obj4.<>t__builder = ETAsyncTaskMethodBuilder.Create();
										obj4.<>4__this = <>8__1;
										obj4.<>1__state = -1;
										((ETAsyncTaskMethodBuilder*)((nint)(&obj4.<>t__builder)))->Start(ref *(SwitchSystemDomainEvent.<>c__DisplayClass3_0.<<Dispatch>b__1>d*)((UIntPtr)(&obj4)));
										return ((ETAsyncTaskMethodBuilder*)((nint)(&obj4.<>t__builder)))->Task;
									}))))).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 6;
										continue;
									}
									goto IL_0582;
								case 20:
									Log.LogError((string)("[System][Domain] 系统切换失败，重新进入时系统切换管线准备失败，系统类型：{0}"), (ESystemDomainType)((int)switchSystemDomainEvent._domainContext.NextDomainType));
									<>7__wrap3 = (byte)(1) != 0;
									num2 = 7;
									continue;
								default:
									num2 = (num - (1)) switch
									{
										1 => 26, 
										6 => 16, 
										0 => 27, 
										8 => 4, 
										5 => 14, 
										2 => 2, 
										7 => 1, 
										3 => 25, 
										9 => 21, 
										4 => 22, 
										_ => 37, 
									};
									continue;
								case 34:
									((ETTask)(eTTask2)).GetResult();
									eTTask2 = ((ETTask)(((EventWithRes<Evt_SwitchSystemDomain>)(switchSystemDomainEvent)).LoadDependentResources3((Scene)(<>8__1.clientScene), (<>8__1.evt)))).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 10;
										continue;
									}
									goto IL_0697;
								case 29:
									((ETTask)(eTTask2)).GetResult();
									eTTask2 = ((ETTask)(((EventWithRes<Evt_SwitchSystemDomain>)(switchSystemDomainEvent)).LoadDependentResources2((Scene)(<>8__1.clientScene), (<>8__1.evt)))).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 24;
										continue;
									}
									goto IL_0576;
								case 35:
									eTTask = ((ETTask<bool>)(((ISystemDomainSwitchPipeline)(switchSystemDomainEvent._domainPipeline)).ExitPrevDomain())).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_0355;
								case 7:
									{
										<>7__wrap2 = ExprUtility.Xor((-2097817526), (-2097817525));
										break;
									}
									IL_0971:
									num2 = 23;
									continue;
									IL_0a55:
									num2 = 29;
									continue;
									IL_07c8:
									num2 = ((!flag2) ? 5 : 20);
									continue;
									IL_0697:
									num2 = 30;
									continue;
									IL_0576:
									num2 = 34;
									continue;
									IL_08ce:
									num2 = 15;
									continue;
									IL_07e0:
									num2 = 28;
									continue;
									IL_0355:
									num2 = 33;
									continue;
									IL_041d:
									num2 = 13;
									continue;
									IL_0582:
									num2 = 11;
									continue;
									IL_0478:
									num2 = 19;
									continue;
									IL_08c2:
									num2 = 0;
									continue;
								}
								break;
							}
						}
						catch (object obj)
						{
							obj2 = 0 switch
							{
								_ => <>7__wrap1 = obj, 
							};
						}
						num2 = 2;
						break;
					case 11:
						{
							num2 = 5;
							break;
						}
						IL_0037:
						while (true)
						{
							switch (num2)
							{
							case 5:
								Log.LogError((string)("[System][Domain] 系统切换失败，系统切换管线准备失败，系统类型：{0}"), (ESystemDomainType)((int)switchSystemDomainEvent._domainContext.NextDomainType));
								flag = (byte)(0) != 0;
								goto end_IL_0037;
							case 3:
								((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(<>8__1.clientScene), (default));
								<>8__1.loadingOptions = ((EventWithRes<Evt_SwitchSystemDomain>)(switchSystemDomainEvent)).GetLoadingOptions((Scene)(<>8__1.clientScene), (<>8__1.evt));
								<>8__1.loadingHandled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								<>7__wrap1 = null;
								<>7__wrap2 = ExprUtility.Multiply((-1691519837), (0));
								break;
							case 2:
								num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 5 : 3);
								continue;
							case 1:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01fa;
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(SwitchSystemDomainEvent.<Dispatch>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
								return;
							default:
								{
									<>8__1 = new <>c__DisplayClass3_0();
									<>8__1.<>4__this = <>4__this;
									<>8__1.clientScene = clientScene;
									<>8__1.evt = evt;
									<>8__1.block = block;
									eTTask = ((ETTask<bool>)(((ISystemDomainSwitchPipeline)(switchSystemDomainEvent._domainPipeline)).Prepare())).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_01fa;
								}
								IL_01fa:
								num2 = 2;
								continue;
							}
							goto case 1;
							continue;
							end_IL_0037:
							break;
						}
						goto end_IL_002b;
					}
					Exception source = default;
					IInteractionBlockScope interactionBlockScope = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
							num = (<>1__state = 11);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SwitchSystemDomainEvent.<Dispatch>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						default:
							if (!<>8__1.loadingHandled)
							{
								num2 = 9;
								continue;
							}
							goto case 1;
						case 8:
							throw obj2;
						case 9:
							eTTask2 = ((ETTask)(((EventWithRes<Evt_SwitchSystemDomain>)(switchSystemDomainEvent)).HideLoading((Scene)(<>8__1.clientScene), (<>8__1.evt), (<>8__1.loadingOptions)))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0d09;
						case 1:
							num2 = 4;
							continue;
						case 13:
							ExceptionDispatchInfo.Capture(source).Throw();
							goto IL_0d92;
						case 6:
							flag = <>7__wrap3;
							break;
						case 5:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0d09;
						case 12:
						{
							Exception obj3 = obj2 as Exception;
							if (obj3 == null)
							{
								source = obj3;
								num2 = 8;
							}
							else
							{
								source = obj3;
								num2 = 13;
							}
							continue;
						}
						case 0:
						{
							((ETTask)(eTTask2)).GetResult();
							IInteractionBlockScope interactionBlockScope2 = <>8__1.block;
							if (interactionBlockScope2 == null)
							{
								interactionBlockScope = interactionBlockScope2;
								num2 = 1;
							}
							else
							{
								interactionBlockScope = interactionBlockScope2;
								num2 = 3;
							}
							continue;
						}
						case 7:
						{
							int num3 = <>7__wrap2;
							num2 = ((num3 == (1)) ? 6 : 10);
							continue;
						}
						case 4:
							obj2 = <>7__wrap1;
							if (obj2 != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_0d92;
						case 3:
							interactionBlockScope.Dispose();
							goto case 1;
						case 10:
							{
								<>7__wrap1 = null;
								flag = (byte)(0) != 0;
								break;
							}
							IL_0d92:
							num2 = 7;
							continue;
							IL_0d09:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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
		private struct <Handle>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene clientScene;

			public Evt_SwitchSystemDomain a;

			public SwitchSystemDomainEvent <>4__this;

			private SystemDomainComponent <domainComp>5__2;

			private IInteractionBlockScope <block>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SwitchSystemDomainEvent switchSystemDomainEvent = <>4__this;
				try
				{
					int num2 = 0;
					ETTask<bool> eTTask = default;
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							Log.LogError((string)("[System][Domain] 系统切换失败，系统正在切换中，系统类型：{0}"), (ESystemDomainType)((int)a.Options.DomainType));
							goto end_IL_0032;
						case 3:
							<domainComp>5__2 = ((Entity)(clientScene)).SystemDomainComp();
							num2 = ((!((SystemDomainComponent)(<domainComp>5__2)).TryBeginSwitching()) ? 1 : 2);
							continue;
						case 2:
							<block>5__3 = ((EventWithRes<Evt_SwitchSystemDomain>)(switchSystemDomainEvent)).BeginInteractionBlock();
							break;
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 3;
								continue;
							}
							break;
						}
						try
						{
							bool flag;
							if (num != 0)
							{
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 1:
										goto end_IL_00f0;
									}
									if (num != (1))
									{
										num2 = 1;
										continue;
									}
									goto IL_04c4;
									continue;
									end_IL_00f0:
									break;
								}
								flag = (byte)(0) != 0;
							}
							try
							{
								num2 = ((num == 0) ? 3 : 5);
								while (true)
								{
									switch (num2)
									{
									case 0:
										Log.LogError((string)("[System][Domain] 系统切换失败，无法构建系统切换上下文，系统类型：{0}"), (ESystemDomainType)((int)a.Options.DomainType));
										goto end_IL_013a;
									case 7:
										num = (<>1__state = 0);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(SwitchSystemDomainEvent.<Handle>d__2*)((UIntPtr)Unsafe.AsPointer(ref this)));
										return;
									case 1:
										eTTask = ((ETTask<bool>)(((SwitchSystemDomainEvent)(switchSystemDomainEvent)).Dispatch((Scene)(clientScene), (a), (IInteractionBlockScope)(<block>5__3)))).GetAwaiter();
										if (!((ETTask<bool>)(eTTask)).IsCompleted)
										{
											num2 = 7;
											continue;
										}
										goto IL_026a;
									case 4:
										Log.LogError((string)("[System][Domain] 系统切换失败，无法创建场景内系统切换管线，系统类型：{0}"), (ESystemDomainType)((int)switchSystemDomainEvent._domainContext.NextDomainType));
										goto end_IL_013a;
									case 6:
										switchSystemDomainEvent._domainPipeline = SystemDomainUtil.CreateIndependentPipeline((Scene)(clientScene), (SystemDomainSwitchContext)(switchSystemDomainEvent._domainContext));
										num2 = ((switchSystemDomainEvent._domainPipeline != null) ? 1 : 4);
										continue;
									case 3:
										eTTask = (ETTask<bool>)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_026a;
									default:
										((EventWithRes<Evt_SwitchSystemDomain>)(switchSystemDomainEvent)).Init((Scene)(clientScene), ref *(Evt_SwitchSystemDomain*)((UIntPtr)Unsafe.AsPointer(ref a)));
										switchSystemDomainEvent._domainContext = SystemDomainUtil.BuildIndependentDomainContext((Scene)(clientScene), (a.Options));
										num2 = ((switchSystemDomainEvent._domainContext == null) ? 0 : 6);
										continue;
									case 2:
										{
											flag = ((ETTask<bool>)(eTTask)).GetResult();
											break;
										}
										IL_026a:
										num2 = 2;
										continue;
									}
									break;
								}
								goto IL_04d0;
								end_IL_013a:;
							}
							catch (Exception ex)
							{
								switch (0)
								{
								default:
								{
									Exception ex2 = ex;
									Log.LogError((string)("[System][Domain] 系统切换失败，捕获异常 {0}，系统类型：{1}"), (Exception)(ex2), (ESystemDomainType)((int)a.Options.DomainType));
									flag = (byte)(1) != 0;
									break;
								}
								}
								goto IL_04d0;
							}
							finally
							{
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 3:
										((SystemDomainComponent)(<domainComp>5__2)).DiscardCrossStaging((ESystemDomainType)((int)switchSystemDomainEvent._domainContext.NextDomainType));
										goto IL_03c4;
									case 2:
										if (switchSystemDomainEvent._domainContext != null)
										{
											num2 = 3;
											continue;
										}
										goto IL_03c4;
									case 1:
										((SystemDomainComponent)(<domainComp>5__2)).EndSwitching();
										break;
									default:
										{
											if (num < ExprUtility.Multiply((-1691519837), (0)))
											{
												num2 = 2;
												continue;
											}
											break;
										}
										IL_03c4:
										num2 = 1;
										continue;
									}
									break;
								}
							}
							goto end_IL_00e7;
							IL_04d0:
							if (flag)
							{
								num2 = 2;
								goto IL_041a;
							}
							goto end_IL_00e7;
							IL_04c4:
							num2 = 0;
							goto IL_041a;
							IL_041a:
							while (true)
							{
								switch (num2)
								{
								case 0:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0456;
								default:
									eTTask2 = ((ETTask)(((EventSystem)(Singleton<EventSystem>.Instance)).PublishAsync((Scene)(clientScene), (new Evt_SwitchSystemDomainFailed
									{
										DomainContext = switchSystemDomainEvent._domainContext
									})))).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_0456;
								case 3:
									num = (<>1__state = 1);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SwitchSystemDomainEvent.<Handle>d__2*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								case 1:
									{
										((ETTask)(eTTask2)).GetResult();
										break;
									}
									IL_0456:
									num2 = 1;
									continue;
								}
								break;
							}
							end_IL_00e7:;
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 2:
									if (<block>5__3 != null)
									{
										num2 = 0;
										continue;
									}
									break;
								case 0:
									<block>5__3.Dispose();
									break;
								default:
									if (num < 0)
									{
										num2 = 2;
										continue;
									}
									break;
								}
								break;
							}
						}
						break;
						continue;
						end_IL_0032:
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					<domainComp>5__2 = null;
					<block>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<domainComp>5__2 = null;
				<block>5__3 = null;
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
		private struct <Run>d__7 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SwitchSystemDomainEvent.<Run>d__7*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009c;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_009c;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_009c:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <UnloadResources>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene clientScene;

			public SwitchSystemDomainEvent <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SwitchSystemDomainEvent switchSystemDomainEvent = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(clientScene), (default));
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016f;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_016f;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SwitchSystemDomainEvent.<UnloadResources>d__5*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(clientScene), (default));
								if (switchSystemDomainEvent._domainContext.SwitchType == (ESystemDomainSwitchType)(1))
								{
									num2 = 4;
									continue;
								}
								break;
							}
							IL_016f:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private SystemDomainSwitchContext _domainContext;

		private ISystemDomainSwitchPipeline _domainPipeline;

		[AsyncStateMachine(typeof(<Handle>d__2))]
		public unsafe override ETTask Handle(Scene clientScene, Evt_SwitchSystemDomain a)
		{
			<Handle>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.clientScene = clientScene;
			obj.a = a;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SwitchSystemDomainEvent.<Handle>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Dispatch>d__3))]
		private unsafe ETTask<bool> Dispatch(Scene clientScene, Evt_SwitchSystemDomain evt, IInteractionBlockScope block)
		{
			<Dispatch>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.clientScene = clientScene;
			obj.evt = evt;
			obj.block = block;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(SwitchSystemDomainEvent.<Dispatch>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void GetDependentRes(Scene clientScene, Evt_SwitchSystemDomain evt, List<string> lstRes)
		{
			((ISystemDomainSwitchPipeline)(_domainPipeline)).GatherNextDomainResources((List<string>)(lstRes));
		}

		[AsyncStateMachine(typeof(<UnloadResources>d__5))]
		private unsafe ETTask UnloadResources(Scene clientScene, Evt_SwitchSystemDomain evt)
		{
			<UnloadResources>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.clientScene = clientScene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SwitchSystemDomainEvent.<UnloadResources>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override LoadingOptions GetLoadingOptions(Scene clientScene, Evt_SwitchSystemDomain evt)
		{
			return ((ISystemDomainSwitchPipeline)(_domainPipeline)).GetLoadingOptions();
		}

		[AsyncStateMachine(typeof(<Run>d__7))]
		protected unsafe override ETTask Run(Scene clientScene, Evt_SwitchSystemDomain evt)
		{
			<Run>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SwitchSystemDomainEvent.<Run>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
