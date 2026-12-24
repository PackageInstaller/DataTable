namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CultivationStoryRequestEndEvent : AAsyncEvent<Evt_CultivationUnitStoryRequestEnd>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public Evt_CultivationUnitStoryRequestEnd evt;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 11 : 9);
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					CultivationCommonStoryStage cultivationCommonStoryStage = default;
					CultivationComponent cultivationComponent = default;
					ETTask<bool> eTTask3 = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
						{
							bool flag2 = ((ETTask<bool>)(eTTask2)).GetResult();
							((ETTask<bool>)(evt.RequestTask)).SetResult(((flag2 ? ((byte)1) : ((byte)0))) != 0);
							break;
						}
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02d5;
						case 5:
							cultivationCommonStoryStage = ((CultivationComponent)(cultivationComponent)).GetCurrentScheduleStage() as CultivationCommonStoryStage;
							num2 = ((cultivationCommonStoryStage != null) ? 10 : 0);
							continue;
						case 8:
							break;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((ETTask<bool>)(eTTask3)).SetResult((((byte)(0))) != 0);
							break;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 13);
							continue;
						case 10:
							eTTask = ((ETTask)(((CultivationCommonStoryStage)(cultivationCommonStoryStage)).RequestStory((ICultivationLogicStoryData)(evt.LogicData), (CultivationUnitStoryData)(evt.UnitData), (ETTask<bool>)(evt.RequestTask)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_02d5;
						case 12:
						{
							ETTask<bool> requestTask = evt.RequestTask;
							if (requestTask == null)
							{
								eTTask3 = requestTask;
								num2 = 8;
							}
							else
							{
								eTTask3 = requestTask;
								num2 = 6;
							}
							continue;
						}
						case 9:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0198;
						case 13:
							cultivationComponent = ((Entity)(scene)).CultivationComp();
							num2 = ((((CultivationComponent)(cultivationComponent)).GetScheduleStage() != evt.CurrentStage) ? 12 : 5);
							continue;
						case 0:
						{
							Log.LogInfo((string)("[Cultivation] 养成剧情播放完毕后，正常请求剧情组 {0} 的剧情单元 {1} 结束"), (((ICultivationLogicStoryData)(evt.LogicData)).LogicID), (evt.UnitData.StoryID));
							bool flag = ((SettingsComponent)(((Entity)(YIUIComponent.ClientScene)).SettingsComp())).GetAutoJumpReadPlot();
							eTTask2 = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(cultivationComponent)).NetworkComp())).RequestCultivatePlotEnd((ICultivationLogicStoryData)(evt.LogicData), (CultivationUnitStoryData)(evt.UnitData), ((flag ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0198;
						}
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_02d5:
							num2 = 2;
							continue;
							IL_0198:
							num2 = 7;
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

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, Evt_CultivationUnitStoryRequestEnd evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
