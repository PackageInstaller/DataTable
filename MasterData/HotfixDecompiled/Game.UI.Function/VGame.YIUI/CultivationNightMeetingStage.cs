namespace VGame.YIUI
{
	[CultivationStageBinding(cfg.Cultivation.EScheduleStageType.NightMeeting)]
	public class CultivationNightMeetingStage : CultivationStageStoryStage
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExitPostprocess>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationNightMeetingStage <>4__this;

			public CultivationStageSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationNightMeetingStage cultivationNightMeetingStage = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 7);
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e1;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
						{
							CultivationScheduleComponent cultivationScheduleComponent = ((CultivationComponent)(((CultivationScheduleStage)(cultivationNightMeetingStage)).Owner)).ScheduleComp();
							((CultivationScheduleComponent)(cultivationScheduleComponent)).ClearNightArrangeData();
							((CultivationScheduleComponent)(cultivationScheduleComponent)).SetNightMeetingFlag((((byte)(0))) != 0);
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<CultivationNightHealingPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0068;
						}
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0068;
						case 5:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((CultivationNightMeetingStage)(cultivationNightMeetingStage)).<>n__0((context)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e1;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e1:
							num2 = 3;
							continue;
							IL_0068:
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

		protected override ETTask AfterStoryEnd()
		{
			return ETTask.CompletedTask;
		}

		[AsyncStateMachine(typeof(<ExitPostprocess>d__1))]
		public unsafe override ETTask ExitPostprocess(CultivationStageSwitchContext context)
		{
			<ExitPostprocess>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
