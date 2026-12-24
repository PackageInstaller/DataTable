namespace VGame.Function
{
	[Event(SceneType.Client)]
	public class SwitchCultivationStageEvent : EventWithRes<Evt_SwitchCultivationStage>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterNextStagePostprocess>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ICultivationScheduleStage prevStage;

			public SwitchCultivationStageEvent <>4__this;

			public ICultivationScheduleStage nextStage;

			public CultivationStageSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SwitchCultivationStageEvent switchCultivationStageEvent = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 2);
					ETTask eTTask = default;
					ICultivationLoadingScheduleStage cultivationLoadingScheduleStage = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (nextStage != null)
							{
								num2 = 5;
								continue;
							}
							goto end_IL_0037;
						case 9:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = switchCultivationStageEvent._scene;
							Evt_HideLoadingWithOptions evt_HideLoadingWithOptions = new Evt_HideLoadingWithOptions
							{
								Level = 4,
								ForceClose = ((byte)(1) != 0)
							};
							TraceRt.ViewEnter((ExprUtility.Xor((-1608198088), (-1200399321))));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_HideLoadingWithOptions));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01ed;
						}
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						default:
							num2 = ((num == (1)) ? 6 : 3);
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto IL_0095;
						case 3:
							cultivationLoadingScheduleStage = prevStage as ICultivationLoadingScheduleStage;
							if (cultivationLoadingScheduleStage != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_0095;
						case 10:
							if (((ICultivationLoadingScheduleStage)(cultivationLoadingScheduleStage)).TransferInEnterPreprocess)
							{
								num2 = 9;
								continue;
							}
							goto IL_0095;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 5:
							eTTask = ((ETTask)(((ICultivationScheduleStage)(nextStage)).EnterPostprocess((context)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							break;
						case 2:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01ed;
							}
							IL_01ed:
							num2 = 7;
							continue;
							IL_0095:
							num2 = 0;
							continue;
						}
						num2 = 4;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterNextStagePreprocess>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ICultivationScheduleStage nextStage;

			public CultivationStageSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fd;
						default:
							if (nextStage != null)
							{
								num2 = 3;
								continue;
							}
							break;
						case 3:
							eTTask = ((ETTask)(((ICultivationScheduleStage)(nextStage)).EnterPreprocess((context)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00fd;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00fd:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExitPrevStagePostprocess>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ICultivationScheduleStage prevStage;

			public CultivationStageSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							if (prevStage != null)
							{
								num2 = 3;
								break;
							}
							goto end_IL_002c;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d7;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_002c;
						case 3:
							{
								eTTask = ((ETTask)(((ICultivationScheduleStage)(prevStage)).ExitPostprocess((context)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									break;
								}
								goto IL_00d7;
							}
							IL_00d7:
							num2 = 4;
							break;
						}
						continue;
						end_IL_002c:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExitPrevStagePreprocess>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ICultivationScheduleStage prevStage;

			public CultivationStageSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 4 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0075;
						case 3:
							((ETTask)(eTTask)).GetResult();
							break;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = ((ETTask)(((ICultivationScheduleStage)(prevStage)).ExitPreprocess((context)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0075;
						default:
							{
								if (prevStage != null)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							IL_0075:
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
		private struct <Handle>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public SwitchCultivationStageEvent <>4__this;

			public Evt_SwitchCultivationStage a;

			private CultivationComponent <cultivationComp>5__2;

			private IInteractionBlockScope <block>5__3;

			private CultivationStageSwitchContext <context>5__4;

			private ICultivationScheduleStage <prevStage>5__5;

			private ICultivationScheduleStage <nextStage>5__6;

			private LoadingOptions <loadingOptions>5__7;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SwitchCultivationStageEvent switchCultivationStageEvent = <>4__this;
				try
				{
					int num2 = 4;
					cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
					ETTask eTTask = default;
					IInteractionBlockScope interactionBlockScope = default;
					ETTask<(bool, CultivationStageSwitchContext, ICultivationScheduleStage, ICultivationScheduleStage)> eTTask3 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							<block>5__3 = ((EventWithRes<Evt_SwitchCultivationStage>)(switchCultivationStageEvent)).BeginInteractionBlock();
							break;
						case 0:
							<cultivationComp>5__2 = ((Entity)(this.scene)).CultivationComp();
							eScheduleStageType = ((CultivationComponent)(<cultivationComp>5__2)).GetScheduleStage();
							num2 = (switchCultivationStageEvent._isSwitching ? 2 : 5);
							continue;
						case 3:
							Log.LogInfo((string)("[Cultivation][Stage] 日程阶段已切换至 {0}，不能再从 {1} 执行切换"), (cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType), (cfg.Cultivation.EScheduleStageType)((int)a.SourceStageType));
							goto end_IL_0032;
						case 5:
							num2 = ((eScheduleStageType == a.SourceStageType) ? 1 : 3);
							continue;
						case 2:
							Log.LogInfo((string)("[Cultivation][Stage] 日程阶段 {0} 正在执行切换，禁止连续执行"), (cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType));
							goto end_IL_0032;
						default:
							if ((uint)num > (uint)13)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						try
						{
							switch (0)
							{
							default:
								_ = 13;
								try
								{
									num2 = num switch
									{
										10 => 18, 
										2 => 47, 
										4 => 20, 
										5 => 30, 
										12 => 45, 
										6 => 44, 
										1 => 15, 
										3 => 2, 
										8 => 21, 
										9 => 12, 
										11 => 24, 
										13 => 28, 
										0 => 22, 
										7 => 10, 
										_ => 31, 
									};
									while (true)
									{
										switch (num2)
										{
										case 45:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0bdd;
										case 32:
											((ETTask)(eTTask)).GetResult();
											eTTask = ((ETTask)(((SwitchCultivationStageEvent)(switchCultivationStageEvent)).SwitchStage((<context>5__4), (ICultivationScheduleStage)(<nextStage>5__6)))).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 17;
												continue;
											}
											goto IL_0786;
										case 7:
											num = (<>1__state = 13);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 12:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0786;
										case 33:
											((ETTask)(eTTask)).GetResult();
											eTTask = ((ETTask)(((EventWithRes<Evt_SwitchCultivationStage>)(switchCultivationStageEvent)).LoadDependentResources2((Scene)(this.scene), (a)))).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 19;
												continue;
											}
											goto IL_0bc5;
										case 13:
											((ETTask)(eTTask)).GetResult();
											eTTask = ((ETTask)(((SwitchCultivationStageEvent)(switchCultivationStageEvent)).LoadExtraResources((Scene)(this.scene), (a)))).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 41;
												continue;
											}
											goto IL_03c6;
										case 36:
											((ETTask)(eTTask)).GetResult();
											eTTask = ((ETTask)(((EventWithRes<Evt_SwitchCultivationStage>)(switchCultivationStageEvent)).LoadDependentResources3((Scene)(this.scene), (a)))).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 43;
												continue;
											}
											goto IL_07da;
										case 23:
										{
											((ETTask)(eTTask)).GetResult();
											IInteractionBlockScope interactionBlockScope2 = <block>5__3;
											if (interactionBlockScope2 == null)
											{
												interactionBlockScope = interactionBlockScope2;
												num2 = 39;
											}
											else
											{
												interactionBlockScope = interactionBlockScope2;
												num2 = 46;
											}
											continue;
										}
										case 30:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_07da;
										case 28:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_07ce;
										case 21:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0545;
										case 19:
											num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 34:
											num = (<>1__state = 1);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 20:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0bc5;
										case 22:
											eTTask3 = (ETTask<(bool, CultivationStageSwitchContext, ICultivationScheduleStage, ICultivationScheduleStage)>)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_03de;
										case 11:
										{
											((ETTask)(eTTask)).GetResult();
											Scene scene5 = this.scene;
											Evt_SwitchCultivationStage evt_SwitchCultivationStage4 = a;
											TraceRt.ViewEnter((341457638));
											ETTask eTTask6 = ((EventWithRes<Evt_SwitchCultivationStage>)(switchCultivationStageEvent)).LoadDependentResources((Scene)(scene5), (evt_SwitchCultivationStage4));
											TraceRt.ViewExit();
											eTTask = ((ETTask)(eTTask6)).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 5;
												continue;
											}
											goto IL_0e1f;
										}
										case 35:
										{
											((ETTask)(eTTask)).GetResult();
											Scene scene4 = this.scene;
											Evt_SwitchCultivationStage evt_SwitchCultivationStage3 = a;
											LoadingOptions loadingOptions2 = <loadingOptions>5__7;
											TraceRt.ViewEnter((262645328));
											ETTask eTTask5 = ((EventWithRes<Evt_SwitchCultivationStage>)(switchCultivationStageEvent)).HideLoading((Scene)(scene4), (evt_SwitchCultivationStage3), (loadingOptions2));
											TraceRt.ViewExit();
											eTTask = ((ETTask)(eTTask5)).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 42;
												continue;
											}
											goto IL_0e6a;
										}
										case 47:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0be9;
										case 41:
											num = (<>1__state = 7);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 3:
											switchCultivationStageEvent._cultivationSwitchContext = <context>5__4;
											switchCultivationStageEvent._nextScheduleStage = <nextStage>5__6;
											eTTask = ((ETTask)(((SwitchCultivationStageEvent)(switchCultivationStageEvent)).ExitPrevStagePreprocess((<context>5__4), (ICultivationScheduleStage)(<prevStage>5__5)))).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 34;
												continue;
											}
											goto IL_03ae;
										case 39:
											num2 = 38;
											continue;
										case 15:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_03ae;
										case 17:
											num = (<>1__state = 9);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 42:
											num = (<>1__state = ExprUtility.Multiply((-1698596379), (-1555418321)));
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 46:
											interactionBlockScope.Dispose();
											goto case 39;
										case 0:
										{
											(bool, CultivationStageSwitchContext, ICultivationScheduleStage, ICultivationScheduleStage) tuple = ((ETTask<(bool, CultivationStageSwitchContext, ICultivationScheduleStage, ICultivationScheduleStage)>)(eTTask3)).GetResult();
											bool item = tuple.Item1;
											<context>5__4 = tuple.Item2;
											<prevStage>5__5 = tuple.Item3;
											<nextStage>5__6 = tuple.Item4;
											num2 = (item ? 3 : 40);
											continue;
										}
										case 44:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0b06;
										case 43:
											num = (<>1__state = 5);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 24:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0e6a;
										case 4:
											num = (<>1__state = 10);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 37:
											((ETTask)(eTTask)).GetResult();
											eTTask = ((ETTask)(((SwitchCultivationStageEvent)(switchCultivationStageEvent)).ExitPrevStagePostprocess((<context>5__4), (ICultivationScheduleStage)(<prevStage>5__5)))).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 9;
												continue;
											}
											goto IL_0545;
										case 29:
											((ETTask)(eTTask)).GetResult();
											((DelayedNotificationComponent)(((Entity)(this.scene)).DelayedNotificationComp())).EnterOrResumeScope((ENotificationScopeType)(8));
											switchCultivationStageEvent._isSwitching = (byte)(0) != 0;
											((CultivationComponent)(<cultivationComp>5__2)).SetSwitchingTargetStage((cfg.Cultivation.EScheduleStageType)(-1));
											eTTask = ((ETTask)(((SwitchCultivationStageEvent)(switchCultivationStageEvent)).EnterNextStagePreprocess((<context>5__4), (ICultivationScheduleStage)(<nextStage>5__6)))).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 4;
												continue;
											}
											goto IL_0871;
										case 25:
											num = (<>1__state = 6);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 2:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0e1f;
										case 26:
										{
											((ETTask)(eTTask)).GetResult();
											<loadingOptions>5__7 = ((EventWithRes<Evt_SwitchCultivationStage>)(switchCultivationStageEvent)).GetLoadingOptions((Scene)(this.scene), (a));
											Scene scene3 = this.scene;
											Evt_SwitchCultivationStage evt_SwitchCultivationStage2 = a;
											LoadingOptions loadingOptions = <loadingOptions>5__7;
											TraceRt.ViewEnter((210018845));
											ETTask eTTask4 = ((EventWithRes<Evt_SwitchCultivationStage>)(switchCultivationStageEvent)).ShowLoading((Scene)(scene3), (evt_SwitchCultivationStage2), (loadingOptions));
											TraceRt.ViewExit();
											eTTask = ((ETTask)(eTTask4)).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 6;
												continue;
											}
											goto IL_0be9;
										}
										case 27:
											num = (<>1__state = 0);
											<>u__1 = eTTask3;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(bool, CultivationStageSwitchContext, ICultivationScheduleStage, ICultivationScheduleStage)>*)((UIntPtr)(&eTTask3)), ref this);
											return;
										case 10:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_03c6;
										case 9:
											num = (<>1__state = 8);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 5:
											num = (<>1__state = 3);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										default:
											switchCultivationStageEvent._isSwitching = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
											((EventWithRes<Evt_SwitchCultivationStage>)(switchCultivationStageEvent)).Init((Scene)(this.scene), ref a);
											eTTask3 = ((ETTask<(bool, CultivationStageSwitchContext, ICultivationScheduleStage, ICultivationScheduleStage)>)(((SwitchCultivationStageEvent)(switchCultivationStageEvent)).Prepare((Scene)(this.scene), (a)))).GetAwaiter();
											if (!((ETTask<(bool, CultivationStageSwitchContext, ICultivationScheduleStage, ICultivationScheduleStage)>)(eTTask3)).IsCompleted)
											{
												num2 = 27;
												continue;
											}
											goto IL_03de;
										case 1:
										{
											((ETTask)(eTTask)).GetResult();
											Scene scene2 = this.scene;
											Evt_SwitchCultivationStage evt_SwitchCultivationStage = a;
											TraceRt.ViewEnter((463421176));
											ETTask eTTask2 = ((AAsyncEvent<Evt_SwitchCultivationStage>)(switchCultivationStageEvent)).Run((Scene)(scene2), (evt_SwitchCultivationStage));
											TraceRt.ViewExit();
											eTTask = ((ETTask)(eTTask2)).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 7;
												continue;
											}
											goto IL_07ce;
										}
										case 6:
											num = (<>1__state = 2);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 8:
											num = (<>1__state = 12);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 14:
											((ETTask)(eTTask)).GetResult();
											eTTask = ((ETTask)(((EventWithRes<Evt_SwitchCultivationStage>)(switchCultivationStageEvent)).LoadDependentResources4((Scene)(this.scene), (a)))).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 25;
												continue;
											}
											goto IL_0b06;
										case 18:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0871;
										case 38:
											eTTask = ((ETTask)(((SwitchCultivationStageEvent)(switchCultivationStageEvent)).EnterNextStagePostprocess((<context>5__4), (ICultivationScheduleStage)(<prevStage>5__5), (ICultivationScheduleStage)(<nextStage>5__6)))).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 8;
												continue;
											}
											goto IL_0bdd;
										case 40:
										{
											EventSystem eventSystem = Singleton<EventSystem>.Instance;
											Scene scene = this.scene;
											Evt_SwitchCultivationStageFailed evt_SwitchCultivationStageFailed = new Evt_SwitchCultivationStageFailed
											{
												StageContext = <context>5__4
											};
											TraceRt.ViewEnter((369865239));
											((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_SwitchCultivationStageFailed));
											TraceRt.ViewExit();
											break;
										}
										case 16:
											{
												((ETTask)(eTTask)).GetResult();
												<context>5__4 = default;
												<prevStage>5__5 = null;
												<nextStage>5__6 = null;
												<loadingOptions>5__7 = default;
												break;
											}
											IL_0bdd:
											num2 = 1;
											continue;
											IL_07da:
											num2 = 14;
											continue;
											IL_0871:
											num2 = 35;
											continue;
											IL_0786:
											num2 = 29;
											continue;
											IL_0b06:
											num2 = 13;
											continue;
											IL_03c6:
											num2 = 37;
											continue;
											IL_03ae:
											num2 = 26;
											continue;
											IL_0be9:
											num2 = 11;
											continue;
											IL_0bc5:
											num2 = 36;
											continue;
											IL_0e6a:
											num2 = 23;
											continue;
											IL_0e1f:
											num2 = 33;
											continue;
											IL_03de:
											num2 = 0;
											continue;
											IL_0545:
											num2 = 32;
											continue;
											IL_07ce:
											num2 = 16;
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
										Log.Error((Exception)(ex));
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
										case 1:
											((DelayedNotificationComponent)(((Entity)(this.scene)).DelayedNotificationComp())).EnterOrResumeScope((ENotificationScopeType)(8));
											switchCultivationStageEvent._isSwitching = (byte)(0) != 0;
											((CultivationComponent)(<cultivationComp>5__2)).SetSwitchingTargetStage((cfg.Cultivation.EScheduleStageType)(-1));
											break;
										default:
											if (num < 0)
											{
												num2 = 1;
												continue;
											}
											break;
										}
										break;
									}
								}
								break;
							}
						}
						finally
						{
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								case 1:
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
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 1;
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
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					<cultivationComp>5__2 = null;
					<block>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<cultivationComp>5__2 = null;
				<block>5__3 = null;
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
		private struct <LoadExtraResources>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SwitchCultivationStageEvent <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SwitchCultivationStageEvent switchCultivationStageEvent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (switchCultivationStageEvent._nextScheduleStage != null)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0034;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0034;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = ((ETTask)(((IExtraResPreloader)(switchCultivationStageEvent._nextScheduleStage)).PreloadExtraResources())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							break;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						}
						num2 = 3;
						continue;
						end_IL_0034:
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
		private struct <Prepare>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<(bool success, CultivationStageSwitchContext context, ICultivationScheduleStage prevStage, ICultivationScheduleStage nextStage)> <>t__builder;

			public Scene scene;

			private CultivationComponent <cultivationComp>5__2;

			private int <prevScheduleID>5__3;

			private cfg.Cultivation.EScheduleStageType <prevStageType>5__4;

			private ICultivationScheduleStage <prevScheduleStage>5__5;

			private CultivateStageSwitchResult <switchResult>5__6;

			private CultivationStageSwitchContext <context>5__7;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				(bool, CultivationStageSwitchContext, ICultivationScheduleStage, ICultivationScheduleStage) tuple;
				try
				{
					int num2 = num switch
					{
						1 => 7, 
						2 => 2, 
						0 => 15, 
						_ => 12, 
					};
					ETTask<bool> eTTask4 = default;
					ETTask<CultivateStageSwitchResult> eTTask = default;
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							num2 = (((ETTask<bool>)(eTTask4)).GetResult() ? 0 : 13);
							continue;
						case 1:
							num = (<>1__state = 2);
							<>u__1 = eTTask4;
							((ETAsyncTaskMethodBuilder<(bool, CultivationStageSwitchContext, ICultivationScheduleStage, ICultivationScheduleStage)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask4)), ref this);
							return;
						case 10:
						{
							CultivateStageSwitchResult cultivateStageSwitchResult = ((ETTask<CultivateStageSwitchResult>)(eTTask)).GetResult();
							<switchResult>5__6 = cultivateStageSwitchResult;
							num2 = ((<switchResult>5__6.ScheduleStage == null) ? 8 : 6);
							continue;
						}
						case 7:
							eTTask = (ETTask<CultivateStageSwitchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009b;
						case 3:
							((ETTask)(eTTask2)).GetResult();
							eTTask = ((ETTask<CultivateStageSwitchResult>)(((CultivationComponent)(<cultivationComp>5__2)).GetAvailableScheduleStageWhenSwitch((<prevScheduleID>5__3), (cfg.Cultivation.EScheduleStageType)((int)<prevStageType>5__4), (ICultivationScheduleStage)(<prevScheduleStage>5__5)))).GetAwaiter();
							if (!((ETTask<CultivateStageSwitchResult>)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_009b;
						case 2:
							eTTask4 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_028a;
						case 8:
							Log.LogError((string)("[Cultivation][Stage] 日程阶段 {0} 无法进入，实例创建失败"), (cfg.Cultivation.EScheduleStageType)((int)<switchResult>5__6.StageType));
							tuple = ((byte)(0) != 0, default, null, null);
							break;
						case 4:
							Log.LogError((string)("[Cultivation][Stage] 日程阶段 {0} 无法进入，已进入"), (cfg.Cultivation.EScheduleStageType)((int)<switchResult>5__6.StageType));
							tuple = ((byte)(0) != 0, default, null, null);
							break;
						case 5:
							<context>5__7 = new CultivationStageSwitchContext
							{
								ScriptID = ((CultivationComponent)(<cultivationComp>5__2)).GetScriptID((((byte)(1))) != 0),
								EnterType = (cfg.Cultivation.EScheduleStageEnterType)(1),
								PrevScheduleID = <prevScheduleID>5__3,
								NextScheduleID = <switchResult>5__6.ScheduleID,
								PrevStageType = <prevStageType>5__4,
								NextStageType = <switchResult>5__6.StageType
							};
							eTTask4 = ((ETTask<bool>)(((ICultivationScheduleStage)(<switchResult>5__6.ScheduleStage)).Prepare((<context>5__7)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask4)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_028a;
						case 15:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011c;
						case 11:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<(bool, CultivationStageSwitchContext, ICultivationScheduleStage, ICultivationScheduleStage)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<CultivateStageSwitchResult>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							<cultivationComp>5__2 = ((Entity)(this.scene)).CultivationComp();
							<prevScheduleID>5__3 = ((CultivationComponent)(<cultivationComp>5__2)).GetScheduleID();
							<prevStageType>5__4 = ((CultivationComponent)(<cultivationComp>5__2)).GetScheduleStage();
							<prevScheduleStage>5__5 = ((CultivationComponent)(<cultivationComp>5__2)).GetCurrentScheduleStage();
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = this.scene;
							Evt_CultivationStoryStageRequestBatch evt_CultivationStoryStageRequestBatch = new Evt_CultivationStoryStageRequestBatch
							{
								CurrentStage = <prevStageType>5__4
							};
							TraceRt.ViewEnter((ExprUtility.Multiply((-1048026345), (-798918725))));
							ETTask eTTask3 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_CultivationStoryStageRequestBatch));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_011c;
						}
						case 13:
							Log.LogError((string)("[Cultivation][Stage] 日程阶段 {0} 无法进入，准备失败"), (cfg.Cultivation.EScheduleStageType)((int)<switchResult>5__6.StageType));
							tuple = ((byte)(0) != 0, default, null, null);
							break;
						case 14:
							if (<prevScheduleID>5__3 == <switchResult>5__6.ScheduleID)
							{
								num2 = 4;
								continue;
							}
							goto IL_036d;
						case 16:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<(bool, CultivationStageSwitchContext, ICultivationScheduleStage, ICultivationScheduleStage)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 6:
							if (<prevStageType>5__4 == <switchResult>5__6.StageType)
							{
								num2 = 14;
								continue;
							}
							goto IL_036d;
						case 0:
							{
								tuple = ((byte)(1) != 0, <context>5__7, <prevScheduleStage>5__5, <switchResult>5__6.ScheduleStage);
								break;
							}
							IL_009b:
							num2 = 10;
							continue;
							IL_036d:
							num2 = 5;
							continue;
							IL_011c:
							num2 = 3;
							continue;
							IL_028a:
							num2 = 9;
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
					<cultivationComp>5__2 = null;
					<prevScheduleStage>5__5 = null;
					<switchResult>5__6 = default;
					((ETAsyncTaskMethodBuilder<(bool, CultivationStageSwitchContext, ICultivationScheduleStage, ICultivationScheduleStage)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<cultivationComp>5__2 = null;
				<prevScheduleStage>5__5 = null;
				<switchResult>5__6 = default;
				((ETAsyncTaskMethodBuilder<(bool, CultivationStageSwitchContext, ICultivationScheduleStage, ICultivationScheduleStage)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((tuple));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<(bool, CultivationStageSwitchContext, ICultivationScheduleStage, ICultivationScheduleStage)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__13 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d1;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d1;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d1:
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
		private struct <SwitchStage>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SwitchCultivationStageEvent <>4__this;

			public ICultivationScheduleStage nextStage;

			public CultivationStageSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SwitchCultivationStageEvent switchCultivationStageEvent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 1);
					ETTask eTTask = default;
					CultivationComponent cultivationComponent = default;
					CultivationArchiveComponent cultivationArchiveComponent = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_032a;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
						{
							CultivationArchiveComponent cultivationArchiveComponent2 = ((CultivationComponent)(cultivationComponent)).ArchiveComp();
							if (cultivationArchiveComponent2 == null)
							{
								cultivationArchiveComponent = cultivationArchiveComponent2;
								num2 = 6;
							}
							else
							{
								cultivationArchiveComponent = cultivationArchiveComponent2;
								num2 = 5;
							}
							continue;
						}
						case 7:
						{
							cfg.Cultivation.EWeatherType weatherType = ((CultivationComponent)(cultivationComponent)).GetWeatherType((context.NextScheduleID));
							EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
							Scene scene3 = switchCultivationStageEvent._scene;
							Evt_TriggerWeatherSignal evt_TriggerWeatherSignal = new Evt_TriggerWeatherSignal
							{
								WeatherType = weatherType
							};
							TraceRt.ViewEnter((113123320));
							((EventSystem)(eventSystem3)).Publish((Scene)(scene3), (evt_TriggerWeatherSignal));
							TraceRt.ViewExit();
							goto IL_0069;
						}
						case 0:
						{
							((ETTask)(eTTask)).GetResult();
							cultivationComponent = ((Entity)(switchCultivationStageEvent._scene)).CultivationComp();
							((CultivationComponent)(cultivationComponent)).SetCurrentScheduleStage((ICultivationScheduleStage)(nextStage));
							Log.LogInfo((string)("[Cultivation][Stage] 日程阶段从 {0} 切换至 {1}"), (cfg.Cultivation.EScheduleStageType)((int)context.PrevStageType), (cfg.Cultivation.EScheduleStageType)((int)context.NextStageType));
							int scriptID = ((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = switchCultivationStageEvent._scene;
							Evt_CultivationScriptBGM evt_CultivationScriptBGM = new Evt_CultivationScriptBGM
							{
								scriptID = scriptID,
								scheduleID = context.PrevScheduleID,
								stageType = context.PrevStageType,
								signalState = (SignalStateType)ExprUtility.Xor((-2097817526), (-2097817525))
							};
							TraceRt.ViewEnter((215003078));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_CultivationScriptBGM));
							TraceRt.ViewExit();
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene2 = switchCultivationStageEvent._scene;
							Evt_CultivationScriptBGM evt_CultivationScriptBGM2 = new Evt_CultivationScriptBGM
							{
								scriptID = scriptID,
								scheduleID = context.NextScheduleID,
								stageType = context.NextStageType,
								signalState = (SignalStateType)ExprUtility.Multiply((-1691519837), (0))
							};
							TraceRt.ViewEnter((186365361));
							((EventSystem)(eventSystem2)).Publish((Scene)(scene2), (evt_CultivationScriptBGM2));
							TraceRt.ViewExit();
							if (context.PrevScheduleID != context.NextScheduleID)
							{
								num2 = 7;
								continue;
							}
							goto IL_0069;
						}
						case 6:
							break;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_032a;
						case 5:
							{
								((CultivationArchiveComponent)(cultivationArchiveComponent)).GetOrAddScheduleHistory();
								break;
							}
							IL_0069:
							num2 = 3;
							continue;
							IL_032a:
							num2 = 0;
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

		private bool _isSwitching;

		private CultivationStageSwitchContext _cultivationSwitchContext;

		private ICultivationScheduleStage _nextScheduleStage;

		[AsyncStateMachine(typeof(<Handle>d__3))]
		public unsafe override ETTask Handle(Scene scene, Evt_SwitchCultivationStage a)
		{
			<Handle>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.a = a;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SwitchCultivationStageEvent.<Handle>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void GetDependentRes(Scene scene, Evt_SwitchCultivationStage evt, List<string> lstRes)
		{
			int num = 0;
			ICultivationScheduleStage cultivationScheduleStage = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((IResCollector)(cultivationScheduleStage)).GatherResources((List<string>)(lstRes));
					return;
				}
				ICultivationScheduleStage nextScheduleStage = _nextScheduleStage;
				if (nextScheduleStage == null)
				{
					cultivationScheduleStage = nextScheduleStage;
					num = 1;
				}
				else
				{
					cultivationScheduleStage = nextScheduleStage;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadExtraResources>d__5))]
		private unsafe ETTask LoadExtraResources(Scene scene, Evt_SwitchCultivationStage evt)
		{
			<LoadExtraResources>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SwitchCultivationStageEvent.<LoadExtraResources>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override LoadingOptions GetLoadingOptions(Scene scene, Evt_SwitchCultivationStage evt)
		{
			int num = 0;
			LoadingConfig loadingConfig = default;
			while (true)
			{
				switch (num)
				{
				default:
					loadingConfig = ((ICultivationScheduleStage)(_nextScheduleStage)).GetLoadingName((_cultivationSwitchContext));
					if (string.IsNullOrWhiteSpace(loadingConfig.UIPath))
					{
						return LoadingOptions.Default;
					}
					break;
				case 1:
					return new LoadingOptions
					{
						UIPath = loadingConfig.UIPath,
						Level = 3
					};
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<Prepare>d__7))]
		private unsafe ETTask<(bool success, CultivationStageSwitchContext context, ICultivationScheduleStage prevStage, ICultivationScheduleStage nextStage)> Prepare(Scene scene, Evt_SwitchCultivationStage evt)
		{
			<Prepare>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<(bool, CultivationStageSwitchContext, ICultivationScheduleStage, ICultivationScheduleStage)>.Create();
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<(bool, CultivationStageSwitchContext, ICultivationScheduleStage, ICultivationScheduleStage)>*)((nint)(&obj.<>t__builder)))->Start(ref *(SwitchCultivationStageEvent.<Prepare>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<(bool, CultivationStageSwitchContext, ICultivationScheduleStage, ICultivationScheduleStage)>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ExitPrevStagePreprocess>d__8))]
		private unsafe ETTask ExitPrevStagePreprocess(CultivationStageSwitchContext context, ICultivationScheduleStage prevStage)
		{
			<ExitPrevStagePreprocess>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.context = context;
			obj.prevStage = prevStage;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SwitchCultivationStageEvent.<ExitPrevStagePreprocess>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ExitPrevStagePostprocess>d__9))]
		private unsafe ETTask ExitPrevStagePostprocess(CultivationStageSwitchContext context, ICultivationScheduleStage prevStage)
		{
			<ExitPrevStagePostprocess>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.context = context;
			obj.prevStage = prevStage;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SwitchCultivationStageEvent.<ExitPrevStagePostprocess>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SwitchStage>d__10))]
		private unsafe ETTask SwitchStage(CultivationStageSwitchContext context, ICultivationScheduleStage nextStage)
		{
			<SwitchStage>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.nextStage = nextStage;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SwitchCultivationStageEvent.<SwitchStage>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterNextStagePreprocess>d__11))]
		private unsafe ETTask EnterNextStagePreprocess(CultivationStageSwitchContext context, ICultivationScheduleStage nextStage)
		{
			<EnterNextStagePreprocess>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.context = context;
			obj.nextStage = nextStage;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SwitchCultivationStageEvent.<EnterNextStagePreprocess>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterNextStagePostprocess>d__12))]
		private unsafe ETTask EnterNextStagePostprocess(CultivationStageSwitchContext context, ICultivationScheduleStage prevStage, ICultivationScheduleStage nextStage)
		{
			<EnterNextStagePostprocess>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.prevStage = prevStage;
			obj.nextStage = nextStage;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SwitchCultivationStageEvent.<EnterNextStagePostprocess>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Run>d__13))]
		protected unsafe override ETTask Run(Scene scene, Evt_SwitchCultivationStage evt)
		{
			<Run>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SwitchCultivationStageEvent.<Run>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
