namespace VGame.YIUI
{
	[CultivationStageBinding(cfg.Cultivation.EScheduleStageType.ScriptEnd)]
	public class CultivationScriptEndStage : CultivationStageStoryStage
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AfterStoryEnd>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScriptEndStage <>4__this;

			private CultivationScheduleComponent <scheduleComp>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScriptEndStage cultivationScriptEndStage = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0135;
						case 3:
							Log.LogInfo((string)("[Cultivation][ScriptEnd] 剧情结束后切换至下一阶段(结算)"));
							eTTask = ((ETTask)(((CultivationScriptEndStage)(cultivationScriptEndStage)).<>n__0())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0135;
						default:
						{
							bool flag = CultivationUtil.IsCycleScriptType((cfg.Cultivation.EScriptType)((int)((CultivationComponent)(((CultivationScheduleStage)(cultivationScriptEndStage)).Owner)).GetScriptType()));
							<scheduleComp>5__2 = ((CultivationComponent)(((CultivationScheduleStage)(cultivationScriptEndStage)).Owner)).ScheduleComp();
							Log.LogInfo((string)("[Cultivation][ScriptEnd] 剧情播放结束回调 AfterStoryEnd: isCycleScript:{0} waitStory:{1}"), ((flag ? ((byte)1) : ((byte)0))) != 0, ((((CultivationScheduleComponent)(<scheduleComp>5__2)).GetScriptEndWaitStory() ? ((byte)1) : ((byte)0))) != 0);
							if (flag)
							{
								num2 = 6;
								continue;
							}
							goto IL_0061;
						}
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							if (!((CultivationScheduleComponent)(<scheduleComp>5__2)).GetScriptEndWaitStory())
							{
								num2 = 4;
								continue;
							}
							goto IL_0061;
						case 4:
							Log.LogInfo((string)("[Cultivation][ScriptEnd] 循环本立即进结算：本回调不切阶段(由拍照面板驱动)"));
							break;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								((CultivationScheduleComponent)(<scheduleComp>5__2)).SetScriptEndWaitStory((((byte)(0))) != 0);
								Log.LogInfo((string)("[Cultivation][ScriptEnd] 已重置 ScriptEndWaitStory=false"));
								break;
							}
							IL_0135:
							num2 = 0;
							continue;
							IL_0061:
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
					<scheduleComp>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scheduleComp>5__2 = null;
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

		[AsyncStateMachine(typeof(<AfterStoryEnd>d__0))]
		protected unsafe override ETTask AfterStoryEnd()
		{
			<AfterStoryEnd>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
