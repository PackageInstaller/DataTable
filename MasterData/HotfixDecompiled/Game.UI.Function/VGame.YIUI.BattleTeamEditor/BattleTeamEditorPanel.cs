namespace VGame.YIUI.BattleTeamEditor
{
	[PanelEvent]
	public sealed class BattleTeamEditorPanel : BattleTeamEditorPanelBase, IYIUIOpen<BattleTeamEditorPageData>, IYIUIOpen
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<Item_Tactic> <>9__160_0;

			internal void <InitStrategyDetailsTips>b__160_0(Item_Tactic item)
			{
				BattleTeamEditorPanel.ApplyMyTacticBlue((Item_Tactic)(item));
				((Item_RefCardIcon_3)(((Item_TacticBase)(item)).u_UIIcon)).EnableLabel((((byte)(0))) != 0);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass161_0
		{
			public int round;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public int waitTeamId;

			public int round;

			internal bool <TryStartBubbleDialog>b__0(CBattleBubbleDialogue bbd)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 3:
						return round == ((CBattleBubbleDialogue)(bbd)).StartConditionParam;
					case 7:
						num = ((waitTeamId != -1) ? 8 : 5);
						break;
					default:
						num = ((((CBattleBubbleDialogue)(bbd)).StartCondition == (bttleBubbleStartCondition)ExprUtility.Xor((-2097817526), (-2097817525))) ? 7 : 6);
						break;
					case 6:
						num = ((((CBattleBubbleDialogue)(bbd)).StartCondition != (bttleBubbleStartCondition)3) ? 2 : 4);
						break;
					case 8:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 5:
						return round == ((CBattleBubbleDialogue)(bbd)).StartConditionParam;
					case 1:
						return (byte)(0) != 0;
					case 4:
						num = ((waitTeamId == -1) ? 1 : 3);
						break;
					case 2:
						return (byte)(0) != 0;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public Evt_BattleBubbleFinish evt;

			internal bool <OnBattleBubbleFinish>b__0(CBattleBubbleDialogue bbd)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return evt.BubbleId == ((CBattleBubbleDialogue)(bbd)).StartConditionParam;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((((CBattleBubbleDialogue)(bbd)).StartCondition != (bttleBubbleStartCondition)2) ? 0 : 2);
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass9_0
		{
			public CBattleBubbleDialogue bbd;

			internal void <StartBubble>b__0()
			{
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((new Evt_BattleBubbleFinish
				{
					BubbleId = ((CBattleBubbleDialogue)(bbd)).ID
				}));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InitStrategyDetailsTips>d__160 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleTeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTeamEditorPanel battleTeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					Tips_StrategyDetails tips_StrategyDetails2 = default;
					object obj4 = default;
					BattleBuildConf battleBuildConf3 = default;
					object obj3 = default;
					int num5 = default;
					Action<Item_Tactic> action2 = default;
					int num3 = default;
					while (true)
					{
						Tips_StrategyDetails tips_StrategyDetails;
						object obj;
						BattleBuildConf battleBuildConf2;
						object obj2;
						int num4;
						Action<Item_Tactic> action;
						switch (num2)
						{
						case 8:
							if (((BattleTeamEditorPanel)(battleTeamEditorPanel)).MyStrategyDetailsTips == null)
							{
								break;
							}
							num2 = 6;
							continue;
						case 2:
							eTTask = ((ETTask)(((Tips_StrategyDetails)(tips_StrategyDetails2)).Init((BoardData)(obj4), (BattleBuildConf)(battleBuildConf3), (TeamSaveData)(obj3), (num5), (Action<Item_Tactic>)(action2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00c5;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c5;
						case 7:
							tips_StrategyDetails = tips_StrategyDetails2;
							obj = obj4;
							battleBuildConf2 = battleBuildConf3;
							obj2 = obj3;
							num4 = num5;
							action = (<>c.<>9__160_0 = (Item_Tactic item) =>
							{
								BattleTeamEditorPanel.ApplyMyTacticBlue((Item_Tactic)(item));
								((Item_RefCardIcon_3)(((Item_TacticBase)(item)).u_UIIcon)).EnableLabel((((byte)(0))) != 0);
							});
							goto IL_0211;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							num3 = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).MyTeamId;
							if (num3 == 0)
							{
								break;
							}
							num2 = 8;
							continue;
						default:
							if (((BattleTeamEditorPanel)(battleTeamEditorPanel)).ViewComponent != null)
							{
								num2 = 5;
								continue;
							}
							break;
						case 6:
						{
							BattleBuildConf battleBuildConf = YIUI_BattleTeamEditorComponentSystem.TeamConf((BattleWorldSnapshot)(YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot()), (num3));
							BattleTeamEditorPanel.ApplyMyStrategyDetailsBlue((Tips_StrategyDetails)(((BattleTeamEditorPanel)(battleTeamEditorPanel)).MyStrategyDetailsTips));
							tips_StrategyDetails = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).MyStrategyDetailsTips;
							obj = null;
							battleBuildConf2 = battleBuildConf;
							obj2 = null;
							num4 = num3;
							action = <>c.<>9__160_0;
							if (action == null)
							{
								action2 = action;
								num5 = num4;
								obj3 = obj2;
								battleBuildConf3 = battleBuildConf2;
								obj4 = obj;
								tips_StrategyDetails2 = tips_StrategyDetails;
								num2 = 7;
								continue;
							}
							goto IL_0211;
						}
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00c5:
							num2 = 4;
							continue;
							IL_0211:
							action2 = action;
							num5 = num4;
							obj3 = obj2;
							battleBuildConf3 = battleBuildConf2;
							obj4 = obj;
							tips_StrategyDetails2 = tips_StrategyDetails;
							num2 = 2;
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
		private struct <OnCloseTween>d__139 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleTeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTeamEditorPanel battleTeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							battleTeamEditorPanel.bFirstShow = (byte)(0) != 0;
							battleTeamEditorPanel._deferTeamRefresh = (byte)(0) != 0;
							battleTeamEditorPanel._strategyDetailsVisible = (byte)(0) != 0;
							((CommonTeamEditor)(((BattleTeamEditorPanelBase)(battleTeamEditorPanel)).u_UICommonTeamEditor)).HideStrategyDetails();
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).HideRoleBubbles();
							((GameObject)(((UnityEngine.Component)(((BattleTeamEditorPanel)(battleTeamEditorPanel)).u_ComW_NotObtainedRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).RecaptureBlur();
							eTTask = ((ETTask)(((UIAnimationAdapter)(((CommonTeamEditorBase)(((BattleTeamEditorPanelBase)(battleTeamEditorPanel)).u_UICommonTeamEditor)).u_ComUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0192;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0192;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0192:
							num2 = 2;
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
		private struct <OnOpen>d__130 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleTeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTeamEditorPanel battleTeamEditorPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 2);
					ETTask<bool> eTTask = default;
					BattleTeamEditorPanel battleTeamEditorPanel2 = default;
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent2 = default;
					BattleTeamEditorPanel battleTeamEditorPanel3 = default;
					object obj = default;
					while (true)
					{
						BattleTeamEditorPanel battleTeamEditorPanel4;
						object obj2;
						switch (num2)
						{
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007e;
						case 3:
							battleTeamEditorPanel4 = battleTeamEditorPanel2;
							obj2 = ((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent2)).ToPageData();
							goto IL_0162;
						case 0:
							battleTeamEditorPanel4 = battleTeamEditorPanel2;
							obj2 = null;
							goto IL_0162;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = ((ETTask<bool>)(((BattleTeamEditorPanel)(battleTeamEditorPanel3)).OpenWithData((BattleTeamEditorPageData)(obj)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_007e;
						default:
						{
							YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).ViewComponent;
							if (yIUI_BattleTeamEditorComponent == null)
							{
								yIUI_BattleTeamEditorComponent2 = yIUI_BattleTeamEditorComponent;
								battleTeamEditorPanel2 = battleTeamEditorPanel;
								num2 = 0;
							}
							else
							{
								yIUI_BattleTeamEditorComponent2 = yIUI_BattleTeamEditorComponent;
								battleTeamEditorPanel2 = battleTeamEditorPanel;
								num2 = 3;
							}
							continue;
						}
						case 4:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0162:
							obj = obj2;
							battleTeamEditorPanel3 = battleTeamEditorPanel4;
							num2 = 5;
							continue;
							IL_007e:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__131 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleTeamEditorPanel <>4__this;

			public BattleTeamEditorPageData pageData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTeamEditorPanel battleTeamEditorPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((BattleTeamEditorPanel)(battleTeamEditorPanel)).OpenWithData((BattleTeamEditorPageData)(pageData)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_008b;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008b;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_008b:
							num2 = 2;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpenTween>d__133 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleTeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTeamEditorPanel battleTeamEditorPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 10, 
						1 => 3, 
						2 => 15, 
						_ => 5, 
					};
					ETTask eTTask = default;
					CameraComponent cameraComponent2 = default;
					Scene scene = default;
					while (true)
					{
						switch (num2)
						{
						case 16:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((16), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 18;
								break;
							}
							goto IL_0406;
						case 19:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene3 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							TraceRt.ViewEnter((181814524));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(scene3), (default));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 4:
							eTTask = ((ETTask)(battleTeamEditorPanel._roleOpenShowTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								break;
							}
							goto IL_028e;
						case 2:
						case 13:
							num2 = 7;
							break;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((CommonTeamEditorBase)(((BattleTeamEditorPanelBase)(battleTeamEditorPanel)).u_UICommonTeamEditor)).u_ComUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_01d4;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d4;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0406;
						case 9:
							if (battleTeamEditorPanel._initialIllustrationPreloadComplete)
							{
								num2 = 17;
								break;
							}
							goto IL_02d1;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_028e;
						case 11:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							((CameraComponent)(cameraComponent2)).SwitchToHorizontalNormalCamera();
							goto case 2;
						case 6:
							((ETTask)(eTTask)).GetResult();
							goto IL_00e2;
						case 17:
							if (battleTeamEditorPanel._roleOpenShowReady)
							{
								num2 = 4;
								break;
							}
							goto IL_02d1;
						case 7:
							if ((UnityEngine.Object)(battleTeamEditorPanel.OwnerGameObject) != (UnityEngine.Object)(null))
							{
								num2 = 19;
								break;
							}
							goto end_IL_0037;
						case 1:
						{
							((ETTask)(eTTask)).GetResult();
							battleTeamEditorPanel.bFirstShow = (byte)(1) != 0;
							Scene scene2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							if (scene2 == null)
							{
								scene = scene2;
								num2 = 2;
							}
							else
							{
								scene = scene2;
								num2 = 14;
							}
							break;
						}
						case 14:
						{
							CameraComponent cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
							if (cameraComponent == null)
							{
								cameraComponent2 = cameraComponent;
								num2 = 13;
							}
							else
							{
								cameraComponent2 = cameraComponent;
								num2 = 8;
							}
							break;
						}
						case 18:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							{
								((ETTask)(eTTask)).GetResult();
								goto IL_00e2;
							}
							IL_01d4:
							num2 = 12;
							break;
							IL_0406:
							num2 = 6;
							break;
							IL_028e:
							num2 = 1;
							break;
							IL_00e2:
							num2 = 9;
							break;
							IL_02d1:
							num2 = 16;
							break;
						}
						continue;
						end_IL_0037:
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
		private struct <OpenHelpTipsAsync>d__146 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleTeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTeamEditorPanel battleTeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, RectTransform, string, string>((RectTransform)(((BattleTeamEditorPanel)(battleTeamEditorPanel)).u_ComNode_TipRectTransform), (string)(battleTeamEditorPanel.helpText), (string)(""), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_009f;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009f;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								if (battleTeamEditorPanel._closeHelpTipsWithPanel)
								{
									BattleTeamEditorPanel.CloseHelpTipsIfOpen();
								}
								break;
							}
							IL_009f:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenWithData>d__132 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleTeamEditorPanel <>4__this;

			public BattleTeamEditorPageData pageData;

			private bool <waitingChange>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTeamEditorPanel battleTeamEditorPanel = <>4__this;
				bool flag2;
				try
				{
					int num2 = 4;
					object obj = default;
					BattleTeamEditorPanel battleTeamEditorPanel2 = default;
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent2 = default;
					BattleTeamEditorPanel battleTeamEditorPanel4 = default;
					long num5 = default;
					long num3 = default;
					Scene scene = default;
					BattleWorldSnapshot battleWorldSnapshot2 = default;
					ETTask eTTask = default;
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent3 = default;
					while (true)
					{
						long num4;
						BattleTeamEditorPanel battleTeamEditorPanel5;
						object obj2;
						switch (num2)
						{
						case 6:
							num4 = 0;
							goto IL_029d;
						case 1:
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).SetPanelInputEnabled((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							battleTeamEditorPanel._closeHelpTipsWithPanel = (byte)(0) != 0;
							battleTeamEditorPanel._initialIllustrationPreloadComplete = (byte)(0) != 0;
							battleTeamEditorPanel._roleOpenShowReady = (byte)(0) != 0;
							battleTeamEditorPanel._roleOpenShowTask = ETTask.CompletedTask;
							battleTeamEditorPanel.bWaitFirstShow = (byte)(1) != 0;
							battleTeamEditorPanel.bFirstShow = (byte)(0) != 0;
							battleTeamEditorPanel5 = battleTeamEditorPanel;
							obj2 = pageData;
							if (obj2 == null)
							{
								obj = obj2;
								battleTeamEditorPanel2 = battleTeamEditorPanel5;
								num2 = 3;
								continue;
							}
							goto IL_028d;
						case 3:
						{
							BattleTeamEditorPanel battleTeamEditorPanel3 = battleTeamEditorPanel2;
							YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).ViewComponent;
							if (yIUI_BattleTeamEditorComponent == null)
							{
								yIUI_BattleTeamEditorComponent2 = yIUI_BattleTeamEditorComponent;
								battleTeamEditorPanel4 = battleTeamEditorPanel3;
								num2 = 8;
							}
							else
							{
								yIUI_BattleTeamEditorComponent2 = yIUI_BattleTeamEditorComponent;
								battleTeamEditorPanel4 = battleTeamEditorPanel3;
								num2 = 2;
							}
							continue;
						}
						case 7:
						{
							num5 = num3;
							Scene scene3 = scene;
							TraceRt.ViewEnter((ExprUtility.Add((1197501820), (-709407161))));
							bool flag = BattleAPI.TryRequestEnemyTeamChange((Scene)(scene3));
							TraceRt.ViewExit();
							<waitingChange>5__2 = flag;
							battleTeamEditorPanel._deferTeamRefresh = <waitingChange>5__2;
							goto IL_02ac;
						}
						case 8:
							battleTeamEditorPanel5 = battleTeamEditorPanel4;
							obj2 = null;
							goto IL_028d;
						case 5:
							num4 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).Sequence;
							goto IL_029d;
						default:
							if ((uint)num > (uint)2)
							{
								num2 = 9;
								continue;
							}
							goto IL_02ac;
						case 2:
							battleTeamEditorPanel5 = battleTeamEditorPanel4;
							obj2 = ((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent2)).ToPageData();
							goto IL_028d;
						case 9:
							if (num != 3)
							{
								num2 = 1;
								continue;
							}
							num2 = 3;
							break;
						case 0:
							{
								battleTeamEditorPanel2._pageData = (BattleTeamEditorPageData)obj;
								battleTeamEditorPanel._strategyDetailsVisible = (byte)(0) != 0;
								scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
								Scene scene2 = scene;
								TraceRt.ViewEnter((242711167));
								BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene2));
								TraceRt.ViewExit();
								battleWorldSnapshot2 = battleWorldSnapshot;
								num2 = ((battleWorldSnapshot2 != null) ? 5 : 6);
								continue;
							}
							IL_029d:
							num3 = num4;
							num2 = 7;
							continue;
							IL_028d:
							obj = obj2;
							battleTeamEditorPanel2 = battleTeamEditorPanel5;
							num2 = 0;
							continue;
							IL_02ac:
							try
							{
								num2 = num switch
								{
									1 => 0, 
									0 => 11, 
									2 => 13, 
									_ => 10, 
								};
								while (true)
								{
									switch (num2)
									{
									case 5:
										((ETTask)(eTTask)).GetResult();
										goto IL_0309;
									case 0:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0442;
									case 3:
										eTTask = ((ETTask)(battleTeamEditorPanel._initialIllustrationPreloadTask)).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 8;
											break;
										}
										goto IL_0442;
									case 2:
										((ETTask)(eTTask)).GetResult();
										if (<waitingChange>5__2)
										{
											num2 = 7;
											break;
										}
										goto end_IL_02b8;
									case 1:
										num = (<>1__state = 2);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 12:
										eTTask = ((ETTask)(BattleTeamEditorPanel.WaitEnemyTeamChange((Scene)(scene), (num5)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 4;
											break;
										}
										goto IL_040d;
									case 14:
										((ETTask)(eTTask)).GetResult();
										goto end_IL_02b8;
									case 13:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0436;
									case 11:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_040d;
									case 6:
										eTTask = ((ETTask)(((BattleTeamEditorPanel)(battleTeamEditorPanel)).PreloadTeamIllustrationsAsync((BattleTeamEditorPageData)(battleTeamEditorPanel._pageData)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 1;
											break;
										}
										goto IL_0436;
									case 4:
										num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									default:
										battleTeamEditorPanel._initialIllustrationPreloadTask = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).PreloadTeamIllustrationsAsync((BattleTeamEditorPageData)(battleTeamEditorPanel._pageData));
										if (<waitingChange>5__2)
										{
											num2 = 12;
											break;
										}
										goto IL_0309;
									case 7:
										yIUI_BattleTeamEditorComponent3 = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).ViewComponent;
										if (yIUI_BattleTeamEditorComponent3 != null)
										{
											num2 = 9;
											break;
										}
										goto IL_0329;
									case 9:
										((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent3)).RefreshContextData();
										((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent3)).RefreshExplosivePoint();
										battleTeamEditorPanel._pageData = ((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent3)).ToPageData();
										goto IL_0329;
									case 8:
										{
											num = (<>1__state = 1);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
											return;
										}
										IL_0329:
										num2 = 6;
										break;
										IL_0309:
										num2 = 3;
										break;
										IL_0436:
										num2 = 14;
										break;
										IL_0442:
										num2 = 2;
										break;
										IL_040d:
										num2 = 5;
										break;
									}
									continue;
									end_IL_02b8:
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
										if (num < ExprUtility.Multiply((-1691519837), (0)))
										{
											goto IL_062e;
										}
										break;
									case 0:
										battleTeamEditorPanel._deferTeamRefresh = (byte)(0) != 0;
										battleTeamEditorPanel._initialIllustrationPreloadComplete = (byte)(1) != 0;
										battleTeamEditorPanel._roleOpenShowReady = (byte)(1) != 0;
										break;
									}
									break;
									IL_062e:
									num2 = 0;
								}
							}
							num2 = 1;
							break;
						}
						break;
					}
					while (true)
					{
						switch (num2)
						{
						default:
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).CaptureRoleBubbleOrder();
							((CommonTeamEditor)(((BattleTeamEditorPanelBase)(battleTeamEditorPanel)).u_UICommonTeamEditor)).Open((BattleTeamEditorPageData)(battleTeamEditorPanel._pageData));
							battleTeamEditorPanel._roleOpenShowTask = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).PlayRoleCardOpenShowAsync();
							battleTeamEditorPanel._prologueExitReady = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							battleTeamEditorPanel._isPrologueExiting = (byte)(0) != 0;
							battleTeamEditorPanel._isPrologueBlockingClick = (byte)(0) != 0;
							eTTask = ((ETTask)(((BattleTeamEditorPanel)(battleTeamEditorPanel)).InitStrategyDetailsTips())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0739;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0739;
						case 2:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								((BattleTeamEditorPanel)(battleTeamEditorPanel)).InitExplosivePoint();
								flag2 = (byte)(1) != 0;
								break;
							}
							IL_0739:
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag2 ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayEffect>d__155 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<double> <>t__builder;

			public BattleTeamEditorPanel <>4__this;

			public string path;

			public double duration;

			private RectTransform <transform>5__2;

			private FxInfo <fxInfo>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTeamEditorPanel battleTeamEditorPanel = <>4__this;
				double expiredTime;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						default:
						{
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							<transform>5__2 = battleTeamEditorPanel.OwnerRectTransform;
							<fxInfo>5__3 = new FxInfo
							{
								path = ZString.Format((string)("Effects/{0}.prefab"), (string)(System.IO.Path.GetFileName(path))),
								key = effectKey,
								pos = ((Transform)(<transform>5__2)).position,
								rot = ((Transform)(<transform>5__2)).rotation,
								duration = duration
							};
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Evt_ShowFx evt_ShowFx = new Evt_ShowFx
							{
								FxInfo = <fxInfo>5__3,
								LoadRes = ((byte)(1) != 0)
							};
							TraceRt.ViewEnter((22477181));
							ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ShowFx));
							TraceRt.ViewExit();
							awaiter = ((ETTask)(eTTask)).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 1:
							{
								((ETTask)(awaiter)).GetResult();
								((Transform)(((GameObject)(<fxInfo>5__3.go)).transform)).SetParent((Transform)(<transform>5__2));
								YIUIFramework.GameObjectExtensions.SetLayerRecursively((GameObject)(<fxInfo>5__3.go), (LayerMask.NameToLayer((string)("UI"))));
								expiredTime = <fxInfo>5__3.expiredTime;
								break;
							}
							IL_0050:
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
					Exception exception = ex;
					<>1__state = -2;
					<transform>5__2 = null;
					<fxInfo>5__3 = null;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<transform>5__2 = null;
				<fxInfo>5__3 = null;
				<>t__builder.SetResult(expiredTime);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayPrologueBlockedClickEffect>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleTeamEditorPanel <>4__this;

			private TaskAwaiter<double> <>u__1;

			private object <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTeamEditorPanel battleTeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					TaskAwaiter<double> taskAwaiter = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 0);
							continue;
						case 4:
							num = (<>1__state = 1);
							<>u__2 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
						{
							double result = taskAwaiter.GetResult();
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((0x793EE864 ^ 2034146799), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((int)result * (1000)), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0212;
						}
						case 0:
							eTTask = (ETTask)<>u__2;
							<>u__2 = null;
							num = (<>1__state = -1);
							goto IL_0212;
						case 2:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_01a9;
						case 5:
							battleTeamEditorPanel._isPrologueBlockingClick = (byte)(1) != 0;
							taskAwaiter = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).PlayEffect((string)(((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0SpecialEndEffect4), (1124146265)).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01a9;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								battleTeamEditorPanel._isPrologueBlockingClick = (byte)(0) != 0;
								break;
							}
							IL_01a9:
							num2 = 7;
							continue;
							IL_0212:
							num2 = 6;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayPrologueExit>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene battleScene;

			public BattleTeamEditorPanel <>4__this;

			public int battleId;

			private Scene <clientScene>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTeamEditorPanel battleTeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 0);
					ETTask eTTask = default;
					UIPostProcessComponent uIPostProcessComponent = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
							((ETTask)(eTTask)).GetResult();
							if (((Scene)(<clientScene>5__2)).CurrentScene() == battleScene)
							{
								num2 = 9;
								continue;
							}
							break;
						default:
						{
							<clientScene>5__2 = YIUIComponent.ClientScene;
							UIPostProcessComponent uIPostProcessComponent2 = UIPostProcessComponentSystem.Get((Scene)(battleScene));
							if (uIPostProcessComponent2 == null)
							{
								uIPostProcessComponent = uIPostProcessComponent2;
								num2 = 10;
							}
							else
							{
								uIPostProcessComponent = uIPostProcessComponent2;
								num2 = 5;
							}
							continue;
						}
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							num2 = 3;
							continue;
						case 7:
							if (((BattleWorldSnapshot)(battleWorldSnapshot)).BattleId != battleId)
							{
								break;
							}
							num2 = 6;
							continue;
						case 6:
							if (!BattleAPI.IsNewbieOutRound((BattleWorldSnapshot)(battleWorldSnapshot)))
							{
								break;
							}
							num2 = 1;
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0387;
						case 9:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene4 = <clientScene>5__2;
							Evt_SpecialAudio evt_SpecialAudio = new Evt_SpecialAudio
							{
								stageType = (CommonState)(0x663CB294 ^ 1715253903),
								signalState = (SignalStateType)(0)
							};
							TraceRt.ViewEnter((62127422));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene4), (evt_SpecialAudio));
							TraceRt.ViewExit();
							if (((Scene)(<clientScene>5__2)).CurrentScene() == battleScene)
							{
								num2 = 2;
								continue;
							}
							break;
						}
						case 2:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene2 = battleScene;
							Evt_ShowPostProcess evt_ShowPostProcess = new Evt_ShowPostProcess
							{
								Duration = (FP)(148753800),
								PathType = (VolumeAssetPathType)5
							};
							TraceRt.ViewEnter((347117648));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(scene2), (evt_ShowPostProcess));
							TraceRt.ViewExit();
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30092), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							Scene scene3 = battleScene;
							TraceRt.ViewEnter((61015260));
							BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene3));
							TraceRt.ViewExit();
							battleWorldSnapshot = battleWorldSnapshot2;
							if (((Scene)(<clientScene>5__2)).CurrentScene() == battleScene && battleWorldSnapshot != null)
							{
								num2 = 7;
								continue;
							}
							break;
						}
						case 5:
							((UIPostProcessComponent)(uIPostProcessComponent)).DelVolumeByKey((string)(effectKey));
							goto case 10;
						case 3:
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).StopEffect();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0387;
						case 1:
							{
								Scene scene = battleScene;
								TraceRt.ViewEnter((482904627));
								BattleAPI.ForceExitBattle((Scene)(scene));
								TraceRt.ViewExit();
								break;
							}
							IL_0387:
							num2 = 11;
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
					<clientScene>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<clientScene>5__2 = null;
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
		private struct <PlayPrologueExitRoundEffect>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleTeamEditorPanel <>4__this;

			public CBattleBubbleDialogue bbd;

			private TaskAwaiter<double> <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTeamEditorPanel battleTeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 5);
					TaskAwaiter<double> taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							if (((CBattleBubbleDialogue)(bbd)).BattleID == ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0DungeonID)
							{
								num2 = 2;
								continue;
							}
							break;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 5:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_01a8;
						case 2:
							if (BattleTeamEditorPanel.IsPrologueExitRound((CBattleBubbleDialogue)(bbd)))
							{
								num2 = 3;
								continue;
							}
							break;
						case 0:
							taskAwaiter.GetResult();
							if (battleTeamEditorPanel.bFirstShow)
							{
								num2 = 1;
								continue;
							}
							break;
						case 3:
							taskAwaiter = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).PlayEffect((string)(((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0SpecialEndEffect1), (1124146265)).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_01a8;
						default:
							if (!battleTeamEditorPanel.bFirstShow)
							{
								break;
							}
							num2 = 6;
							continue;
						case 1:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
								Evt_ShowPostProcess evt_ShowPostProcess = new Evt_ShowPostProcess
								{
									Duration = (FP)(148753800),
									PathType = (VolumeAssetPathType)3
								};
								TraceRt.ViewEnter((450940741));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowPostProcess));
								TraceRt.ViewExit();
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Add((1383466205), (-1383436115))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
								break;
							}
							IL_01a8:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayPrologueExtraEnterEffect>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleTeamEditorPanel <>4__this;

			private Scene <scene>5__2;

			private TaskAwaiter<double> <>u__1;

			private object <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTeamEditorPanel battleTeamEditorPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 4, 
						0 => 16, 
						1 => 0, 
						_ => 12, 
					};
					TaskAwaiter<double> taskAwaiter = default;
					ETTask eTTask2 = default;
					UIPostProcessComponent uIPostProcessComponent2 = default;
					Scene scene3 = default;
					while (true)
					{
						switch (num2)
						{
						case 16:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_0253;
						case 0:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_0348;
						case 13:
							((ETTask)(eTTask2)).GetResult();
							num2 = (battleTeamEditorPanel.bFirstShow ? 5 : 10);
							continue;
						case 18:
							break;
						case 8:
							num = (<>1__state = 2);
							<>u__2 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 4:
							eTTask2 = (ETTask)<>u__2;
							<>u__2 = null;
							num = (<>1__state = -1);
							goto IL_027c;
						case 3:
							taskAwaiter = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).PlayEffect((string)(((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0SpecialEndEffect2), (1124146265)).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_0253;
						default:
							if (battleTeamEditorPanel._prologueExtraEffectShown)
							{
								break;
							}
							num2 = 9;
							continue;
						case 17:
							((UIPostProcessComponent)(uIPostProcessComponent2)).DelVolumeByKey((string)(effectKey));
							break;
						case 15:
							num = (<>1__state = 0);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 11:
							break;
						case 7:
							taskAwaiter.GetResult();
							if (!battleTeamEditorPanel.bFirstShow)
							{
								break;
							}
							num2 = 1;
							continue;
						case 14:
						{
							UIPostProcessComponent uIPostProcessComponent = ((Entity)(scene3)).GetComponent<UIPostProcessComponent>();
							if (uIPostProcessComponent == null)
							{
								uIPostProcessComponent2 = uIPostProcessComponent;
								num2 = 11;
							}
							else
							{
								uIPostProcessComponent2 = uIPostProcessComponent;
								num2 = 17;
							}
							continue;
						}
						case 2:
							taskAwaiter.GetResult();
							taskAwaiter = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).PlayEffect((string)(((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0SpecialEndEffect4), (1124146265)).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0348;
						case 9:
							if (battleTeamEditorPanel.bFirstShow)
							{
								num2 = 3;
								continue;
							}
							break;
						case 10:
						{
							battleTeamEditorPanel._prologueExtraEffectShown = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							Scene scene2 = <scene>5__2;
							if (scene2 == null)
							{
								scene3 = scene2;
								num2 = 18;
							}
							else
							{
								scene3 = scene2;
								num2 = 14;
							}
							continue;
						}
						case 6:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 1:
						{
							battleTeamEditorPanel._prologueExtraEffectShown = (byte)(1) != 0;
							<scene>5__2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = <scene>5__2;
							Evt_ShowPostProcess evt_ShowPostProcess = new Evt_ShowPostProcess
							{
								Duration = (FP)(0),
								PathType = (VolumeAssetPathType)(4),
								Params = 
								{
									Key = effectKey
								}
							};
							TraceRt.ViewEnter((168955203));
							ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ShowPostProcess));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(eTTask)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_027c;
						}
						case 5:
							{
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Add((1383466205), (-1383436115))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
								break;
							}
							IL_0348:
							num2 = 7;
							continue;
							IL_027c:
							num2 = 13;
							continue;
							IL_0253:
							num2 = 2;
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
					<scene>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<scene>5__2 = null;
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
		private struct <PreloadTeamIllustrationsAsync>d__136 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleTeamEditorPageData pageData;

			private VGame.Core.Pool.PooledObject<List<int>> <__ids>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					List<int> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__ids>5__2 = VGame.Core.Pool.ListPool<int>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 13 : 3);
						ETTask eTTask = default;
						object obj3 = default;
						BattleTeamEditorPageData battleTeamEditorPageData3 = default;
						BattleTeamEditorTeamData battleTeamEditorTeamData = default;
						BattleTeamEditorTeamData battleTeamEditorTeamData2 = default;
						BattleTeamEditorPageData battleTeamEditorPageData = default;
						object obj4 = default;
						while (true)
						{
							object obj;
							object obj2;
							switch (num2)
							{
							case 7:
								obj = null;
								goto IL_028c;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00e1;
							case 8:
								obj2 = null;
								goto IL_0246;
							case 2:
								BattleTeamEditorPanel.AddIllustrationIds((List<BattleTeamEditorRoleData>)(obj3), (List<int>)(list));
								eTTask = ((ETTask)(RawImageSetter.PreloadCharacterIllustrationsByID((List<int>)(list), (ECharacterIllustrationType)(ExprUtility.Xor((-2097817526), (-2097817525)))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 12;
									continue;
								}
								goto IL_00e1;
							case 1:
								obj2 = null;
								goto IL_0246;
							case 10:
							{
								BattleTeamEditorTeamData enemyTeam = battleTeamEditorPageData3.EnemyTeam;
								if (enemyTeam == null)
								{
									battleTeamEditorTeamData = enemyTeam;
									num2 = 7;
								}
								else
								{
									battleTeamEditorTeamData = enemyTeam;
									num2 = 6;
								}
								continue;
							}
							case 5:
								obj2 = battleTeamEditorTeamData2.Roles;
								goto IL_0246;
							default:
							{
								BattleTeamEditorPageData battleTeamEditorPageData4 = pageData;
								if (battleTeamEditorPageData4 == null)
								{
									battleTeamEditorPageData = battleTeamEditorPageData4;
									num2 = 1;
								}
								else
								{
									battleTeamEditorPageData = battleTeamEditorPageData4;
									num2 = 11;
								}
								continue;
							}
							case 9:
							{
								BattleTeamEditorPanel.AddIllustrationIds((List<BattleTeamEditorRoleData>)(obj4), (List<int>)(list));
								BattleTeamEditorPageData battleTeamEditorPageData2 = pageData;
								if (battleTeamEditorPageData2 == null)
								{
									battleTeamEditorPageData3 = battleTeamEditorPageData2;
									num2 = 4;
								}
								else
								{
									battleTeamEditorPageData3 = battleTeamEditorPageData2;
									num2 = 10;
								}
								continue;
							}
							case 4:
								obj = null;
								goto IL_028c;
							case 12:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 11:
							{
								BattleTeamEditorTeamData myTeam = battleTeamEditorPageData.MyTeam;
								if (myTeam == null)
								{
									battleTeamEditorTeamData2 = myTeam;
									num2 = 8;
								}
								else
								{
									battleTeamEditorTeamData2 = myTeam;
									num2 = 5;
								}
								continue;
							}
							case 6:
								obj = battleTeamEditorTeamData.Roles;
								goto IL_028c;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_028c:
								obj3 = obj;
								num2 = 2;
								continue;
								IL_0246:
								obj4 = obj2;
								num2 = 9;
								continue;
								IL_00e1:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_02db;
								}
								break;
							case 0:
								((IDisposable)<__ids>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_02db:
							num2 = 0;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__ids>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__ids>5__2 = default;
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
		private struct <ShowStrategyDetailsTips>d__161 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleTeamEditorPanel <>4__this;

			public bool isMine;

			private Tips_StrategyDetails <tips>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTeamEditorPanel battleTeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					BattleBuildConf battleBuildConf = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					ETTask eTTask = default;
					<>c__DisplayClass161_0 obj2 = default;
					int idx3 = default;
					int idx4 = default;
					int idx5 = default;
					BattleBuildConf battleBuildConf2 = default;
					bool flag = default;
					TacticInfo recommendedTactic = default;
					int idx0 = default;
					int idx1 = default;
					int idx2 = default;
					while (true)
					{
						switch (num2)
						{
						case 17:
							battleBuildConf = YIUI_BattleTeamEditorComponentSystem.TeamConf((BattleWorldSnapshot)(battleWorldSnapshot), (((BattleTeamEditorPanel)(battleTeamEditorPanel)).MyTeamId));
							if (battleBuildConf != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0457;
						case 1:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							if (((BattleTeamEditorPanel)(battleTeamEditorPanel)).EnemyTeamId != 0)
							{
								num2 = 16;
								continue;
							}
							goto IL_0206;
						case 14:
						{
							<>c__DisplayClass161_0 obj3 = obj2;
							int num5 = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).EnemyTeamId;
							YIUI_BattleTeamEditorComponentSystem.ReadTacticSlotIdx((BattleWorldSnapshot)(battleWorldSnapshot), (num5), out idx3, out idx4, out idx5);
							eTTask = ((ETTask)(((Tips_StrategyDetails)(<tips>5__2)).Init((BoardData)(null), (BattleBuildConf)(battleBuildConf2), (TeamSaveData)(null), (num5), (Action<Item_Tactic>)((Action<Item_Tactic>)((Item_Tactic item) =>
							{
								int num6 = 4;
								int num10 = default;
								Item_Tactic item_Tactic3 = default;
								bool flag3 = default;
								Item_Tactic item_Tactic4 = default;
								int num9 = default;
								bool flag2 = default;
								int num8 = default;
								Item_Tactic item_Tactic = default;
								int num7 = default;
								while (true)
								{
									int num12;
									Item_Tactic item_Tactic5;
									int num11;
									switch (num6)
									{
									default:
										((Item_RefCardIcon_3)(((Item_TacticBase)(item)).u_UIIcon)).EnableLabel((((byte)(0))) != 0);
										num10 = YIUI_BattleTeamEditorComponentSystem.TacticSlotOrder((item.tacticData.idx), (idx3), (idx4), (idx5));
										num6 = ((num10 < 0) ? 9 : 0);
										break;
									case 8:
									{
										Item_Tactic item_Tactic2 = item_Tactic3;
										if (!flag3)
										{
											item_Tactic4 = item_Tactic2;
											num6 = 5;
										}
										else
										{
											item_Tactic4 = item_Tactic2;
											num6 = 3;
										}
										break;
									}
									case 1:
										flag3 = YIUI_BattleTeamEditorComponentSystem.IsEnemyStrategySlotIntelUnlocked((num9));
										if (!flag2)
										{
											item_Tactic3 = item;
											num6 = 8;
										}
										else
										{
											item_Tactic3 = item;
											num6 = 6;
										}
										break;
									case 9:
										num12 = 0;
										goto IL_0145;
									case 6:
										item_Tactic5 = item_Tactic3;
										num11 = 2;
										goto IL_0193;
									case 3:
										item_Tactic5 = item_Tactic4;
										num11 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_0193;
									case 0:
										num12 = ((num10 < obj3.round) ? 1 : 0);
										goto IL_0145;
									case 5:
										item_Tactic5 = item_Tactic4;
										num11 = 1;
										goto IL_0193;
									case 2:
										flag2 = (byte)num8 != 0;
										num9 = ((num10 < 0) ? 3 : num10);
										num6 = 1;
										break;
									case 7:
										{
											((Item_Tactic)(item_Tactic)).SetItemState((num7));
											((Item_Tactic)(item)).EnableRightDragTag((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
											((GameObject)(item.OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
											return;
										}
										IL_0193:
										num7 = num11;
										item_Tactic = item_Tactic5;
										num6 = 7;
										break;
										IL_0145:
										num8 = num12;
										num6 = 2;
										break;
									}
								}
							}))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_031f;
						}
						case 5:
							if (isMine)
							{
								num2 = 15;
								continue;
							}
							goto IL_0457;
						case 9:
							obj2.round = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).curRound;
							battleWorldSnapshot = YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot();
							flag = (byte)(0) != 0;
							if (!isMine)
							{
								num2 = 11;
								continue;
							}
							goto IL_0206;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0337;
						case 13:
							((ETTask)(eTTask)).GetResult();
							((Tips_StrategyDetails)(<tips>5__2)).EnableDragTips((((byte)(1))) != 0);
							((Tips_StrategyDetails)(<tips>5__2)).EnableSplitLine((((byte)(1))) != 0);
							flag = (byte)(1) != 0;
							goto IL_0457;
						case 12:
							if (<tips>5__2 == null)
							{
								break;
							}
							num2 = 9;
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_031f;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							((ETTask)(eTTask)).GetResult();
							<tips>5__2.OnTacticOrderChanged = null;
							((Tips_StrategyDetails)(<tips>5__2)).EnableDragTips((((byte)(0))) != 0);
							((Tips_StrategyDetails)(<tips>5__2)).EnableSplitLine((((byte)(0))) != 0);
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							goto IL_0457;
						case 15:
							if (((BattleTeamEditorPanel)(battleTeamEditorPanel)).MyTeamId != 0)
							{
								num2 = 17;
								continue;
							}
							goto IL_0457;
						default:
							num2 = ((num != (1)) ? 8 : 3);
							continue;
						case 8:
						{
							obj2 = new <>c__DisplayClass161_0();
							YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).ViewComponent;
							<tips>5__2 = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).GetStrategyDetailsTips(((isMine ? ((byte)1) : ((byte)0))) != 0);
							if (yIUI_BattleTeamEditorComponent == null)
							{
								break;
							}
							num2 = 12;
							continue;
						}
						case 16:
							battleBuildConf2 = YIUI_BattleTeamEditorComponentSystem.TeamConf((BattleWorldSnapshot)(battleWorldSnapshot), (((BattleTeamEditorPanel)(battleTeamEditorPanel)).EnemyTeamId));
							if (battleBuildConf2 != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_0457;
						case 4:
						{
							<>c__DisplayClass161_0 obj = obj2;
							int num3 = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).MyTeamId;
							int num4 = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).EnemyTeamId;
							bool hasRecommendedTactic = YIUI_BattleTeamEditorComponentSystem.TryGetRecommendedTactic((BattleWorldSnapshot)(battleWorldSnapshot), (num3), (obj.round), (num4), out recommendedTactic);
							YIUI_BattleTeamEditorComponentSystem.ReadTacticSlotIdx((BattleWorldSnapshot)(battleWorldSnapshot), (num3), out idx0, out idx1, out idx2);
							BattleTeamEditorPanel.ApplyMyStrategyDetailsBlue((Tips_StrategyDetails)(<tips>5__2));
							eTTask = ((ETTask)(((Tips_StrategyDetails)(<tips>5__2)).Init((BoardData)(null), (BattleBuildConf)(battleBuildConf), (TeamSaveData)(null), (num3), (Action<Item_Tactic>)((Action<Item_Tactic>)((Item_Tactic item) =>
							{
								int num6 = 2;
								Item_Tactic item_Tactic2 = default;
								int num10 = default;
								bool flag3 = default;
								int num13 = default;
								Item_Tactic item_Tactic3 = default;
								int num12 = default;
								int num7 = default;
								while (true)
								{
									Item_Tactic item_Tactic;
									int num8;
									int num9;
									int num11;
									switch (num6)
									{
									case 5:
										item_Tactic = item_Tactic2;
										num8 = 2;
										goto IL_0166;
									case 7:
										num9 = 0;
										goto IL_013f;
									default:
										BattleTeamEditorPanel.ApplyMyTacticBlue((Item_Tactic)(item));
										num10 = YIUI_BattleTeamEditorComponentSystem.TacticSlotOrder((item.tacticData.idx), (idx0), (idx1), (idx2));
										num6 = ((num10 < 0) ? 7 : 0);
										break;
									case 9:
										num11 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_0175;
									case 1:
										flag3 = (byte)num13 != 0;
										if (!flag3)
										{
											item_Tactic2 = item;
											num6 = 3;
										}
										else
										{
											item_Tactic2 = item;
											num6 = 5;
										}
										break;
									case 6:
										((Item_Tactic)(item_Tactic3)).SetItemState((num12));
										num6 = ((!hasRecommendedTactic) ? 9 : 8);
										break;
									case 8:
										num11 = ((item.tacticData.idx == recommendedTactic.idx) ? 1 : 0);
										goto IL_0175;
									case 0:
										num9 = ((num10 < obj.round) ? 1 : 0);
										goto IL_013f;
									case 3:
										item_Tactic = item_Tactic2;
										num8 = 0;
										goto IL_0166;
									case 4:
										{
											bool flag2 = (byte)num7 != 0;
											((Item_RefCardIcon_3)(((Item_TacticBase)(item)).u_UIIcon)).EnableLabel((((byte)ExprUtility.And((((flag3 ? 1 : 0) == 0) ? 1 : 0), (flag2 ? 1 : 0)))) != 0);
											((Item_Tactic)(item)).EnableRightDragTag((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
											((GameObject)(item.OwnerGameObject)).SetActive((((byte)(1))) != 0);
											return;
										}
										IL_0166:
										num12 = num8;
										item_Tactic3 = item_Tactic;
										num6 = 6;
										break;
										IL_013f:
										num13 = num9;
										num6 = 1;
										break;
										IL_0175:
										num7 = num11;
										num6 = 4;
										break;
									}
								}
							}))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0337;
						}
						case 7:
							{
								((Tips_StrategyDetails)(<tips>5__2)).FreshDate();
								((BattleTeamEditorPanel)(battleTeamEditorPanel)).SetStrategyDetailsTipsDragInteractable((Tips_StrategyDetails)(<tips>5__2), ((isMine ? ((byte)1) : ((byte)0))) != 0);
								battleTeamEditorPanel._strategyDetailsVisible = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								battleTeamEditorPanel._strategyDetailsIsMine = isMine;
								((CommonTeamEditor)(((BattleTeamEditorPanelBase)(battleTeamEditorPanel)).u_UICommonTeamEditor)).ShowStrategyDetails(((isMine ? ((byte)1) : ((byte)0))) != 0);
								break;
							}
							IL_031f:
							num2 = 10;
							continue;
							IL_0457:
							if (!flag)
							{
								break;
							}
							num2 = 7;
							continue;
							IL_0337:
							num2 = 13;
							continue;
							IL_0206:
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
					<tips>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<tips>5__2 = null;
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
		private struct <StartBubble>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CBattleBubbleDialogue bbd;

			public BattleTeamEditorPanel <>4__this;

			private <>c__DisplayClass9_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTeamEditorPanel battleTeamEditorPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 20, 
						2 => 12, 
						1 => 6, 
						_ => 0, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 17:
							((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((((BattleTeamEditorPanel)(battleTeamEditorPanel)).gameSndInstance), (((byte)(1))) != 0);
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).gameSndInstance = ((ulong)ExprUtility.Multiply((-1691519837), (0)));
							goto IL_03e9;
						case 4:
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((new Evt_BattleBubbleFinish
							{
								BubbleId = ((CBattleBubbleDialogue)(<>8__1.bbd)).ID
							}));
							goto end_IL_0037;
						case 10:
							((ETTask)(eTTask)).GetResult();
							goto IL_061b;
						case 7:
							((ETTask)(eTTask)).GetResult();
							if (((BattleTeamEditorPanel)(battleTeamEditorPanel)).gameSndInstance != 0L)
							{
								num2 = 17;
								continue;
							}
							goto IL_03e9;
						case 9:
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).gameSndInstance = (((VGameAudioManager)(VGameAudioManager.Instance)).PlayVoice((string)(((CBattleBubbleDialogue)(<>8__1.bbd)).WwiseID), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null)));
							goto IL_0627;
						case 15:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ExprUtility.Multiply((((CBattleBubbleDialogue)(<>8__1.bbd)).DelayTime), (ExprUtility.Multiply((654786763), (-1431824712))))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0295;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0295;
						case 8:
							if (!string.IsNullOrWhiteSpace(((CBattleBubbleDialogue)(<>8__1.bbd)).WwiseID))
							{
								num2 = 9;
								continue;
							}
							goto IL_0627;
						case 14:
							eTTask = ((ETTask)(((BattleTeamEditorPanel)(battleTeamEditorPanel)).StartRoleBubble((CBattleBubbleDialogue)(<>8__1.bbd)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_00ea;
						case 1:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((Mathf.CeilToInt((ExprUtility.Multiply((((CBattleBubbleDialogue)(<>8__1.bbd)).Time), (1000))))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0146;
						case 19:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 20:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ea;
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							if (((BattleTeamEditorPanel)(battleTeamEditorPanel)).gameSndInstance != 0L)
							{
								num2 = 21;
								continue;
							}
							goto IL_03dd;
						case 21:
							((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((((BattleTeamEditorPanel)(battleTeamEditorPanel)).gameSndInstance), (((byte)(1))) != 0);
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).gameSndInstance = ((ulong)ExprUtility.Multiply((-1691519837), (0)));
							goto IL_03dd;
						case 2:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 16:
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).bInStroy = (((byte)ExprUtility.Or((((BattleTeamEditorPanel)(battleTeamEditorPanel)).bInStroy ? 1 : 0), (((CBattleBubbleDialogue)(<>8__1.bbd)).NotInterrupted ? 1 : 0)))) != 0;
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).ShowPrologueExitButton();
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).DispatchBubbleFinish((((CBattleBubbleDialogue)(<>8__1.bbd)).ID));
							goto end_IL_0037;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0146;
						case 18:
						{
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).bInStroy = (((((BattleTeamEditorPanel)(battleTeamEditorPanel)).bInStroy | ((CBattleBubbleDialogue)(<>8__1.bbd)).NotInterrupted) ? ((byte)1) : ((byte)0))) != 0;
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = ((Entity)(YIUIComponent.ClientScene)).ClientScene();
							Evt_FacePopup_Check evt_FacePopup_Check = new Evt_FacePopup_Check
							{
								featureId = (EGuideType)((CBattleBubbleDialogue)(<>8__1.bbd)).TargetValue,
								closeCallback = () =>
								{
									((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((new Evt_BattleBubbleFinish
									{
										BubbleId = ((CBattleBubbleDialogue)(<>8__1.bbd)).ID
									}));
								},
								forceTrigger = ((byte)(1) != 0)
							};
							TraceRt.ViewEnter((91088005));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_FacePopup_Check));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 13:
							{
								((BattleTeamEditorPanel)(battleTeamEditorPanel)).bInStroy = (((byte)ExprUtility.Or((((BattleTeamEditorPanel)(battleTeamEditorPanel)).bInStroy ? 1 : 0), (((CBattleBubbleDialogue)(<>8__1.bbd)).NotInterrupted ? 1 : 0)))) != 0;
								if (((CBattleBubbleDialogue)(<>8__1.bbd)).DelayTime > 0)
								{
									num2 = 15;
									continue;
								}
								goto IL_061b;
							}
							IL_03e9:
							num2 = 4;
							continue;
							IL_03dd:
							num2 = 8;
							continue;
							IL_0146:
							num2 = 7;
							continue;
							IL_061b:
							num2 = 3;
							continue;
							IL_00ea:
							num2 = 19;
							continue;
							IL_0295:
							num2 = 10;
							continue;
							IL_0627:
							num2 = 1;
							continue;
						}
						<>8__1 = new <>c__DisplayClass9_0();
						<>8__1.bbd = bbd;
						battleTarget battleTarget2 = ((CBattleBubbleDialogue)(<>8__1.bbd)).Target;
						switch (battleTarget2 - (1))
						{
						case battleTarget.Extra:
							num2 = 16;
							break;
						case battleTarget.ExitBtn:
							num2 = 18;
							break;
						case (battleTarget)0:
						case battleTarget.FixedVtype:
						case battleTarget.FixedIpid:
						case battleTarget.FixedIndex:
							num2 = 14;
							break;
						default:
							num2 = 13;
							break;
						}
						continue;
						end_IL_0037:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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
		private struct <StartRoleBubble>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleTeamEditorPanel <>4__this;

			public CBattleBubbleDialogue bbd;

			private int <roleIndex>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTeamEditorPanel battleTeamEditorPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						4 => 4, 
						0 => 20, 
						3 => 11, 
						1 => 7, 
						2 => 31, 
						_ => 30, 
					};
					Item_Role_Small item_Role_Small = default;
					ETTask eTTask = default;
					int num3 = default;
					Item_Role_Small item_Role_Small3 = default;
					string text = default;
					Item_Role_Big item_Role_Big = default;
					object obj = default;
					while (true)
					{
						string text2;
						switch (num2)
						{
						case 41:
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).DispatchBubbleFinish((((CBattleBubbleDialogue)(bbd)).ID));
							break;
						case 37:
						{
							Item_Role_Small item_Role_Small2 = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).u_UILeft_Node_3;
							if (item_Role_Small2 == null)
							{
								item_Role_Small = item_Role_Small2;
								num2 = 14;
							}
							else
							{
								item_Role_Small = item_Role_Small2;
								num2 = 34;
							}
							continue;
						}
						case 6:
							((ETTask)(eTTask)).GetResult();
							goto case 14;
						case 38:
							if (num3 == 1000000)
							{
								num2 = 13;
								continue;
							}
							goto case 14;
						case 43:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 23:
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).gameSndInstance = (((VGameAudioManager)(VGameAudioManager.Instance)).PlayVoice((string)(((CBattleBubbleDialogue)(bbd)).WwiseID), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null)));
							goto IL_05de;
						case 42:
							((ETTask)(((Item_Role_Small)(item_Role_Small3)).ShowBubble((string)(text)))).Coroutine();
							goto case 14;
						case 35:
							if (((BattleTeamEditorPanel)(battleTeamEditorPanel)).gameSndInstance != 0L)
							{
								num2 = 21;
								continue;
							}
							goto IL_076c;
						case 0:
							if (!string.IsNullOrWhiteSpace(((CBattleBubbleDialogue)(bbd)).WwiseID))
							{
								num2 = 23;
								continue;
							}
							goto IL_05de;
						case 14:
						case 36:
						case 45:
							num2 = 26;
							continue;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_07d4;
						case 17:
							((ETTask)(((Item_Role_Small_1)(((BattleTeamEditorPanel)(battleTeamEditorPanel)).u_UI_HackNode)).ShowBubble((string)(text)))).Coroutine();
							goto case 14;
						case 22:
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).bInStroy = (((byte)ExprUtility.Or((((BattleTeamEditorPanel)(battleTeamEditorPanel)).bInStroy ? 1 : 0), (((CBattleBubbleDialogue)(bbd)).NotInterrupted ? 1 : 0)))) != 0;
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).HideRoleBubbles();
							num2 = ((<roleIndex>5__2 != 1000000) ? 39 : 10);
							continue;
						case 2:
						{
							Item_Role_Small item_Role_Small4 = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).u_UILeft_Node_2;
							if (item_Role_Small4 == null)
							{
								item_Role_Small3 = item_Role_Small4;
								num2 = 45;
							}
							else
							{
								item_Role_Small3 = item_Role_Small4;
								num2 = 42;
							}
							continue;
						}
						case 25:
						{
							Item_Role_Big item_Role_Big2 = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).u_UILeft_Node_1;
							if (item_Role_Big2 == null)
							{
								item_Role_Big = item_Role_Big2;
								num2 = 36;
							}
							else
							{
								item_Role_Big = item_Role_Big2;
								num2 = 1;
							}
							continue;
						}
						case 15:
							((ETTask)(eTTask)).GetResult();
							goto IL_0791;
						case 9:
							num2 = ((((CBattleBubbleDialogue)(bbd)).Text == 0) ? 3 : 17);
							continue;
						case 18:
							((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((((BattleTeamEditorPanel)(battleTeamEditorPanel)).gameSndInstance), (((byte)(1))) != 0);
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).gameSndInstance = ((ulong)(0));
							goto IL_00fb;
						case 3:
							eTTask = ((ETTask)(((Item_Role_Small_1)(((BattleTeamEditorPanel)(battleTeamEditorPanel)).u_UI_HackNode)).ShowRole())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 32;
								continue;
							}
							goto IL_085f;
						case 21:
							((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((((BattleTeamEditorPanel)(battleTeamEditorPanel)).gameSndInstance), (((byte)(1))) != 0);
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).gameSndInstance = ((ulong)(0));
							goto IL_076c;
						case 8:
							text2 = Lang.GetText((((CBattleBubbleDialogue)(bbd)).Text), (((byte)(0))) != 0);
							goto IL_09d3;
						case 12:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((Mathf.CeilToInt((ExprUtility.Multiply((((CBattleBubbleDialogue)(bbd)).Time), (ExprUtility.Multiply((654786763), (-1431824712))))))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_09c7;
						case 31:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_085f;
						case 26:
							if (((CBattleBubbleDialogue)(bbd)).DelayTime > 0)
							{
								num2 = 19;
								continue;
							}
							goto IL_092c;
						default:
							<roleIndex>5__2 = ((BattleTeamEditorPanel)(battleTeamEditorPanel)).GetRoleBubbleIndex((CBattleBubbleDialogue)(bbd));
							num2 = ((<roleIndex>5__2 < 0) ? 41 : 22);
							continue;
						case 20:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_082c;
						case 19:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ExprUtility.Multiply((((CBattleBubbleDialogue)(bbd)).DelayTime), (1000))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 43;
								continue;
							}
							goto IL_07d4;
						case 39:
							eTTask = ((ETTask)(((BattleTeamEditorPanel)(battleTeamEditorPanel)).PlayPrologueExitRoundEffect((CBattleBubbleDialogue)(bbd)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 44;
								continue;
							}
							goto IL_08fc;
						case 44:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_09c7;
						case 10:
							eTTask = ((ETTask)(((BattleTeamEditorPanel)(battleTeamEditorPanel)).PlayPrologueExtraEnterEffect())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 24;
								continue;
							}
							goto IL_082c;
						case 16:
							((ETTask)(eTTask)).GetResult();
							goto IL_0791;
						case 24:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 34:
							((ETTask)(((Item_Role_Small)(item_Role_Small)).ShowBubble((string)(text)))).Coroutine();
							goto case 14;
						case 5:
							num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((ETTask)(((Item_Role_Big)(item_Role_Big)).ShowBubble((string)(text)))).Coroutine();
							goto case 14;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_08fc;
						case 27:
							if (((CBattleBubbleDialogue)(bbd)).Text == 0)
							{
								text2 = string.Empty;
								goto IL_09d3;
							}
							num2 = 8;
							continue;
						case 40:
							((ETTask)(eTTask)).GetResult();
							goto IL_092c;
						case 28:
							text = (string)obj;
							num3 = <roleIndex>5__2;
							num2 = num3 switch
							{
								1 => 2, 
								2 => 37, 
								0 => 25, 
								_ => 38, 
							};
							continue;
						case 32:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							if (((BattleTeamEditorPanel)(battleTeamEditorPanel)).u_UI_HackNode != null)
							{
								num2 = 9;
								continue;
							}
							goto case 14;
						case 29:
							((ETTask)(eTTask)).GetResult();
							((BattleTeamEditorPanel)(battleTeamEditorPanel)).HideRoleBubbles();
							if (((BattleTeamEditorPanel)(battleTeamEditorPanel)).gameSndInstance != 0L)
							{
								num2 = 18;
								continue;
							}
							goto IL_00fb;
						case 33:
							{
								((BattleTeamEditorPanel)(battleTeamEditorPanel)).DispatchBubbleFinish((((CBattleBubbleDialogue)(bbd)).ID));
								break;
							}
							IL_08fc:
							num2 = 15;
							continue;
							IL_082c:
							num2 = 16;
							continue;
							IL_07d4:
							num2 = 40;
							continue;
							IL_092c:
							num2 = 35;
							continue;
							IL_09c7:
							num2 = 29;
							continue;
							IL_09d3:
							obj = text2;
							num2 = 28;
							continue;
							IL_085f:
							num2 = 6;
							continue;
							IL_00fb:
							num2 = 33;
							continue;
							IL_076c:
							num2 = 0;
							continue;
							IL_0791:
							num2 = 27;
							continue;
							IL_05de:
							num2 = 12;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitEnemyTeamChange>d__138 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene battleScene;

			public long sequence;

			private int <guard>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 6 : 3);
					ETTask eTTask = default;
					BattleWorldSnapshot battleWorldSnapshot2 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
						{
							int num3 = <guard>5__2;
							<guard>5__2 = ExprUtility.Add((num3), (1));
							if (num3 >= ExprUtility.Multiply((-2142949513), (1299177083)))
							{
								goto end_IL_002d;
							}
							num2 = 7;
							break;
						}
						case 1:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((16), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								break;
							}
							goto IL_0195;
						case 8:
							((ETTask)(eTTask)).GetResult();
							goto IL_010e;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							if (((BattleWorldSnapshot)(battleWorldSnapshot2)).Sequence <= sequence)
							{
								goto IL_00ea;
							}
							goto end_IL_002d;
						case 4:
							if (!((BattleWorldSnapshot)(battleWorldSnapshot2)).EnemyTeamChangePending)
							{
								num2 = 2;
								break;
							}
							goto IL_00ea;
						case 7:
						{
							Scene scene = battleScene;
							TraceRt.ViewEnter((295319144));
							BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
							TraceRt.ViewExit();
							battleWorldSnapshot2 = battleWorldSnapshot;
							if (battleWorldSnapshot2 != null)
							{
								num2 = 4;
								break;
							}
							goto IL_00ea;
						}
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0195;
						default:
							{
								<guard>5__2 = 0;
								goto IL_010e;
							}
							IL_0195:
							num2 = 8;
							break;
							IL_00ea:
							num2 = 1;
							break;
							IL_010e:
							num2 = 0;
							break;
						}
						continue;
						end_IL_002d:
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

		private const int extraIndex = 1000000;

		private const string PrologueExitAnimLayer = "Switch";

		private static readonly int PrologueExitShowHash = Animator.StringToHash((string)("Show"));

		private static readonly int PrologueExitClickHash = Animator.StringToHash((string)("Complete_PvpMatching"));

		private bool _isClosing;

		private int _closeCountDownId = -1;

		private int _timeoutCountDownId = -1;

		private bool _pauseCountDownTriggered;

		private double curResidueTime;

		private bool _enableCloseCountDown;

		private bool _enableTimeoutCountDown;

		private bool _enablePauseCountDown;

		private bool bWaitFirstShow;

		private bool bFirstShow;

		private static string effectKey = "BattleTeamEditor";

		private const int ForbidOnStageTextId = 300840;

		private string helpText = "";

		private BattleTeamEditorPageData _pageData;

		private bool _strategyDetailsVisible;

		private bool _strategyDetailsIsMine;

		private bool _prologueExitReady;

		private bool _isPrologueExiting;

		private bool _prologueExtraEffectShown;

		private bool _isPrologueBlockingClick;

		private readonly List<int> _roleBubbleOriginalConfigIds = new List<int>(3);

		private bool _deferTeamRefresh;

		private bool _closeHelpTipsWithPanel;

		private ETTask _initialIllustrationPreloadTask = ETTask.CompletedTask;

		private bool _initialIllustrationPreloadComplete;

		private bool _roleOpenShowReady;

		private ETTask _roleOpenShowTask = ETTask.CompletedTask;

		public ulong gameSndInstance { get; set; }

		public bool bInStroy { get; set; }

		private BattleTeamEditorPanelController _controller
		{
			get
			{
				int num = 2;
				CommonTeamEditor commonTeamEditor = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return null;
					case 0:
						return ((CommonTeamEditor)(commonTeamEditor)).Controller;
					}
					CommonTeamEditor commonTeamEditor2 = ((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor;
					if (commonTeamEditor2 == null)
					{
						commonTeamEditor = commonTeamEditor2;
						num = 1;
					}
					else
					{
						commonTeamEditor = commonTeamEditor2;
						num = 0;
					}
				}
			}
		}

		private Item_Role_Big u_UILeft_Node_1 => ((CommonTeamEditor)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).MyBigRole;

		private Item_Role_Small u_UILeft_Node_2 => ((CommonTeamEditor)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).MySmallRole2;

		private Item_Role_Small u_UILeft_Node_3 => ((CommonTeamEditor)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).MySmallRole3;

		private Item_Role_Big u_UIRight_Node_1 => ((CommonTeamEditor)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).EnemyBigRole;

		private Item_Role_Small u_UIRight_Node_2 => ((CommonTeamEditor)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).EnemySmallRole2;

		private Item_Role_Small u_UIRight_Node_3 => ((CommonTeamEditor)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).EnemySmallRole3;

		private Item_Role_Small_1 u_UI_HackNode => ((CommonTeamEditorBase)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_UIItem_Role_Small_1_1;

		private UIButton u_ComBtn_PrologueExitUIButton => ((CommonTeamEditorBase)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComBtn_TacticalAdjustment_1UIButton;

		private Animator u_ComBtn_PrologueExitAnimator => ((CommonTeamEditorBase)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComBtn_TacticalAdjustment_1Animator;

		private Item_StrategySet u_UIPnl_Explosive_Self => ((CommonTeamEditor)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).MyStrategy;

		private Item_StrategySet u_UIPnl_Explosive_Other => ((CommonTeamEditor)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).EnemyStrategy;

		private TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI => ((CommonTeamEditorBase)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_TimeTextMeshProUGUI;

		private Animator u_ComBtn_TacticalAdjustmentAnimator => ((CommonTeamEditorBase)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComBtn_TacticalAdjustmentAnimator;

		private RectTransform u_ComW_NotObtainedRectTransform => ((CommonTeamEditorBase)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComW_NotObtainedRectTransform;

		private RectTransform u_ComNode_TipRectTransform => ((CommonTeamEditorBase)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComNode_TipRectTransform;

		private TextMeshProUGUI u_ComTxt_Round_NumTextMeshProUGUI => ((CommonTeamEditorBase)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_Round_NumTextMeshProUGUI;

		private TextMeshProUGUI u_ComTxt_ExplosivePoint_1TextMeshProUGUI => ((CommonTeamEditorBase)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_ExplosivePoint_1TextMeshProUGUI;

		private Image u_ComImg_Explosive_IconImage => ((CommonTeamEditorBase)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComImg_Explosive_IconImage;

		private TextMeshProUGUI u_ComTxt_Explosive_DetailTextMeshProUGUI => ((CommonTeamEditorBase)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_Explosive_DetailTextMeshProUGUI;

		private UIStateBinder u_ComTitleUIStateBinder => ((CommonTeamEditorBase)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTitleUIStateBinder;

		private Tips_StrategyDetails MyStrategyDetailsTips => ((CommonTeamEditor)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).MyStrategyDetailsTips;

		private Tips_StrategyDetails EnemyStrategyDetailsTips => ((CommonTeamEditor)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).EnemyStrategyDetailsTips;

		private YIUI_BattleTeamEditorComponent ViewComponent => ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_BattleTeamEditorComponent>();

		private int MyTeamId
		{
			get
			{
				int num = 2;
				YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return 0;
					case 0:
						return ((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).GetMyTeamId();
					}
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent2 = ((BattleTeamEditorPanel)(this)).ViewComponent;
					if (yIUI_BattleTeamEditorComponent2 == null)
					{
						yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
						num = 1;
					}
					else
					{
						yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
						num = 0;
					}
				}
			}
		}

		private int EnemyTeamId
		{
			get
			{
				int num = 2;
				YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return 0;
					case 0:
						return ((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).GetEnemyTeamId();
					}
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent2 = ((BattleTeamEditorPanel)(this)).ViewComponent;
					if (yIUI_BattleTeamEditorComponent2 == null)
					{
						yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
						num = 1;
					}
					else
					{
						yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
						num = 0;
					}
				}
			}
		}

		private int curRound
		{
			get
			{
				int num = 0;
				YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return 0;
					case 1:
						return yIUI_BattleTeamEditorComponent.CurRound;
					}
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent2 = ((BattleTeamEditorPanel)(this)).ViewComponent;
					if (yIUI_BattleTeamEditorComponent2 == null)
					{
						yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
						num = 2;
					}
					else
					{
						yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
						num = 1;
					}
				}
			}
		}

		public bool bCheckBattleBubbleDialogue(CBattleBubbleDialogue bbd)
		{
			int num = 8;
			int num8 = default;
			int result2 = default;
			int num6 = default;
			CBttleBubbleCondition current = default;
			int result = default;
			int num3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			CCharacter cCharacter = default;
			int result3 = default;
			int num7 = default;
			object obj = default;
			int num5 = default;
			while (true)
			{
				int num9;
				bool flag;
				switch (num)
				{
				case 3:
					num9 = 1;
					goto IL_0156;
				case 0:
					num = ((((CBattleBubbleDialogue)(bbd)).Target == (battleTarget)6) ? 3 : 2);
					break;
				case 2:
					num9 = ((((((BattleTeamEditorPanel)(this)).GetRoleBubbleIndex((CBattleBubbleDialogue)(bbd)) < 0) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0156;
				case 6:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_00bc;
				case 5:
					if (((CBattleBubbleDialogue)(bbd)).Target != (battleTarget)5)
					{
						num = 0;
						break;
					}
					goto IL_014a;
				default:
					flag = (byte)(0) != 0;
					if (((CBattleBubbleDialogue)(bbd)).Target != (battleTarget)(4))
					{
						num = 5;
						break;
					}
					goto IL_014a;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					flag = (byte)num8 != 0;
					goto IL_00bc;
				case 4:
					{
						List<CBttleBubbleCondition>.Enumerator enumerator = ((CBattleBubbleDialogue)(bbd)).Condition.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01f8:
								num = 18;
								while (true)
								{
									int num2;
									object obj2;
									switch (num)
									{
									case 9:
										return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									case 11:
										if (ExprUtility.Add((result2), (num6)) != 0)
										{
											num = 12;
											continue;
										}
										break;
									case 14:
										int.TryParse(((CBttleBubbleCondition)(current)).ConditionParam, out result);
										num = ((((CBattleBubbleDialogue)(bbd)).Target != (battleTarget)3) ? 15 : 16);
										continue;
									case 12:
										return (byte)(0) != 0;
									case 3:
										return (byte)(0) != 0;
									case 0:
										num2 = 0;
										goto IL_0557;
									case 5:
										if (_pageData.MyTeam.Roles[num3].ConfigId == result)
										{
											break;
										}
										goto IL_026d;
									case 7:
										num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
										goto IL_0557;
									case 13:
										if (((CCharacter)(cCharacter)).IpId == (cfg.ip_character.IPCharacterEnum)result3)
										{
											break;
										}
										goto IL_0528;
									case 4:
										obj2 = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((_pageData.MyTeam.Roles[num7].ConfigId));
										goto IL_0565;
									case 6:
										num7 = ((BattleTeamEditorPanel)(this)).GetRoleBubbleIndex((CBattleBubbleDialogue)(bbd));
										if (num7 >= 0)
										{
											num = 4;
											continue;
										}
										obj2 = null;
										goto IL_0565;
									case 2:
										int.TryParse(((CBttleBubbleCondition)(current)).ConditionParam, out result3);
										num = ((((CBattleBubbleDialogue)(bbd)).Target != (battleTarget)3) ? 3 : 6);
										continue;
									case 16:
										num3 = ((BattleTeamEditorPanel)(this)).GetRoleBubbleIndex((CBattleBubbleDialogue)(bbd));
										if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
										{
											num = 5;
											continue;
										}
										goto IL_026d;
									default:
									{
										current = enumerator.Current;
										battleCondition battleCondition2 = ((CBttleBubbleCondition)(current)).Condition;
										switch (battleCondition2 - (1))
										{
										case (battleCondition)0:
											num = 17;
											continue;
										case battleCondition.BB_Battle_Advantage:
											num = 14;
											continue;
										case battleCondition.BB_Fixed_Character:
											num = 2;
											continue;
										}
										break;
									}
									case 10:
										return (byte)(0) != 0;
									case 8:
										cCharacter = (CCharacter)obj;
										if (cCharacter != null)
										{
											num = 13;
											continue;
										}
										goto IL_0528;
									case 19:
									{
										int num4 = num5;
										num6 = BattleAPI.GetBattleAdvantage((BattleWorldSnapshot)(battleWorldSnapshot), (num4));
										int.TryParse(((CBttleBubbleCondition)(current)).ConditionParam, out result2);
										if (num6 * result2 <= 0)
										{
											num = 11;
											continue;
										}
										break;
									}
									case 15:
										return (byte)(0) != 0;
									case 17:
									{
										Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
										TraceRt.ViewEnter((1108331009 ^ 0x4287422F));
										BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
										TraceRt.ViewExit();
										battleWorldSnapshot = battleWorldSnapshot2;
										num = ((battleWorldSnapshot != null) ? 7 : 0);
										continue;
									}
									case 18:
										{
											if (enumerator.MoveNext())
											{
												num = 1;
												continue;
											}
											goto end_IL_0181;
										}
										IL_026d:
										num = 10;
										continue;
										IL_0557:
										num5 = num2;
										num = 19;
										continue;
										IL_0565:
										obj = obj2;
										num = 8;
										continue;
										IL_0528:
										num = 9;
										continue;
									}
									goto IL_01f8;
									continue;
									end_IL_0181:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						return 0 switch
						{
							_ => (byte)(1) != 0, 
						};
					}
					IL_0156:
					num8 = num9;
					num = 7;
					break;
					IL_014a:
					num = 6;
					break;
					IL_00bc:
					num = (flag ? 4 : 1);
					break;
				}
			}
		}

		private int GetRoleBubbleIndex(CBattleBubbleDialogue bbd)
		{
			int num = 7;
			int num4 = default;
			List<BattleTeamEditorRoleData> list = default;
			int num3 = default;
			int num2 = default;
			BattleTeamEditorPageData battleTeamEditorPageData = default;
			int num5 = default;
			BattleTeamEditorTeamData battleTeamEditorTeamData = default;
			CCharacter cCharacter = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 13:
					num4 += 1;
					goto IL_00aa;
				case 6:
					if (num4 >= list.Count)
					{
						break;
					}
					num = 24;
					continue;
				case 9:
					if (list[num3].ConfigId == num2)
					{
						return num3;
					}
					num = 0;
					continue;
				case 1:
					num2 = _roleBubbleOriginalConfigIds[((CBattleBubbleDialogue)(bbd)).TargetValue];
					num3 = 0;
					goto IL_0307;
				case 16:
				{
					BattleTeamEditorPageData pageData = _pageData;
					if (pageData == null)
					{
						battleTeamEditorPageData = pageData;
						num = 14;
					}
					else
					{
						battleTeamEditorPageData = pageData;
						num = 15;
					}
					continue;
				}
				case 4:
					if (list.Count != 0)
					{
						num = 19;
						continue;
					}
					goto IL_00cd;
				case 0:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0307;
				case 21:
					if (list[num5].ConfigId != ((CBattleBubbleDialogue)(bbd)).TargetValue)
					{
						num = 20;
						continue;
					}
					return num5;
				case 15:
				{
					BattleTeamEditorTeamData myTeam = battleTeamEditorPageData.MyTeam;
					if (myTeam == null)
					{
						battleTeamEditorTeamData = myTeam;
						num = 17;
					}
					else
					{
						battleTeamEditorTeamData = myTeam;
						num = 5;
					}
					continue;
				}
				case 20:
					num5 += 1;
					goto IL_0113;
				default:
					num = ((((CBattleBubbleDialogue)(bbd)).Target == (battleTarget)(4)) ? 22 : 16);
					continue;
				case 10:
					if (num3 < list.Count)
					{
						num = 9;
						continue;
					}
					return -1;
				case 2:
					num5 = 0;
					goto IL_0113;
				case 11:
					if (((CBattleBubbleDialogue)(bbd)).TargetValue >= 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a4;
				case 8:
					if (((CCharacter)(cCharacter)).IpId == (cfg.ip_character.IPCharacterEnum)((CBattleBubbleDialogue)(bbd)).TargetValue)
					{
						return num4;
					}
					goto IL_014b;
				case 5:
					obj2 = battleTeamEditorTeamData.Roles;
					goto IL_03fc;
				case 23:
					num4 = 0;
					goto IL_00aa;
				case 3:
					if (((CBattleBubbleDialogue)(bbd)).TargetValue < _roleBubbleOriginalConfigIds.Count)
					{
						num = 1;
						continue;
					}
					goto IL_00a4;
				case 12:
					if (num5 >= list.Count)
					{
						break;
					}
					num = 21;
					continue;
				case 14:
					obj2 = null;
					goto IL_03fc;
				case 24:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((list[num4].ConfigId));
					if (cCharacter != null)
					{
						num = 8;
						continue;
					}
					goto IL_014b;
				case 19:
				{
					battleTarget battleTarget2 = ((CBattleBubbleDialogue)(bbd)).Target;
					switch (battleTarget2 - (1))
					{
					case battleTarget.FixedVtype:
						num = 23;
						continue;
					case battleTarget.FixedIpid:
						num = 11;
						continue;
					case (battleTarget)0:
						num = 2;
						continue;
					}
					break;
				}
				case 17:
					obj2 = null;
					goto IL_03fc;
				case 22:
					return ExprUtility.Multiply((-682837789), (944015552));
				case 18:
					{
						list = (List<BattleTeamEditorRoleData>)obj;
						if (list != null)
						{
							num = 4;
							continue;
						}
						goto IL_00cd;
					}
					IL_0307:
					num = 10;
					continue;
					IL_03fc:
					obj = obj2;
					num = 18;
					continue;
					IL_014b:
					num = 13;
					continue;
					IL_00a4:
					return -1;
					IL_00cd:
					return -1;
					IL_00aa:
					num = 6;
					continue;
					IL_0113:
					num = 12;
					continue;
				}
				break;
			}
			return -1;
		}

		private void HideRoleBubbles()
		{
			int num = 9;
			Item_Role_Small item_Role_Small = default;
			Item_Role_Big item_Role_Big = default;
			Item_Role_Small item_Role_Small3 = default;
			Item_Role_Small_1 item_Role_Small_ = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = 7;
					break;
				case 7:
				{
					Item_Role_Small item_Role_Small4 = ((BattleTeamEditorPanel)(this)).u_UILeft_Node_2;
					if (item_Role_Small4 == null)
					{
						item_Role_Small = item_Role_Small4;
						num = 0;
					}
					else
					{
						item_Role_Small = item_Role_Small4;
						num = 1;
					}
					break;
				}
				default:
				{
					Item_Role_Big item_Role_Big2 = ((BattleTeamEditorPanel)(this)).u_UILeft_Node_1;
					if (item_Role_Big2 == null)
					{
						item_Role_Big = item_Role_Big2;
						num = 6;
					}
					else
					{
						item_Role_Big = item_Role_Big2;
						num = 11;
					}
					break;
				}
				case 11:
					((ETTask)(((Item_Role_Big)(item_Role_Big)).HideBubble())).Coroutine();
					goto case 6;
				case 2:
					num = 4;
					break;
				case 0:
					num = 8;
					break;
				case 3:
					((ETTask)(((Item_Role_Small)(item_Role_Small3)).HideBubble())).Coroutine();
					goto case 2;
				case 5:
					return;
				case 4:
				{
					Item_Role_Small_1 item_Role_Small_2 = ((BattleTeamEditorPanel)(this)).u_UI_HackNode;
					if (item_Role_Small_2 == null)
					{
						item_Role_Small_ = item_Role_Small_2;
						num = 5;
					}
					else
					{
						item_Role_Small_ = item_Role_Small_2;
						num = 10;
					}
					break;
				}
				case 8:
				{
					Item_Role_Small item_Role_Small2 = ((BattleTeamEditorPanel)(this)).u_UILeft_Node_3;
					if (item_Role_Small2 == null)
					{
						item_Role_Small3 = item_Role_Small2;
						num = 2;
					}
					else
					{
						item_Role_Small3 = item_Role_Small2;
						num = 3;
					}
					break;
				}
				case 1:
					((ETTask)(((Item_Role_Small)(item_Role_Small)).HideBubble())).Coroutine();
					goto case 0;
				case 10:
					((ETTask)(((Item_Role_Small_1)(item_Role_Small_)).HideBubble())).Coroutine();
					return;
				}
			}
		}

		private void DispatchBubbleFinish(int bubbleId)
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((new Evt_BattleBubbleFinish
			{
				BubbleId = bubbleId
			}));
		}

		[AsyncStateMachine(typeof(<StartRoleBubble>d__5))]
		private unsafe ETTask StartRoleBubble(CBattleBubbleDialogue bbd)
		{
			<StartRoleBubble>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.bbd = bbd;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void TryStartBubbleDialog()
		{
			int num = 0;
			CBattleBubbleDialogue cBattleBubbleDialogue = default;
			<>c__DisplayClass6_0 obj = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleStateComponent battleStateComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((BattleTeamEditorPanel)(this)).StartBubble((CBattleBubbleDialogue)(cBattleBubbleDialogue)))).Coroutine();
					return;
				case 2:
					obj.waitTeamId = ((BattleWorldSnapshot)(battleWorldSnapshot)).WaitPauseTeamId;
					obj.round = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRound;
					cBattleBubbleDialogue = ((BattleTeamEditorPanel)(this)).PickBubble((((BattleStateComponent)(battleStateComponent)).BattleId), (Func<CBattleBubbleDialogue, bool>)(new Func<CBattleBubbleDialogue, bool>(obj.<TryStartBubbleDialog>b__0)));
					if (cBattleBubbleDialogue != null)
					{
						num = 1;
						continue;
					}
					return;
				}
				obj = new <>c__DisplayClass6_0();
				Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
				TraceRt.ViewEnter((35269791));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				battleStateComponent = BattleAPI.GetCurrentBattleState((Scene)(YIUIComponent.ClientScene));
				if (battleWorldSnapshot == null || battleStateComponent == null)
				{
					return;
				}
				num = 2;
			}
		}

		public void OnBattleBubbleFinish(Evt_BattleBubbleFinish evt)
		{
			int num = 2;
			CBattleBubbleDialogue cBattleBubbleDialogue = default;
			BattleStateComponent battleStateComponent = default;
			<>c__DisplayClass7_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((BattleTeamEditorPanel)(this)).StartBubble((CBattleBubbleDialogue)(cBattleBubbleDialogue)))).Coroutine();
					return;
				case 0:
					((BattleTeamEditorPanel)(this)).bInStroy = (((byte)(0))) != 0;
					cBattleBubbleDialogue = ((BattleTeamEditorPanel)(this)).PickBubble((((BattleStateComponent)(battleStateComponent)).BattleId), (Func<CBattleBubbleDialogue, bool>)(new Func<CBattleBubbleDialogue, bool>(obj.<OnBattleBubbleFinish>b__0)));
					if (cBattleBubbleDialogue != null)
					{
						num = 1;
						continue;
					}
					return;
				}
				obj = new <>c__DisplayClass7_0();
				obj.evt = evt;
				battleStateComponent = BattleAPI.GetCurrentBattleState((Scene)(YIUIComponent.ClientScene));
				if (battleStateComponent != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private unsafe CBattleBubbleDialogue PickBubble(int battleId, Func<CBattleBubbleDialogue, bool> conditionFilter)
		{
			switch (0)
			{
			default:
			{
				List<CBattleBubbleDialogue> list = default;
				VGame.Core.Pool.PooledObject<List<CBattleBubbleDialogue>> pooledObject = VGame.Core.Pool.ListPool<CBattleBubbleDialogue>.Get(out list);
				try
				{
					switch (0)
					{
					default:
					{
						int num = -1;
						int num2 = 0;
						List<CBattleBubbleDialogue>.Enumerator enumerator = ((TbBattleBubbleDialogue)(((Tables)(CfgManager.tables)).TbBattleBubbleDialogue)).DataList.GetEnumerator();
						int num3;
						try
						{
							CBattleBubbleDialogue current = default;
							while (true)
							{
								IL_012d:
								num3 = 5;
								while (true)
								{
									switch (num3)
									{
									case 7:
										num2 += ((CBattleBubbleDialogue)(current)).RandWeight;
										list.Add(current);
										break;
									default:
										current = enumerator.Current;
										if (((CBattleBubbleDialogue)(current)).BattleID != battleId)
										{
											num3 = 6;
											continue;
										}
										goto IL_0115;
									case 8:
										if (((CBattleBubbleDialogue)(current)).Priority >= num)
										{
											num3 = 2;
											continue;
										}
										break;
									case 5:
										if (!enumerator.MoveNext())
										{
											goto end_IL_008a;
										}
										num3 = 1;
										continue;
									case 6:
										if (((CBattleBubbleDialogue)(current)).BattleID != 0)
										{
											break;
										}
										goto IL_0115;
									case 4:
										list.Clear();
										num2 = 0;
										num = ((CBattleBubbleDialogue)(current)).Priority;
										goto IL_0121;
									case 0:
										if (((CBattleBubbleDialogue)(current)).Priority > num)
										{
											num3 = 4;
											continue;
										}
										goto IL_0121;
									case 2:
										if (((BattleTeamEditorPanel)(this)).bCheckBattleBubbleDialogue((CBattleBubbleDialogue)(current)))
										{
											num3 = 0;
											continue;
										}
										break;
									case 3:
										{
											if (conditionFilter(current))
											{
												num3 = 8;
												continue;
											}
											break;
										}
										IL_0115:
										num3 = 3;
										continue;
										IL_0121:
										num3 = 7;
										continue;
									}
									goto IL_012d;
									continue;
									end_IL_008a:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num3 = 1;
						CBattleBubbleDialogue current2 = default;
						while (true)
						{
							switch (num3)
							{
							default:
								num3 = ((num2 <= 0) ? 2 : 0);
								break;
							case 2:
								return null;
							case 0:
							{
								int num4 = UnityEngine.Random.Range((0), (num2));
								enumerator = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_02e8:
										num3 = 2;
										while (true)
										{
											switch (num3)
											{
											default:
												current2 = enumerator.Current;
												num3 = ((num4 >= ((CBattleBubbleDialogue)(current2)).RandWeight) ? 1 : 3);
												continue;
											case 3:
												return current2;
											case 1:
												break;
											case 2:
												if (enumerator.MoveNext())
												{
													num3 = 0;
													continue;
												}
												goto end_IL_0284;
											}
											num4 -= ((CBattleBubbleDialogue)(current2)).RandWeight;
											goto IL_02e8;
											continue;
											end_IL_0284:
											break;
										}
										break;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								return 0 switch
								{
									_ => (CBattleBubbleDialogue)null, 
								};
							}
							}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		[AsyncStateMachine(typeof(<StartBubble>d__9))]
		public unsafe ETTask StartBubble(CBattleBubbleDialogue bbd)
		{
			<StartBubble>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.bbd = bbd;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayPrologueExtraEnterEffect>d__10))]
		private unsafe ETTask PlayPrologueExtraEnterEffect()
		{
			<PlayPrologueExtraEnterEffect>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayPrologueExitRoundEffect>d__11))]
		private unsafe ETTask PlayPrologueExitRoundEffect(CBattleBubbleDialogue bbd)
		{
			<PlayPrologueExitRoundEffect>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.bbd = bbd;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool IsPrologueExitRound(CBattleBubbleDialogue bbd)
		{
			int num = 1;
			CBattleBubbleDialogue value = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 2:
					return ((((CBattleBubbleDialogue)(bbd)).StartConditionParam < ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0ForceStopRound) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 4:
					num = (((TbBattleBubbleDialogue)(((Tables)(CfgManager.tables)).TbBattleBubbleDialogue)).DataMap.TryGetValue(((CBattleBubbleDialogue)(bbd)).StartConditionParam, out value) ? 5 : 3);
					continue;
				case 5:
					return BattleTeamEditorPanel.IsPrologueExitRound((CBattleBubbleDialogue)(value));
				case 0:
					return (byte)(0) != 0;
				}
				bttleBubbleStartCondition bttleBubbleStartCondition2 = ((CBattleBubbleDialogue)(bbd)).StartCondition;
				switch (ExprUtility.Subtract(((int)bttleBubbleStartCondition2), (ExprUtility.Xor((-2097817526), (-2097817525)))))
				{
				default:
					num = 0;
					break;
				case 1:
					num = 4;
					break;
				case 0:
				case 2:
					num = 2;
					break;
				}
			}
		}

		private bool TryBlockTacticalAdjustmentInPrologue()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!_isPrologueBlockingClick)
					{
						num = 0;
						break;
					}
					goto IL_008f;
				default:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((ExprUtility.Multiply((-1160699203), (1517386175))));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					num = ((!BattleAPI.IsNewbieOutRound((BattleWorldSnapshot)(battleWorldSnapshot))) ? 3 : 2);
					break;
				}
				case 3:
					return (byte)(0) != 0;
				case 0:
					((ETTask)(((BattleTeamEditorPanel)(this)).PlayPrologueBlockedClickEffect())).Coroutine();
					goto IL_008f;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_008f:
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayPrologueBlockedClickEffect>d__14))]
		private unsafe ETTask PlayPrologueBlockedClickEffect()
		{
			<PlayPrologueBlockedClickEffect>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ShowPrologueExitButton()
		{
			int num = 4;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!_isPrologueExiting)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					if (BattleAPI.IsNewbieOutRound((BattleWorldSnapshot)(battleWorldSnapshot)))
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					if (!(UnityEngine.Object)(((BattleTeamEditorPanel)(this)).u_ComBtn_PrologueExitUIButton) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					_prologueExitReady = (byte)(1) != 0;
					((GameObject)(((UnityEngine.Component)(((BattleTeamEditorPanel)(this)).u_ComBtn_TacticalAdjustmentAnimator)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((BattleTeamEditorPanel)(this)).u_ComBtn_PrologueExitUIButton)).gameObject)).SetActive((((byte)(1))) != 0);
					((Selectable)(((BattleTeamEditorPanel)(this)).u_ComBtn_PrologueExitUIButton)).interactable = (((byte)(1))) != 0;
					((BattleTeamEditorPanel)(this)).PlayPrologueExitButtonAnim((PrologueExitShowHash));
					return;
				}
				Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
				TraceRt.ViewEnter((ExprUtility.Add((-1416200812), (1457441671))));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (battleWorldSnapshot != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void PlayPrologueExitButtonAnim(int stateHash)
		{
			int num = 0;
			Animator animator = default;
			while (true)
			{
				switch (num)
				{
				default:
					animator = ((BattleTeamEditorPanel)(this)).u_ComBtn_PrologueExitAnimator;
					if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((ETTask)(((Animator)(animator)).PlayAndWaitAnimation((stateHash), (1913848805), (1908845755), (((Animator)(animator)).GetLayerIndex((string)("Switch"))), (0), (0), (((byte)(0))) != 0))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		private void OnClickPrologueExit()
		{
			int num = 5;
			BattleTeamEditorPanelController battleTeamEditorPanelController = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			Scene scene = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					if (_isPrologueExiting)
					{
						return;
					}
					num = 0;
					break;
				case 0:
				{
					BattleTeamEditorPanelController battleTeamEditorPanelController2 = ((BattleTeamEditorPanel)(this))._controller;
					if (battleTeamEditorPanelController2 == null)
					{
						battleTeamEditorPanelController = battleTeamEditorPanelController2;
						num = 7;
					}
					else
					{
						battleTeamEditorPanelController = battleTeamEditorPanelController2;
						num = 2;
					}
					break;
				}
				case 2:
					num3 = (((BattleTeamEditorFlow)(((BattleTeamEditorPanelController)(battleTeamEditorPanelController)).Flow)).IsClosing ? 1 : 0);
					goto IL_0142;
				case 6:
					if (BattleAPI.IsNewbieOutRound((BattleWorldSnapshot)(battleWorldSnapshot)))
					{
						num = 8;
						break;
					}
					return;
				default:
					if (_prologueExitReady)
					{
						num = 3;
						break;
					}
					return;
				case 7:
					num3 = 0;
					goto IL_0142;
				case 4:
				{
					scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					Scene scene2 = scene;
					TraceRt.ViewEnter((ExprUtility.Add((-1910819502), (-2047492265))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 6;
						break;
					}
					return;
				}
				case 1:
					if (num2 != 0)
					{
						return;
					}
					num = 4;
					break;
				case 8:
					{
						_isPrologueExiting = (byte)(1) != 0;
						((Selectable)(((BattleTeamEditorPanel)(this)).u_ComBtn_PrologueExitUIButton)).interactable = (((byte)(0))) != 0;
						((BattleTeamEditorPanel)(this)).PlayPrologueExitButtonAnim((PrologueExitClickHash));
						((ETTask)(((BattleTeamEditorPanel)(this)).PlayPrologueExit((Scene)(scene), (((BattleWorldSnapshot)(battleWorldSnapshot)).BattleId)))).Coroutine();
						return;
					}
					IL_0142:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayPrologueExit>d__21))]
		private unsafe ETTask PlayPrologueExit(Scene battleScene, int battleId)
		{
			<PlayPrologueExit>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.battleScene = battleScene;
			obj.battleId = battleId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnTacticChangeStatusChanged(Evt_TacticChangeStatusChanged evt)
		{
			int num = 6;
			YIUI_TacticHudComponent yIUI_TacticHudComponent = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (!_enableCloseCountDown)
					{
						return;
					}
					num = 2;
					break;
				case 5:
					yIUI_TacticHudComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>();
					num = ((!((YIUI_TacticHudComponent)(yIUI_TacticHudComponent)).IsGlobalTacticChangeStatusRegistered((EGlobalTacticChangeStatus)(8))) ? 7 : 3);
					break;
				case 2:
					if (_closeCountDownId == -1)
					{
						num = 1;
						break;
					}
					return;
				case 4:
					((BattleTeamEditorPanel)(this)).StartCloseCountDown((((byte)(0))) != 0);
					return;
				case 1:
					if (((YIUI_TacticHudComponent)(yIUI_TacticHudComponent)).IsGlobalTacticChangeStatusRegistered((EGlobalTacticChangeStatus)(4)))
					{
						num = 4;
						break;
					}
					return;
				default:
					if (!_isClosing)
					{
						num = 5;
						break;
					}
					return;
				case 3:
					if (evt.Timeout)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					((BattleTeamEditorPanel)(this)).DoClosePanel((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		public void EnableCloseCountDown(bool enable)
		{
			_enableCloseCountDown = enable;
		}

		private unsafe void StartCloseCountDown(bool bPause)
		{
			int num = 3;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
			double num3 = default;
			while (true)
			{
				double num4;
				switch (num)
				{
				default:
					if (!_enableCloseCountDown)
					{
						return;
					}
					num = 2;
					break;
				case 0:
					num4 = yIUI_BattleTeamEditorComponent.countDownTime;
					goto IL_006d;
				case 2:
					((BattleTeamEditorPanel)(this)).StopCloseCountDown();
					yIUI_BattleTeamEditorComponent = ((BattleTeamEditorPanel)(this)).ViewComponent;
					if (yIUI_BattleTeamEditorComponent != null)
					{
						num = 0;
						break;
					}
					num4 = -652000555;
					goto IL_006d;
				case 1:
					{
						double num2 = (curResidueTime = num3);
						((TMP_Text)(((BattleTeamEditorPanel)(this)).u_ComTxt_TimeTextMeshProUGUI)).SetText((string)(ZString.Concat((string)(Mathf.Ceil(((float)num2)).ToString()), (string)("S"))), (((byte)(1))) != 0);
						((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref _closeCountDownId, (num2), (-690150853), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(CloseCountDownCallback)), (((byte)(0))) != 0);
						return;
					}
					IL_006d:
					num3 = num4;
					num = 1;
					break;
				}
			}
		}

		private void StopCloseCountDown()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_closeCountDownId == -1)
					{
						return;
					}
					break;
				case 1:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_closeCountDownId));
					_closeCountDownId = -1;
					return;
				}
				num = 1;
			}
		}

		private void CloseCountDownCallback(double residueTime, double elapseTime, double totalTime)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_timeoutCountDownId != -1)
					{
						num = 1;
						break;
					}
					goto IL_0026;
				default:
					num = ((!(elapseTime < totalTime)) ? 2 : 3);
					break;
				case 5:
					curResidueTime = residueTime;
					((TMP_Text)(((BattleTeamEditorPanel)(this)).u_ComTxt_TimeTextMeshProUGUI)).SetText((string)(ZString.Concat((string)(Mathf.Ceil(((float)residueTime)).ToString()), (string)("S"))), (((byte)(1))) != 0);
					return;
				case 3:
					if (curResidueTime > residueTime)
					{
						num = 0;
						break;
					}
					return;
				case 1:
					((BattleTeamEditorPanel)(this)).StopTimeoutCountDown();
					goto IL_0026;
				case 2:
					{
						((TMP_Text)(((BattleTeamEditorPanel)(this)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)("");
						((ETTask)(((BattleTeamEditorPanel)(this)).PlayCountdownHideAndClose())).Coroutine();
						return;
					}
					IL_0026:
					num = 5;
					break;
				}
			}
		}

		private ETTask PlayCountdownHideAndClose()
		{
			((BattleTeamEditorPanel)(this)).DoClosePanel((((byte)(1))) != 0);
			return ETTask.CompletedTask;
		}

		private void StartPauseCountDown()
		{
			int num = 2;
			BattleStateComponent battleStateComponent2 = default;
			int num2 = default;
			int num5 = default;
			PVPArenaComponent pVPArenaComponent = default;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			while (true)
			{
				int num4;
				int num3;
				switch (num)
				{
				case 8:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01e6;
				case 7:
				{
					_pauseCountDownTriggered = (byte)(1) != 0;
					BattleStateComponent battleStateComponent = BattleAPI.GetCurrentBattleState((Scene)(YIUIComponent.ClientScene));
					if (battleStateComponent == null)
					{
						battleStateComponent2 = battleStateComponent;
						num = 11;
					}
					else
					{
						battleStateComponent2 = battleStateComponent;
						num = 0;
					}
					break;
				}
				default:
					if (!_enablePauseCountDown)
					{
						return;
					}
					num = 12;
					break;
				case 10:
					if (num2 == 0)
					{
						return;
					}
					goto IL_0192;
				case 1:
					if (num5 != 0)
					{
						num = 4;
						break;
					}
					goto IL_0192;
				case 0:
					num3 = (((((BattleStateComponent)(battleStateComponent2)).IsPvp() ? 1 : 0) == 0) ? 1 : 0);
					goto IL_01c0;
				case 4:
				{
					PVPArenaComponent pVPArenaComponent2 = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
					if (pVPArenaComponent2 == null)
					{
						pVPArenaComponent = pVPArenaComponent2;
						num = 8;
					}
					else
					{
						pVPArenaComponent = pVPArenaComponent2;
						num = 5;
					}
					break;
				}
				case 5:
					num4 = (((PVPArenaComponent)(pVPArenaComponent)).IsPVPBattle() ? 1 : 0);
					goto IL_01e6;
				case 9:
					if (((BattleWorldSnapshot)(battleWorldSnapshot2)).WaitPauseTeamId == -1)
					{
						return;
					}
					num = 3;
					break;
				case 11:
					num3 = 1;
					goto IL_01c0;
				case 12:
					if (_pauseCountDownTriggered)
					{
						return;
					}
					num = 7;
					break;
				case 6:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((444194486));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					if (battleWorldSnapshot2 == null)
					{
						return;
					}
					num = 9;
					break;
				}
				case 3:
					{
						((BattleTeamEditorPanel)(this)).StartCloseCountDown((((byte)(1))) != 0);
						return;
					}
					IL_0192:
					num = 6;
					break;
					IL_01e6:
					num2 = num4;
					num = 10;
					break;
					IL_01c0:
					num5 = num3;
					num = 1;
					break;
				}
			}
		}

		private unsafe void StartTimeoutCountDown()
		{
			int num = 8;
			PVPArenaComponent pVPArenaComponent = default;
			int num3 = default;
			BattleStateComponent battleStateComponent = default;
			int num4 = default;
			while (true)
			{
				int num5;
				int num2;
				switch (num)
				{
				case 9:
				{
					PVPArenaComponent pVPArenaComponent2 = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
					if (pVPArenaComponent2 == null)
					{
						pVPArenaComponent = pVPArenaComponent2;
						num = 5;
					}
					else
					{
						pVPArenaComponent = pVPArenaComponent2;
						num = 7;
					}
					break;
				}
				case 2:
					if (num3 != 0)
					{
						goto IL_0101;
					}
					return;
				case 3:
				{
					((BattleTeamEditorPanel)(this)).StopTimeoutCountDown();
					BattleStateComponent battleStateComponent2 = BattleAPI.GetCurrentBattleState((Scene)(YIUIComponent.ClientScene));
					if (battleStateComponent2 == null)
					{
						battleStateComponent = battleStateComponent2;
						num = 4;
					}
					else
					{
						battleStateComponent = battleStateComponent2;
						num = 0;
					}
					break;
				}
				case 0:
					num5 = (((BattleStateComponent)(battleStateComponent)).IsPvp() ? 1 : 0);
					goto IL_0154;
				case 1:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref _timeoutCountDownId, (830779308), (-690150853), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(TimeoutCountDownCallback)), (((byte)(0))) != 0);
					return;
				default:
					if (!_enableTimeoutCountDown)
					{
						return;
					}
					num = 3;
					break;
				case 4:
					num5 = 0;
					goto IL_0154;
				case 6:
					if (num4 == 0)
					{
						num = 9;
						break;
					}
					goto IL_0101;
				case 7:
					num2 = (((PVPArenaComponent)(pVPArenaComponent)).IsPVPBattle() ? 1 : 0);
					goto IL_0178;
				case 5:
					{
						num2 = 0;
						goto IL_0178;
					}
					IL_0178:
					num3 = num2;
					num = 2;
					break;
					IL_0154:
					num4 = num5;
					num = 6;
					break;
					IL_0101:
					num = 1;
					break;
				}
			}
		}

		private void StopTimeoutCountDown()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_timeoutCountDownId == -1)
					{
						return;
					}
					break;
				case 0:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_timeoutCountDownId));
					_timeoutCountDownId = -1;
					return;
				}
				num = 0;
			}
		}

		private void TimeoutCountDownCallback(double residueTime, double elapseTime, double totalTime)
		{
			int num = 6;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
			double num3 = default;
			while (true)
			{
				double num4;
				switch (num)
				{
				default:
					yIUI_BattleTeamEditorComponent = ((BattleTeamEditorPanel)(this)).ViewComponent;
					if (yIUI_BattleTeamEditorComponent != null)
					{
						num = 1;
						break;
					}
					num4 = -652000555;
					goto IL_0135;
				case 4:
					curResidueTime = residueTime;
					((TMP_Text)(((BattleTeamEditorPanel)(this)).u_ComTxt_TimeTextMeshProUGUI)).SetText((string)(ZString.Concat((string)(Mathf.Ceil(((float)residueTime)).ToString()), (string)("S"))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 7:
				{
					double num2 = num3;
					if (!(residueTime > num2))
					{
						num = 3;
						break;
					}
					return;
				}
				case 8:
					((BattleTeamEditorPanel)(this)).StopCloseCountDown();
					goto IL_011f;
				case 3:
					num = ((!(elapseTime < totalTime)) ? 5 : 0);
					break;
				case 1:
					num4 = yIUI_BattleTeamEditorComponent.countDownTime;
					goto IL_0135;
				case 2:
					if (_closeCountDownId != -1)
					{
						num = 8;
						break;
					}
					goto IL_011f;
				case 0:
					if (curResidueTime > residueTime)
					{
						num = 2;
						break;
					}
					return;
				case 5:
					{
						((TMP_Text)(((BattleTeamEditorPanel)(this)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)("");
						((ETTask)(((BattleTeamEditorPanel)(this)).PlayCountdownHideAndClose())).Coroutine();
						return;
					}
					IL_0135:
					num3 = num4;
					num = 7;
					break;
					IL_011f:
					num = 4;
					break;
				}
			}
		}

		private void StopAllCountDown()
		{
			((BattleTeamEditorPanel)(this)).StopCloseCountDown();
			((BattleTeamEditorPanel)(this)).StopTimeoutCountDown();
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((BattleTeamEditorPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("Character");
			lstRes.Add("Skill");
			lstRes.Add("VGameUI/BoardEditorPanel/Prefabs/Item_Tactic.prefab");
			lstRes.Add("VGameUI/BoardEditorPanel/Prefabs/Item_FeatureDesc.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_ExplosivePoint.prefab");
		}

		protected override void Initialize()
		{
			int num = 3;
			object obj2 = default;
			BattleTeamEditorPanelController battleTeamEditorPanelController = default;
			UIButton uIButton = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					obj = null;
					goto IL_0290;
				case 10:
					if (obj2 != null)
					{
						num = 0;
						break;
					}
					goto IL_024c;
				case 4:
					obj = ((BattleTeamEditorPanelController)(battleTeamEditorPanelController)).Flow;
					goto IL_0290;
				case 7:
					((BattleTeamEditorPanelController)(((BattleTeamEditorPanel)(this))._controller)).QueryForbidOnStage = (Func<int, int, int, int, bool>)((Func<int, int, int, int, bool>)((int currentRoleIndex, int targetRoleIndex, int currentSlotIndex, int targetSlotIndex) =>
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 2:
								return ((YIUI_BattleTeamEditorComponent)(((BattleTeamEditorPanel)(this)).ViewComponent)).IsMoveBlockedByForbidOnStage((currentRoleIndex), (targetRoleIndex), (currentSlotIndex), (targetSlotIndex));
							default:
								num2 = ((((BattleTeamEditorPanel)(this)).ViewComponent == null) ? 0 : 2);
								break;
							case 0:
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							}
						}
					}));
					((BattleTeamEditorPanelController)(((BattleTeamEditorPanel)(this))._controller)).OnForbidOnStageDrag = (System.Action)(new System.Action(ShowForbidOnStageTip));
					goto IL_0042;
				default:
				{
					((CommonTeamEditor)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).Bind((IBattleTeamEditorDataSource)(new BattleTeamEditorDataSource(((BattleTeamEditorPanel)(this)).ViewComponent)));
					BattleTeamEditorPanelController battleTeamEditorPanelController2 = ((BattleTeamEditorPanel)(this))._controller;
					if (battleTeamEditorPanelController2 == null)
					{
						battleTeamEditorPanelController = battleTeamEditorPanelController2;
						num = 6;
					}
					else
					{
						battleTeamEditorPanelController = battleTeamEditorPanelController2;
						num = 4;
					}
					break;
				}
				case 1:
					((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnCloseRequested = () =>
					{
						((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					};
					((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnDataChanged = RefreshFromComponent;
					((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnStrategyDetailsRequested = (bool isMine) =>
					{
						((ETTask)(((BattleTeamEditorPanel)(this)).ShowStrategyDetailsTips(((isMine ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					};
					((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnStrategyDetailsClosed = () =>
					{
						_strategyDetailsVisible = (byte)(0) != 0;
						((BattleTeamEditorPanel)(this)).OnStrategyDetailsClosedForGuide();
					};
					((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnHelpClicked = OnEventBtn_HelpAction;
					((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnMyTeamDetailClicked = OnEventBtn_MyTeamDetailAction;
					((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnEnemyTeamDetailClicked = OnEventBtn_EnemyTeamDetailAction;
					if (((BattleTeamEditorPanel)(this))._controller != null)
					{
						num = 7;
						break;
					}
					goto IL_0042;
				case 0:
					((BattleTeamEditorPanelController)(((BattleTeamEditorPanel)(this))._controller)).Flow.SetInputEnabled = SetPanelInputEnabled;
					goto IL_024c;
				case 9:
				{
					((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnTacticalAdjustmentClicked = () =>
					{
												goto __obf_state_948_default;
						__obf_state_948_4:
							if (((BattleTeamEditorPanel)(this))._controller == null)
							{
								return;
							}
							goto __obf_state_948_1;
						__obf_state_948_default:
							if (_prologueExitReady)
							{
								return;
							}
							goto __obf_state_948_2;
						__obf_state_948_2:
							if (_isPrologueExiting)
							{
								return;
							}
							goto __obf_state_948_0;
						__obf_state_948_0:
							if (((BattleTeamEditorPanel)(this)).TryBlockTacticalAdjustmentInPrologue())
							{
								return;
							}
							goto __obf_state_948_4;
						__obf_state_948_1:
							((ETTask)(((BattleTeamEditorFlow)(((BattleTeamEditorPanelController)(((BattleTeamEditorPanel)(this))._controller)).Flow)).PlayCountdownHideAndClose())).Coroutine();
							return;


					};
					UIButton uIButton2 = ((BattleTeamEditorPanel)(this)).u_ComBtn_PrologueExitUIButton;
					if ((object)uIButton2 == null)
					{
						uIButton = uIButton2;
						num = 8;
					}
					else
					{
						uIButton = uIButton2;
						num = 2;
					}
					break;
				}
				case 2:
					((UnityEngine.Events.UnityEvent)(((Button)(uIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickPrologueExit)));
					goto case 8;
				case 8:
					num = 5;
					break;
				case 5:
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_BattleBubbleFinish>)(new Action<Evt_BattleBubbleFinish>(OnBattleBubbleFinish)), (((byte)(0))) != 0);
						helpText = ((cfg.common.Text)(((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((300063)))).Zh;
						return;
					}
					IL_0290:
					obj2 = obj;
					num = 10;
					break;
					IL_024c:
					num = 1;
					break;
					IL_0042:
					num = 9;
					break;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 6;
					break;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent3)).RegisterEvent((Action<Evt_TeamSortChange>)(new Action<Evt_TeamSortChange>(OnTeamSortChange)), (((byte)(0))) != 0);
					goto case 4;
				default:
				{
					EventDispatcherComponent eventDispatcherComponent4 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent4 == null)
					{
						eventDispatcherComponent3 = eventDispatcherComponent4;
						num = 4;
					}
					else
					{
						eventDispatcherComponent3 = eventDispatcherComponent4;
						num = 2;
					}
					break;
				}
				case 4:
					num = 5;
					break;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent2)).RegisterEvent((Action<Evt_FreashTactic>)(new Action<Evt_FreashTactic>(OnFreashTactic)), (((byte)(0))) != 0);
					goto case 1;
				case 5:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 1;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 0;
					}
					break;
				}
				case 6:
					YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
					return;
				}
			}
		}

		protected override void OnDisable()
		{
			int num = 5;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = 3;
					break;
				case 6:
					((EventDispatcherComponent)(eventDispatcherComponent3)).UnRegisterEvent((Action<Evt_FreashTactic>)(new Action<Evt_FreashTactic>(OnFreashTactic)));
					goto case 0;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent4 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent4 == null)
					{
						eventDispatcherComponent3 = eventDispatcherComponent4;
						num = 0;
					}
					else
					{
						eventDispatcherComponent3 = eventDispatcherComponent4;
						num = 6;
					}
					break;
				}
				default:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 4;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					break;
				}
				case 0:
					num = 1;
					break;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_TeamSortChange>)(new Action<Evt_TeamSortChange>(OnTeamSortChange)));
					goto case 4;
				case 1:
					YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
					return;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 5;
			UIButton uIButton2 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					UIButton uIButton = ((BattleTeamEditorPanel)(this)).u_ComBtn_PrologueExitUIButton;
					if ((object)uIButton == null)
					{
						uIButton2 = uIButton;
						num = 3;
					}
					else
					{
						uIButton2 = uIButton;
						num = 2;
					}
					break;
				}
				case 2:
					((UnityEngine.Events.UnityEvent)(((Button)(uIButton2)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickPrologueExit)));
					goto case 3;
				case 3:
					num = 0;
					break;
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<Evt_BattleBubbleFinish>)(new Action<Evt_BattleBubbleFinish>(OnBattleBubbleFinish)));
					goto case 6;
				case 6:
					num = 1;
					break;
				case 0:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 6;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 4;
					}
					break;
				}
				case 1:
					((BattleTeamEditorPanel)(this)).StopEffect();
					return;
				}
			}
		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			_closeHelpTipsWithPanel = (byte)(1) != 0;
			BattleTeamEditorPanel.CloseHelpTipsIfOpen();
		}

		protected override void OnClose()
		{
			int num = 1;
			Scene scene = default;
			UIPostProcessComponent uIPostProcessComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				case 3:
					num = 4;
					continue;
				case 0:
				{
					UIPostProcessComponent uIPostProcessComponent2 = ((Entity)(scene)).GetComponent<UIPostProcessComponent>();
					if (uIPostProcessComponent2 == null)
					{
						uIPostProcessComponent = uIPostProcessComponent2;
						num = 2;
					}
					else
					{
						uIPostProcessComponent = uIPostProcessComponent2;
						num = 5;
					}
					continue;
				}
				case 5:
					((UIPostProcessComponent)(uIPostProcessComponent)).DelVolumeByKey((string)(effectKey));
					goto case 2;
				case 4:
					((BattleTeamEditorPanel)(this)).StopEffect();
					return;
				}
				_deferTeamRefresh = (byte)(0) != 0;
				_prologueExtraEffectShown = (byte)(0) != 0;
				Scene scene2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 3;
				}
				else
				{
					scene = scene2;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__130))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__130 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__131))]
		public unsafe ETTask<bool> OnOpen(BattleTeamEditorPageData pageData)
		{
			<OnOpen>d__131 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.pageData = pageData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenWithData>d__132))]
		private unsafe ETTask<bool> OpenWithData(BattleTeamEditorPageData pageData)
		{
			<OpenWithData>d__132 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.pageData = pageData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__133))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__133 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private ETTask PlayRoleCardOpenShowAsync()
		{
			int num = 1;
			CommonTeamEditor commonTeamEditor = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ETTask.CompletedTask;
				default:
					commonTeamEditor = ((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor;
					num = ((commonTeamEditor == null) ? 0 : 2);
					break;
				case 2:
				{
					ETTask[] array = new ETTask[ExprUtility.Add((2018297415), (-2018297411))];
					array[0] = BattleTeamEditorPanel.PlayChildOpenShow((UIBase)(((CommonTeamEditor)(commonTeamEditor)).MySmallRole2));
					array[1] = BattleTeamEditorPanel.PlayChildOpenShow((UIBase)(((CommonTeamEditor)(commonTeamEditor)).MySmallRole3));
					array[2] = BattleTeamEditorPanel.PlayChildOpenShow((UIBase)(((CommonTeamEditor)(commonTeamEditor)).EnemySmallRole2));
					array[3] = BattleTeamEditorPanel.PlayChildOpenShow((UIBase)(((CommonTeamEditor)(commonTeamEditor)).EnemySmallRole3));
					return ETTaskHelper.WaitAll((array));
				}
				}
			}
		}

		private static ETTask PlayChildOpenShow(UIBase child)
		{
			object obj = child?.OwnerGameObject;
						goto __obf_state_949_default;
			__obf_state_949_1:
				if (!((GameObject)(child.OwnerGameObject)).activeInHierarchy)
				{
					goto IL_0028;
				}
				goto __obf_state_949_2;
			__obf_state_949_3:
				return ETTask.CompletedTask;
			__obf_state_949_default:
				if (!(UnityEngine.Object)(obj) == (UnityEngine.Object)(null))
				{
					goto __obf_state_949_1;
				}
				goto IL_0028;
			__obf_state_949_2:
				{
					return ((UIBase)(child)).PlayByAnimEventShow();
				}
			IL_0028:
				goto __obf_state_949_3;


		}

		[AsyncStateMachine(typeof(<PreloadTeamIllustrationsAsync>d__136))]
		private unsafe ETTask PreloadTeamIllustrationsAsync(BattleTeamEditorPageData pageData)
		{
			<PreloadTeamIllustrationsAsync>d__136 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.pageData = pageData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void AddIllustrationIds(List<BattleTeamEditorRoleData> roles, List<int> configIds)
		{
			if (roles == null)
			{
				return;
			}
			BattleTeamEditorRoleData battleTeamEditorRoleData = default;
			int num2 = default;
						goto __obf_state_950_default;
			__obf_state_950_1:
				configIds.Add(battleTeamEditorRoleData.ConfigId);
				goto IL_0045;
			__obf_state_950_6:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_002f;
			__obf_state_950_5:
				if (num2 >= roles.Count)
				{
					return;
				}
				goto __obf_state_950_4;
			__obf_state_950_0:
				if (battleTeamEditorRoleData.ConfigId > 0)
				{
					goto __obf_state_950_1;
				}
				goto IL_0045;
			__obf_state_950_4:
				battleTeamEditorRoleData = roles[num2];
				if (battleTeamEditorRoleData != null)
				{
					goto __obf_state_950_2;
				}
				goto IL_0045;
			__obf_state_950_2:
				if (battleTeamEditorRoleData.IsUnlocked)
				{
					goto __obf_state_950_0;
				}
				goto IL_0045;
			__obf_state_950_default:
				{
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_002f;
				}
			IL_002f:
				goto __obf_state_950_5;
			IL_0045:
				goto __obf_state_950_6;


		}

		[AsyncStateMachine(typeof(<WaitEnemyTeamChange>d__138))]
		private unsafe static ETTask WaitEnemyTeamChange(Scene battleScene, long sequence)
		{
			<WaitEnemyTeamChange>d__138 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.battleScene = battleScene;
			obj.sequence = sequence;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__139))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__139 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RecaptureBlur()
		{
			UIBlur uIBlur = default;
						goto __obf_state_951_default;
			__obf_state_951_2:
				uIBlur = ((GameObject)(OwnerGameObject)).GetComponentInChildren<UIBlur>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				if ((UnityEngine.Object)(uIBlur) != (UnityEngine.Object)(null))
				{
					goto __obf_state_951_1;
				}
				return;
			__obf_state_951_1:
				((UIBlur)(uIBlur)).RecaptureScene();
				return;
			__obf_state_951_default:
				if ((UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_951_2;


		}

		private void Update()
		{
						goto __obf_state_952_default;
			__obf_state_952_1:
				bWaitFirstShow = (byte)(0) != 0;
				((BattleTeamEditorPanel)(this)).TryStartBubbleDialog();
				((BattleTeamEditorPanel)(this)).TryTriggerIntelGuide();
				return;
			__obf_state_952_default:
				if (bFirstShow)
				{
					goto __obf_state_952_0;
				}
				return;
			__obf_state_952_0:
				if (bWaitFirstShow)
				{
					goto __obf_state_952_1;
				}
				return;


		}

		private void CaptureRoleBubbleOrder()
		{
			int num = 6;
			BattleTeamEditorPageData battleTeamEditorPageData = default;
			object obj2 = default;
			BattleTeamEditorTeamData battleTeamEditorTeamData = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
				{
					_roleBubbleOriginalConfigIds.Clear();
					BattleTeamEditorPageData pageData = _pageData;
					if (pageData == null)
					{
						battleTeamEditorPageData = pageData;
						num = 5;
					}
					else
					{
						battleTeamEditorPageData = pageData;
						num = 3;
					}
					break;
				}
				case 2:
					if (obj2 == null)
					{
						return;
					}
					num = 0;
					break;
				case 3:
				{
					BattleTeamEditorTeamData myTeam = battleTeamEditorPageData.MyTeam;
					if (myTeam == null)
					{
						battleTeamEditorTeamData = myTeam;
						num = 4;
					}
					else
					{
						battleTeamEditorTeamData = myTeam;
						num = 1;
					}
					break;
				}
				case 4:
					obj = null;
					goto IL_00a5;
				case 1:
					obj = battleTeamEditorTeamData.Roles;
					goto IL_00a5;
				case 5:
					obj = null;
					goto IL_00a5;
				case 0:
					{
						List<BattleTeamEditorRoleData>.Enumerator enumerator = _pageData.MyTeam.Roles.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									}
									break;
								}
								BattleTeamEditorRoleData current = enumerator.Current;
								_roleBubbleOriginalConfigIds.Add(current.ConfigId);
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_00a5:
					obj2 = obj;
					num = 2;
					break;
				}
			}
		}

		public void DoClosePanel(bool sendTacticChangeEnd = true)
		{
			int num = 0;
			BattleTeamEditorPanelController battleTeamEditorPanelController = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((BattleTeamEditorFlow)(((BattleTeamEditorPanelController)(battleTeamEditorPanelController)).Flow)).DoClose(((sendTacticChangeEnd ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				BattleTeamEditorPanelController battleTeamEditorPanelController2 = ((BattleTeamEditorPanel)(this))._controller;
				if (battleTeamEditorPanelController2 == null)
				{
					battleTeamEditorPanelController = battleTeamEditorPanelController2;
					num = 1;
				}
				else
				{
					battleTeamEditorPanelController = battleTeamEditorPanelController2;
					num = 2;
				}
			}
		}

		private void SetPanelInputEnabled(bool enabled)
		{
			GraphicRaycaster graphicRaycaster = default;
						goto __obf_state_953_default;
			__obf_state_953_2:
				((Behaviour)(graphicRaycaster)).enabled = ((enabled ? ((byte)1) : ((byte)0))) != 0;
				return;
			__obf_state_953_0:
				graphicRaycaster = ((GameObject)(OwnerGameObject)).GetComponent<GraphicRaycaster>();
				if ((UnityEngine.Object)(graphicRaycaster) != (UnityEngine.Object)(null))
				{
					goto __obf_state_953_2;
				}
				return;
			__obf_state_953_default:
				if ((UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_953_0;


		}

		protected override void OnEventBtn_HelpAction()
		{
			((ETTask)(((BattleTeamEditorPanel)(this)).OpenHelpTipsAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OpenHelpTipsAsync>d__146))]
		private unsafe ETTask OpenHelpTipsAsync()
		{
			<OpenHelpTipsAsync>d__146 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void CloseHelpTipsIfOpen()
		{
						goto __obf_state_954_default;
			__obf_state_954_default:
				if (YIUIFramework.Singleton<PanelMgr>.Inst != null)
				{
					goto __obf_state_954_1;
				}
				return;
			__obf_state_954_1:
				if (!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<Panel_SmallTipsPanel>((((byte)(1))) != 0))
				{
					return;
				}
				goto __obf_state_954_2;
			__obf_state_954_2:
				((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel<Panel_SmallTipsPanel>((((byte)(0))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
				return;


		}

		protected override void OnEventBtn_MyTeamDetailAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BattleTeamEditorPanel)(this)).bInStroy)
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<TeamInfoDetailPanel, int, int>((0), (0), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		protected override void OnEventBtn_EnemyTeamDetailAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BattleTeamEditorPanel)(this)).bInStroy)
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<TeamInfoDetailPanel, int, int>((ExprUtility.Xor((-2097817526), (-2097817525))), (ExprUtility.Multiply((-1691519837), (0))), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		protected override void OnEventBtn_StrategyDetailsAction()
		{
			((CommonTeamEditor)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).HideStrategyDetails();
		}

		private void ShowForbidOnStageTip()
		{
			cfg.common.Text text2 = default;
						goto __obf_state_955_default;
			__obf_state_955_default:
				text2 = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((300840));
				if (text2 == null)
				{
					return;
				}
				goto __obf_state_955_0;
			__obf_state_955_0:
				if (string.IsNullOrEmpty(((cfg.common.Text)(text2)).Zh))
				{
					return;
				}
				goto __obf_state_955_1;
			__obf_state_955_1:
				{
					string text = ((cfg.common.Text)(text2)).Zh;
					int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					int num3 = 0;
					TraceRt.ViewEnter((132706739));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}


		}

		private void OnFreashTactic(Evt_FreashTactic evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_deferTeamRefresh)
					{
						return;
					}
					break;
				case 0:
					((BattleTeamEditorPanel)(this)).RefreshFromComponent();
					((BattleTeamEditorPanel)(this)).TryTriggerTacticCounterOkGuide((evt.TeamId));
					return;
				}
				num = 0;
			}
		}

		private void OnTeamSortChange(Evt_TeamSortChange evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_deferTeamRefresh)
					{
						return;
					}
					break;
				case 1:
					((BattleTeamEditorPanel)(this)).RefreshFromComponent();
					return;
				}
				num = 1;
			}
		}

		private void RefreshFromComponent()
		{
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
						goto __obf_state_956_default;
			__obf_state_956_default:
				yIUI_BattleTeamEditorComponent = ((BattleTeamEditorPanel)(this)).ViewComponent;
				if (yIUI_BattleTeamEditorComponent != null)
				{
					goto __obf_state_956_1;
				}
				return;
			__obf_state_956_1:
				((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).RefreshContextData();
				((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).RefreshExplosivePoint();
				_pageData = ((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).ToPageData();
				((CommonTeamEditor)(((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).Refresh((BattleTeamEditorPageData)(_pageData));
				((BattleTeamEditorPanel)(this)).UpdateExplosivePoint((yIUI_BattleTeamEditorComponent.ExplosiveSfID), (yIUI_BattleTeamEditorComponent.NextRound));
				if (_strategyDetailsVisible)
				{
					goto __obf_state_956_2;
				}
				return;
			__obf_state_956_2:
				((ETTask)(((BattleTeamEditorPanel)(this)).ShowStrategyDetailsTips(((_strategyDetailsIsMine ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<PlayEffect>d__155))]
		private Task<double> PlayEffect(string path, double duration = 0.0)
		{
			<PlayEffect>d__155 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder<double>.Create();
			stateMachine.<>4__this = this;
			stateMachine.path = path;
			stateMachine.duration = duration;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private void StopEffect()
		{
			((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).RemoveEffectByKey((string)(effectKey), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void InitExplosivePoint()
		{
			int num = 0;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					yIUI_BattleTeamEditorComponent = ((BattleTeamEditorPanel)(this)).ViewComponent;
					if (yIUI_BattleTeamEditorComponent == null)
					{
						return;
					}
					break;
				case 1:
					((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).RefreshExplosivePoint();
					((BattleTeamEditorPanel)(this)).UpdateExplosivePoint((yIUI_BattleTeamEditorComponent.ExplosiveSfID), (yIUI_BattleTeamEditorComponent.NextRound));
					return;
				}
				num = 1;
			}
		}

		private void UpdateExplosivePoint(int sfID, int nextRound)
		{
			int num = 2;
			PassiveSkill passiveSkill = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ETTask)(((Image)(((BattleTeamEditorPanel)(this)).u_ComImg_Explosive_IconImage)).SetImageSpriteByIconStr((string)(((PassiveSkill)(passiveSkill)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_019d;
				case 6:
				{
					((TMP_Text)(((BattleTeamEditorPanel)(this)).u_ComTxt_ExplosivePoint_1TextMeshProUGUI)).SetText((string)(((PassiveSkill)(passiveSkill)).Name), (((byte)(1))) != 0);
					bool flag = (string.IsNullOrEmpty(((PassiveSkill)(passiveSkill)).Icon) ? 1 : 0) == 0;
					((GameObject)(((UnityEngine.Component)(((BattleTeamEditorPanel)(this)).u_ComImg_Explosive_IconImage)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 0;
						break;
					}
					goto IL_019d;
				}
				case 5:
					((UIStateBinder)(((BattleTeamEditorPanel)(this)).u_ComTitleUIStateBinder)).ApplyState((0));
					return;
				default:
					((TMP_Text)(((BattleTeamEditorPanel)(this)).u_ComTxt_Round_NumTextMeshProUGUI)).SetText((string)(nextRound.ToString()), (((byte)(1))) != 0);
					num = ((sfID == 0) ? 4 : 3);
					break;
				case 3:
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((sfID), (1));
					num = ((passiveSkill != null) ? 6 : 5);
					break;
				case 1:
					((TMP_Text)(((BattleTeamEditorPanel)(this)).u_ComTxt_Explosive_DetailTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(((PassiveSkill)(passiveSkill)).Desc), (((byte)(1))) != 0);
					((UIStateBinder)(((BattleTeamEditorPanel)(this)).u_ComTitleUIStateBinder)).ApplyState((1));
					return;
				case 4:
					{
						((UIStateBinder)(((BattleTeamEditorPanel)(this)).u_ComTitleUIStateBinder)).ApplyState((0));
						return;
					}
					IL_019d:
					num = 1;
					break;
				}
			}
		}

		private Tips_StrategyDetails GetStrategyDetailsTips(bool isMine)
		{
			return (isMine ? 0 : 1) switch
			{
				0 => ((BattleTeamEditorPanel)(this)).MyStrategyDetailsTips, 
				_ => ((BattleTeamEditorPanel)(this)).EnemyStrategyDetailsTips, 
			};
		}

		[AsyncStateMachine(typeof(<InitStrategyDetailsTips>d__160))]
		private unsafe ETTask InitStrategyDetailsTips()
		{
			<InitStrategyDetailsTips>d__160 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowStrategyDetailsTips>d__161))]
		private unsafe ETTask ShowStrategyDetailsTips(bool isMine)
		{
			<ShowStrategyDetailsTips>d__161 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.isMine = isMine;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnStrategyDetailsClosedForGuide()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!bFirstShow)
					{
						return;
					}
					break;
				case 1:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
					{
						Type = (EGuideTriggerType)(4),
						Args = GuideTriggerArgs.ForGuideNotify((7000006), (0))
					};
					TraceRt.ViewEnter((231670205));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_NewbieGuideTrigger));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 1;
			}
		}

		private void TryTriggerIntelGuide()
		{
			int num = 6;
			BattleTeamEditorPageData battleTeamEditorPageData = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = null;
					goto IL_00a7;
				case 4:
					obj2 = battleTeamEditorPageData.MyStrategy;
					goto IL_00a7;
				default:
					if (((BattleTeamEditorPanel)(this)).ViewComponent == null)
					{
						return;
					}
					num = 0;
					break;
				case 0:
				{
					BattleTeamEditorPageData pageData = _pageData;
					if (pageData == null)
					{
						battleTeamEditorPageData = pageData;
						num = 1;
					}
					else
					{
						battleTeamEditorPageData = pageData;
						num = 4;
					}
					break;
				}
				case 2:
					if (!_pageData.MyStrategy.IsCounterLose)
					{
						return;
					}
					num = 3;
					break;
				case 5:
					if (obj != null)
					{
						num = 2;
						break;
					}
					return;
				case 3:
					{
						((BattleTeamEditorPanel)(this)).TryTriggerTacticGuide((ExprUtility.Multiply((-1358246541), (332406483))));
						return;
					}
					IL_00a7:
					obj = obj2;
					num = 5;
					break;
				}
			}
		}

		private void TryTriggerTacticCounterOkGuide(int teamId)
		{
			int num = 0;
			int num2 = default;
			BattleTeamEditorPageData battleTeamEditorPageData = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					if (teamId != num2)
					{
						return;
					}
					num = 3;
					break;
				case 3:
				{
					BattleTeamEditorPageData pageData = _pageData;
					if (pageData == null)
					{
						battleTeamEditorPageData = pageData;
						num = 5;
					}
					else
					{
						battleTeamEditorPageData = pageData;
						num = 2;
					}
					break;
				}
				case 5:
					obj = null;
					goto IL_00bb;
				default:
					num2 = ((BattleTeamEditorPanel)(this)).MyTeamId;
					if (num2 != 0)
					{
						num = 1;
						break;
					}
					return;
				case 6:
					if (obj2 != null)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					if (!_pageData.MyStrategy.IsCounterWin)
					{
						return;
					}
					num = 7;
					break;
				case 2:
					obj = battleTeamEditorPageData.MyStrategy;
					goto IL_00bb;
				case 7:
					{
						((BattleTeamEditorPanel)(this)).TryTriggerTacticGuide((ExprUtility.Xor((1456648221), (1454931927))));
						return;
					}
					IL_00bb:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}

		private void TryTriggerTacticGuide(int guideId)
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
			{
				Type = (EGuideTriggerType)(4),
				Args = GuideTriggerArgs.ForGuideNotify((guideId), (ExprUtility.Multiply((-1691519837), (0))))
			};
			TraceRt.ViewEnter((118222444));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_NewbieGuideTrigger));
			TraceRt.ViewExit();
		}

		private static void ApplyMyStrategyDetailsBlue(Tips_StrategyDetails tips)
		{
			if (tips != null)
			{
				switch (0)
				{
				}
				((Tips_StrategyDetailsBase)(tips)).ApplyStateFlip((Tips_StrategyDetailsBase.EFlip)(0));
			}
		}

		private static void ApplyMyTacticBlue(Item_Tactic item)
		{
			if (item != null)
			{
				switch (0)
				{
				}
				((Item_TacticBase)(item)).ApplyStateFlip((Item_TacticBase.EFlip)(0));
			}
		}

		private void SetStrategyDetailsTipsDragInteractable(Tips_StrategyDetails tips, bool interactable)
		{
			if (tips == null)
			{
				return;
			}
			int num = 12;
			bool flag = default;
			int num2 = default;
			int num3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			bool flag3 = default;
			int num7 = default;
			DragItemSlot dragItemSlot = default;
			bool flag2 = default;
			DragItemSlot[] array = default;
			int num9 = default;
			int num4 = default;
			while (true)
			{
				int num6;
				int num5;
				int num8;
				switch (num)
				{
				case 14:
					flag = num2 < num3;
					num = (interactable ? 8 : 1);
					continue;
				case 15:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle)
					{
						num = 11;
						continue;
					}
					goto IL_005c;
				case 16:
					flag3 = (byte)num7 != 0;
					dragItemSlot.bCanReleaseItem = flag2;
					if ((UnityEngine.Object)(dragItemSlot.curItem) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_01af;
				case 9:
					dragItemSlot = array[num2];
					if (!(UnityEngine.Object)(dragItemSlot) == (UnityEngine.Object)(null))
					{
						num = 14;
						continue;
					}
					goto IL_01af;
				case 5:
					num6 = 0;
					goto IL_02c4;
				case 6:
					num2 += 1;
					goto IL_010a;
				default:
					array = ((Tips_StrategyDetails)(tips)).GetTacticSlots();
					battleWorldSnapshot = YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot();
					if (battleWorldSnapshot != null)
					{
						num = 15;
						continue;
					}
					goto IL_005c;
				case 2:
					flag2 = (byte)num9 != 0;
					num = ((interactable | flag) ? 4 : 13);
					continue;
				case 13:
					num5 = (YIUI_BattleTeamEditorComponentSystem.IsEnemyStrategySlotIntelUnlocked((num2)) ? 1 : 0);
					break;
				case 8:
					num8 = (((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_02d2;
				case 1:
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02d2;
				case 10:
					if (num2 < array.Length)
					{
						num = 9;
						continue;
					}
					return;
				case 3:
					num6 = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRound;
					goto IL_02c4;
				case 4:
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 7:
					num3 = num4;
					num2 = 0;
					goto IL_010a;
				case 0:
					dragItemSlot.curItem.bCanDrag = flag2;
					dragItemSlot.curItem.bCanPress = ((flag2 ? 1 : 0) == 0) & flag3;
					((Behaviour)(dragItemSlot.curItem)).enabled = (((byte)(1))) != 0;
					goto IL_01af;
				case 11:
					{
						if (((BattleWorldSnapshot)(battleWorldSnapshot)).CurRound > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 3;
							continue;
						}
						goto IL_005c;
					}
					IL_02d2:
					num9 = num8;
					num = 2;
					continue;
					IL_005c:
					num = 5;
					continue;
					IL_01af:
					num = 6;
					continue;
					IL_010a:
					num = 10;
					continue;
					IL_02c4:
					num4 = num6;
					num = 7;
					continue;
				}
				num7 = num5;
				num = 16;
			}
		}
	}
}
