namespace VGame.Function.Cultivation
{
	[SystemDomainHandler(ESystemDomainCategory.Base, ESystemDomainType.Cultivation)]
	public class CultivationDomainHandler : SwitchableSystemDomainHandler<CultivationComponent>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterPostprocess>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDomainHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDomainHandler cultivationDomainHandler = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(((ICultivationScheduleStage)(cultivationDomainHandler._currentScheduleStage)).EnterPostprocess((cultivationDomainHandler._cultivationSwitchContext)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_004d;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((CultivationDomainHandler)(cultivationDomainHandler)).SubmitCultivationDomainClickOss((EOssPlayerClickAction)(6));
								break;
							}
							IL_004d:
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
		private struct <OnEnterPreprocess>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDomainHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDomainHandler cultivationDomainHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							CultivationArchiveComponent cultivationArchiveComponent = ((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).ArchiveComp();
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).ClientScene();
							Evt_LoadAudio evt_LoadAudio = new Evt_LoadAudio
							{
								storyID = ((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).GetScriptID((((byte)(1))) != 0)
							};
							TraceRt.ViewEnter((523677326));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_LoadAudio));
							TraceRt.ViewExit();
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene2 = ((Entity)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).ClientScene();
							Evt_CultivationScriptBGM evt_CultivationScriptBGM = new Evt_CultivationScriptBGM
							{
								scriptID = ((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).GetScriptID((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0),
								scheduleID = ((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).GetScheduleID(),
								stageType = ((ICultivationScheduleStage)(cultivationDomainHandler._currentScheduleStage)).StageType,
								signalState = (SignalStateType)(0)
							};
							TraceRt.ViewEnter((285588907));
							((EventSystem)(eventSystem2)).Publish((Scene)(scene2), (evt_CultivationScriptBGM));
							TraceRt.ViewExit();
							cfg.Cultivation.EWeatherType weatherType = ((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).GetWeatherType((((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).GetScheduleID()));
							EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
							Scene scene3 = ((Entity)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).ClientScene();
							Evt_TriggerWeatherSignal evt_TriggerWeatherSignal = new Evt_TriggerWeatherSignal
							{
								WeatherType = weatherType
							};
							TraceRt.ViewEnter((385783062));
							((EventSystem)(eventSystem3)).Publish((Scene)(scene3), (evt_TriggerWeatherSignal));
							TraceRt.ViewExit();
							((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(2));
							Log.LogInfo((string)("[Cultivation][Stage] 日程阶段定位至 {0}"), (cfg.Cultivation.EScheduleStageType)((int)((ICultivationScheduleStage)(cultivationDomainHandler._currentScheduleStage)).StageType));
							((CultivationArchiveComponent)(cultivationArchiveComponent)).GetOrAddScheduleHistory();
							((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).SetSwitchingTargetStage((cfg.Cultivation.EScheduleStageType)(-1));
							eTTask = ((ETTask)(((ICultivationScheduleStage)(cultivationDomainHandler._currentScheduleStage)).EnterPreprocess((cultivationDomainHandler._cultivationSwitchContext)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0050;
						}
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0050:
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
		private struct <OnExitPostprocess>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDomainHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDomainHandler cultivationDomainHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(((ICultivationScheduleStage)(cultivationDomainHandler._currentScheduleStage)).ExitPostprocess((cultivationDomainHandler._cultivationSwitchContext)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00bd;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bd;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								StoryComponentSystem.SetStoryDataProvider((IStoryDataProvider)(null));
								break;
							}
							IL_00bd:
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
		private struct <OnExitPreprocess>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDomainHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDomainHandler cultivationDomainHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0107;
						default:
							((CultivationDomainHandler)(cultivationDomainHandler)).SubmitCultivationDomainClickOss((EOssPlayerClickAction)(7));
							eTTask = ((ETTask)(((ICultivationScheduleStage)(cultivationDomainHandler._currentScheduleStage)).ExitPreprocess((cultivationDomainHandler._cultivationSwitchContext)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0107;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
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
		private struct <OnPrepare>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationDomainHandler <>4__this;

			private int <prevScheduleID>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDomainHandler cultivationDomainHandler = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						0 => 13, 
						1 => 12, 
						2 => 2, 
						3 => 7, 
						_ => 1, 
					};
					ETTask<bool> eTTask2 = default;
					ETTask<CultivateStageSwitchResult> eTTask = default;
					int num4 = default;
					CultivationStoryComponent cultivationStoryComponent = default;
					CultivateStageSwitchResult cultivateStageSwitchResult = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 20:
							num2 = ((!((ETTask<bool>)(eTTask2)).GetResult()) ? 22 : 21);
							continue;
						case 7:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010c;
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 19:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_05f1;
						case 22:
							flag = (byte)(0) != 0;
							break;
						case 13:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0415;
						case 15:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<CultivateStageSwitchResult>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
						{
							bool flag2 = (byte)num4 != 0;
							<prevScheduleID>5__2 = ((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).GetScheduleID();
							cfg.Cultivation.EScheduleStageType eScheduleStageType = ((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).GetScheduleStage();
							eTTask = ((ETTask<CultivateStageSwitchResult>)(((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).GetAvailableScheduleStageWhenLocate((<prevScheduleID>5__2), (cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType), ((flag2 ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<CultivateStageSwitchResult>)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_04ec;
						}
						case 18:
							num3 = (((CultivationStoryComponent)(cultivationStoryComponent)).IsForceNextStage() ? 1 : 0);
							goto IL_05f1;
						case 0:
							flag = (byte)(0) != 0;
							break;
						case 2:
							eTTask = (ETTask<CultivateStageSwitchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04ec;
						case 9:
							cultivationDomainHandler._cultivationSwitchContext = new CultivationStageSwitchContext
							{
								ScriptID = ((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).GetScriptID((((byte)(1))) != 0),
								EnterType = (cfg.Cultivation.EScheduleStageEnterType)ExprUtility.Multiply((-1691519837), (0)),
								PrevScheduleID = <prevScheduleID>5__2,
								NextScheduleID = cultivateStageSwitchResult.ScheduleID,
								PrevStageType = (cfg.Cultivation.EScheduleStageType)-1,
								NextStageType = cultivateStageSwitchResult.StageType
							};
							cultivationDomainHandler._currentScheduleStage = cultivateStageSwitchResult.ScheduleStage;
							((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).SetCurrentScheduleStage((ICultivationScheduleStage)(cultivationDomainHandler._currentScheduleStage));
							eTTask2 = ((ETTask<bool>)(((ICultivationScheduleStage)(cultivationDomainHandler._currentScheduleStage)).Prepare((cultivationDomainHandler._cultivationSwitchContext)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_010c;
						case 16:
							num2 = ((!((ETTask<bool>)(eTTask2)).GetResult()) ? 0 : 3);
							continue;
						default:
							eTTask2 = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).NetworkComp())).RequestCultivateInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0415;
						case 12:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03f1;
						case 10:
							num = (<>1__state = 3);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 4:
							flag = (byte)(0) != 0;
							break;
						case 21:
							eTTask2 = ((ETTask<bool>)(((CultivationScriptComponent)(((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).ScriptComp())).EnsureCultivateInfoBoard())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 23;
								continue;
							}
							goto IL_03f1;
						case 5:
							flag = (byte)(0) != 0;
							break;
						case 23:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 17:
							num2 = ((!((ETTask<bool>)(eTTask2)).GetResult()) ? 5 : 8);
							continue;
						case 8:
							cultivationStoryComponent = ((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).StoryComp();
							num2 = (((CultivationStoryComponent)(cultivationStoryComponent)).IsInterruptedByServer() ? 18 : 19);
							continue;
						case 14:
							cultivateStageSwitchResult = ((ETTask<CultivateStageSwitchResult>)(eTTask)).GetResult();
							num2 = ((cultivateStageSwitchResult.ScheduleStage != null) ? 9 : 4);
							continue;
						case 3:
							{
								StoryComponentSystem.SetStoryDataProvider((IStoryDataProvider)(new CultivationStoryDataProvider(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)));
								((ReflectionCardShopComponent)(((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).ReflectionCardShopComp())).SetShopType((EReflectionCardShopType)(1));
								flag = (byte)(1) != 0;
								break;
							}
							IL_04ec:
							num2 = 14;
							continue;
							IL_0415:
							num2 = 20;
							continue;
							IL_03f1:
							num2 = 17;
							continue;
							IL_05f1:
							num4 = num3;
							num2 = 6;
							continue;
							IL_010c:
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
		private struct <OnResume>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDomainHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDomainHandler cultivationDomainHandler = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f4;
						default:
							eTTask = ((ETTask)(((ICultivationScheduleStage)(cultivationDomainHandler._currentScheduleStage)).Resume((cultivationDomainHandler._cultivationSwitchContext)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f4;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00f4:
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
		private struct <OnSuspend>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDomainHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDomainHandler cultivationDomainHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fa;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(((ICultivationScheduleStage)(cultivationDomainHandler._currentScheduleStage)).Suspend((cultivationDomainHandler._cultivationSwitchContext)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00fa;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00fa:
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
		private struct <PreloadExtraResources>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDomainHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDomainHandler cultivationDomainHandler = <>4__this;
				try
				{
					ETTask eTTask = default;
					CultivationDomainHandler cultivationDomainHandler4 = default;
					long preloadCharacterLoaderLeaseId = default;
					CultivationDomainHandler cultivationDomainHandler3 = default;
					ALoader aLoader = default;
					List<VGame.Model.StoryCharacterData> list2 = default;
					LoaderComponent loaderComponent = default;
					List<int> list = default;
					VGame.Model.StoryCharacterData current = default;
					int num2;
					switch (num)
					{
					case 1:
						num2 = 6;
						goto IL_0037;
					case 0:
						num2 = 3;
						goto IL_0037;
					default:
						num2 = 5;
						goto IL_0037;
					case 2:
						{
							num2 = 0;
							break;
						}
						IL_0037:
						while (true)
						{
							CultivationDomainHandler cultivationDomainHandler2;
							long num3;
							switch (num2)
							{
							case 4:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								cultivationDomainHandler4._preloadCharacterLoaderLeaseId = preloadCharacterLoaderLeaseId;
								goto IL_01a5;
							case 2:
								cultivationDomainHandler2 = cultivationDomainHandler3;
								num3 = aLoader.LeaseId;
								goto IL_033c;
							case 9:
								((ETTask)(eTTask)).GetResult();
								list2 = ((CultivationStoryComponent)(((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).StoryComp())).GetStoryCharacters((Func<CultivationCharacterData, bool>)(null));
								if (list2 == null)
								{
									goto end_IL_0037;
								}
								num2 = 12;
								continue;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0263;
							case 11:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 10:
							{
								cultivationDomainHandler._preloadCharacterLoader = ((LoaderComponent)(loaderComponent)).Get((string)("OwnedCultivationCharacters"), (((byte)(1))) != 0, (((byte)(1))) != 0);
								ALoader preloadCharacterLoader = cultivationDomainHandler._preloadCharacterLoader;
								if (preloadCharacterLoader == null)
								{
									aLoader = preloadCharacterLoader;
									cultivationDomainHandler3 = cultivationDomainHandler;
									num2 = 8;
								}
								else
								{
									aLoader = preloadCharacterLoader;
									cultivationDomainHandler3 = cultivationDomainHandler;
									num2 = 2;
								}
								continue;
							}
							case 7:
								((ETTask)(eTTask)).GetResult();
								eTTask = ((ETTask)(((IExtraResPreloader)(cultivationDomainHandler._currentScheduleStage)).PreloadExtraResources())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 11;
									continue;
								}
								goto IL_0134;
							case 8:
								cultivationDomainHandler2 = cultivationDomainHandler3;
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_033c;
							case 12:
								if (list2.Count == 0)
								{
									goto end_IL_0037;
								}
								num2 = 0;
								continue;
							default:
								eTTask = ((ETTask)(((CultivationDomainHandler)(cultivationDomainHandler)).<>n__0())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_0263;
							case 6:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0134;
							case 0:
								loaderComponent = Singleton<LoaderComponent>.Instance;
								if (!((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(cultivationDomainHandler._preloadCharacterLoader), (cultivationDomainHandler._preloadCharacterLoaderLeaseId)))
								{
									num2 = 10;
									continue;
								}
								goto IL_01a5;
							case 13:
								{
									list = new List<int>();
									List<VGame.Model.StoryCharacterData>.Enumerator enumerator = list2.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0381:
											num2 = 0;
											while (true)
											{
												switch (num2)
												{
												case 0:
													if (!enumerator.MoveNext())
													{
														goto end_IL_0364;
													}
													num2 = 1;
													continue;
												case 2:
													list.Add(current.CharacterID);
													if (current.FormInTeam == cfg.Cultivation.EFormInTeam.Normal)
													{
														num2 = 4;
														continue;
													}
													break;
												case 4:
													cultivationDomainHandler._preloadedCharacterIds.Add(current.CharacterID);
													break;
												case 3:
													if (current.CharacterID > 0)
													{
														num2 = 2;
														continue;
													}
													break;
												default:
													current = enumerator.Current;
													if (current != null)
													{
														num2 = 3;
														continue;
													}
													break;
												}
												goto IL_0381;
												continue;
												end_IL_0364:
												break;
											}
											break;
										}
									}
									finally
									{
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											default:
												if (num < 0)
												{
													goto IL_0452;
												}
												break;
											case 0:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											}
											break;
											IL_0452:
											num2 = 0;
										}
									}
									num2 = 2;
									break;
								}
								IL_0263:
								num2 = 7;
								continue;
								IL_033c:
								preloadCharacterLoaderLeaseId = num3;
								cultivationDomainHandler4 = cultivationDomainHandler2;
								num2 = 1;
								continue;
								IL_0134:
								num2 = 9;
								continue;
								IL_01a5:
								num2 = 13;
								continue;
							}
							goto end_IL_022e;
							continue;
							end_IL_0037:
							break;
						}
						goto end_IL_002b;
						end_IL_022e:
						break;
					}
					while (true)
					{
						switch (num2)
						{
						default:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).ClientScene();
							Evt_PreloadStoryCharacters evt_PreloadStoryCharacters = new Evt_PreloadStoryCharacters
							{
								Loader = cultivationDomainHandler._preloadCharacterLoader,
								Characters = cultivationDomainHandler._preloadedCharacterIds,
								ExemptCharacterIds = list
							};
							TraceRt.ViewEnter((45052912));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_PreloadStoryCharacters));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_051f;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_051f;
						case 1:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_051f:
							num2 = 3;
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
		private struct <UnloadExtraResources>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDomainHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDomainHandler cultivationDomainHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 8);
					ETTask eTTask = default;
					LoaderComponent loaderComponent = default;
					ALoader preloadCharacterLoader = default;
					long preloadCharacterLoaderLeaseId = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00aa;
						case 0:
							eTTask = ((ETTask)(((CultivationDomainHandler)(cultivationDomainHandler)).<>n__1())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								break;
							}
							goto IL_00a1;
						case 2:
							((LoaderComponent)(loaderComponent)).Release((ALoader)(preloadCharacterLoader), (preloadCharacterLoaderLeaseId));
							goto end_IL_0034;
						case 1:
						{
							((ETTask)(eTTask)).GetResult();
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner)).ClientScene();
							Evt_UnloadStoryCharacters evt_UnloadStoryCharacters = new Evt_UnloadStoryCharacters
							{
								Characters = cultivationDomainHandler._preloadedCharacterIds
							};
							TraceRt.ViewEnter((ExprUtility.Add((-987238555), (1106817933))));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_UnloadStoryCharacters));
							TraceRt.ViewExit();
							cultivationDomainHandler._preloadedCharacterIds.Clear();
							preloadCharacterLoader = cultivationDomainHandler._preloadCharacterLoader;
							preloadCharacterLoaderLeaseId = cultivationDomainHandler._preloadCharacterLoaderLeaseId;
							cultivationDomainHandler._preloadCharacterLoader = null;
							cultivationDomainHandler._preloadCharacterLoaderLeaseId = 0;
							loaderComponent = Singleton<LoaderComponent>.Instance;
							if (preloadCharacterLoader != null && loaderComponent != null)
							{
								num2 = 2;
								break;
							}
							goto end_IL_0034;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							num2 = ((num != (1)) ? 0 : 6);
							break;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((IExtraResPreloader)(cultivationDomainHandler._currentScheduleStage)).UnloadExtraResources())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								break;
							}
							goto IL_00aa;
						case 8:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00a1;
							}
							IL_00aa:
							num2 = 1;
							break;
							IL_00a1:
							num2 = 5;
							break;
						}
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

		private const string PreloadCharacterLoaderName = "OwnedCultivationCharacters";

		private CultivationStageSwitchContext _cultivationSwitchContext;

		private ICultivationScheduleStage _currentScheduleStage;

		private readonly List<int> _preloadedCharacterIds = new List<int>();

		private ALoader _preloadCharacterLoader;

		private long _preloadCharacterLoaderLeaseId;

		public override void GatherResources(List<string> lstRes)
		{
			((SwitchableSystemDomainHandler)(this)).GatherResources((List<string>)(lstRes));
			((IResCollector)(_currentScheduleStage)).GatherResources((List<string>)(lstRes));
		}

		[AsyncStateMachine(typeof(<PreloadExtraResources>d__7))]
		protected unsafe override ETTask PreloadExtraResources()
		{
			<PreloadExtraResources>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationDomainHandler.<PreloadExtraResources>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UnloadExtraResources>d__8))]
		protected unsafe override ETTask UnloadExtraResources()
		{
			<UnloadExtraResources>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationDomainHandler.<UnloadExtraResources>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override LoadingConfig GetLoadingConfig(SystemDomainSwitchContext context)
		{
			LoadingConfig result = default;
						goto __obf_state_219_default;
			__obf_state_219_2:
				if (!string.IsNullOrEmpty(result.UIPath))
				{
					goto IL_00a0;
				}
				goto __obf_state_219_1;
			__obf_state_219_3:
				if (result.OverrideSystemLevel)
				{
					goto __obf_state_219_5;
				}
				goto IL_0078;
			__obf_state_219_default:
				result = ((ICultivationScheduleStage)(_currentScheduleStage)).GetLoadingName((_cultivationSwitchContext));
				if (result.OverrideSceneLevel)
				{
					goto __obf_state_219_0;
				}
				goto IL_003f;
			__obf_state_219_0:
				if (!context.IsSceneLevelSwitch)
				{
					goto IL_003f;
				}
				goto IL_00a0;
			__obf_state_219_5:
				if (context.IsSceneLevelSwitch)
				{
					goto IL_0078;
				}
				goto IL_00a0;
			__obf_state_219_1:
				{
					return ((SwitchableSystemDomainHandler)(this)).GetLoadingConfig((SystemDomainSwitchContext)(context));
				}
			IL_003f:
				goto __obf_state_219_3;
			IL_00a0:
				return result;
			IL_0078:
				goto __obf_state_219_2;


		}

		[AsyncStateMachine(typeof(<OnPrepare>d__10))]
		protected unsafe override ETTask<bool> OnPrepare(SystemDomainSwitchContext context)
		{
			<OnPrepare>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationDomainHandler.<OnPrepare>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterPreprocess>d__11))]
		protected unsafe override ETTask OnEnterPreprocess(SystemDomainSwitchContext context)
		{
			<OnEnterPreprocess>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationDomainHandler.<OnEnterPreprocess>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterPostprocess>d__12))]
		protected unsafe override ETTask OnEnterPostprocess(SystemDomainSwitchContext context)
		{
			<OnEnterPostprocess>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationDomainHandler.<OnEnterPostprocess>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnExitPreprocess>d__13))]
		protected unsafe override ETTask OnExitPreprocess(SystemDomainSwitchContext context)
		{
			<OnExitPreprocess>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationDomainHandler.<OnExitPreprocess>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnExitPostprocess>d__14))]
		protected unsafe override ETTask OnExitPostprocess(SystemDomainSwitchContext context)
		{
			<OnExitPostprocess>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationDomainHandler.<OnExitPostprocess>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnSuspend>d__15))]
		protected unsafe override ETTask OnSuspend(SystemDomainSwitchContext context)
		{
			<OnSuspend>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationDomainHandler.<OnSuspend>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnResume>d__16))]
		protected unsafe override ETTask OnResume(SystemDomainSwitchContext context)
		{
			<OnResume>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationDomainHandler.<OnResume>d__16*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SubmitCultivationDomainClickOss(EOssPlayerClickAction action)
		{
			if (action == EOssPlayerClickAction.None)
			{
				return;
			}
			int num = 6;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			DataAnalysisComponent dataAnalysisComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					num = ((action == (EOssPlayerClickAction)6) ? 7 : 3);
					continue;
				case 3:
					num2 = ((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(this)).Owner)).GetScriptID((((byte)(1))) != 0);
					num3 = ((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(this)).Owner)).GetScriptDifficulty();
					num4 = ((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(this)).Owner)).GetScheduleID();
					num5 = (int)((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(this)).Owner)).GetScheduleStage();
					goto IL_004f;
				case 1:
					Log.LogError((string)("[Cultivation][OssReport] 点击上报失败：DataAnalysisComponent 为空"));
					return;
				case 0:
					dataAnalysisComponent = (DataAnalysisComponent)obj2;
					num = ((dataAnalysisComponent != null) ? 5 : 1);
					continue;
				case 4:
					obj = null;
					goto IL_019c;
				case 7:
					num2 = _cultivationSwitchContext.ScriptID;
					num3 = ((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(this)).Owner)).GetScriptDifficulty();
					num4 = _cultivationSwitchContext.NextScheduleID;
					num5 = (int)_cultivationSwitchContext.NextStageType;
					goto IL_004f;
				case 2:
					obj = ((Entity)(scene)).DataAnalysisComp();
					goto IL_019c;
				case 8:
					{
						string text = ZString.Format((string)("{0}|{1}|{2}|{3}|{4}"), ((int)action), (num2), (num3), (num4), (num5));
						((DataAnalysisComponent)(dataAnalysisComponent)).SafeSubmitOssLog((5), (string)(text));
						return;
					}
					IL_019c:
					obj2 = obj;
					num = 0;
					continue;
					IL_004f:
					num = 8;
					continue;
				}
				Scene scene2 = ((Entity)(((SwitchableSystemDomainHandler<CultivationComponent>)(this)).Owner)).ClientScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 4;
				}
				else
				{
					scene = scene2;
					num = 2;
				}
			}
		}

		protected override void OnAssembleComponents()
		{
			((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(this)).Owner)).AssembleDomainComponents();
		}

		protected override void OnDisassembleComponents()
		{
			((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(this)).Owner)).DisassembleDomainComponents();
		}

		protected override void OnRollbackComponents()
		{
			((CultivationComponent)(((SwitchableSystemDomainHandler<CultivationComponent>)(this)).Owner)).RollbackDomainComponents();
		}
	}
}
