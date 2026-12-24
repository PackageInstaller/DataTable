namespace VGame.Function
{
	[FriendOf(typeof(CultivationComponent))]
	public static class CultivationComponentSystem
	{
		public class CultivationComponentAwakeSystem : AwakeSystem<CultivationComponent>
		{
			protected override void Awake(CultivationComponent self)
			{
				((CultivationComponent)(self)).RegisterScheduleStageBindings();
				((CultivationComponent)(self)).RegisterTeamCheckerBindings();
				((CultivationComponent)(self)).RegisterCharacterCheckerBindings();
			}
		}

		[EntitySystem]
		public class VGame_Model_CultivationComponent_ResetSystem : ResetSystem<CultivationComponent>
		{
			protected override void Reset(CultivationComponent self)
			{
				CultivationComponentSystem.Reset((CultivationComponent)(self));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<PlayerCultivateScriptResultInfoMsg, List<CultivationEndingData>> <>9__2_0;

			public static Func<PlayerCultivateScriptResultInfoMsg, int> <>9__2_1;

			public static Func<CultivationBubbleLogicStoryData, bool> <>9__49_0;

			internal List<CultivationEndingData> <SyncFromLogin>b__2_0(PlayerCultivateScriptResultInfoMsg x)
			{
				return ServerDataConverter.ToList((IEnumerable<PlayerCultivateScriptResultTypeInfoMsg>)(((PlayerCultivateScriptResultInfoMsg)(x)).ResultTypeInfo), (Func<PlayerCultivateScriptResultTypeInfoMsg, CultivationEndingData>)(new Func<PlayerCultivateScriptResultTypeInfoMsg, CultivationEndingData>(GetCultivationEndingDataFromServer)));
			}

			internal int <SyncFromLogin>b__2_1(PlayerCultivateScriptResultInfoMsg x)
			{
				return ((PlayerCultivateScriptResultInfoMsg)(x)).ScriptId;
			}

			internal bool <GetCharacterHasBubble>b__49_0(CultivationBubbleLogicStoryData x)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((CultivationBubbleLogicStoryData)(x)).BubbleType == (cfg.Cultivation.EBubbleType)ExprUtility.Multiply((-1691519837), (0));
					case 1:
						return (byte)(0) != 0;
					}
					num = (((CultivationBubbleLogicStoryData)(x)).Completed ? 1 : 0);
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BackToMatchingStage>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationComponent self;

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
					int num2 = ((num == 0) ? 6 : 4);
					ETTask<bool> eTTask = default;
					cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 3 : 1);
							continue;
						case 7:
						{
							bool flag2 = ((SettingsComponent)(((Entity)(((Entity)(self)).ClientScene())).SettingsComp())).GetAutoJumpReadPlot();
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(self)).NetworkComp())).RequestCultivateChangeNextStage((((byte)(1))) != 0, (((byte)(1))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_011b;
						}
						case 1:
							flag = (byte)(0) != 0;
							break;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011b;
						default:
							eScheduleStageType = ((CultivationComponent)(self)).GetScheduleStage();
							num2 = ((eScheduleStageType != (cfg.Cultivation.EScheduleStageType)520) ? 5 : 7);
							continue;
						case 5:
							Log.LogInfo((string)("[Cultivation][Stage] 日程阶段只能从 {0} 进行战斗回溯，不能从 {1} 执行回溯"), (cfg.Cultivation.EScheduleStageType)(520), (cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType));
							flag = (byte)(0) != 0;
							break;
						case 3:
							{
								Log.LogInfo((string)("[Cultivation][Stage] 养成日程阶段回溯至战斗中"));
								flag = (byte)(1) != 0;
								break;
							}
							IL_011b:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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
		private struct <GetAvailableScheduleStage>d__62 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<CultivateStageSwitchResult> <>t__builder;

			public int scheduleID;

			public cfg.Cultivation.EScheduleStageType stageType;

			public ICultivationScheduleStage scheduleStage;

			public CultivationComponent self;

			private int <counter>5__2;

			private int <nextScheduleID>5__3;

			private cfg.Cultivation.EScheduleStageType <nextStageType>5__4;

			private ICultivationScheduleStage <nextScheduleStage>5__5;

			private CultivationNetworkComponent <networkComp>5__6;

			private bool <scheduleChanged>5__7;

			private bool <dayNightSwitched>5__8;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivateStageSwitchResult cultivateStageSwitchResult;
				try
				{
					int num2 = ((num != 0) ? 17 : 14);
					ETTask<bool> eTTask = default;
					CultivateStageSwitchResult cultivateStageSwitchResult2 = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							if (<counter>5__2 > 0)
							{
								num2 = 5;
								continue;
							}
							goto IL_05e5;
						case 0:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 21;
								continue;
							}
							goto IL_012c;
						case 11:
							<nextScheduleStage>5__5 = CultivationComponentSystem.CreateScheduleStage((CultivationComponent)(self), (cfg.Cultivation.EScheduleStageType)((int)<nextStageType>5__4));
							if (<nextScheduleStage>5__5 != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_04ec;
						case 4:
							if (((ICultivationScheduleStage)(<nextScheduleStage>5__5)).HasAnythingToDo())
							{
								goto IL_04ec;
							}
							num2 = 10;
							continue;
						case 1:
							if (<dayNightSwitched>5__8)
							{
								num2 = 9;
								continue;
							}
							goto IL_00c9;
						case 6:
							<counter>5__2 = 0;
							<nextScheduleID>5__3 = scheduleID;
							<nextStageType>5__4 = stageType;
							<nextScheduleStage>5__5 = scheduleStage;
							<networkComp>5__6 = ((CultivationComponent)(self)).NetworkComp();
							<scheduleChanged>5__7 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							<dayNightSwitched>5__8 = (byte)(0) != 0;
							goto IL_058c;
						case 14:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0504;
						case 10:
						{
							Log.LogInfo((string)("[Cultivation][Stage] 目标日程阶段 {0} 不存在有效操作，继续向后查找下一个有效日程阶段"), (cfg.Cultivation.EScheduleStageType)((int)<nextStageType>5__4));
							int num3 = <counter>5__2;
							<counter>5__2 = ExprUtility.Add((num3), (1));
							goto IL_058c;
						}
						case 16:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009c;
						case 5:
							Log.LogInfo((string)("[Cultivation][Stage] 触发日程阶段跳跃，更新目标日程阶段为 {0}"), (cfg.Cultivation.EScheduleStageType)((int)<nextStageType>5__4));
							goto IL_05e5;
						default:
							num2 = ((num == (1)) ? 16 : 6);
							continue;
						case 7:
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(<networkComp>5__6)).RequestCultivateInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_009c;
						case 8:
						{
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene2 = ((Entity)(self)).ClientScene();
							TraceRt.ViewEnter((386446015));
							((EventSystem)(eventSystem2)).Publish((Scene)(scene2), (default));
							TraceRt.ViewExit();
							EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
							Scene scene3 = ((Entity)(self)).ClientScene();
							Evt_TriggerCultivationSignal evt_TriggerCultivationSignal2 = new Evt_TriggerCultivationSignal
							{
								signal = (AudioSignal)100026
							};
							TraceRt.ViewEnter((150888762));
							((EventSystem)(eventSystem3)).Publish((Scene)(scene3), (evt_TriggerCultivationSignal2));
							TraceRt.ViewExit();
							goto IL_00c9;
						}
						case 22:
							cultivateStageSwitchResult2 = new CultivateStageSwitchResult
							{
								ScheduleID = <nextScheduleID>5__3,
								StageType = <nextStageType>5__4,
								ScheduleStage = <nextScheduleStage>5__5
							};
							goto IL_0574;
						case 12:
							cultivateStageSwitchResult2 = new CultivateStageSwitchResult
							{
								ScheduleID = <nextScheduleID>5__3,
								StageType = <nextStageType>5__4,
								ScheduleStage = <nextScheduleStage>5__5
							};
							goto IL_0574;
						case 20:
							<nextScheduleID>5__3 = ((CultivationComponent)(self)).GetScheduleID();
							<nextStageType>5__4 = ((CultivationComponent)(self)).GetScheduleStage();
							<scheduleChanged>5__7 = ((scheduleID == <nextScheduleID>5__3) ? 1 : 0) == 0;
							<dayNightSwitched>5__8 = CultivationUtil.IsDayNightSwitched((cfg.Cultivation.EScheduleStageType)((int)stageType), (cfg.Cultivation.EScheduleStageType)((int)<nextStageType>5__4));
							if (<scheduleChanged>5__7 | <dayNightSwitched>5__8)
							{
								num2 = 7;
								continue;
							}
							goto IL_012c;
						case 15:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(self)).ClientScene();
							Evt_TriggerCultivationSignal evt_TriggerCultivationSignal = new Evt_TriggerCultivationSignal
							{
								signal = (AudioSignal)100025
							};
							TraceRt.ViewEnter((5631511));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_TriggerCultivationSignal));
							TraceRt.ViewExit();
							goto IL_00c9;
						}
						case 21:
							cultivateStageSwitchResult2 = new CultivateStageSwitchResult
							{
								ScheduleID = <nextScheduleID>5__3,
								StageType = <nextStageType>5__4,
								ScheduleStage = <nextScheduleStage>5__5
							};
							goto IL_0574;
						case 23:
							num2 = ((!<scheduleChanged>5__7) ? 1 : 8);
							continue;
						case 18:
						{
							bool flag = ((SettingsComponent)(((Entity)(((Entity)(self)).ClientScene())).SettingsComp())).GetAutoJumpReadPlot();
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(<networkComp>5__6)).RequestCultivateChangeNextStage((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_0504;
						}
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 19:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 20 : 22);
							continue;
						case 2:
							{
								cultivateStageSwitchResult = cultivateStageSwitchResult2;
								break;
							}
							IL_05e5:
							num2 = 12;
							continue;
							IL_00c9:
							num2 = 2;
							continue;
							IL_012c:
							num2 = 11;
							continue;
							IL_0574:
							num2 = 23;
							continue;
							IL_04ec:
							num2 = 3;
							continue;
							IL_009c:
							num2 = 0;
							continue;
							IL_0504:
							num2 = 19;
							continue;
							IL_058c:
							num2 = 18;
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
					<nextScheduleStage>5__5 = null;
					<networkComp>5__6 = null;
					((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<nextScheduleStage>5__5 = null;
				<networkComp>5__6 = null;
				((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((cultivateStageSwitchResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetAvailableScheduleStageWhenLocate>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<CultivateStageSwitchResult> <>t__builder;

			public CultivationComponent self;

			public cfg.Cultivation.EScheduleStageType stageType;

			public bool forceNextStage;

			public int scheduleID;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivateStageSwitchResult cultivateStageSwitchResult;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ICultivationScheduleStage cultivationScheduleStage = default;
					ETTask<CultivateStageSwitchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (((ICultivationScheduleStage)(cultivationScheduleStage)).HasAnythingToDo())
							{
								goto IL_0071;
							}
							goto IL_007a;
						case 1:
							cultivateStageSwitchResult = new CultivateStageSwitchResult
							{
								ScheduleID = scheduleID,
								StageType = stageType,
								ScheduleStage = cultivationScheduleStage
							};
							break;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<CultivateStageSwitchResult>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							eTTask = ((ETTask<CultivateStageSwitchResult>)(CultivationComponentSystem.GetAvailableScheduleStage((CultivationComponent)(self), (scheduleID), (cfg.Cultivation.EScheduleStageType)((int)stageType), (ICultivationScheduleStage)(cultivationScheduleStage)))).GetAwaiter();
							if (!((ETTask<CultivateStageSwitchResult>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00ce;
						case 2:
							eTTask = (ETTask<CultivateStageSwitchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ce;
						default:
							cultivationScheduleStage = CultivationComponentSystem.CreateScheduleStage((CultivationComponent)(self), (cfg.Cultivation.EScheduleStageType)((int)stageType));
							if (cultivationScheduleStage != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0071;
						case 5:
							if (!forceNextStage)
							{
								num2 = 0;
								continue;
							}
							goto IL_007a;
						case 6:
							{
								cultivateStageSwitchResult = ((ETTask<CultivateStageSwitchResult>)(eTTask)).GetResult();
								break;
							}
							IL_0071:
							num2 = 1;
							continue;
							IL_007a:
							num2 = 7;
							continue;
							IL_00ce:
							num2 = 6;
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
					((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((cultivateStageSwitchResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetAvailableScheduleStageWhenSwitch>d__60 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<CultivateStageSwitchResult> <>t__builder;

			public ICultivationScheduleStage scheduleStage;

			public int scheduleID;

			public cfg.Cultivation.EScheduleStageType stageType;

			public CultivationComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivateStageSwitchResult cultivateStageSwitchResult;
				try
				{
					int num2 = ((num == 0) ? 5 : 0);
					ETTask<CultivateStageSwitchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							cultivateStageSwitchResult = new CultivateStageSwitchResult
							{
								ScheduleID = scheduleID,
								StageType = stageType,
								ScheduleStage = null
							};
							break;
						case 2:
							eTTask = ((ETTask<CultivateStageSwitchResult>)(CultivationComponentSystem.GetAvailableScheduleStage((CultivationComponent)(self), (scheduleID), (cfg.Cultivation.EScheduleStageType)((int)stageType), (ICultivationScheduleStage)(scheduleStage)))).GetAwaiter();
							if (!((ETTask<CultivateStageSwitchResult>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00f7;
						case 5:
							eTTask = (ETTask<CultivateStageSwitchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f7;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<CultivateStageSwitchResult>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							num2 = ((scheduleStage != null) ? 2 : 4);
							continue;
						case 3:
							{
								cultivateStageSwitchResult = ((ETTask<CultivateStageSwitchResult>)(eTTask)).GetResult();
								break;
							}
							IL_00f7:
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
					((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((cultivateStageSwitchResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TransferToNextStageAsync>d__52 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationComponent self;

			public cfg.Cultivation.EScheduleStageType sourceStage;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(self)).ClientScene();
							Evt_SwitchCultivationStage evt_SwitchCultivationStage = new Evt_SwitchCultivationStage
							{
								SourceStageType = sourceStage
							};
							TraceRt.ViewEnter((314251734));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_SwitchCultivationStage));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00c7;
						}
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c7;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00c7:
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
		private struct <TransferToNextStageAsyncWhenBattleSettleEnd>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationComponent self;

			public cfg.Cultivation.EScheduleStageType sourceStage;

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
					int num2 = ((num == 0) ? 8 : 6);
					ETTask<bool> eTTask = default;
					cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0123;
						case 4:
						{
							bool flag2 = ((SettingsComponent)(((Entity)(((Entity)(self)).ClientScene())).SettingsComp())).GetAutoJumpReadPlot();
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(self)).NetworkComp())).RequestCultivateChangeNextStage((((byte)(0))) != 0, (((byte)(1))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0123;
						}
						case 7:
							Log.LogInfo((string)("[Cultivation][Stage] 日程阶段只能从 {0} 进行结束结算，不能从 {1} 结束结算"), (cfg.Cultivation.EScheduleStageType)((int)sourceStage), (cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType));
							flag = (byte)(0) != 0;
							break;
						case 3:
							Log.LogError((string)("[Settle] 养成白天战斗结算流程，养成外切换阶段失败"));
							flag = (byte)(0) != 0;
							break;
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							num2 = (((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).IsDomainActive((ESystemDomainType)(2)) ? 0 : 4);
							continue;
						default:
							eScheduleStageType = ((CultivationComponent)(self)).GetScheduleStage();
							num2 = ((eScheduleStageType == sourceStage) ? 5 : 7);
							continue;
						case 2:
							num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 3 : 1);
							continue;
						case 0:
							((CultivationComponent)(self)).TransferToNextStage((cfg.Cultivation.EScheduleStageType)((int)sourceStage));
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 1:
							{
								((ETTask)(SceneChangeHelper.GotoLobbyAsync((Scene)(((Entity)(self)).ClientScene()), (ESystemDomainType)(2), (string)(""), (Func<ETTask>)(null)))).Coroutine();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0123:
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

		[EntitySystem]
		private static void Reset(this CultivationComponent self)
		{
						goto __obf_state_47_default;
			__obf_state_47_4:
				self.ScriptEndings.Clear();
				self.ScriptEndings = null;
				goto IL_003e;
			__obf_state_47_3:
				self.Characters.Clear();
				self.Characters = null;
				goto IL_0022;
			__obf_state_47_0:
				if (self.ScriptEndings != null)
				{
					goto __obf_state_47_4;
				}
				goto IL_003e;
			__obf_state_47_default:
				if (self.Characters != null)
				{
					goto __obf_state_47_3;
				}
				goto IL_0022;
			__obf_state_47_2:
				{
					self.ScriptID = ExprUtility.Multiply((-1691519837), (0));
					self.ScriptType = (cfg.Cultivation.EScriptType)ExprUtility.Multiply((-1691519837), (0));
					self.ScriptState = (EnumCultivateScriptState)ExprUtility.Multiply((-1691519837), (0));
					self.ScriptDifficulty = 0;
					self.ScheduleID = ExprUtility.Multiply((-1691519837), (0));
					self.ScheduleType = (cfg.Cultivation.EScheduleType)(0);
					self.ScheduleStage = (cfg.Cultivation.EScheduleStageType)-1;
					self.ScheduleIndex = 0;
					self.ScheduleCount = ExprUtility.Multiply((-1691519837), (0));
					self.TeamID = 0;
					self.Rating = null;
					self.OpenWithNotEnoughEnergy = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					self.CurrentStage = null;
					self.SwitchingTargetStage = (cfg.Cultivation.EScheduleStageType)-1;
					self.InheritSource = null;
					self.CurrentScriptStartCount = 0;
					return;
				}
			IL_003e:
				goto __obf_state_47_2;
			IL_0022:
				goto __obf_state_47_0;


		}

		public static void ClearRunningScriptCache(this CultivationComponent self)
		{
			((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).DeleteAccountPref((string)("CultivationMatchTypeChange"));
			((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).DeleteAccountPref((string)("dongaili_tempkey"));
			((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).DeleteAccountPref((string)("dongaili_key"));
			((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).DeleteAccountPref((string)("CultivationSkipTwoPopupShown"));
			((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).DeleteAccountPref((string)("SkipUnlockMsgBox"));
			((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).DeleteAccountPref((string)("SkipCleanMsgBox"));
		}

		public static void SyncFromLogin(this CultivationComponent self, RoleLoginCultivateInfoMsg info)
		{
			int num = 1;
			PlayerCultivateResultInfoMsg playerCultivateResultInfoMsg = default;
			CultivationComponent cultivationComponent6 = default;
			PlayerCultivateSimpleCycleInfoMsg playerCultivateSimpleCycleInfoMsg = default;
			CultivationComponent cultivationComponent4 = default;
			object obj4 = default;
			Func<PlayerCultivateScriptResultInfoMsg, List<CultivationEndingData>> func4 = default;
			Func<PlayerCultivateScriptResultInfoMsg, int> func2 = default;
			Func<PlayerCultivateScriptResultInfoMsg, List<CultivationEndingData>> func = default;
			object obj = default;
			CultivationComponent cultivationComponent = default;
			CultivationComponent cultivationComponent3 = default;
			object obj3 = default;
			while (true)
			{
				CultivationComponent cultivationComponent2;
				object obj2;
				Func<PlayerCultivateScriptResultInfoMsg, List<CultivationEndingData>> func3;
				CultivationComponent cultivationComponent7;
				object obj6;
				Func<PlayerCultivateScriptResultInfoMsg, List<CultivationEndingData>> func5;
				Func<PlayerCultivateScriptResultInfoMsg, int> func6;
				CultivationComponent cultivationComponent5;
				object obj5;
				switch (num)
				{
				case 10:
				{
					PlayerCultivateResultInfoMsg playerCultivateResultInfoMsg2 = ((RoleLoginCultivateInfoMsg)(info)).ResultInfo;
					if (playerCultivateResultInfoMsg2 == null)
					{
						playerCultivateResultInfoMsg = playerCultivateResultInfoMsg2;
						cultivationComponent6 = self;
						num = 3;
					}
					else
					{
						playerCultivateResultInfoMsg = playerCultivateResultInfoMsg2;
						cultivationComponent6 = self;
						num = 2;
					}
					break;
				}
				case 4:
					self.ScriptID = ((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).ScriptId;
					self.ScriptType = (cfg.Cultivation.EScriptType)((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).ScriptType;
					self.ScriptState = (EnumCultivateScriptState)((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).ScriptState;
					self.ScriptDifficulty = ((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).Difficulty;
					self.ScheduleID = ((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).ScheduleId;
					self.ScheduleType = (cfg.Cultivation.EScheduleType)((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).ScheduleType;
					self.ScheduleStage = (cfg.Cultivation.EScheduleStageType)((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).ScheduleStage;
					self.ScheduleIndex = ((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).CurrentDayOrder;
					self.ScheduleCount = ((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).MaxDayOrder;
					self.Characters = ServerDataConverter.ToList((IEnumerable<PlayerCultivateSimpleCharacterInfoMsg>)(((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).CharacterList), (Func<PlayerCultivateSimpleCharacterInfoMsg, CultivationCharacterBriefData>)(new Func<PlayerCultivateSimpleCharacterInfoMsg, CultivationCharacterBriefData>(GetCultivationCharacterBriefDataFromServer)));
					self.Rating = ServerDataConverter.GetCultivationRatingData((PlayerCultivateScriptRatingMsg)(((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).RatingInfo));
					self.InheritSource = CultivationComponentSystem.GetCultivationInheritDataFromServer((PlayerCultivateScriptCompleteChessCardsMsg)(((RoleLoginCultivateInfoMsg)(info)).CompleteChessMsg), (PlayerCultivateScriptRatingMsg)(((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).RatingInfo));
					self.CurrentScriptStartCount = ((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).CurScriptStartCount;
					self.OpenWithNotEnoughEnergy = ((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).SkipConsumePhysical == (1);
					goto IL_0054;
				case 9:
					cultivationComponent2 = cultivationComponent4;
					obj2 = obj4;
					func3 = (<>c.<>9__2_0 = (PlayerCultivateScriptResultInfoMsg x) => ServerDataConverter.ToList((IEnumerable<PlayerCultivateScriptResultTypeInfoMsg>)(((PlayerCultivateScriptResultInfoMsg)(x)).ResultTypeInfo), (Func<PlayerCultivateScriptResultTypeInfoMsg, CultivationEndingData>)(new Func<PlayerCultivateScriptResultTypeInfoMsg, CultivationEndingData>(GetCultivationEndingDataFromServer))));
					goto IL_0288;
				case 0:
					cultivationComponent7 = cultivationComponent4;
					obj6 = obj4;
					func5 = func4;
					func6 = <>c.<>9__2_1;
					if (func6 == null)
					{
						func2 = func6;
						func = func5;
						obj = obj6;
						cultivationComponent = cultivationComponent7;
						num = 6;
						break;
					}
					goto IL_02ac;
				case 5:
					self.ScriptState = (EnumCultivateScriptState)3;
					goto IL_0054;
				default:
					playerCultivateSimpleCycleInfoMsg = ((RoleLoginCultivateInfoMsg)(info)).SimpleCycleInfo;
					num = ((playerCultivateSimpleCycleInfoMsg != null) ? 4 : 5);
					break;
				case 2:
					cultivationComponent5 = cultivationComponent6;
					obj5 = ((PlayerCultivateResultInfoMsg)(playerCultivateResultInfoMsg)).ScriptResultList;
					goto IL_0268;
				case 6:
					cultivationComponent7 = cultivationComponent;
					obj6 = obj;
					func5 = func;
					func6 = (<>c.<>9__2_1 = (PlayerCultivateScriptResultInfoMsg x) => ((PlayerCultivateScriptResultInfoMsg)(x)).ScriptId);
					goto IL_02ac;
				case 3:
					cultivationComponent5 = cultivationComponent6;
					obj5 = null;
					goto IL_0268;
				case 8:
					cultivationComponent2 = cultivationComponent3;
					obj2 = obj3;
					func3 = <>c.<>9__2_0;
					if (func3 == null)
					{
						func4 = func3;
						obj4 = obj2;
						cultivationComponent4 = cultivationComponent2;
						num = 9;
						break;
					}
					goto IL_0288;
				case 7:
					{
						cultivationComponent.ScriptEndings = ServerDataConverter.ToMap((IEnumerable<PlayerCultivateScriptResultInfoMsg>)(obj), (Func<PlayerCultivateScriptResultInfoMsg, List<CultivationEndingData>>)(func), (Func<PlayerCultivateScriptResultInfoMsg, int>)(func2));
						return;
					}
					IL_0288:
					func4 = func3;
					obj4 = obj2;
					cultivationComponent4 = cultivationComponent2;
					num = 0;
					break;
					IL_0268:
					obj3 = obj5;
					cultivationComponent3 = cultivationComponent5;
					num = 8;
					break;
					IL_0054:
					num = 10;
					break;
					IL_02ac:
					func2 = func6;
					func = func5;
					obj = obj6;
					cultivationComponent = cultivationComponent7;
					num = 7;
					break;
				}
			}
		}

		public static void SyncFromCultivateScriptSelect(this CultivationComponent self, ZoneCultivateSelectScriptResp info)
		{
			PlayerCultivateSimpleCycleInfoMsg playerCultivateSimpleCycleInfoMsg = ((ZoneCultivateSelectScriptResp)(info)).SimpleCycleInfo;
			self.ScriptID = ((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).ScriptId;
			self.ScriptType = (cfg.Cultivation.EScriptType)((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).ScriptType;
			self.ScriptState = (EnumCultivateScriptState)((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).ScriptState;
			self.ScriptDifficulty = ((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).Difficulty;
			self.ScheduleID = ((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).ScheduleId;
			self.ScheduleType = (cfg.Cultivation.EScheduleType)((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).ScheduleType;
			self.ScheduleStage = (cfg.Cultivation.EScheduleStageType)((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).ScheduleStage;
			self.ScheduleIndex = ((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).CurrentDayOrder;
			self.ScheduleCount = ((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).MaxDayOrder;
			self.Characters = ServerDataConverter.ToList((IEnumerable<PlayerCultivateSimpleCharacterInfoMsg>)(((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).CharacterList), (Func<PlayerCultivateSimpleCharacterInfoMsg, CultivationCharacterBriefData>)(new Func<PlayerCultivateSimpleCharacterInfoMsg, CultivationCharacterBriefData>(GetCultivationCharacterBriefDataFromServer)));
			self.Rating = ServerDataConverter.GetCultivationRatingData((PlayerCultivateScriptRatingMsg)(((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).RatingInfo));
			self.CurrentScriptStartCount = ((PlayerCultivateSimpleCycleInfoMsg)(playerCultivateSimpleCycleInfoMsg)).CurScriptStartCount;
		}

		public static void SyncFromCultivateScriptComplete(this CultivationComponent self, ZoneCultivatesScriptCompleteMsg info)
		{
			int num = 3;
			CultivationComponent cultivationComponent4 = default;
			PlayerCultivateScriptCompleteChessCardsMsg playerCultivateScriptCompleteChessCardsMsg5 = default;
			ZoneMemoryCardDetailMsg zoneMemoryCardDetailMsg2 = default;
			CultivationComponent cultivationComponent2 = default;
			PlayerCultivateScriptCompleteChessCardsMsg playerCultivateScriptCompleteChessCardsMsg3 = default;
			ZoneCultivatesCycleSettleMsg zoneCultivatesCycleSettleMsg2 = default;
			CultivationComponent cultivationComponent = default;
			PlayerCultivateScriptCompleteChessCardsMsg playerCultivateScriptCompleteChessCardsMsg = default;
			object obj = default;
			while (true)
			{
				CultivationComponent cultivationComponent3;
				PlayerCultivateScriptCompleteChessCardsMsg playerCultivateScriptCompleteChessCardsMsg4;
				object obj2;
				switch (num)
				{
				case 0:
					cultivationComponent3 = cultivationComponent4;
					playerCultivateScriptCompleteChessCardsMsg4 = playerCultivateScriptCompleteChessCardsMsg5;
					obj2 = ((ZoneMemoryCardDetailMsg)(zoneMemoryCardDetailMsg2)).RatingInfo;
					goto IL_00d4;
				case 2:
					cultivationComponent3 = cultivationComponent2;
					playerCultivateScriptCompleteChessCardsMsg4 = playerCultivateScriptCompleteChessCardsMsg3;
					obj2 = null;
					goto IL_00d4;
				case 5:
				{
					CultivationComponent cultivationComponent5 = cultivationComponent2;
					PlayerCultivateScriptCompleteChessCardsMsg playerCultivateScriptCompleteChessCardsMsg6 = playerCultivateScriptCompleteChessCardsMsg3;
					ZoneMemoryCardDetailMsg zoneMemoryCardDetailMsg = ((ZoneCultivatesCycleSettleMsg)(zoneCultivatesCycleSettleMsg2)).MemoryCardDetailInfo;
					if (zoneMemoryCardDetailMsg == null)
					{
						zoneMemoryCardDetailMsg2 = zoneMemoryCardDetailMsg;
						playerCultivateScriptCompleteChessCardsMsg5 = playerCultivateScriptCompleteChessCardsMsg6;
						cultivationComponent4 = cultivationComponent5;
						num = 1;
					}
					else
					{
						zoneMemoryCardDetailMsg2 = zoneMemoryCardDetailMsg;
						playerCultivateScriptCompleteChessCardsMsg5 = playerCultivateScriptCompleteChessCardsMsg6;
						cultivationComponent4 = cultivationComponent5;
						num = 0;
					}
					break;
				}
				case 1:
					cultivationComponent3 = cultivationComponent4;
					playerCultivateScriptCompleteChessCardsMsg4 = playerCultivateScriptCompleteChessCardsMsg5;
					obj2 = null;
					goto IL_00d4;
				default:
				{
					self.ScriptState = (EnumCultivateScriptState)((ZoneCultivatesScriptCompleteMsg)(info)).ScriptState;
					PlayerCultivateScriptCompleteChessCardsMsg playerCultivateScriptCompleteChessCardsMsg2 = ((ZoneCultivatesScriptCompleteMsg)(info)).ChessCardInfo;
					ZoneCultivatesCycleSettleMsg zoneCultivatesCycleSettleMsg = ((ZoneCultivatesScriptCompleteMsg)(info)).CycleSettleInfo;
					if (zoneCultivatesCycleSettleMsg == null)
					{
						zoneCultivatesCycleSettleMsg2 = zoneCultivatesCycleSettleMsg;
						playerCultivateScriptCompleteChessCardsMsg3 = playerCultivateScriptCompleteChessCardsMsg2;
						cultivationComponent2 = self;
						num = 2;
					}
					else
					{
						zoneCultivatesCycleSettleMsg2 = zoneCultivatesCycleSettleMsg;
						playerCultivateScriptCompleteChessCardsMsg3 = playerCultivateScriptCompleteChessCardsMsg2;
						cultivationComponent2 = self;
						num = 5;
					}
					break;
				}
				case 4:
					{
						cultivationComponent.InheritSource = CultivationComponentSystem.GetCultivationInheritDataFromServer((PlayerCultivateScriptCompleteChessCardsMsg)(playerCultivateScriptCompleteChessCardsMsg), (PlayerCultivateScriptRatingMsg)(obj));
						CultivationComponentSystem.UpdateCultivationScriptEndingFromServer((CultivationComponent)(self), (ZoneCultivatesScriptCompleteMsg)(info));
						return;
					}
					IL_00d4:
					obj = obj2;
					playerCultivateScriptCompleteChessCardsMsg = playerCultivateScriptCompleteChessCardsMsg4;
					cultivationComponent = cultivationComponent3;
					num = 4;
					break;
				}
			}
		}

		public static void SyncFromCultivateScriptForfeit(this CultivationComponent self, ZoneCultivateScriptForfeitResp info)
		{
			self.ScriptState = (EnumCultivateScriptState)((ZoneCultivateScriptForfeitResp)(info)).ScriptState;
		}

		internal static void SyncFromCultivateInfo(this CultivationComponent self, ZoneCultivateInfo info)
		{
			self.ScriptID = ((ZoneCultivateInfo)(info)).ScriptId;
			self.ScriptType = (cfg.Cultivation.EScriptType)((ZoneCultivateInfo)(info)).ScriptType;
			self.ScriptDifficulty = ((ZoneCultivateInfo)(info)).Difficulty;
			self.ScheduleID = ((ZoneCultivateInfo)(info)).ScheduleId;
			self.ScheduleType = (cfg.Cultivation.EScheduleType)((ZoneCultivateInfo)(info)).ScheduleType;
			self.ScheduleStage = (cfg.Cultivation.EScheduleStageType)((ZoneCultivateInfo)(info)).ScheduleStage;
			self.TeamID = ((ZoneCultivateInfo)(info)).TeamName;
			self.Characters = ServerDataConverter.ToList((IEnumerable<ZoneCultivateCharacterInfo>)(((ZoneCultivateInfo)(info)).CharacterList), (Func<ZoneCultivateCharacterInfo, CultivationCharacterBriefData>)(new Func<ZoneCultivateCharacterInfo, CultivationCharacterBriefData>(GetCultivationCharacterBriefDataFromServer)));
			self.Rating = ServerDataConverter.GetCultivationRatingData((PlayerCultivateScriptRatingMsg)(((ZoneCultivateInfo)(info)).RatingInfo));
			self.OpenWithNotEnoughEnergy = ((ZoneCultivateInfo)(info)).SkipConsumePhysical == (1);
			self.Fans = ((ZoneCultivateInfo)(info)).Fans;
			self.Points = ((ZoneCultivateInfo)(info)).Points;
			self.CurrentScriptStartCount = ((ZoneCultivateInfo)(info)).CurScriptStartCount;
		}

		internal static void SyncFromSubComponents(this CultivationComponent self)
		{
			CultivationArchiveComponent cultivationArchiveComponent = ((CultivationComponent)(self)).ArchiveComp();
			self.ScheduleIndex = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetElapsedCalendarDateCount();
			self.ScheduleCount = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetTotalCalendarDateCount();
		}

		internal static void SyncFromCultivateStage(this CultivationComponent self, ZoneCultivateChangeNextStageResp info)
		{
			self.ScheduleID = ((ZoneCultivateChangeNextStageResp)(info)).ScheduleId;
			self.ScheduleStage = (cfg.Cultivation.EScheduleStageType)((ZoneCultivateChangeNextStageResp)(info)).ScheduleStage;
			self.SwitchingTargetStage = (cfg.Cultivation.EScheduleStageType)((ZoneCultivateChangeNextStageResp)(info)).ScheduleStage;
		}

		internal static void SyncFromCultivateNotify(this CultivationComponent self, CultivationRatingData rating)
		{
			self.Rating = rating;
		}

		internal static void SyncFromCultivateNotify(this CultivationComponent self, List<CultivationCharacterBriefData> characters)
		{
			self.Characters = characters;
		}

		private static CultivationCharacterBriefData GetCultivationCharacterBriefDataFromServer(PlayerCultivateSimpleCharacterInfoMsg info)
		{
			return new CultivationCharacterBriefData
			{
				IP = (cfg.ip_character.IPCharacterEnum)((PlayerCultivateSimpleCharacterInfoMsg)(info)).IpId,
				StoryCharacterID = ((PlayerCultivateSimpleCharacterInfoMsg)(info)).CharacterStoryId,
				IsLeader = ((PlayerCultivateSimpleCharacterInfoMsg)(info)).IsLeader,
				Position = ((PlayerCultivateSimpleCharacterInfoMsg)(info)).ShowPos,
				FormInTeam = (cfg.Cultivation.EFormInTeam)((PlayerCultivateSimpleCharacterInfoMsg)(info)).FormInTeam,
				PendantUnlocked = ((PlayerCultivateSimpleCharacterInfoMsg)(info)).PendantUnlocked
			};
		}

		private static CultivationCharacterBriefData GetCultivationCharacterBriefDataFromServer(ZoneCultivateCharacterInfo info)
		{
			return new CultivationCharacterBriefData
			{
				IP = (cfg.ip_character.IPCharacterEnum)((ZoneCultivateCharacterInfo)(info)).IpId,
				StoryCharacterID = ((ZoneCultivateCharacterInfo)(info)).StoryId,
				IsLeader = ((uint)((ZoneCultivateCharacterInfo)(info)).IsLeader > (uint)(0)),
				Position = ((ZoneCultivateCharacterInfo)(info)).ShowPos,
				FormInTeam = (cfg.Cultivation.EFormInTeam)((ZoneCultivateCharacterInfo)(info)).FormInTeam,
				PendantUnlocked = ((uint)((ZoneCultivateCharacterInfo)(info)).PendantUnlocked > (uint)(0))
			};
		}

		private static CultivationEndingData GetCultivationEndingDataFromServer(PlayerCultivateScriptResultTypeInfoMsg info)
		{
			return new CultivationEndingData
			{
				ID = ((PlayerCultivateScriptResultTypeInfoMsg)(info)).ScriptResultId,
				Type = (cfg.Cultivation.ScriptEndType)((PlayerCultivateScriptResultTypeInfoMsg)(info)).ResultType,
				Count = ((PlayerCultivateScriptResultTypeInfoMsg)(info)).Count
			};
		}

		private static CultivationInheritSourceData GetCultivationInheritDataFromServer(PlayerCultivateScriptCompleteChessCardsMsg chessInfo, PlayerCultivateScriptRatingMsg ratingInfo)
		{
			if (chessInfo != null && ratingInfo != null)
			{
				return 0 switch
				{
					_ => new CultivationInheritSourceData
					{
						Rating = ServerDataConverter.GetCultivationRatingData((PlayerCultivateScriptRatingMsg)(ratingInfo)),
						MaxChessNum = ((PlayerCultivateScriptCompleteChessCardsMsg)(chessInfo)).SaveNum,
						MaxChessRarity = ((PlayerCultivateScriptCompleteChessCardsMsg)(chessInfo)).SaveRarity,
						ChessList = ServerDataConverter.ToList((IEnumerable<PlayerCultivateChessCardSimpleInfoMsg>)(((PlayerCultivateScriptCompleteChessCardsMsg)(chessInfo)).BackpackList), (Func<PlayerCultivateChessCardSimpleInfoMsg, CultivationInheritChessData>)(new Func<PlayerCultivateChessCardSimpleInfoMsg, CultivationInheritChessData>(ServerDataConverter.GetReflectionCardData)))
					}, 
				};
			}
			return null;
		}

		private static void UpdateCultivationScriptEndingFromServer(this CultivationComponent self, ZoneCultivatesScriptCompleteMsg info)
		{
			int num = 2;
			CultivationComponent cultivationComponent = default;
			List<CultivationEndingData> value = default;
			CultivationEndingData current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					cultivationComponent.ScriptEndings = new Dictionary<int, List<CultivationEndingData>>();
					goto IL_0043;
				case 0:
					value = (self.ScriptEndings[self.ScriptID] = new List<CultivationEndingData>());
					goto IL_0092;
				default:
					cultivationComponent = self;
					if (cultivationComponent.ScriptEndings == null)
					{
						num = 1;
						break;
					}
					goto IL_0043;
				case 4:
					if (!self.ScriptEndings.TryGetValue(self.ScriptID, out value))
					{
						num = 0;
						break;
					}
					goto IL_0092;
				case 3:
					{
						int num2 = ((ZoneCultivatesScriptCompleteMsg)(info)).ScriptResultId;
						List<CultivationEndingData>.Enumerator enumerator = value.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0101:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										current.Count += ExprUtility.Xor((-2097817526), (-2097817525));
										return;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00ba;
										}
										num = 1;
										continue;
									}
									current = enumerator.Current;
									if (current.ID == num2)
									{
										num = 0;
										continue;
									}
									goto IL_0101;
									continue;
									end_IL_00ba:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						}
						value.Add(new CultivationEndingData
						{
							ID = num2,
							Type = (cfg.Cultivation.ScriptEndType)((ZoneCultivatesScriptCompleteMsg)(info)).ResultType,
							Count = (1)
						});
						return;
					}
					IL_0092:
					num = 3;
					break;
					IL_0043:
					num = 4;
					break;
				}
			}
		}

		internal unsafe static void RegisterScheduleStageBindings(this CultivationComponent self)
		{
			switch (0)
			{
			default:
			{
				self.StageBindings = new Dictionary<int, System.Type>();
				HashSet<System.Type>.Enumerator enumerator = ((EventSystem)(Singleton<EventSystem>.Instance)).GetTypes((System.Type)(typeof(CultivationStageBindingAttribute))).GetEnumerator();
				try
				{
					System.Type type2 = default;
					int key = default;
					CultivationStageBindingAttribute cultivationStageBindingAttribute = default;
					System.Type value = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								type2 = ((HashSet<System.Type>.Enumerator*)((nint)(&enumerator)))->Current;
								if (!type2.IsInterface)
								{
									num = 1;
									continue;
								}
								break;
							case 7:
								key = (int)((CultivationStageBindingAttribute)(cultivationStageBindingAttribute)).StageType;
								if (self.StageBindings.TryGetValue(key, out value))
								{
									num = 0;
									continue;
								}
								goto IL_008a;
							case 0:
								Log.LogError((string)("[Cultivation] 日程阶段 {0} 已绑定 {1}，将重新绑定 {2}"), (cfg.Cultivation.EScheduleStageType)((int)((CultivationStageBindingAttribute)(cultivationStageBindingAttribute)).StageType), (System.Type)(value), (System.Type)(type2));
								goto IL_008a;
							case 6:
								if (typeof(ICultivationScheduleStage).IsAssignableFrom(type2))
								{
									num = 5;
									continue;
								}
								break;
							case 2:
								if (!((HashSet<System.Type>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									return;
								}
								num = 4;
								continue;
							case 1:
								if (!type2.IsAbstract)
								{
									num = 6;
									continue;
								}
								break;
							case 3:
								self.StageBindings[key] = type2;
								break;
							case 5:
								{
									cultivationStageBindingAttribute = ((ICustomAttributeProvider)(type2)).GetAttribute<CultivationStageBindingAttribute>();
									if (cultivationStageBindingAttribute != null)
									{
										num = 7;
										continue;
									}
									break;
								}
								IL_008a:
								num = 3;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		internal static bool TryGetStageBinding(this CultivationComponent self, cfg.Cultivation.EScheduleStageType scheduleStage, out System.Type stageType)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return self.StageBindings.TryGetValue((int)scheduleStage, out stageType);
				case 2:
					return (byte)(0) != 0;
				}
				stageType = null;
				num = ((self.StageBindings == null) ? 2 : 0);
			}
		}

		internal unsafe static void RegisterTeamCheckerBindings(this CultivationComponent self)
		{
			switch (0)
			{
			default:
			{
				self.TeamCheckerBindings = new Dictionary<int, System.Type>();
				HashSet<System.Type>.Enumerator enumerator = ((EventSystem)(Singleton<EventSystem>.Instance)).GetTypes((System.Type)(typeof(CultivationTeamCheckerBindingAttribute))).GetEnumerator();
				try
				{
					CultivationTeamCheckerBindingAttribute cultivationTeamCheckerBindingAttribute = default;
					System.Type value = default;
					System.Type type2 = default;
					int key = default;
					while (true)
					{
						int num = 4;
						while (true)
						{
							switch (num)
							{
							case 2:
								Log.LogError((string)("[Cultivation] 队伍属性检查器 {0} 已绑定 {1}，将重新绑定 {2}"), (ECultivationTeamPropertyType)((int)((CultivationTeamCheckerBindingAttribute)(cultivationTeamCheckerBindingAttribute)).PropertyType), (System.Type)(value), (System.Type)(type2));
								goto IL_017f;
							default:
								type2 = ((HashSet<System.Type>.Enumerator*)((nint)(&enumerator)))->Current;
								if (!type2.IsInterface)
								{
									num = 3;
									continue;
								}
								break;
							case 4:
								if (!((HashSet<System.Type>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 6:
								key = (int)((CultivationTeamCheckerBindingAttribute)(cultivationTeamCheckerBindingAttribute)).PropertyType;
								if (self.TeamCheckerBindings.TryGetValue(key, out value))
								{
									num = 2;
									continue;
								}
								goto IL_017f;
							case 5:
								if (typeof(ICultivationTeamPropertyChecker).IsAssignableFrom(type2))
								{
									num = 7;
									continue;
								}
								break;
							case 0:
								self.TeamCheckerBindings[key] = type2;
								break;
							case 3:
								if (!type2.IsAbstract)
								{
									num = 5;
									continue;
								}
								break;
							case 7:
								{
									cultivationTeamCheckerBindingAttribute = ((ICustomAttributeProvider)(type2)).GetAttribute<CultivationTeamCheckerBindingAttribute>();
									if (cultivationTeamCheckerBindingAttribute != null)
									{
										num = 6;
										continue;
									}
									break;
								}
								IL_017f:
								num = 0;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		internal static bool TryGetTeamCheckerBinding(this CultivationComponent self, ECultivationTeamPropertyType propertyType, out System.Type checkerType)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return self.TeamCheckerBindings.TryGetValue((int)propertyType, out checkerType);
				case 0:
					return (byte)(0) != 0;
				}
				checkerType = null;
				num = ((self.TeamCheckerBindings == null) ? 0 : 2);
			}
		}

		internal unsafe static void RegisterCharacterCheckerBindings(this CultivationComponent self)
		{
			switch (0)
			{
			default:
			{
				self.CharacterCheckerBindings = new Dictionary<int, System.Type>();
				HashSet<System.Type>.Enumerator enumerator = ((EventSystem)(Singleton<EventSystem>.Instance)).GetTypes((System.Type)(typeof(CultivationCharacterCheckerBindingAttribute))).GetEnumerator();
				try
				{
					System.Type type2 = default;
					int key = default;
					CultivationCharacterCheckerBindingAttribute cultivationCharacterCheckerBindingAttribute = default;
					System.Type value = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!type2.IsAbstract)
								{
									num = 5;
									continue;
								}
								break;
							case 5:
								if (typeof(ICultivationCharacterPropertyChecker).IsAssignableFrom(type2))
								{
									num = 7;
									continue;
								}
								break;
							case 1:
								key = (int)((CultivationCharacterCheckerBindingAttribute)(cultivationCharacterCheckerBindingAttribute)).PropertyType;
								if (self.CharacterCheckerBindings.TryGetValue(key, out value))
								{
									num = 2;
									continue;
								}
								goto IL_00b4;
							case 7:
								cultivationCharacterCheckerBindingAttribute = ((ICustomAttributeProvider)(type2)).GetAttribute<CultivationCharacterCheckerBindingAttribute>();
								if (cultivationCharacterCheckerBindingAttribute != null)
								{
									num = 1;
									continue;
								}
								break;
							case 4:
								self.CharacterCheckerBindings[key] = type2;
								break;
							default:
								type2 = ((HashSet<System.Type>.Enumerator*)((nint)(&enumerator)))->Current;
								if (!type2.IsInterface)
								{
									num = 3;
									continue;
								}
								break;
							case 2:
								Log.LogError((string)("[Cultivation] 角色属性检查器 {0} 已绑定 {1}，将重新绑定 {2}"), (ECultivationCharacterPropertyType)((int)((CultivationCharacterCheckerBindingAttribute)(cultivationCharacterCheckerBindingAttribute)).PropertyType), (System.Type)(value), (System.Type)(type2));
								goto IL_00b4;
							case 0:
								{
									if (((HashSet<System.Type>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										num = 6;
										continue;
									}
									return;
								}
								IL_00b4:
								num = 4;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		internal static bool TryGetCharacterCheckerBinding(this CultivationComponent self, ECultivationCharacterPropertyType propertyType, out System.Type checkerType)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return self.CharacterCheckerBindings.TryGetValue((int)propertyType, out checkerType);
				case 0:
					return (byte)(0) != 0;
				}
				checkerType = null;
				num = ((self.CharacterCheckerBindings != null) ? 1 : 0);
			}
		}

		public static int GetScriptID(this CultivationComponent self, bool validateScriptState = true)
		{
			int num;
			if (validateScriptState)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0035;
			IL_0035:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 0:
					return self.ScriptID;
				}
				if (CultivationUtil.IsValidScriptState((EnumCultivateScriptState)((int)self.ScriptState)))
				{
					break;
				}
				num = 2;
			}
			goto IL_0035;
		}

		public static cfg.Cultivation.EScriptType GetScriptType(this CultivationComponent self)
		{
			return self.ScriptType;
		}

		public static bool GetScriptCanGloryMemory(this CultivationComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return self.ScriptType == (cfg.Cultivation.EScriptType)2;
				case 2:
					return (byte)(1) != 0;
				}
				num = ((self.ScriptType != (cfg.Cultivation.EScriptType)(1)) ? 1 : 2);
			}
		}

		public static EnumCultivateScriptState GetScriptState(this CultivationComponent self)
		{
			return self.ScriptState;
		}

		public static int GetScriptDifficulty(this CultivationComponent self)
		{
			return self.ScriptDifficulty;
		}

		public static bool IsLastPlayableMatchSchedule(this CultivationComponent self, int scheduleID)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					return CultivationUtil.IsLastPlayableMatchSchedule((num2), (self.ScriptDifficulty), (scheduleID));
				}
				num2 = ((CultivationComponent)(self)).GetScriptID((((byte)(1))) != 0);
				num = ((num2 <= 0) ? 1 : 2);
			}
		}

		public static int GetScheduleID(this CultivationComponent self)
		{
			return self.ScheduleID;
		}

		public static cfg.Cultivation.EScheduleType GetScheduleType(this CultivationComponent self)
		{
			return self.ScheduleType;
		}

		public static cfg.Cultivation.EScheduleStageType GetScheduleStage(this CultivationComponent self)
		{
			return self.ScheduleStage;
		}

		public static int GetScheduleIndex(this CultivationComponent self)
		{
			return self.ScheduleIndex;
		}

		public static int GetScheduleCount(this CultivationComponent self)
		{
			return self.ScheduleCount;
		}

		public static int GetTeamID(this CultivationComponent self)
		{
			return self.TeamID;
		}

		public static IReadOnlyList<CultivationCharacterBriefData> GetCharacters(this CultivationComponent self)
		{
			return self.Characters;
		}

		public static CultivationRatingData GetRating(this CultivationComponent self)
		{
			return self.Rating;
		}

		public static bool GetOpenWithNotEnoughEnergy(this CultivationComponent self)
		{
			return self.OpenWithNotEnoughEnergy;
		}

		public static void SetOpenWithNotEnoughEnergy(this CultivationComponent self, bool openWithNotEnoughEnergy)
		{
			self.OpenWithNotEnoughEnergy = openWithNotEnoughEnergy;
		}

		public static int GetFans(this CultivationComponent self)
		{
			return self.Fans;
		}

		public static void SetFans(this CultivationComponent self, int fans)
		{
			self.Fans = fans;
		}

		public static int GetPoints(this CultivationComponent self)
		{
			return self.Points;
		}

		public static void SetPoints(this CultivationComponent self, int points)
		{
			self.Points = points;
		}

		public static int GetCurrentScriptStartCount(this CultivationComponent self)
		{
			return self.CurrentScriptStartCount;
		}

		public static int GetCultivationScriptCompleteCount(this CultivationComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((self.ScriptEndings == null) ? 1 : 2);
					break;
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					Dictionary<int, List<CultivationEndingData>>.Enumerator enumerator = self.ScriptEndings.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							}
							if (enumerator.MoveNext())
							{
								switch (0)
								{
								}
								enumerator.Current.Deconstruct(out var _, out var value);
								List<CultivationEndingData>.Enumerator enumerator2 = value.GetEnumerator();
								try
								{
									while (true)
									{
										IL_00e5:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_00c0;
												}
												num = 1;
												continue;
											}
											CultivationEndingData current = enumerator2.Current;
											num2 = ExprUtility.Add((num2), (current.Count));
											goto IL_00e5;
											continue;
											end_IL_00c0:
											break;
										}
										break;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								continue;
							}
							return num2;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		public static int GetCultivationScriptCompleteCount(this CultivationComponent self, int scriptID)
		{
			int num = 3;
			List<CultivationEndingData> value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (self.ScriptEndings.TryGetValue(scriptID, out value))
					{
						num = 2;
						break;
					}
					goto IL_0020;
				default:
					if (self.ScriptEndings != null)
					{
						num = 1;
						break;
					}
					goto IL_0020;
				case 0:
					return 0;
				case 2:
					{
						int num2 = 0;
						List<CultivationEndingData>.Enumerator enumerator = value.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										return num2;
									}
									break;
								}
								CultivationEndingData current = enumerator.Current;
								num2 += current.Count;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0020:
					num = 0;
					break;
				}
			}
		}

		public static int GetCultivationScriptEndingAchieveCount(this CultivationComponent self, int scriptID, cfg.Cultivation.ScriptEndType scriptEndType)
		{
			int num = 3;
			List<CultivationEndingData> value = default;
			CultivationEndingData current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!self.ScriptEndings.TryGetValue(scriptID, out value))
					{
						goto IL_0032;
					}
					num = 0;
					break;
				case 2:
					return ExprUtility.Multiply((-1691519837), (0));
				default:
					if (self.ScriptEndings != null)
					{
						num = 1;
						break;
					}
					goto IL_0032;
				case 0:
					{
						List<CultivationEndingData>.Enumerator enumerator = value.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00d5:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0085;
									case 0:
										return current.Count;
									}
									current = enumerator.Current;
									if (current.Type == scriptEndType)
									{
										num = 0;
										continue;
									}
									goto IL_00d5;
									continue;
									end_IL_0085:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						return 0 switch
						{
							_ => ExprUtility.Multiply((-1691519837), (0)), 
						};
					}
					IL_0032:
					num = 2;
					break;
				}
			}
		}

		public static void ClearCultivationInheritSource(this CultivationComponent self)
		{
			self.InheritSource = null;
		}

		public static CultivationInheritSourceData GetCultivationInheritSource(this CultivationComponent self)
		{
			return self.InheritSource;
		}

		private unsafe static ICultivationScheduleStage CreateScheduleStage(this CultivationComponent self, cfg.Cultivation.EScheduleStageType stageType)
		{
			int num = 0;
			System.Type type2 = default;
			ICultivationScheduleStage cultivationScheduleStage = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.LogError((string)("[Cultivation][Stage] 日程阶段 {0} 绑定的 {1} 创建失败"), (cfg.Cultivation.EScheduleStageType)((int)stageType), (System.Type)(type2));
					return null;
				case 3:
					cultivationScheduleStage = Activator.CreateInstance(type2) as ICultivationScheduleStage;
					num = ((cultivationScheduleStage != null) ? 1 : 2);
					break;
				case 4:
					Log.LogError((string)("[Cultivation][Stage] 日程阶段 {0} 未注册，无法创建实例"), (cfg.Cultivation.EScheduleStageType)((int)stageType));
					return null;
				default:
					num = (((CultivationComponent)(self)).TryGetStageBinding((cfg.Cultivation.EScheduleStageType)((int)stageType), out *(System.Type*)((UIntPtr)(&type2))) ? 3 : 4);
					break;
				case 1:
					((ICultivationScheduleStage)(cultivationScheduleStage)).StageType = (cfg.Cultivation.EScheduleStageType)((int)stageType);
					((ICultivationScheduleStage)(cultivationScheduleStage)).Owner = (CultivationComponent)(self);
					return cultivationScheduleStage;
				}
			}
		}

		public static bool GetCharacterHasBubble(this CultivationComponent self, Func<CultivationCharacterData, bool> predicate)
		{
			int num = 5;
			CultivationCharacterData cultivationCharacterData = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			CultivationStoryComponent cultivationStoryComponent = default;
			int num2 = default;
			CultivationStoryComponent cultivationStoryComponent2 = default;
			Func<CultivationBubbleLogicStoryData, bool> func = default;
			while (true)
			{
				CultivationStoryComponent cultivationStoryComponent3;
				int num3;
				Func<CultivationBubbleLogicStoryData, bool> func2;
				switch (num)
				{
				case 3:
					cultivationCharacterData = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByCondition((Func<CultivationCharacterData, bool>)(predicate));
					num = ((cultivationCharacterData == null) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 2:
					cultivationStoryComponent3 = cultivationStoryComponent;
					num3 = num2;
					func2 = (<>c.<>9__49_0 = (CultivationBubbleLogicStoryData x) =>
					{
						int num4 = 2;
						while (true)
						{
							switch (num4)
							{
							case 0:
								return ((CultivationBubbleLogicStoryData)(x)).BubbleType == (cfg.Cultivation.EBubbleType)ExprUtility.Multiply((-1691519837), (0));
							default:
								num4 = (((CultivationBubbleLogicStoryData)(x)).Completed ? 1 : 0);
								break;
							case 1:
								return (byte)(0) != 0;
							}
						}
					});
					goto IL_00e2;
				case 0:
					cultivationStoryComponent3 = cultivationStoryComponent2;
					num3 = (int)cultivationCharacterData.IP;
					func2 = <>c.<>9__49_0;
					if (func2 == null)
					{
						func = func2;
						num2 = num3;
						cultivationStoryComponent = cultivationStoryComponent3;
						num = 2;
						break;
					}
					goto IL_00e2;
				default:
					cultivationStoryComponent2 = ((CultivationComponent)(self)).StoryComp();
					cultivationScriptComponent = ((CultivationComponent)(self)).ScriptComp();
					num = ((cultivationStoryComponent2 == null || cultivationScriptComponent == null) ? 6 : 3);
					break;
				case 4:
					{
						return ((CultivationStoryComponent)(cultivationStoryComponent)).GetBubbleLogicStory((cfg.ip_character.IPCharacterEnum)(num2), (Func<CultivationBubbleLogicStoryData, bool>)(func)) != null;
					}
					IL_00e2:
					func = func2;
					num2 = num3;
					cultivationStoryComponent = cultivationStoryComponent3;
					num = 4;
					break;
				}
			}
		}

		public static void TransferToNextStage(this CultivationComponent self, cfg.Cultivation.EScheduleStageType sourceStage)
		{
			EventSystem eventSystem = Singleton<EventSystem>.Instance;
			Scene scene = ((Entity)(self)).ClientScene();
			Evt_SwitchCultivationStage evt_SwitchCultivationStage = new Evt_SwitchCultivationStage
			{
				SourceStageType = sourceStage
			};
			TraceRt.ViewEnter((470824166));
			((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_SwitchCultivationStage));
			TraceRt.ViewExit();
		}

		[AsyncStateMachine(typeof(<TransferToNextStageAsync>d__52))]
		public unsafe static ETTask TransferToNextStageAsync(this CultivationComponent self, cfg.Cultivation.EScheduleStageType sourceStage)
		{
			<TransferToNextStageAsync>d__52 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.sourceStage = sourceStage;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationComponentSystem.<TransferToNextStageAsync>d__52*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void TransferToNextStageWhenBattleSettleStart(this CultivationComponent self, cfg.Cultivation.EScheduleStageType sourceStage)
		{
			int num = 1;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					ICultivationScheduleStage cultivationScheduleStage = ((CultivationComponent)(self)).GetCurrentScheduleStage();
					if (cultivationScheduleStage == null)
					{
						num = 0;
						break;
					}
					goto IL_008d;
				}
				case 0:
				{
					ICultivationScheduleStage cultivationScheduleStage = CultivationComponentSystem.CreateScheduleStage((CultivationComponent)(self), (cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType));
					((CultivationComponent)(self)).SetCurrentScheduleStage((ICultivationScheduleStage)(cultivationScheduleStage));
					goto IL_008d;
				}
				default:
					eScheduleStageType = ((CultivationComponent)(self)).GetScheduleStage();
					num = ((eScheduleStageType != sourceStage) ? 4 : 2);
					break;
				case 4:
					Log.LogInfo((string)("[Cultivation][Stage] 日程阶段只能从 {0} 进行结束结算，不能从 {1} 结束结算"), (cfg.Cultivation.EScheduleStageType)((int)sourceStage), (cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType));
					return;
				case 3:
					{
						((CultivationComponent)(self)).TransferToNextStage((cfg.Cultivation.EScheduleStageType)((int)sourceStage));
						return;
					}
					IL_008d:
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<TransferToNextStageAsyncWhenBattleSettleEnd>d__54))]
		public unsafe static ETTask<bool> TransferToNextStageAsyncWhenBattleSettleEnd(this CultivationComponent self, cfg.Cultivation.EScheduleStageType sourceStage)
		{
			<TransferToNextStageAsyncWhenBattleSettleEnd>d__54 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.sourceStage = sourceStage;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationComponentSystem.<TransferToNextStageAsyncWhenBattleSettleEnd>d__54*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<BackToMatchingStage>d__55))]
		public unsafe static ETTask<bool> BackToMatchingStage(this CultivationComponent self)
		{
			<BackToMatchingStage>d__55 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationComponentSystem.<BackToMatchingStage>d__55*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static ICultivationScheduleStage GetCurrentScheduleStage(this CultivationComponent self)
		{
			return self.CurrentStage;
		}

		internal static void SetCurrentScheduleStage(this CultivationComponent self, ICultivationScheduleStage stage)
		{
			self.CurrentStage = stage;
		}

		internal static void SetSwitchingTargetStage(this CultivationComponent self, cfg.Cultivation.EScheduleStageType stageType)
		{
			self.SwitchingTargetStage = stageType;
		}

		public static cfg.Cultivation.EScheduleStageType GetSwitchingTargetStage(this CultivationComponent self)
		{
			return self.SwitchingTargetStage;
		}

		[AsyncStateMachine(typeof(<GetAvailableScheduleStageWhenSwitch>d__60))]
		internal unsafe static ETTask<CultivateStageSwitchResult> GetAvailableScheduleStageWhenSwitch(this CultivationComponent self, int scheduleID, cfg.Cultivation.EScheduleStageType stageType, ICultivationScheduleStage scheduleStage)
		{
			<GetAvailableScheduleStageWhenSwitch>d__60 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>.Create();
			obj.self = self;
			obj.scheduleID = scheduleID;
			obj.stageType = stageType;
			obj.scheduleStage = scheduleStage;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationComponentSystem.<GetAvailableScheduleStageWhenSwitch>d__60*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GetAvailableScheduleStageWhenLocate>d__61))]
		internal unsafe static ETTask<CultivateStageSwitchResult> GetAvailableScheduleStageWhenLocate(this CultivationComponent self, int scheduleID, cfg.Cultivation.EScheduleStageType stageType, bool forceNextStage = false)
		{
			<GetAvailableScheduleStageWhenLocate>d__61 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>.Create();
			obj.self = self;
			obj.scheduleID = scheduleID;
			obj.stageType = stageType;
			obj.forceNextStage = forceNextStage;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationComponentSystem.<GetAvailableScheduleStageWhenLocate>d__61*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GetAvailableScheduleStage>d__62))]
		private unsafe static ETTask<CultivateStageSwitchResult> GetAvailableScheduleStage(this CultivationComponent self, int scheduleID, cfg.Cultivation.EScheduleStageType stageType, ICultivationScheduleStage scheduleStage)
		{
			<GetAvailableScheduleStage>d__62 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>.Create();
			obj.self = self;
			obj.scheduleID = scheduleID;
			obj.stageType = stageType;
			obj.scheduleStage = scheduleStage;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationComponentSystem.<GetAvailableScheduleStage>d__62*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<CultivateStageSwitchResult>*)((nint)(&obj.<>t__builder)))->Task;
		}

		internal static cfg.Cultivation.EWeatherType GetWeatherType(this CultivationComponent self, int scheduleID)
		{
			int num = 4;
			CultivationArchiveComponent cultivationArchiveComponent2 = default;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			int? num3 = default;
			while (true)
			{
				int? num4;
				switch (num)
				{
				case 1:
				{
					CultivationCalendarDateData cultivationCalendarDateData2 = ((CultivationArchiveComponent)(cultivationArchiveComponent2)).GetCalendarDate((scheduleID));
					if (cultivationCalendarDateData2 == null)
					{
						cultivationCalendarDateData = cultivationCalendarDateData2;
						num = 2;
					}
					else
					{
						cultivationCalendarDateData = cultivationCalendarDateData2;
						num = 0;
					}
					break;
				}
				default:
				{
					CultivationArchiveComponent cultivationArchiveComponent = ((CultivationComponent)(self)).ArchiveComp();
					if (cultivationArchiveComponent == null)
					{
						cultivationArchiveComponent2 = cultivationArchiveComponent;
						num = 5;
					}
					else
					{
						cultivationArchiveComponent2 = cultivationArchiveComponent;
						num = 1;
					}
					break;
				}
				case 0:
					num4 = cultivationCalendarDateData.WeatherID;
					goto IL_00a3;
				case 5:
					num4 = null;
					goto IL_00a3;
				case 2:
					num4 = null;
					goto IL_00a3;
				case 3:
					{
						int? num2 = num3;
						return CultivationUtil.GetWeatherType((num2.GetValueOrDefault()));
					}
					IL_00a3:
					num3 = num4;
					num = 3;
					break;
				}
			}
		}

		public static CultivationComponent CultivationComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).SystemDomainComp())).GetComponent<CultivationComponent>();
		}

		public static void AssembleDomainComponents(this CultivationComponent self)
		{
			((Entity)(self)).GetOrAddComponent<CultivationArchiveComponent>();
			((Entity)(self)).GetOrAddComponent<CultivationBattleComponent>();
			((Entity)(self)).GetOrAddComponent<CultivationCacheComponent>();
			((Entity)(self)).GetOrAddComponent<CultivationCheckerComponent>();
			((Entity)(self)).GetOrAddComponent<CultivationScheduleComponent>();
			((Entity)(self)).GetOrAddComponent<CultivationScriptComponent>();
			((Entity)(self)).GetOrAddComponent<CultivationSettlementComponent>();
			((Entity)(self)).GetOrAddComponent<CultivationSnapshotComponent>();
			((Entity)(self)).GetOrAddComponent<CultivationStoryComponent>();
			CrossDomainStagingComponent crossDomainStagingComponent = ((Entity)(self)).CrossDomainStagingComp();
			((CrossDomainStagingComponent)(crossDomainStagingComponent)).BeginStaging((ESystemDomainType)(2));
			((Entity)(crossDomainStagingComponent)).AddComponent<PlotRecapComponent>((((byte)(0))) != 0);
			((Entity)(crossDomainStagingComponent)).AddComponent<ReflectionCardShopComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		public static void DisassembleDomainComponents(this CultivationComponent self)
		{
			((Entity)(self)).RemoveComponent<CultivationStoryComponent>();
			((Entity)(self)).RemoveComponent<CultivationSnapshotComponent>();
			((Entity)(self)).RemoveComponent<CultivationSettlementComponent>();
			((Entity)(self)).RemoveComponent<CultivationScriptComponent>();
			((Entity)(self)).RemoveComponent<CultivationScheduleComponent>();
			((Entity)(self)).RemoveComponent<CultivationCheckerComponent>();
			((Entity)(self)).RemoveComponent<CultivationCacheComponent>();
			((Entity)(self)).RemoveComponent<CultivationBattleComponent>();
			((Entity)(self)).RemoveComponent<CultivationArchiveComponent>();
			((Entity)(((Entity)(self)).CrossDomainComp())).RemoveComponent<PlotRecapComponent>();
			((Entity)(((Entity)(self)).CrossDomainComp())).RemoveComponent<ReflectionCardShopComponent>();
		}

		public static void RollbackDomainComponents(this CultivationComponent self)
		{
			((Entity)(self)).RemoveComponent<CultivationStoryComponent>();
			((Entity)(self)).RemoveComponent<CultivationSnapshotComponent>();
			((Entity)(self)).RemoveComponent<CultivationSettlementComponent>();
			((Entity)(self)).RemoveComponent<CultivationScriptComponent>();
			((Entity)(self)).RemoveComponent<CultivationScheduleComponent>();
			((Entity)(self)).RemoveComponent<CultivationCheckerComponent>();
			((Entity)(self)).RemoveComponent<CultivationCacheComponent>();
			((Entity)(self)).RemoveComponent<CultivationBattleComponent>();
			((Entity)(self)).RemoveComponent<CultivationArchiveComponent>();
		}

		public static CultivationArchiveComponent ArchiveComp(this CultivationComponent self)
		{
			return ((Entity)(self)).GetComponent<CultivationArchiveComponent>();
		}

		public static CultivationBattleComponent BattleComp(this CultivationComponent self)
		{
			return ((Entity)(self)).GetComponent<CultivationBattleComponent>();
		}

		public static CultivationCacheComponent CacheComp(this CultivationComponent self)
		{
			return ((Entity)(self)).GetComponent<CultivationCacheComponent>();
		}

		public static CultivationCheckerComponent CheckerComp(this CultivationComponent self)
		{
			return ((Entity)(self)).GetComponent<CultivationCheckerComponent>();
		}

		public static CultivationNetworkComponent NetworkComp(this CultivationComponent self)
		{
			return ((Entity)(self)).GetComponent<CultivationNetworkComponent>();
		}

		public static CultivationScheduleComponent ScheduleComp(this CultivationComponent self)
		{
			return ((Entity)(self)).GetComponent<CultivationScheduleComponent>();
		}

		public static CultivationScriptComponent ScriptComp(this CultivationComponent self)
		{
			return ((Entity)(self)).GetComponent<CultivationScriptComponent>();
		}

		public static CultivationSettlementComponent SettlementComp(this CultivationComponent self)
		{
			return ((Entity)(self)).GetComponent<CultivationSettlementComponent>();
		}

		public static CultivationSnapshotComponent SnapshotComp(this CultivationComponent self)
		{
			return ((Entity)(self)).GetComponent<CultivationSnapshotComponent>();
		}

		public static CultivationStoryComponent StoryComp(this CultivationComponent self)
		{
			return ((Entity)(self)).GetComponent<CultivationStoryComponent>();
		}

		public static CultivationComponent CultivationComp(this CultivationArchiveComponent self)
		{
			return ((Entity)(self)).GetParent<CultivationComponent>();
		}

		public static CultivationBattleComponent BattleComp(this CultivationArchiveComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationBattleComponent>();
		}

		public static CultivationCacheComponent CacheComp(this CultivationArchiveComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationCacheComponent>();
		}

		public static CultivationCheckerComponent CheckerComp(this CultivationArchiveComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationCheckerComponent>();
		}

		public static CultivationNetworkComponent NetworkComp(this CultivationArchiveComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationNetworkComponent>();
		}

		public static CultivationScheduleComponent ScheduleComp(this CultivationArchiveComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationScheduleComponent>();
		}

		public static CultivationScriptComponent ScriptComp(this CultivationArchiveComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationScriptComponent>();
		}

		public static CultivationSettlementComponent SettlementComp(this CultivationArchiveComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationSettlementComponent>();
		}

		public static CultivationSnapshotComponent SnapshotComp(this CultivationArchiveComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationSnapshotComponent>();
		}

		public static CultivationStoryComponent StoryComp(this CultivationArchiveComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationStoryComponent>();
		}

		public static CultivationComponent CultivationComp(this CultivationBattleComponent self)
		{
			return ((Entity)(self)).GetParent<CultivationComponent>();
		}

		public static CultivationArchiveComponent ArchiveComp(this CultivationBattleComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationArchiveComponent>();
		}

		public static CultivationCacheComponent CacheComp(this CultivationBattleComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationCacheComponent>();
		}

		public static CultivationCheckerComponent CheckerComp(this CultivationBattleComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationCheckerComponent>();
		}

		public static CultivationNetworkComponent NetworkComp(this CultivationBattleComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationNetworkComponent>();
		}

		public static CultivationScheduleComponent ScheduleComp(this CultivationBattleComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationScheduleComponent>();
		}

		public static CultivationScriptComponent ScriptComp(this CultivationBattleComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationScriptComponent>();
		}

		public static CultivationSettlementComponent SettlementComp(this CultivationBattleComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationSettlementComponent>();
		}

		public static CultivationSnapshotComponent SnapshotComp(this CultivationBattleComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationSnapshotComponent>();
		}

		public static CultivationStoryComponent StoryComp(this CultivationBattleComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationStoryComponent>();
		}

		public static CultivationComponent CultivationComp(this CultivationCacheComponent self)
		{
			return ((Entity)(self)).GetParent<CultivationComponent>();
		}

		public static CultivationArchiveComponent ArchiveComp(this CultivationCacheComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationArchiveComponent>();
		}

		public static CultivationBattleComponent BattleComp(this CultivationCacheComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationBattleComponent>();
		}

		public static CultivationCheckerComponent CheckerComp(this CultivationCacheComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationCheckerComponent>();
		}

		public static CultivationNetworkComponent NetworkComp(this CultivationCacheComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationNetworkComponent>();
		}

		public static CultivationScheduleComponent ScheduleComp(this CultivationCacheComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationScheduleComponent>();
		}

		public static CultivationScriptComponent ScriptComp(this CultivationCacheComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationScriptComponent>();
		}

		public static CultivationSettlementComponent SettlementComp(this CultivationCacheComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationSettlementComponent>();
		}

		public static CultivationSnapshotComponent SnapshotComp(this CultivationCacheComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationSnapshotComponent>();
		}

		public static CultivationStoryComponent StoryComp(this CultivationCacheComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationStoryComponent>();
		}

		public static CultivationComponent CultivationComp(this CultivationCheckerComponent self)
		{
			return ((Entity)(self)).GetParent<CultivationComponent>();
		}

		public static CultivationArchiveComponent ArchiveComp(this CultivationCheckerComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationArchiveComponent>();
		}

		public static CultivationBattleComponent BattleComp(this CultivationCheckerComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationBattleComponent>();
		}

		public static CultivationCacheComponent CacheComp(this CultivationCheckerComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationCacheComponent>();
		}

		public static CultivationNetworkComponent NetworkComp(this CultivationCheckerComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationNetworkComponent>();
		}

		public static CultivationScheduleComponent ScheduleComp(this CultivationCheckerComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationScheduleComponent>();
		}

		public static CultivationScriptComponent ScriptComp(this CultivationCheckerComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationScriptComponent>();
		}

		public static CultivationSettlementComponent SettlementComp(this CultivationCheckerComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationSettlementComponent>();
		}

		public static CultivationSnapshotComponent SnapshotComp(this CultivationCheckerComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationSnapshotComponent>();
		}

		public static CultivationStoryComponent StoryComp(this CultivationCheckerComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationStoryComponent>();
		}

		public static CultivationComponent CultivationComp(this CultivationNetworkComponent self)
		{
			return ((Entity)(self)).GetParent<CultivationComponent>();
		}

		public static CultivationArchiveComponent ArchiveComp(this CultivationNetworkComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationArchiveComponent>();
		}

		public static CultivationBattleComponent BattleComp(this CultivationNetworkComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationBattleComponent>();
		}

		public static CultivationCacheComponent CacheComp(this CultivationNetworkComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationCacheComponent>();
		}

		public static CultivationCheckerComponent CheckerComp(this CultivationNetworkComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationCheckerComponent>();
		}

		public static CultivationScheduleComponent ScheduleComp(this CultivationNetworkComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationScheduleComponent>();
		}

		public static CultivationScriptComponent ScriptComp(this CultivationNetworkComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationScriptComponent>();
		}

		public static CultivationSettlementComponent SettlementComp(this CultivationNetworkComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationSettlementComponent>();
		}

		public static CultivationSnapshotComponent SnapshotComp(this CultivationNetworkComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationSnapshotComponent>();
		}

		public static CultivationStoryComponent StoryComp(this CultivationNetworkComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationStoryComponent>();
		}

		public static CultivationComponent CultivationComp(this CultivationScheduleComponent self)
		{
			return ((Entity)(self)).GetParent<CultivationComponent>();
		}

		public static CultivationArchiveComponent ArchiveComp(this CultivationScheduleComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationArchiveComponent>();
		}

		public static CultivationBattleComponent BattleComp(this CultivationScheduleComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationBattleComponent>();
		}

		public static CultivationCacheComponent CacheComp(this CultivationScheduleComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationCacheComponent>();
		}

		public static CultivationCheckerComponent CheckerComp(this CultivationScheduleComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationCheckerComponent>();
		}

		public static CultivationNetworkComponent NetworkComp(this CultivationScheduleComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationNetworkComponent>();
		}

		public static CultivationScriptComponent ScriptComp(this CultivationScheduleComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationScriptComponent>();
		}

		public static CultivationSettlementComponent SettlementComp(this CultivationScheduleComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationSettlementComponent>();
		}

		public static CultivationSnapshotComponent SnapshotComp(this CultivationScheduleComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationSnapshotComponent>();
		}

		public static CultivationStoryComponent StoryComp(this CultivationScheduleComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationStoryComponent>();
		}

		public static CultivationComponent CultivationComp(this CultivationScriptComponent self)
		{
			return ((Entity)(self)).GetParent<CultivationComponent>();
		}

		public static CultivationArchiveComponent ArchiveComp(this CultivationScriptComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationArchiveComponent>();
		}

		public static CultivationBattleComponent BattleComp(this CultivationScriptComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationBattleComponent>();
		}

		public static CultivationCacheComponent CacheComp(this CultivationScriptComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationCacheComponent>();
		}

		public static CultivationCheckerComponent CheckerComp(this CultivationScriptComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationCheckerComponent>();
		}

		public static CultivationNetworkComponent NetworkComp(this CultivationScriptComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationNetworkComponent>();
		}

		public static CultivationScheduleComponent ScheduleComp(this CultivationScriptComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationScheduleComponent>();
		}

		public static CultivationSettlementComponent SettlementComp(this CultivationScriptComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationSettlementComponent>();
		}

		public static CultivationSnapshotComponent SnapshotComp(this CultivationScriptComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationSnapshotComponent>();
		}

		public static CultivationStoryComponent StoryComp(this CultivationScriptComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationStoryComponent>();
		}

		public static CultivationComponent CultivationComp(this CultivationSettlementComponent self)
		{
			return ((Entity)(self)).GetParent<CultivationComponent>();
		}

		public static CultivationArchiveComponent ArchiveComp(this CultivationSettlementComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationArchiveComponent>();
		}

		public static CultivationBattleComponent BattleComp(this CultivationSettlementComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationBattleComponent>();
		}

		public static CultivationCacheComponent CacheComp(this CultivationSettlementComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationCacheComponent>();
		}

		public static CultivationCheckerComponent CheckerComp(this CultivationSettlementComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationCheckerComponent>();
		}

		public static CultivationNetworkComponent NetworkComp(this CultivationSettlementComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationNetworkComponent>();
		}

		public static CultivationScheduleComponent ScheduleComp(this CultivationSettlementComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationScheduleComponent>();
		}

		public static CultivationScriptComponent ScriptComp(this CultivationSettlementComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationScriptComponent>();
		}

		public static CultivationSnapshotComponent SnapshotComp(this CultivationSettlementComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationSnapshotComponent>();
		}

		public static CultivationStoryComponent StoryComp(this CultivationSettlementComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationStoryComponent>();
		}

		public static CultivationComponent CultivationComp(this CultivationSnapshotComponent self)
		{
			return ((Entity)(self)).GetParent<CultivationComponent>();
		}

		public static CultivationArchiveComponent ArchiveComp(this CultivationSnapshotComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationArchiveComponent>();
		}

		public static CultivationBattleComponent BattleComp(this CultivationSnapshotComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationBattleComponent>();
		}

		public static CultivationCacheComponent CacheComp(this CultivationSnapshotComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationCacheComponent>();
		}

		public static CultivationCheckerComponent CheckerComp(this CultivationSnapshotComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationCheckerComponent>();
		}

		public static CultivationNetworkComponent NetworkComp(this CultivationSnapshotComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationNetworkComponent>();
		}

		public static CultivationScheduleComponent ScheduleComp(this CultivationSnapshotComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationScheduleComponent>();
		}

		public static CultivationScriptComponent ScriptComp(this CultivationSnapshotComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationScriptComponent>();
		}

		public static CultivationSettlementComponent SettlementComp(this CultivationSnapshotComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationSettlementComponent>();
		}

		public static CultivationStoryComponent StoryComp(this CultivationSnapshotComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationStoryComponent>();
		}

		public static CultivationComponent CultivationComp(this CultivationStoryComponent self)
		{
			return ((Entity)(self)).GetParent<CultivationComponent>();
		}

		public static CultivationArchiveComponent ArchiveComp(this CultivationStoryComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationArchiveComponent>();
		}

		public static CultivationBattleComponent BattleComp(this CultivationStoryComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationBattleComponent>();
		}

		public static CultivationCacheComponent CacheComp(this CultivationStoryComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationCacheComponent>();
		}

		public static CultivationCheckerComponent CheckerComp(this CultivationStoryComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationCheckerComponent>();
		}

		public static CultivationNetworkComponent NetworkComp(this CultivationStoryComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationNetworkComponent>();
		}

		public static CultivationScheduleComponent ScheduleComp(this CultivationStoryComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationScheduleComponent>();
		}

		public static CultivationScriptComponent ScriptComp(this CultivationStoryComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationScriptComponent>();
		}

		public static CultivationSettlementComponent SettlementComp(this CultivationStoryComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationSettlementComponent>();
		}

		public static CultivationSnapshotComponent SnapshotComp(this CultivationStoryComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CultivationComponent>())).GetComponent<CultivationSnapshotComponent>();
		}
	}
}
