namespace VGame.Battle.API
{
	internal abstract class SystemIndependentDomainSwitchPipeline : SystemDomainSwitchPipeline
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BeginExitPrevDomain>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SystemIndependentDomainSwitchPipeline <>4__this;

			public Func<ETTask> showLoading;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SystemIndependentDomainSwitchPipeline systemIndependentDomainSwitchPipeline = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 2);
					ETTask eTTask = default;
					ETTask eTTask2 = default;
					object obj2 = default;
					Func<ETTask> func2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0169;
						case 10:
							eTTask2 = (ETTask)obj2;
							if (eTTask2 != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_00bc;
						case 1:
							obj = null;
							goto IL_02ba;
						case 3:
							eTTask = ((ETTask)(((SystemIndependentDomainSwitchPipeline)(systemIndependentDomainSwitchPipeline)).ExitPrevDomainPreprocess())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_023f;
						case 11:
							((ETTask)(eTTask)).GetResult();
							goto IL_00bc;
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SystemIndependentDomainSwitchPipeline.<BeginExitPrevDomain>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_023f;
						default:
							num2 = ((num != (1)) ? 3 : 4);
							continue;
						case 7:
							obj = func2();
							goto IL_02ba;
						case 0:
						{
							((ETTask)(eTTask)).GetResult();
							((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(systemIndependentDomainSwitchPipeline.ClientScene), (new Evt_SystemDomainBGM
							{
								PrevDomain = systemIndependentDomainSwitchPipeline.DomainContext.PrevDomainType,
								NextDomain = systemIndependentDomainSwitchPipeline.DomainContext.NextDomainType,
								Signal = (AudioSignal)600001
							}));
							Func<ETTask> func = showLoading;
							if (func == null)
							{
								func2 = func;
								num2 = 1;
							}
							else
							{
								func2 = func;
								num2 = 7;
							}
							continue;
						}
						case 5:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0169;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SystemIndependentDomainSwitchPipeline.<BeginExitPrevDomain>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 12:
							{
								((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(systemIndependentDomainSwitchPipeline.ClientScene), (new Evt_SystemDomainBGM
								{
									PrevDomain = systemIndependentDomainSwitchPipeline.DomainContext.PrevDomainType,
									NextDomain = systemIndependentDomainSwitchPipeline.DomainContext.NextDomainType,
									Signal = (AudioSignal)600002
								}));
								break;
							}
							IL_02ba:
							obj2 = obj;
							num2 = 10;
							continue;
							IL_0169:
							num2 = 11;
							continue;
							IL_00bc:
							num2 = 12;
							continue;
							IL_023f:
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
		private struct <EnterNextDomain>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SystemIndependentDomainSwitchPipeline <>4__this;

			public Func<ETTask> hideLoading;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SystemIndependentDomainSwitchPipeline systemIndependentDomainSwitchPipeline = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 11, 
						0 => 9, 
						2 => 8, 
						_ => 6, 
					};
					ETTask eTTask = default;
					ETTask eTTask2 = default;
					Func<ETTask> func = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0171;
						case 4:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SystemIndependentDomainSwitchPipeline.<EnterNextDomain>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0135;
						case 3:
							eTTask = ((ETTask)(((SystemIndependentDomainSwitchPipeline)(systemIndependentDomainSwitchPipeline)).EnterNextDomainPostprocess())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0171;
						case 14:
							obj = null;
							goto IL_02f5;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto IL_007f;
						case 10:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01f3;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f3;
						case 13:
						{
							((ETTask)(eTTask)).GetResult();
							Func<ETTask> func2 = hideLoading;
							if (func2 == null)
							{
								func = func2;
								num2 = 14;
							}
							else
							{
								func = func2;
								num2 = 7;
							}
							continue;
						}
						case 2:
							eTTask2 = (ETTask)obj2;
							if (eTTask2 != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_007f;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SystemIndependentDomainSwitchPipeline.<EnterNextDomain>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						default:
							eTTask = ((ETTask)(((SystemIndependentDomainSwitchPipeline)(systemIndependentDomainSwitchPipeline)).EnterNextDomainPreprocess())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0135;
						case 7:
							obj = func();
							goto IL_02f5;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SystemIndependentDomainSwitchPipeline.<EnterNextDomain>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 12:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0171:
							num2 = 12;
							continue;
							IL_0135:
							num2 = 13;
							continue;
							IL_01f3:
							num2 = 0;
							continue;
							IL_007f:
							num2 = 3;
							continue;
							IL_02f5:
							obj2 = obj;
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
		private struct <OnExitPrevDomain>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SystemIndependentDomainSwitchPipeline <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SystemIndependentDomainSwitchPipeline systemIndependentDomainSwitchPipeline = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = ((ETTask)(((SystemIndependentDomainSwitchPipeline)(systemIndependentDomainSwitchPipeline)).ExitPrevDomainPostprocess())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0095;
						default:
							if (((SystemIndependentDomainSwitchPipeline)(systemIndependentDomainSwitchPipeline)).CloseAllPanelExceptionLoading())
							{
								num2 = 3;
								continue;
							}
							goto IL_007d;
						case 3:
							((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(systemIndependentDomainSwitchPipeline.ClientScene), (new Evt_CloseAllUIPanelExceptOne(systemIndependentDomainSwitchPipeline.DomainContext.LoadingPanelName)));
							goto IL_007d;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SystemIndependentDomainSwitchPipeline.<OnExitPrevDomain>d__2*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0095;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0095:
							num2 = 0;
							continue;
							IL_007d:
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

		protected SystemIndependentDomainSwitchPipeline(Scene clientScene, SystemDomainSwitchContext context)
			: base(clientScene, context)
		{
		}

		[AsyncStateMachine(typeof(<BeginExitPrevDomain>d__1))]
		public unsafe override ETTask BeginExitPrevDomain(Func<ETTask> showLoading)
		{
			<BeginExitPrevDomain>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.showLoading = showLoading;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SystemIndependentDomainSwitchPipeline.<BeginExitPrevDomain>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnExitPrevDomain>d__2))]
		protected unsafe override ETTask OnExitPrevDomain()
		{
			<OnExitPrevDomain>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SystemIndependentDomainSwitchPipeline.<OnExitPrevDomain>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterNextDomain>d__3))]
		public unsafe override ETTask EnterNextDomain(Func<ETTask> hideLoading)
		{
			<EnterNextDomain>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.hideLoading = hideLoading;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SystemIndependentDomainSwitchPipeline.<EnterNextDomain>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public unsafe override LoadingOptions GetLoadingOptions()
		{
			int num = 1;
			<>c__DisplayClass4_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return GetSystemLevelOptions(ref *(SystemIndependentDomainSwitchPipeline.<>c__DisplayClass4_0*)((UIntPtr)(&obj)));
				default:
					obj.loadingPanelName = DomainContext.LoadingPanelName;
					num = ((!string.IsNullOrWhiteSpace(obj.loadingPanelName)) ? 2 : 3);
					break;
				case 2:
					return GetSystemLevelOptions(ref *(SystemIndependentDomainSwitchPipeline.<>c__DisplayClass4_0*)((UIntPtr)(&obj)));
				case 3:
					obj.loadingPanelName = (DomainContext.LoadingPanelName = ((SystemIndependentDomainSwitchPipeline)(this)).GetLoadingPanelName());
					if (!string.IsNullOrWhiteSpace(obj.loadingPanelName))
					{
						num = 0;
						break;
					}
					return LoadingOptions.Default;
				}
			}
		}

		protected abstract ETTask ExitPrevDomainPreprocess();

		protected abstract ETTask ExitPrevDomainPostprocess();

		protected abstract ETTask EnterNextDomainPreprocess();

		protected abstract ETTask EnterNextDomainPostprocess();

		protected unsafe virtual string GetLoadingPanelName()
		{
			LoadingConfig loadingConfig = default;
			ISwitchableSystemDomainHandler switchableSystemDomainHandler = default;
						goto __obf_state_109_default;
			__obf_state_109_2:
				loadingConfig = ((ISwitchableSystemDomainHandler)(switchableSystemDomainHandler)).GetLoadingConfig((SystemDomainSwitchContext)(DomainContext));
				goto IL_001a;
			__obf_state_109_default:
				loadingConfig = default;
				if (((SystemDomainComponent)(DomainComp)).TryGetSwitchableHandler((ESystemDomainType)((int)DomainContext.NextDomainType), out *(ISwitchableSystemDomainHandler*)((UIntPtr)(&switchableSystemDomainHandler))))
				{
					goto __obf_state_109_2;
				}
				goto IL_001a;
			__obf_state_109_0:
				{
					return loadingConfig.UIPath;
				}
			IL_001a:
				goto __obf_state_109_0;


		}

		protected virtual bool CloseAllPanelExceptionLoading()
		{
			return (string.IsNullOrWhiteSpace(DomainContext.LoadingPanelName) ? 1 : 0) == 0;
		}
	}
}
