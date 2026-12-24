namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class BattleSettlementPVEBacktrackEvent : AAsyncEvent<Evt_BattleSettlementPVEBacktrack>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_BattleSettlementPVEBacktrack evt;

			private Scene <currentScene>5__2;

			private PreBattleViewComponent <stage>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						3 => 17, 
						4 => 5, 
						1 => 18, 
						6 => 13, 
						2 => 23, 
						5 => 7, 
						0 => 15, 
						_ => 0, 
					};
					ETTask eTTask2 = default;
					ETTask<bool> eTTask4 = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 9:
						{
							((ETTask)(eTTask2)).GetResult();
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_CloseAllUIPanelExceptOne evt_CloseAllUIPanelExceptOne = new Evt_CloseAllUIPanelExceptOne
							{
								PanelName = evt.BacktrackPanelName
							};
							TraceRt.ViewEnter((11984530));
							((ET.EventSystem)(eventSystem3)).Publish((Scene)(clientScene2), (evt_CloseAllUIPanelExceptOne));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((500), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0795;
						}
						case 12:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 1:
							num = (<>1__state = 5);
							<>u__1 = eTTask4;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask4)), ref this);
							return;
						case 23:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0460;
						default:
						{
							<currentScene>5__2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							ET.EventSystem eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene3 = YIUIComponent.ClientScene;
							Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
							{
								PanelName = evt.BacktrackPanelName
							};
							TraceRt.ViewEnter((313561077));
							ETTask eTTask5 = ((ET.EventSystem)(eventSystem4)).PublishAsync((Scene)(clientScene3), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(eTTask5)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_0407;
						}
						case 20:
							num = (<>1__state = 3);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 6:
							if (((ETTask<bool>)(eTTask4)).GetResult())
							{
								num2 = 16;
								continue;
							}
							goto IL_0202;
						case 15:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0407;
						case 7:
							eTTask4 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0789;
						case 4:
							((ETTask)(eTTask2)).GetResult();
							eTTask2 = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((500), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_02d4;
						case 5:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02d4;
						case 22:
							((ETTask)(eTTask2)).GetResult();
							goto IL_0202;
						case 19:
							num = (<>1__state = 6);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 8:
						{
							((ETTask)(eTTask2)).GetResult();
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene3 = <currentScene>5__2;
							TraceRt.ViewEnter((471567815));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene3), (default));
							TraceRt.ViewExit();
							Scene scene4 = <currentScene>5__2;
							int num3 = 1;
							TraceRt.ViewEnter((191868501));
							BattleAPI.SetPreBattleType((Scene)(scene4), (EPreBattleType)(num3));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(BattleAPI.WaitTriggerAIIdle((Scene)(<currentScene>5__2)))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0460;
						}
						case 2:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 18:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0795;
						case 11:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 21:
							((ETTask)(eTTask2)).GetResult();
							<stage>5__3 = ((Entity)(<currentScene>5__2)).GetComponent<PreBattleViewComponent>();
							eTTask4 = ((ETTask<bool>)(((PreBattleViewComponent)(<stage>5__3)).LoadStageAssetsAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask4)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0789;
						case 17:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_046c;
						case 10:
						{
							((ETTask)(eTTask2)).GetResult();
							Scene scene2 = <currentScene>5__2;
							TraceRt.ViewEnter((ExprUtility.Xor((1008742356), (1026039439))));
							ETTask eTTask3 = BattleAPI.CloseAIAsync((Scene)(scene2));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_046c;
						}
						case 13:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0348;
						case 16:
						{
							((PreBattleViewComponent)(<stage>5__3)).CreateStage();
							Scene scene = <currentScene>5__2;
							TraceRt.ViewEnter((ExprUtility.Xor((320950790), (70264667))));
							ETTask eTTask = BattleAPI.EnterPreBattle((Scene)(scene));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(eTTask)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_0348;
						}
						case 14:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
								{
									PanelName = evt.BacktrackPanelName
								};
								TraceRt.ViewEnter((486001435));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseUIPanel));
								TraceRt.ViewExit();
								break;
							}
							IL_0348:
							num2 = 22;
							continue;
							IL_0460:
							num2 = 10;
							continue;
							IL_046c:
							num2 = 4;
							continue;
							IL_02d4:
							num2 = 21;
							continue;
							IL_0789:
							num2 = 6;
							continue;
							IL_0202:
							num2 = 14;
							continue;
							IL_0795:
							num2 = 8;
							continue;
							IL_0407:
							num2 = 9;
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
					<currentScene>5__2 = null;
					<stage>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<currentScene>5__2 = null;
				<stage>5__3 = null;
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
		protected unsafe override ETTask Run(Scene scene, Evt_BattleSettlementPVEBacktrack evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettlementPVEBacktrackEvent.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
