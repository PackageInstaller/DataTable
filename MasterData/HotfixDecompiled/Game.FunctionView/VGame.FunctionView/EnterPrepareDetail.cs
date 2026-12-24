namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class EnterPrepareDetail : AAsyncEvent<Evt_EnterPrepareDetail>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static System.Action <>9__0_0;

			internal void <Run>b__0_0()
			{
				Scene clientScene = YIUIComponent.ClientScene;
				TeamSaveData teamSaveData = ((PVPArenaComponent)(((Entity)(clientScene)).PVPArenaComp())).TeamSaveData;
				TraceRt.ViewEnter((ExprUtility.Add((819689190), (-582760617))));
				((TeamSaveData)(teamSaveData)).SaveData((TeamEntity)(null));
				TraceRt.ViewExit();
				ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
				TraceRt.ViewEnter((279704302));
				((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (default));
				TraceRt.ViewExit();
				ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
				TraceRt.ViewEnter((220934489));
				((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene), (default));
				TraceRt.ViewExit();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			private Scene <currentScene>5__2;

			private int <teamId>5__3;

			private PreBattleViewComponent <preBattleView>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 9);
					ET.EventSystem eventSystem4 = default;
					Scene scene7 = default;
					ref Evt_ShowUIPanel<System.Action, bool> reference2 = default;
					ETTask eTTask = default;
					Evt_ShowUIPanel<System.Action, bool> evt_ShowUIPanel = default;
					System.Action p = default;
					while (true)
					{
						ET.EventSystem eventSystem3;
						Scene scene6;
						ref Evt_ShowUIPanel<System.Action, bool> reference;
						System.Action action;
						switch (num2)
						{
						case 6:
							eventSystem3 = eventSystem4;
							scene6 = scene7;
							reference = ref reference2;
							action = (<>c.<>9__0_0 = () =>
							{
								Scene clientScene = YIUIComponent.ClientScene;
								TeamSaveData teamSaveData = ((PVPArenaComponent)(((Entity)(clientScene)).PVPArenaComp())).TeamSaveData;
								TraceRt.ViewEnter((ExprUtility.Add((819689190), (-582760617))));
								((TeamSaveData)(teamSaveData)).SaveData((TeamEntity)(null));
								TraceRt.ViewExit();
								ET.EventSystem eventSystem6 = ET.Singleton<ET.EventSystem>.Instance;
								TraceRt.ViewEnter((279704302));
								((ET.EventSystem)(eventSystem6)).Publish((Scene)(clientScene), (default));
								TraceRt.ViewExit();
								ET.EventSystem eventSystem7 = ET.Singleton<ET.EventSystem>.Instance;
								TraceRt.ViewEnter((220934489));
								((ET.EventSystem)(eventSystem7)).Publish((Scene)(clientScene), (default));
								TraceRt.ViewExit();
							});
							goto IL_0515;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0306;
						case 2:
						{
							((ETTask)(eTTask)).GetResult();
							Scene scene3 = <currentScene>5__2;
							int num6 = <teamId>5__3;
							int num7 = 102;
							int num8 = ExprUtility.Xor((-2097817526), (-2097817525));
							int num9 = 1;
							int num10 = 0;
							int num11 = 0;
							TraceRt.ViewEnter((243332138));
							BattleAPI.PostInput((Scene)(scene3), (num6), (EInputKey)(num7), (((byte)num8)) != 0, (((byte)num9)) != 0, (num10), (((byte)num11)) != 0);
							TraceRt.ViewExit();
							<preBattleView>5__4 = ((Entity)(<currentScene>5__2)).GetComponent<PreBattleViewComponent>();
							((PreBattleViewComponent)(<preBattleView>5__4)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene4 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							Evt_PreBattleUIStateChange evt_PreBattleUIStateChange = new Evt_PreBattleUIStateChange
							{
								state = (EPreBattleState)(4)
							};
							TraceRt.ViewEnter((ExprUtility.Multiply((-1262313159), (2003822006))));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(scene4), (evt_PreBattleUIStateChange));
							TraceRt.ViewExit();
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene5 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							TraceRt.ViewEnter((431510897));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene5), (default));
							TraceRt.ViewExit();
							eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							scene6 = YIUIComponent.ClientScene;
							evt_ShowUIPanel = new Evt_ShowUIPanel<System.Action, bool>
							{
								PanelName = "BattlePreparePanel"
							};
							reference = ref evt_ShowUIPanel;
							action = <>c.<>9__0_0;
							if (action == null)
							{
								p = action;
								reference2 = ref reference;
								scene7 = scene6;
								eventSystem4 = eventSystem3;
								num2 = 6;
								continue;
							}
							goto IL_0515;
						}
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
						{
							ET.EventSystem eventSystem5 = eventSystem4;
							Scene scene8 = scene7;
							reference2.p1 = p;
							evt_ShowUIPanel.p2 = (byte)(1) != 0;
							Evt_ShowUIPanel<System.Action, bool> evt_ShowUIPanel2 = evt_ShowUIPanel;
							TraceRt.ViewEnter((333431552));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem5)).PublishAsync((Scene)(scene8), (evt_ShowUIPanel2));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_008c;
						}
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 7);
							continue;
						case 7:
							<currentScene>5__2 = ((Scene)(this.scene)).CurrentScene();
							if (PreviewSceneQuery.TryMyTeamId((Scene)(<currentScene>5__2), out <teamId>5__3))
							{
								num2 = 10;
								continue;
							}
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008c;
						case 10:
						{
							BattleLineupGate.RebuildTeam((Scene)(<currentScene>5__2), (<teamId>5__3), (((byte)(0))) != 0);
							Scene scene = <currentScene>5__2;
							int num3 = <teamId>5__3;
							TraceRt.ViewEnter((ExprUtility.Add((2006796270), (-1981085161))));
							BattleAPI.ResetTeamPositionAndFSM((Scene)(scene), (num3));
							TraceRt.ViewExit();
							Scene scene2 = <currentScene>5__2;
							int num4 = <teamId>5__3;
							int num5 = 0;
							TraceRt.ViewEnter((ExprUtility.Add((696126002), (-337260969))));
							BattleAPI.SetViewForce((Scene)(scene2), (num4), (num5));
							TraceRt.ViewExit();
							BattleAPI.PreviewBindEnterFrame((Scene)(<currentScene>5__2), (Scene)(this.scene));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((5), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0306;
						}
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								((PreBattleViewComponent)(<preBattleView>5__4)).IsShowingDetail = (((byte)(1))) != 0;
								break;
							}
							IL_0515:
							p = action;
							reference2 = ref reference;
							scene7 = scene6;
							eventSystem4 = eventSystem3;
							num2 = 8;
							continue;
							IL_0306:
							num2 = 2;
							continue;
							IL_008c:
							num2 = 4;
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
					<preBattleView>5__4 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<currentScene>5__2 = null;
				<preBattleView>5__4 = null;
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
		protected unsafe override ETTask Run(Scene scene, Evt_EnterPrepareDetail args)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(EnterPrepareDetail.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
