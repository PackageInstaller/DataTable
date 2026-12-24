namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class EnterPrepare : AAsyncEvent<Evt_EnterPrepare>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static System.Action <>9__0_0;

			internal void <Run>b__0_0()
			{
				((ETTask)(EnterPrepare.Exit())).Coroutine();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Exit>d__1 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 9 : 1);
					CultivationComponent cultivationComponent = default;
					GameObject gameObject3 = default;
					object obj3 = default;
					GameObject gameObject2 = default;
					object obj2 = default;
					Scene scene2 = default;
					ETTask eTTask = default;
					while (true)
					{
						object obj4;
						switch (num2)
						{
						case 17:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_CultivationScriptBGM evt_CultivationScriptBGM = new Evt_CultivationScriptBGM
							{
								scriptID = ((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)(1))) != 0),
								scheduleID = ((CultivationComponent)(cultivationComponent)).GetScheduleID(),
								stageType = ((CultivationComponent)(cultivationComponent)).GetScheduleStage(),
								signalState = (SignalStateType)(0)
							};
							TraceRt.ViewEnter((ExprUtility.Add((-1718292978), (1944045591))));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CultivationScriptBGM));
							TraceRt.ViewExit();
							goto IL_0427;
						}
						case 10:
							((GameObject)(gameObject3)).SetActive((((byte)(1))) != 0);
							goto case 6;
						case 12:
						{
							GameObject gameObject4 = ((TerrainViewComponent)(obj3)).TerrainRoot;
							if ((object)gameObject4 == null)
							{
								gameObject2 = gameObject4;
								num2 = 6;
							}
							else
							{
								gameObject2 = gameObject4;
								num2 = 8;
							}
							continue;
						}
						case 8:
						{
							GameObject gameObject = ((GameObject)(gameObject2)).gameObject;
							if ((object)gameObject == null)
							{
								gameObject3 = gameObject;
								num2 = 11;
							}
							else
							{
								gameObject3 = gameObject;
								num2 = 10;
							}
							continue;
						}
						case 15:
						{
							object obj = obj2;
							if (obj == null)
							{
								obj3 = obj;
								num2 = 19;
							}
							else
							{
								obj3 = obj;
								num2 = 12;
							}
							continue;
						}
						case 4:
							obj4 = ((Entity)(scene2)).GetComponent<TerrainViewComponent>();
							goto IL_051b;
						case 13:
						{
							ET.EventSystem eventSystem6 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene6 = YIUIComponent.ClientScene;
							Evt_ShowLoading evt_ShowLoading = new Evt_ShowLoading
							{
								UIPath = "CommonLoadingPanel"
							};
							TraceRt.ViewEnter((253195791));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem6)).PublishAsync((Scene)(clientScene6), (evt_ShowLoading));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_015c;
						}
						case 16:
							obj4 = null;
							goto IL_051b;
						case 6:
						case 11:
						case 19:
							num2 = 3;
							continue;
						case 2:
						{
							((ETTask)(eTTask)).GetResult();
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene3 = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((ExprUtility.Add((-351022858), (654017975))));
							((ET.EventSystem)(eventSystem3)).Publish((Scene)(clientScene3), (default));
							TraceRt.ViewExit();
							ET.EventSystem eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene4 = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((521217104));
							((ET.EventSystem)(eventSystem4)).Publish((Scene)(clientScene4), (default));
							TraceRt.ViewExit();
							ET.EventSystem eventSystem5 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene5 = YIUIComponent.ClientScene;
							Evt_SpecialAudio evt_SpecialAudio = new Evt_SpecialAudio
							{
								stageType = (CommonState)(33),
								signalState = (SignalStateType)(1)
							};
							TraceRt.ViewEnter((14346739));
							((ET.EventSystem)(eventSystem5)).Publish((Scene)(clientScene5), (evt_SpecialAudio));
							TraceRt.ViewExit();
							Scene scene = BattleViewActor.Scene;
							if (scene == null)
							{
								scene2 = scene;
								num2 = 16;
							}
							else
							{
								scene2 = scene;
								num2 = 4;
							}
							continue;
						}
						case 5:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((85142342));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(clientScene2), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01af;
						}
						default:
							num2 = ((num != (1)) ? 13 : 7);
							continue;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01af;
						case 3:
							cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							if (cultivationComponent != null)
							{
								num2 = 17;
								continue;
							}
							goto IL_0427;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015c;
						case 0:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 14:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 18:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0427:
							num2 = 5;
							continue;
							IL_01af:
							num2 = 18;
							continue;
							IL_015c:
							num2 = 2;
							continue;
							IL_051b:
							obj2 = obj4;
							num2 = 15;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			private Scene <currentScene>5__2;

			private PreBattleViewComponent <preBattleView>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 0);
					ETTask eTTask = default;
					int num3 = default;
					Evt_ShowUIPanel<System.Action> evt_ShowUIPanel2 = default;
					System.Action p = default;
					ref Evt_ShowUIPanel<System.Action> reference = default;
					Scene scene3 = default;
					ET.EventSystem eventSystem3 = default;
					while (true)
					{
						ET.EventSystem eventSystem4;
						Scene scene4;
						ref Evt_ShowUIPanel<System.Action> reference2;
						System.Action action;
						switch (num2)
						{
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							<currentScene>5__2 = ((Scene)(this.scene)).CurrentScene();
							num2 = (PreviewSceneQuery.TryMyTeamId((Scene)(<currentScene>5__2), out *(int*)((UIntPtr)(&num3))) ? 6 : 9);
							continue;
						case 6:
							BattleLineupGate.RebuildTeam((Scene)(<currentScene>5__2), (num3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							num2 = ((PreviewSceneQuery.OnFieldCount((Scene)(<currentScene>5__2), (num3)) != 0) ? 7 : 2);
							continue;
						case 9:
						{
							int num9 = ExprUtility.Xor((-2097817526), (-2097817525));
							int num10 = 1;
							int num11 = ExprUtility.Xor((-2097817526), (-2097817525));
							int num12 = 1;
							TraceRt.ViewEnter((480962845));
							UIHelper.ShowMessageBox((string)("开发中提示：当前芯盒内没有角色，无法打开战备，请从商店 - 芯盒进入芯盒来放置角色"), (Action<MessageBoxCallbackData>)(null), (MessageBoxStyle)(num9), (MessageBoxType)(num10), (string)("确定"), (string)("取 消"), (((byte)num11)) != 0, (BtnColor)(num12), (System.Action)(null));
							TraceRt.ViewExit();
							((ETTask)(EnterPrepare.Exit())).Coroutine();
							break;
						}
						case 7:
						{
							Scene scene5 = <currentScene>5__2;
							int num8 = num3;
							TraceRt.ViewEnter((63550878));
							BattleAPI.ResetTeamPositionAndFSM((Scene)(scene5), (num8));
							TraceRt.ViewExit();
							<preBattleView>5__3 = ((Entity)(<currentScene>5__2)).GetComponent<PreBattleViewComponent>();
							((PreBattleViewComponent)(<preBattleView>5__3)).SetActive((((byte)(1))) != 0);
							eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
							scene4 = YIUIComponent.ClientScene;
							evt_ShowUIPanel2 = new Evt_ShowUIPanel<System.Action>
							{
								PanelName = "TeamAdjustmentPanel"
							};
							reference2 = ref evt_ShowUIPanel2;
							action = <>c.<>9__0_0;
							if (action == null)
							{
								p = action;
								reference = ref reference2;
								scene3 = scene4;
								eventSystem3 = eventSystem4;
								num2 = 4;
								continue;
							}
							goto IL_03c7;
						}
						case 2:
						{
							int num4 = 1;
							int num5 = ExprUtility.Xor((-2097817526), (-2097817525));
							int num6 = ExprUtility.Xor((-2097817526), (-2097817525));
							int num7 = 1;
							TraceRt.ViewEnter((125394255));
							UIHelper.ShowMessageBox((string)("开发中提示：当前芯盒内没有角色，无法打开战备，请从商店 - 芯盒进入芯盒来放置角色"), (Action<MessageBoxCallbackData>)(null), (MessageBoxStyle)(num4), (MessageBoxType)(num5), (string)("确定"), (string)("取 消"), (((byte)num6)) != 0, (BtnColor)(num7), (System.Action)(null));
							TraceRt.ViewExit();
							((ETTask)(EnterPrepare.Exit())).Coroutine();
							break;
						}
						case 4:
							eventSystem4 = eventSystem3;
							scene4 = scene3;
							reference2 = ref reference;
							action = (<>c.<>9__0_0 = () =>
							{
								((ETTask)(EnterPrepare.Exit())).Coroutine();
							});
							goto IL_03c7;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0061;
						case 1:
						{
							ET.EventSystem eventSystem2 = eventSystem3;
							Scene scene2 = scene3;
							reference.p1 = p;
							Evt_ShowUIPanel<System.Action> evt_ShowUIPanel = evt_ShowUIPanel2;
							TraceRt.ViewEnter((67522578));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0061;
						}
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								BattleAPI.PreviewBindEnterFrame((Scene)(<currentScene>5__2), (Scene)(this.scene));
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
								Evt_PreBattleUIStateChange evt_PreBattleUIStateChange = new Evt_PreBattleUIStateChange
								{
									state = (EPreBattleState)3
								};
								TraceRt.ViewEnter((30314007));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_PreBattleUIStateChange));
								TraceRt.ViewExit();
								((PreBattleViewComponent)(<preBattleView>5__3)).IsShowing = (((byte)(1))) != 0;
								break;
							}
							IL_0061:
							num2 = 8;
							continue;
							IL_03c7:
							p = action;
							reference = ref reference2;
							scene3 = scene4;
							eventSystem3 = eventSystem4;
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
					<currentScene>5__2 = null;
					<preBattleView>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<currentScene>5__2 = null;
				<preBattleView>5__3 = null;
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
		protected unsafe override ETTask Run(Scene scene, Evt_EnterPrepare args)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(EnterPrepare.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Exit>d__1))]
		private unsafe static ETTask Exit()
		{
			<Exit>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(EnterPrepare.<Exit>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
