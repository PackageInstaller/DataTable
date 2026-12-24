namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class BattleSettlementScorePanelCloseEvent : AAsyncEvent<Evt_BattleSettlementScorePanelClose>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_BattleSettlementScorePanelClose evt;

			private GameObject <closingScene>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num == 0)
					{
						goto IL_0086;
					}
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						default:
							if (BattleSettleSceneHelper.IsCurrentScoreScene((evt.ViewData)))
							{
								goto IL_0073;
							}
							goto end_IL_002d;
						case 0:
							<closingScene>5__2 = BattleSettleSceneHelper.BeginSceneClose();
							break;
						}
						goto IL_0086;
						IL_0073:
						num2 = 0;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_0086:
					try
					{
						num2 = ((num == 0) ? 0 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0149;
							default:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_ShowUIPanel<BattleSettlementData> evt_ShowUIPanel = new Evt_ShowUIPanel<BattleSettlementData>
								{
									PanelName = "BattleStatisticsPanel",
									p1 = evt.ViewData
								};
								TraceRt.ViewEnter((135879753));
								ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_ShowUIPanel));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0149;
							}
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0149:
								num2 = 1;
								continue;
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
									goto IL_0200;
								}
								break;
							case 0:
								BattleSettleSceneHelper.DestroySceneIfCurrent((GameObject)(<closingScene>5__2));
								break;
							}
							break;
							IL_0200:
							num2 = 0;
						}
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<closingScene>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<closingScene>5__2 = null;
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
		protected unsafe override ETTask Run(Scene scene, Evt_BattleSettlementScorePanelClose evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettlementScorePanelCloseEvent.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
