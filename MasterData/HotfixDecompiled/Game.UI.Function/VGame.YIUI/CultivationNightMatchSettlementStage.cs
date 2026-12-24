namespace VGame.YIUI
{
	[CultivationStageBinding(cfg.Cultivation.EScheduleStageType.NightMatchSettlement)]
	public class CultivationNightMatchSettlementStage : CultivationCommonMatchSettlementStage
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterPreprocess>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationNightMatchSettlementStage <>4__this;

			public CultivationStageSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationNightMatchSettlementStage cultivationNightMatchSettlementStage = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 3);
					ETTask eTTask = default;
					CultivationScheduleComponent cultivationScheduleComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((CultivationNightMatchSettlementStage)(cultivationNightMatchSettlementStage)).<>n__0((context)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0054;
						case 2:
							((CultivationScheduleComponent)(cultivationScheduleComponent)).SetNightBattleInstanceID((0));
							((CultivationScheduleComponent)(cultivationScheduleComponent)).ClearNightArrangeData();
							break;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0054;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								cultivationScheduleComponent = ((CultivationComponent)(((CultivationScheduleStage)(cultivationNightMatchSettlementStage)).Owner)).ScheduleComp();
								if (cultivationScheduleComponent != null)
								{
									num2 = 2;
									continue;
								}
								break;
							}
							IL_0054:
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

		protected override void OnPrepare(BattleSettleData settleData)
		{
			ViewData = BattleSettleUtils.GetCultivationSettleData((BattleSettleData)(settleData), (EDungeonType)(7));
			((DungeonComponent)(((Entity)(((CultivationScheduleStage)(this)).Owner)).DungeonComp())).SetEnemyInfoUnlockStatus((EBattleIntelType)(-1), (((byte)(0))) != 0);
		}

		[AsyncStateMachine(typeof(<OnEnterPreprocess>d__1))]
		protected unsafe override ETTask OnEnterPreprocess(CultivationStageSwitchContext context)
		{
			<OnEnterPreprocess>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
