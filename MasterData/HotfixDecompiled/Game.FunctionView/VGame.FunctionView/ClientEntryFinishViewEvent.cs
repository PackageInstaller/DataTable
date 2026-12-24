namespace VGame.FunctionView
{
	[Event(SceneType.Process)]
	public class ClientEntryFinishViewEvent : AAsyncEvent<Evt_ClientEntryFinishView>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 7 : 6);
					ETTask eTTask = default;
					int num5 = default;
					BattleEntryRequest battleEntryRequest = default;
					int num3 = default;
					int num7 = default;
					int num8 = default;
					EPreBattleType preBattleType = default;
					bool needRecordPve = default;
					string fakeSptName = default;
					int seed = default;
					while (true)
					{
						int num9;
						int sceneId;
						switch (num2)
						{
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d1;
						case 11:
							num9 = num5;
							sceneId = battleEntryRequest.SceneId;
							goto IL_0431;
						case 10:
							if (SceneUtil.GetSceneTypeByID((num3)) != (ESceneType)(4))
							{
								num2 = 9;
								continue;
							}
							goto IL_00b9;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 12 : 4);
							continue;
						case 3:
							((ETTask)(eTTask)).GetResult();
							break;
						case 0:
							num9 = num5;
							sceneId = Index.Define.SceneId;
							goto IL_0431;
						case 1:
						{
							int num6 = num7;
							num3 = num8;
							preBattleType = battleEntryRequest.PreBattleType;
							needRecordPve = battleEntryRequest.NeedRecordPve;
							fakeSptName = battleEntryRequest.FakeSptName;
							seed = battleEntryRequest.Seed;
							BattleEntryRequest battleEntryRequest2 = battleEntryRequest;
							TraceRt.ViewEnter((101396034));
							((BattleEntryRequest)(battleEntryRequest2)).Reset();
							TraceRt.ViewExit();
							if (num6 == 0)
							{
								num2 = 10;
								continue;
							}
							goto IL_00b9;
						}
						case 8:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
						{
							((LocalStorageComponent)(((Entity)(YIUIComponent.ClientScene)).LocalStorageComp())).InitGlobalStorage();
							Scene clientScene3 = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((452823277));
							((Entity)(clientScene3)).GetOrAddComponent<UISafeAreaAdpterComponent>();
							TraceRt.ViewExit();
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene4 = YIUIComponent.ClientScene;
							Evt_DisplayInfo evt_DisplayInfo = new Evt_DisplayInfo
							{
								Show = GameOptions.ReallyShowStoryId
							};
							TraceRt.ViewEnter((ExprUtility.Xor((-131667941), (-77881213))));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene4), (evt_DisplayInfo));
							TraceRt.ViewExit();
							battleEntryRequest = BattleEntryRequest.Current;
							bool changeStartScene = battleEntryRequest.ChangeStartScene;
							if (!changeStartScene)
							{
								num5 = (changeStartScene ? 1 : 0);
								num2 = 0;
							}
							else
							{
								num5 = (changeStartScene ? 1 : 0);
								num2 = 11;
							}
							continue;
						}
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
						{
							Scene clientScene2 = YIUIComponent.ClientScene;
							int num4 = num3;
							TraceRt.ViewEnter((ExprUtility.Xor((722019117), (945079895))));
							ETTask eTTask3 = SceneChangeHelper.GotoBootAsync((Scene)(clientScene2), (num4), (string)(""));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d1;
						}
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dd;
						case 5:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_EnterPVE evt_EnterPVE = new Evt_EnterPVE
							{
								sceneId = num3,
								preBattleType = preBattleType,
								bNeedRecord = needRecordPve,
								fakeSptName = fakeSptName,
								seed = seed
							};
							TraceRt.ViewEnter((195148330));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_EnterPVE));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_00dd;
						}
						case 13:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00dd:
							num2 = 13;
							continue;
							IL_00d1:
							num2 = 3;
							continue;
							IL_00b9:
							num2 = 5;
							continue;
							IL_0431:
							num8 = sceneId;
							num7 = num9;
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
		protected unsafe override ETTask Run(Scene scene, Evt_ClientEntryFinishView args)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ClientEntryFinishViewEvent.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
