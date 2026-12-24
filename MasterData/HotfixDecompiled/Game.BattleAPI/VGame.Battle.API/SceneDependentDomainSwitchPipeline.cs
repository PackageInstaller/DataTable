namespace VGame.Battle.API
{
	internal class SceneDependentDomainSwitchPipeline : SystemDomainSwitchPipeline
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BeginExitPrevDomain>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SceneDependentDomainSwitchPipeline <>4__this;

			public Func<ETTask> showLoading;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneDependentDomainSwitchPipeline sceneDependentDomainSwitchPipeline = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 4);
					ETTask eTTask = default;
					Func<ETTask> func2 = default;
					ETTask eTTask2 = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SceneDependentDomainSwitchPipeline.<BeginExitPrevDomain>d__2*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0203;
						default:
							num2 = ((num != (1)) ? 7 : 12);
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0271;
						case 1:
							obj2 = func2();
							goto IL_0337;
						case 3:
							obj2 = null;
							goto IL_0337;
						case 7:
						{
							((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(sceneDependentDomainSwitchPipeline.ClientScene), (new Evt_SystemDomainBGM
							{
								PrevDomain = sceneDependentDomainSwitchPipeline.DomainContext.PrevDomainType,
								NextDomain = sceneDependentDomainSwitchPipeline.DomainContext.NextDomainType,
								ExitingSceneType = sceneDependentDomainSwitchPipeline.DomainContext.PrevSceneType,
								Signal = (AudioSignal)600001
							}));
							Func<ETTask> func = showLoading;
							if (func == null)
							{
								func2 = func;
								num2 = 3;
							}
							else
							{
								func2 = func;
								num2 = 1;
							}
							continue;
						}
						case 10:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0271;
						case 11:
							eTTask2 = (ETTask)obj;
							if (eTTask2 != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_027d;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_027d;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SceneDependentDomainSwitchPipeline.<BeginExitPrevDomain>d__2*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 0:
							((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(sceneDependentDomainSwitchPipeline.ClientScene), (new Evt_SystemDomainBGM
							{
								PrevDomain = sceneDependentDomainSwitchPipeline.DomainContext.PrevDomainType,
								NextDomain = sceneDependentDomainSwitchPipeline.DomainContext.NextDomainType,
								ExitingSceneType = sceneDependentDomainSwitchPipeline.DomainContext.PrevSceneType,
								Signal = (AudioSignal)600002
							}));
							eTTask = ((ETTask)(((SystemDomainSwitchPipeline)(sceneDependentDomainSwitchPipeline)).ExitDomainsPreprocess())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0203;
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0271:
							num2 = 5;
							continue;
							IL_027d:
							num2 = 0;
							continue;
							IL_0203:
							num2 = 9;
							continue;
							IL_0337:
							obj = obj2;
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
		private struct <EnterNextDomain>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SceneDependentDomainSwitchPipeline <>4__this;

			public Func<ETTask> hideLoading;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneDependentDomainSwitchPipeline sceneDependentDomainSwitchPipeline = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 5, 
						2 => 4, 
						1 => 12, 
						_ => 7, 
					};
					ETTask eTTask = default;
					ETTask eTTask2 = default;
					object obj2 = default;
					Func<ETTask> func = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 13:
							obj = null;
							goto IL_02f2;
						case 0:
							eTTask = ((ETTask)(((SceneDependentDomainSwitchPipeline)(sceneDependentDomainSwitchPipeline)).EnterNextDomainPostprocess())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_007f;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007f;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0219;
						case 2:
							eTTask2 = (ETTask)obj2;
							if (eTTask2 != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_00a3;
						default:
							eTTask = ((ETTask)(((SceneDependentDomainSwitchPipeline)(sceneDependentDomainSwitchPipeline)).EnterNextDomainPreprocess())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_025d;
						case 8:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0219;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_00a3;
						case 3:
						{
							((ETTask)(eTTask)).GetResult();
							Func<ETTask> func2 = hideLoading;
							if (func2 == null)
							{
								func = func2;
								num2 = 13;
							}
							else
							{
								func = func2;
								num2 = 10;
							}
							continue;
						}
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_025d;
						case 10:
							obj = func();
							goto IL_02f2;
						case 9:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SceneDependentDomainSwitchPipeline.<EnterNextDomain>d__4*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 11:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SceneDependentDomainSwitchPipeline.<EnterNextDomain>d__4*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SceneDependentDomainSwitchPipeline.<EnterNextDomain>d__4*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 14:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_02f2:
							obj2 = obj;
							num2 = 2;
							continue;
							IL_007f:
							num2 = 14;
							continue;
							IL_025d:
							num2 = 3;
							continue;
							IL_00a3:
							num2 = 0;
							continue;
							IL_0219:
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
		private struct <OnExitPrevDomain>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SceneDependentDomainSwitchPipeline <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneDependentDomainSwitchPipeline sceneDependentDomainSwitchPipeline = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d4;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SceneDependentDomainSwitchPipeline.<OnExitPrevDomain>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						default:
							eTTask = ((ETTask)(((SystemDomainSwitchPipeline)(sceneDependentDomainSwitchPipeline)).ExitDomainsPostprocess())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d4;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d4:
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

		protected readonly SceneSwitchContext SceneContext;

		public SceneDependentDomainSwitchPipeline(Scene clientScene, SceneSwitchContext sceneContext, SystemDomainSwitchContext context)
			: base(clientScene, context)
		{
			SceneContext = sceneContext;
		}

		[AsyncStateMachine(typeof(<BeginExitPrevDomain>d__2))]
		public unsafe override ETTask BeginExitPrevDomain(Func<ETTask> showLoading)
		{
			<BeginExitPrevDomain>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.showLoading = showLoading;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneDependentDomainSwitchPipeline.<BeginExitPrevDomain>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnExitPrevDomain>d__3))]
		protected unsafe override ETTask OnExitPrevDomain()
		{
			<OnExitPrevDomain>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneDependentDomainSwitchPipeline.<OnExitPrevDomain>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterNextDomain>d__4))]
		public unsafe override ETTask EnterNextDomain(Func<ETTask> hideLoading)
		{
			<EnterNextDomain>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.hideLoading = hideLoading;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneDependentDomainSwitchPipeline.<EnterNextDomain>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void UpdateActiveDomain()
		{
			((SystemDomainComponent)(DomainComp)).PushDomain((ESystemDomainType)((int)DomainContext.NextDomainType));
			Log.LogInfo((string)("[System][Domain] 系统域由 {0} 切换至 {1}，切换方式：{2}，切换级别：场景间"), (ESystemDomainType)((int)DomainContext.PrevDomainType), (ESystemDomainType)((int)DomainContext.NextDomainType), (ESystemDomainSwitchType)((int)DomainContext.SwitchType));
		}

		public unsafe override LoadingOptions GetLoadingOptions()
		{
			int num = 2;
			<>c__DisplayClass6_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (SceneContext.BattleLoadMode == (EBattleLoadMode)(1))
					{
						return LoadingOptions.Default;
					}
					num = 0;
					break;
				case 0:
					obj.loadingPanelName = SceneContext.LoadingPanelName;
					num = ((!string.IsNullOrWhiteSpace(obj.loadingPanelName)) ? 1 : 4);
					break;
				case 3:
					return GetSceneLevelOptions(ref *(SceneDependentDomainSwitchPipeline.<>c__DisplayClass6_0*)((UIntPtr)(&obj)));
				case 1:
					return GetSceneLevelOptions(ref *(SceneDependentDomainSwitchPipeline.<>c__DisplayClass6_0*)((UIntPtr)(&obj)));
				case 4:
					obj.loadingPanelName = (SceneContext.LoadingPanelName = ((SceneDependentDomainSwitchPipeline)(this)).GetLoadingPanelName());
					if (!string.IsNullOrWhiteSpace(obj.loadingPanelName))
					{
						num = 3;
						break;
					}
					return LoadingOptions.Default;
				}
			}
		}

		private ETTask EnterNextDomainPreprocess()
		{
			return ((ISwitchableSystemDomainHandler)(((SystemDomainComponent)(DomainComp)).GetSwitchableHandler((ESystemDomainType)((int)DomainContext.NextDomainType)))).EnterPreprocess((SystemDomainSwitchContext)(DomainContext));
		}

		private ETTask EnterNextDomainPostprocess()
		{
			return ((ISwitchableSystemDomainHandler)(((SystemDomainComponent)(DomainComp)).GetSwitchableHandler((ESystemDomainType)((int)DomainContext.NextDomainType)))).EnterPostprocess((SystemDomainSwitchContext)(DomainContext));
		}

		private unsafe string GetLoadingPanelName()
		{
			int num = 3;
			LoadingConfig loadingConfig = default;
			ISwitchableSystemDomainHandler switchableSystemDomainHandler = default;
			string result = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!string.IsNullOrWhiteSpace(loadingConfig.UIPath))
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					loadingConfig = ((ISwitchableSystemDomainHandler)(switchableSystemDomainHandler)).GetLoadingConfig((SystemDomainSwitchContext)(DomainContext));
					if (loadingConfig.OverrideSceneLevel)
					{
						num = 2;
						continue;
					}
					break;
				default:
					result = SystemDomainUtil.GetSceneLoadingName((SceneSwitchContext)(SceneContext));
					if (((SystemDomainComponent)(DomainComp)).TryGetSwitchableHandler((ESystemDomainType)((int)DomainContext.NextDomainType), out *(ISwitchableSystemDomainHandler*)((UIntPtr)(&switchableSystemDomainHandler))))
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					result = loadingConfig.UIPath;
					break;
				}
				break;
			}
			return result;
		}
	}
}
