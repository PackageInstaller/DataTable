namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class UICultivationReloadStandbyStoryEvent : AAsyncEvent<Evt_UI_CultivationReloadStandbyStory>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 9 : 5);
					ETTask eTTask = default;
					CultivationComponent cultivationComponent = default;
					int num4 = default;
					SystemDomainComponent systemDomainComponent2 = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0192;
						case 7:
							if (!CultivationUtil.IsStandbyStage((cfg.Cultivation.EScheduleStageType)((int)((CultivationComponent)(cultivationComponent)).GetScheduleStage())))
							{
								break;
							}
							num2 = 4;
							continue;
						case 8:
							cultivationComponent = ((Entity)(scene)).CultivationComp();
							if (cultivationComponent != null)
							{
								num2 = 7;
								continue;
							}
							break;
						case 4:
							eTTask = ((ETTask)(CultivationStoryUtil.ReloadStandbyStory())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0192;
						case 3:
							if (num4 != 0)
							{
								break;
							}
							num2 = 8;
							continue;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (scene == null)
							{
								break;
							}
							num2 = 11;
							continue;
						case 2:
							num3 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0249;
						case 11:
							if (((Entity)(scene)).IsDisposed)
							{
								break;
							}
							num2 = 0;
							continue;
						case 1:
							num3 = (((((SystemDomainComponent)(systemDomainComponent2)).IsDomainActive((ESystemDomainType)(2)) ? 1 : 0) == 0) ? 1 : 0);
							goto IL_0249;
						case 0:
						{
							SystemDomainComponent systemDomainComponent = ((Entity)(scene)).SystemDomainComp();
							if (systemDomainComponent == null)
							{
								systemDomainComponent2 = systemDomainComponent;
								num2 = 2;
							}
							else
							{
								systemDomainComponent2 = systemDomainComponent;
								num2 = 1;
							}
							continue;
						}
						case 10:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0192:
							num2 = 10;
							continue;
							IL_0249:
							num4 = num3;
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

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, Evt_UI_CultivationReloadStandbyStory evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
