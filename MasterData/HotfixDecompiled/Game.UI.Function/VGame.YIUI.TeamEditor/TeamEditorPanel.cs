namespace VGame.YIUI.TeamEditor
{
	[PanelEvent]
	public sealed class TeamEditorPanel : TeamEditorPanelBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass33_0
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
		private struct <ClickCaiCaiZiSpecial_001Button>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamEditorPanel <>4__this;

			private object <>u__1;

			private TaskAwaiter<double> <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamEditorPanel teamEditorPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 0, 
						2 => 3, 
						1 => 10, 
						_ => 11, 
					};
					UIPostProcessComponent uIPostProcessComponent2 = default;
					ETTask eTTask = default;
					TaskAwaiter<double> taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							((UIPostProcessComponent)(uIPostProcessComponent2)).DelVolumeByKey((string)(effectKey));
							goto case 5;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03c6;
						case 10:
							taskAwaiter = <>u__2;
							<>u__2 = default;
							num = (<>1__state = -1);
							goto IL_0077;
						case 6:
						{
							taskAwaiter.GetResult();
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							Evt_ShowPostProcess evt_ShowPostProcess = new Evt_ShowPostProcess
							{
								Duration = teamEditorPanel.guideVolumeTime,
								PathType = (VolumeAssetPathType)5
							};
							TraceRt.ViewEnter((354255907));
							((ET.EventSystem)(eventSystem3)).Publish((Scene)(scene2), (evt_ShowPostProcess));
							TraceRt.ViewExit();
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((1610698511), (299708852))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel<TeamInfoDetailEntrancePanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ExprUtility.Xor((1547091891), (1547086019))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_027b;
						}
						case 9:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
						{
							((ETTask)(eTTask)).GetResult();
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_SpecialAudio evt_SpecialAudio = new Evt_SpecialAudio
							{
								stageType = (CommonState)(0x663CB294 ^ 1715253903),
								signalState = (SignalStateType)ExprUtility.Multiply((-1691519837), (0))
							};
							TraceRt.ViewEnter((378018794));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene), (evt_SpecialAudio));
							TraceRt.ViewExit();
							taskAwaiter = ((TeamEditorPanel)(teamEditorPanel)).PlayEffect((string)(((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0SpecialEndEffect3), (1124146265)).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0077;
						}
						case 5:
							num2 = 1;
							continue;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
						{
							UIPostProcessComponent uIPostProcessComponent = UIPostProcessComponentSystem.Get((Scene)(((Scene)(YIUIComponent.ClientScene)).CurrentScene()));
							if (uIPostProcessComponent == null)
							{
								uIPostProcessComponent2 = uIPostProcessComponent;
								num2 = 5;
							}
							else
							{
								uIPostProcessComponent2 = uIPostProcessComponent;
								num2 = 8;
							}
							continue;
						}
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_027b;
						case 7:
							num = (<>1__state = 1);
							<>u__2 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 1:
							((TeamEditorPanel)(teamEditorPanel)).StopEffect();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_03c6;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								((EventDispatcherComponent)(((Entity)(((Entity)(teamEditorPanel.self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((default));
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene scene = ((Entity)(teamEditorPanel.self)).CurrentScene();
								TraceRt.ViewEnter((483769368));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
								TraceRt.ViewExit();
								break;
							}
							IL_0077:
							num2 = 6;
							continue;
							IL_03c6:
							num2 = 12;
							continue;
							IL_027b:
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
		private struct <ClickCloseBtn>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamEditorPanel <>4__this;

			private TaskAwaiter<double> <>u__1;

			private object <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamEditorPanel teamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 11);
					TaskAwaiter<double> taskAwaiter = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num2 = (teamEditorPanel.bInStroy ? 8 : 3);
							continue;
						case 8:
							if (!teamEditorPanel.bHideClick)
							{
								num2 = 5;
								continue;
							}
							goto IL_0174;
						case 5:
							teamEditorPanel.bHideClick = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							taskAwaiter = ((TeamEditorPanel)(teamEditorPanel)).PlayEffect((string)(((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0SpecialEndEffect4), (1124146265)).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_01ca;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_0174;
						case 7:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__2 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 9);
							continue;
						case 6:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_01ca;
						case 4:
							teamEditorPanel.bHideClick = (byte)(0) != 0;
							break;
						case 9:
							eTTask = (ETTask)<>u__2;
							<>u__2 = null;
							num = (<>1__state = -1);
							goto IL_0168;
						case 2:
						{
							double result = taskAwaiter.GetResult();
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((0x793EE864 ^ 2034146799), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((int)result * (1000)), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0168;
						}
						case 3:
							((TeamEditorPanel)(teamEditorPanel)).DoClosePanel((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30063), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							break;
						case 10:
							{
								num = (<>1__state = 0);
								<>u__1 = taskAwaiter;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
								return;
							}
							IL_01ca:
							num2 = 2;
							continue;
							IL_0168:
							num2 = 1;
							continue;
							IL_0174:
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
		private struct <OnOpen>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TeamEditorPanel <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				TeamEditorPanel teamEditorPanel = <>4__this;
				bool flag;
				try
				{
					int num = 1;
					BattleWorldSnapshot battleWorldSnapshot = default;
					BattleStateComponent battleStateComponent2 = default;
					Scene scene2 = default;
					int num4 = default;
					while (true)
					{
						int num5;
						switch (num)
						{
						case 5:
							num5 = 1;
							goto IL_019b;
						case 4:
							if (!((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle)
							{
								num = 7;
								continue;
							}
							goto IL_011f;
						case 0:
							num5 = (((((BattleStateComponent)(battleStateComponent2)).IsPvpAndNotRecord() ? 1 : 0) == 0) ? 1 : 0);
							goto IL_019b;
						case 6:
						{
							scene2 = ((Entity)(teamEditorPanel.self)).CurrentScene();
							Scene scene3 = scene2;
							TraceRt.ViewEnter((502226907));
							BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene3));
							TraceRt.ViewExit();
							battleWorldSnapshot = battleWorldSnapshot2;
							if (battleWorldSnapshot != null)
							{
								num = 4;
								continue;
							}
							goto IL_011f;
						}
						default:
						{
							BattleStateComponent battleStateComponent = BattleAPI.GetCurrentBattleState((Scene)(YIUIComponent.ClientScene));
							if (battleStateComponent == null)
							{
								battleStateComponent2 = battleStateComponent;
								num = 5;
							}
							else
							{
								battleStateComponent2 = battleStateComponent;
								num = 0;
							}
							continue;
						}
						case 2:
							if (num4 != 0)
							{
								num = 6;
								continue;
							}
							goto IL_011f;
						case 7:
						{
							Scene scene = scene2;
							int num2 = ExprUtility.Multiply((-1691519837), (0));
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((221964141));
							BattleAPI.Pause((Scene)(scene), (((byte)num2)) != 0, (((byte)num3)) != 0);
							TraceRt.ViewExit();
							goto IL_011f;
						}
						case 3:
							{
								((YIUI_TacticHudComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>())).SetLocalTacticChangeStatus((ELocalTacticChangeStatus)(1));
								teamEditorPanel.curResidueTime = -882248573;
								((TeamEditorPanel)(teamEditorPanel)).StartTimeoutCountDown();
								flag = (byte)(1) != 0;
								break;
							}
							IL_019b:
							num4 = num5;
							num = 2;
							continue;
							IL_011f:
							num = 3;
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
		private struct <PlayEffect>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<double> <>t__builder;

			public TeamEditorPanel <>4__this;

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
				TeamEditorPanel teamEditorPanel = <>4__this;
				double expiredTime;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 0:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0084;
						default:
						{
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							<transform>5__2 = teamEditorPanel.OwnerRectTransform;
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
							TraceRt.ViewEnter((293148888));
							ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ShowFx));
							TraceRt.ViewExit();
							awaiter = ((ETTask)(eTTask)).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0084;
						}
						case 3:
							{
								((ETTask)(awaiter)).GetResult();
								((Transform)(((GameObject)(<fxInfo>5__3.go)).transform)).SetParent((Transform)(<transform>5__2));
								YIUIFramework.GameObjectExtensions.SetLayerRecursively((GameObject)(<fxInfo>5__3.go), (LayerMask.NameToLayer((string)("UI"))));
								expiredTime = <fxInfo>5__3.expiredTime;
								break;
							}
							IL_0084:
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
		private struct <StartBubble>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CBattleBubbleDialogue bbd;

			public TeamEditorPanel <>4__this;

			private <>c__DisplayClass33_0 <>8__1;

			private object <>u__1;

			private TaskAwaiter<double> <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamEditorPanel teamEditorPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						3 => 23, 
						7 => 11, 
						6 => 10, 
						5 => 50, 
						2 => 3, 
						4 => 12, 
						1 => 27, 
						8 => 36, 
						0 => 15, 
						9 => 48, 
						_ => 34, 
					};
					ETTask eTTask = default;
					TaskAwaiter<double> taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 14:
							((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((teamEditorPanel.gameSndInstance), (((byte)(1))) != 0);
							teamEditorPanel.gameSndInstance = (ulong)ExprUtility.Multiply((-1691519837), (0));
							goto IL_084a;
						case 36:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0e67;
						case 32:
							if (!string.IsNullOrWhiteSpace(((CBattleBubbleDialogue)(<>8__1.bbd)).WwiseID))
							{
								num2 = 45;
								continue;
							}
							goto IL_0548;
						case 26:
							((ETTask)(eTTask)).GetResult();
							goto IL_04d4;
						case 43:
							((ETTask)(eTTask)).GetResult();
							goto IL_0adf;
						case 45:
							teamEditorPanel.gameSndInstance = ((VGameAudioManager)(VGameAudioManager.Instance)).PlayVoice((string)(((CBattleBubbleDialogue)(<>8__1.bbd)).WwiseID), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null));
							goto IL_0548;
						case 9:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 17:
						{
							teamEditorPanel.bInStroy |= ((CBattleBubbleDialogue)(<>8__1.bbd)).NotInterrupted;
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene2 = ((Entity)(teamEditorPanel.self)).ClientScene();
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
							TraceRt.ViewEnter((383643204));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene2), (evt_FacePopup_Check));
							TraceRt.ViewExit();
							break;
						}
						case 42:
							((ETTask)(eTTask)).GetResult();
							goto IL_0622;
						case 5:
							taskAwaiter = ((TeamEditorPanel)(teamEditorPanel)).PlayEffect((string)(((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0SpecialEndEffect1), (1124146265)).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 35;
								continue;
							}
							goto IL_0a11;
						case 2:
							((TMP_Text)(((TeamEditorPanelBase)(teamEditorPanel)).u_ComTxt_ChatTextMeshProUGUI)).SetText((string)(Lang.GetText((((CBattleBubbleDialogue)(<>8__1.bbd)).Text), (((byte)(0))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							eTTask = ((ETTask)(((Animator)(((TeamEditorPanelBase)(teamEditorPanel)).u_ComTeamMemberItemAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_Chat_Show"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_109f;
						default:
						{
							<>8__1 = new <>c__DisplayClass33_0();
							<>8__1.bbd = bbd;
							battleTarget battleTarget2 = ((CBattleBubbleDialogue)(<>8__1.bbd)).Target;
							num2 = ExprUtility.Subtract(((int)battleTarget2), (4)) switch
							{
								2 => 17, 
								1 => 20, 
								0 => 49, 
								_ => 38, 
							};
							continue;
						}
						case 30:
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((new Evt_BattleBubbleFinish
							{
								BubbleId = ((CBattleBubbleDialogue)(<>8__1.bbd)).ID
							}));
							break;
						case 33:
							((ETTask)(eTTask)).GetResult();
							teamEditorPanel.bShowSecondEff = (byte)(1) != 0;
							goto IL_05c5;
						case 49:
							teamEditorPanel.bInStroy |= ((CBattleBubbleDialogue)(<>8__1.bbd)).NotInterrupted;
							if (!teamEditorPanel.bShowSecondEff)
							{
								num2 = 4;
								continue;
							}
							goto IL_05c5;
						case 0:
							if (((TeamEditorPanel)(teamEditorPanel)).IsNewbieExitRound((CBattleBubbleDialogue)(<>8__1.bbd)))
							{
								num2 = 5;
								continue;
							}
							goto IL_01c9;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01bd;
						case 41:
							if (((CBattleBubbleDialogue)(<>8__1.bbd)).Text != 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_0622;
						case 7:
							num = (<>1__state = 7);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 51:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((Animator)(((TeamEditorPanelBase)(teamEditorPanel)).u_ComTeamEditorPanelAnimator)).PlayAndWaitAnimation((Animator.StringToHash((string)("UI_Btn_Blue_Loop"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0e05;
						case 16:
							if (((CBattleBubbleDialogue)(<>8__1.bbd)).DelayTime > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 18;
								continue;
							}
							goto IL_0adf;
						case 19:
							num = (<>1__state = 8);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							num = (<>1__state = 5);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 31:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 46:
							num = (<>1__state = 2);
							<>u__2 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 44:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							if (teamEditorPanel.gameSndInstance != 0L)
							{
								num2 = 28;
								continue;
							}
							goto IL_032c;
						case 23:
							taskAwaiter = <>u__2;
							<>u__2 = default;
							num = (<>1__state = -1);
							goto IL_0a5f;
						case 38:
							if (((CBattleBubbleDialogue)(<>8__1.bbd)).BattleID == newbieDungeonID)
							{
								num2 = 0;
								continue;
							}
							goto IL_01c9;
						case 24:
							((ETTask)(eTTask)).GetResult();
							((Behaviour)(((TeamEditorPanelBase)(teamEditorPanel)).u_ComBigBtn_HackAnimator)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((new Evt_BattleBubbleFinish
							{
								BubbleId = ((CBattleBubbleDialogue)(<>8__1.bbd)).ID
							}));
							break;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0df9;
						case 4:
							taskAwaiter = ((TeamEditorPanel)(teamEditorPanel)).PlayEffect((string)(((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0SpecialEndEffect2), (1124146265)).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 46;
								continue;
							}
							goto IL_0beb;
						case 25:
							num = (<>1__state = 3);
							<>u__2 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 29:
							((ETTask)(eTTask)).GetResult();
							if (((CBattleBubbleDialogue)(<>8__1.bbd)).Text != 0)
							{
								num2 = 37;
								continue;
							}
							goto IL_04d4;
						case 18:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ExprUtility.Multiply((((CBattleBubbleDialogue)(<>8__1.bbd)).DelayTime), (ExprUtility.Multiply((654786763), (-1431824712))))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 22;
								continue;
							}
							goto IL_01bd;
						case 21:
						{
							taskAwaiter.GetResult();
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene3 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							Evt_ShowPostProcess evt_ShowPostProcess2 = new Evt_ShowPostProcess
							{
								Duration = teamEditorPanel.guideVolumeTime,
								PathType = (VolumeAssetPathType)3
							};
							TraceRt.ViewEnter((0x46C4AB65 ^ 1428745623));
							((ET.EventSystem)(eventSystem3)).Publish((Scene)(scene3), (evt_ShowPostProcess2));
							TraceRt.ViewExit();
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30090), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							goto IL_01c9;
						}
						case 8:
						{
							taskAwaiter.GetResult();
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							Evt_ShowPostProcess evt_ShowPostProcess = new Evt_ShowPostProcess
							{
								Duration = (FP)(ExprUtility.Multiply((-1691519837), (0))),
								PathType = (VolumeAssetPathType)(4),
								Params = 
								{
									Key = effectKey
								}
							};
							TraceRt.ViewEnter((350646107));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowPostProcess));
							TraceRt.ViewExit();
							((GameObject)(((UnityEngine.Component)(((TeamEditorPanelBase)(teamEditorPanel)).u_ComExtraRootRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30090), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
							eTTask = ((ETTask)(((Animator)(((TeamEditorPanelBase)(teamEditorPanel)).u_ComTeamMemberItemAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Black_Show"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 31;
								continue;
							}
							goto IL_0df9;
						}
						case 47:
							taskAwaiter.GetResult();
							taskAwaiter = ((TeamEditorPanel)(teamEditorPanel)).PlayEffect((string)(((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0SpecialEndEffect4), (1124146265)).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 25;
								continue;
							}
							goto IL_0a5f;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0862;
						case 35:
							num = (<>1__state = 9);
							<>u__2 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04c8;
						case 1:
							if (teamEditorPanel.gameSndInstance != 0L)
							{
								num2 = 14;
								continue;
							}
							goto IL_084a;
						case 27:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0e05;
						case 50:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_109f;
						case 48:
							taskAwaiter = <>u__2;
							<>u__2 = default;
							num = (<>1__state = -1);
							goto IL_0a11;
						case 22:
							num = (<>1__state = 6);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 37:
							eTTask = ((ETTask)(((Animator)(((TeamEditorPanelBase)(teamEditorPanel)).u_ComTeamMemberItemAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_Chat_Hide"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_0e67;
						case 39:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((Mathf.CeilToInt((ExprUtility.Multiply((((CBattleBubbleDialogue)(<>8__1.bbd)).Time), (ExprUtility.Multiply((654786763), (-1431824712))))))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0862;
						case 28:
							((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((teamEditorPanel.gameSndInstance), (((byte)(1))) != 0);
							teamEditorPanel.gameSndInstance = (ulong)(0);
							goto IL_032c;
						case 3:
							taskAwaiter = <>u__2;
							<>u__2 = default;
							num = (<>1__state = -1);
							goto IL_0beb;
						case 20:
							teamEditorPanel.bInStroy |= ((CBattleBubbleDialogue)(<>8__1.bbd)).NotInterrupted;
							((Behaviour)(((TeamEditorPanelBase)(teamEditorPanel)).u_ComBigBtn_HackAnimator)).enabled = (((byte)(0))) != 0;
							eTTask = ((ETTask)(((Animator)(((TeamEditorPanelBase)(teamEditorPanel)).u_ComTeamEditorPanelAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_Btn_Blue"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 44;
								continue;
							}
							goto IL_04c8;
						case 40:
							{
								List<Item_TeamMember>.Enumerator enumerator = teamEditorPanel.self.TeamMember.GetEnumerator();
								try
								{
									while (true)
									{
										IL_119f:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (enumerator.MoveNext())
												{
													num2 = 1;
													continue;
												}
												goto end_IL_118e;
											}
											((ETTask)(((Item_TeamMember)(enumerator.Current)).TryStartBubble((CBattleBubbleDialogue)(<>8__1.bbd), (TeamEditorPanel)(teamEditorPanel)))).Coroutine();
											goto IL_119f;
											continue;
											end_IL_118e:
											break;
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
												goto IL_120a;
											}
											break;
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_120a:
										num2 = 0;
									}
								}
								break;
							}
							IL_0a11:
							num2 = 21;
							continue;
							IL_04c8:
							num2 = 51;
							continue;
							IL_0862:
							num2 = 29;
							continue;
							IL_0622:
							num2 = 16;
							continue;
							IL_0beb:
							num2 = 47;
							continue;
							IL_0df9:
							num2 = 33;
							continue;
							IL_0adf:
							num2 = 6;
							continue;
							IL_0a5f:
							num2 = 8;
							continue;
							IL_032c:
							num2 = 32;
							continue;
							IL_04d4:
							num2 = 1;
							continue;
							IL_0e05:
							num2 = 24;
							continue;
							IL_084a:
							num2 = 30;
							continue;
							IL_01bd:
							num2 = 43;
							continue;
							IL_0548:
							num2 = 39;
							continue;
							IL_01c9:
							num2 = 40;
							continue;
							IL_05c5:
							num2 = 41;
							continue;
							IL_0e67:
							num2 = 26;
							continue;
							IL_109f:
							num2 = 42;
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

		private YIUI_TeamEditorComponent self;

		public ulong gameSndInstance;

		public bool bInStroy;

		private Dictionary<int, bool> bubbleIsNewbieExitRound = new Dictionary<int, bool>();

		private static float hackDuration = -1492999995;

		private static int newbieDungeonID;

		private FP guideVolumeTime = (FP)(148753800);

		private static string effectKey = "TeamEditor";

		private bool isClosing;

		private bool bShowSecondEff;

		private bool bHideClick;

		private const string CloseBtnCountDownFormat = "{0}";

		private const string CloseBtnHintFormat = "对手已完成战术调整，{0}秒后强制开始回合";

		private int _closeCountDownId = -1;

		private bool _pauseCountDownTriggered;

		private const string TimeoutHintFormat = "战术调整超时，{0}秒后强制开始回合";

		private int _timeoutCountDownId = -1;

		private bool _isClosing;

		private double curResidueTime;

		private bool TryMyTeam(out BattleWorldSnapshot snapshot, out BattleWorldTeam team)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
					num2 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((((BattleWorldSnapshot)(snapshot)).MyTeamId));
					num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 3 : 4);
					continue;
				case 3:
					return (byte)(0) != 0;
				case 4:
					team = ((BattleWorldSnapshot)(snapshot)).TeamAt((num2));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				Scene scene = ((Entity)(self)).CurrentScene();
				TraceRt.ViewEnter((282466892));
				BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
				TraceRt.ViewExit();
				snapshot = battleWorldSnapshot;
				team = default;
				num = ((snapshot == null) ? 2 : 0);
			}
		}

		protected unsafe override void Initialize()
		{
			int num = 7;
			int num2 = default;
			int num12 = default;
			int num17 = default;
			DragItemGroup dragItemGroup = default;
			int num4 = default;
			int num5 = default;
			int num6 = default;
			BattleWorldTeam battleWorldTeam = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num10 = default;
			int num14 = default;
			DragItemGroup dragItemGroup2 = default;
			int num8 = default;
			int num9 = default;
			while (true)
			{
				int num7;
				int num16;
				int num13;
				int num15;
				switch (num)
				{
				case 1:
					num = ((num2 >= num12) ? 2 : 14);
					continue;
				case 11:
					num12 = num17;
					((YIUI_TeamEditorComponent)(self)).ResizeUIItems(ref self.TacticOnStageSlot, (num12));
					dragItemGroup = ((TeamEditorPanelBase)(this)).u_ComRT_CoreRootDragItemGroup;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0249;
				case 10:
				{
					int num3 = num4;
					num5 = num6;
					if (num3 == 0)
					{
						num = 3;
						continue;
					}
					num7 = battleWorldTeam.TeamId;
					goto IL_0750;
				}
				case 14:
				{
					Transform transform = ((GameObject)(GameObjectPoolHelper.GetObjectFromPool((string)("VGameUI/Common/Tactic/Prefabs/TacticOnStageSlotView.prefab"), (((byte)(1))) != 0, (5)))).transform;
					((Transform)(transform)).SetParent((Transform)(((TeamEditorPanelBase)(this)).u_ComRT_TacticRootRectTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Transform)(transform)).SetSiblingIndex((num2));
					UIViewContainer<Item_TacticOnStageSlot, TacticOnStageSlotView>.SetView((Item_TacticOnStageSlot)(self.TacticOnStageSlot[num2]), (TacticOnStageSlotView)(YIUIFactory.GetOrCreateCommon<TacticOnStageSlotView>((GameObject)(((UnityEngine.Component)(transform)).gameObject))));
					((Item_TacticOnStageSlot)(self.TacticOnStageSlot[num2])).SetData((num2), (DragItemGroup)(dragItemGroup), (RectTransform)(((Graphic)(((TeamEditorPanelBase)(this)).u_ComW_TeamTacticImage)).rectTransform));
					num2 += 1;
					goto IL_0249;
				}
				case 9:
					num16 = ((BattleWorldSnapshot)(battleWorldSnapshot)).RoundTotal;
					goto IL_075e;
				case 8:
					num = ((num10 < num5) ? 5 : 13);
					continue;
				case 3:
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0750;
				case 4:
					num13 = num14;
					num15 = 0;
					goto IL_0740;
				case 0:
					num16 = 0;
					goto IL_075e;
				case 12:
					num13 = num14;
					num15 = battleWorldTeam.MemberCount;
					goto IL_0740;
				case 13:
					self.curDragTactic = null;
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_FreashTactic>)(new Action<Evt_FreashTactic>(OnFreashTactic)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_BattleBubbleFinish>)(new Action<Evt_BattleBubbleFinish>(OnBattleBubbleFinish)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((UnityEngine.UI.LoopScrollRect)(((TeamEditorPanelBase)(this)).u_ComW_BackUpLoopVerticalScrollRect)).AddItemRefreshListener((Action<Transform, int>)(new Action<Transform, int>(OnBackUpItemRefresh)));
					self.recycleSlot = ((TeamEditorPanelBase)(this)).u_ComRT_RecycleSlotDragItemSlot;
					self.recycleSlot.bCanReleaseItem = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((UnityEventBase)(((DragItemSlot)(self.recycleSlot)).OnItemReleaseInRange)).RemoveAllListeners();
					num = ((battleWorldSnapshot == null) ? 0 : 9);
					continue;
				case 5:
				{
					Transform transform2 = ((GameObject)(GameObjectPoolHelper.GetObjectFromPool((string)("VGameUI/Common/TeamMember/Prefabs/TeamMemberSlotItem.prefab"), (((byte)(1))) != 0, (4)))).transform;
					TeamMemberSlotItem teamMemberSlotItem = YIUIFactory.CreateCommon<TeamMemberSlotItem>((GameObject)(((UnityEngine.Component)(transform2)).gameObject));
					UIViewContainer<Item_TeamMemberSlot, TeamMemberSlotItem>.SetView((Item_TeamMemberSlot)(self.TeamMemberSlot[num10]), (TeamMemberSlotItem)(teamMemberSlotItem));
					((Transform)(transform2)).SetParent((Transform)(((TeamEditorPanelBase)(this)).u_ComRT_TeamGroupRectTransform), (((byte)(0))) != 0);
					((Transform)(transform2)).SetSiblingIndex((num10));
					DragItem dragItem = ((Item_TeamMemberSlot)(self.TeamMemberSlot[num10])).SetData((DragItemGroup)(dragItemGroup2));
					TeamMemberItem teamMemberItem = YIUIFactory.CreateCommon<TeamMemberItem>((GameObject)(((UnityEngine.Component)(dragItem)).gameObject));
					UIViewContainer<Item_TeamMember, TeamMemberItem>.SetView((Item_TeamMember)(self.TeamMember[num10]), (TeamMemberItem)(teamMemberItem));
					self.TeamMemberDic.Add(dragItem, self.TeamMember[num10]);
					((UnityEvent<DragItem>)(((DragItem)(dragItem)).OnReleaseToPool)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(self.TeamMemberReleaseToPool)));
					int num11 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (num10));
					((Item_TeamMember)(self.TeamMember[num10])).SetData((num8), (num11), (RectTransform)(((TeamEditorPanelBase)(this)).u_ComRT_TeamGroupRectTransform), (Item_TeamMemberSlot)(self.TeamMemberSlot[num10]));
					((UnityEventBase)(((DragItem)(dragItem)).OnPointUp)).RemoveAllListeners();
					((UnityEvent<DragItem>)(((DragItem)(dragItem)).OnPointUp)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(self.OnTeamMemberPointUp)));
					((Item_TeamMemberSlot)(self.TeamMemberSlot[num10])).CreateBackUp((GameObject)(((Item_TeamMember)(self.TeamMember[num10])).GetGo()));
					((Item_TeamMember)(self.TeamMember[num10])).ReSetBubble();
					num10 += 1;
					goto IL_01f8;
				}
				case 6:
					num8 = num9;
					((YIUI_TeamEditorComponent)(self)).ResizeUIItems(ref self.TeamMemberSlot, (num5));
					((YIUI_TeamEditorComponent)(self)).ResizeUIItems(ref self.TeamMember, (num5));
					num10 = 0;
					goto IL_01f8;
				case 2:
					{
						LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((TeamEditorPanelBase)(this)).u_ComRT_TacticRootRectTransform));
						self.animeCnt = 0;
						self.OnTacticDragStartAcion = OnTacticDragStart;
						((UnityEngine.Events.UnityEvent)(((Button)(((TeamEditorPanelBase)(this)).u_ComW_CloseBtnButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickCloseBtn)));
						((UnityEngine.Events.UnityEvent)(((Button)(((TeamEditorPanelBase)(this)).u_ComBigBtn_HackYIUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickCaiCaiZiSpecial_001Button)));
						((GameObject)(((UnityEngine.Component)(((TeamEditorPanelBase)(this)).u_ComCountDownHintRectTransform)).gameObject)).Active((((byte)(0))) != 0);
						newbieDungeonID = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0DungeonID;
						isClosing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						bShowSecondEff = (byte)(0) != 0;
						return;
					}
					IL_01f8:
					num = 8;
					continue;
					IL_0249:
					num = 1;
					continue;
					IL_0740:
					num6 = num15;
					num4 = num13;
					num = 10;
					continue;
					IL_0750:
					num9 = num7;
					num = 6;
					continue;
					IL_075e:
					num17 = num16;
					num = 11;
					continue;
				}
				YIUIComponent instance = YIUIComponent.Instance;
				TraceRt.ViewEnter((187571184));
				YIUI_TeamEditorComponent yIUI_TeamEditorComponent = ((Entity)(instance)).GetOrAddComponent<YIUI_TeamEditorComponent>();
				TraceRt.ViewExit();
				self = yIUI_TeamEditorComponent;
				UIViewContainer<YIUI_TeamEditorComponent, TeamEditorPanel>.SetView((YIUI_TeamEditorComponent)(self), (TeamEditorPanel)(this));
				((TMP_Text)(((TeamEditorPanelBase)(this)).u_ComTxt_countdownTextMeshProUGUI)).text = (string)("");
				((GameObject)(((UnityEngine.Component)(((TeamEditorPanelBase)(this)).u_ComExtraRootRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				self.bWaitFirstShow = (byte)(1) != 0;
				self.bFirstShow = (byte)(0) != 0;
				((CanvasGroup)(((TeamEditorPanelBase)(this)).u_ComW_TeamRootCanvasGroup)).alpha = (1913848805);
				((CanvasGroup)(((TeamEditorPanelBase)(this)).u_ComW_BackUpSlotCanvasGroup)).alpha = (1913848805);
				((CanvasGroup)(((TeamEditorPanelBase)(this)).u_ComW_TeamTacticCanvasGroup)).alpha = (1913848805);
				dragItemGroup2 = ((UnityEngine.Component)(((TeamEditorPanelBase)(this)).u_ComRT_TeamViewportRectTransform)).GetComponent<DragItemGroup>();
				bool flag = ((TeamEditorPanel)(this)).TryMyTeam(out battleWorldSnapshot, out battleWorldTeam);
				if (!flag)
				{
					num14 = (flag ? 1 : 0);
					num = 4;
				}
				else
				{
					num14 = (flag ? 1 : 0);
					num = 12;
				}
			}
		}

		public unsafe void FreashBackUpTactic()
		{
			int num = 5;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleWorldTeam battleWorldTeam = default;
			int num3 = default;
			float num4 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (self.bWaitFirstShow)
					{
						num = 2;
						break;
					}
					goto IL_0115;
				default:
					num2 = 0;
					if (((TeamEditorPanel)(this)).TryMyTeam(out battleWorldSnapshot, out battleWorldTeam))
					{
						num = 4;
						break;
					}
					goto IL_0121;
				case 1:
					((GameObject)(((UnityEngine.Component)(((TeamEditorPanelBase)(this)).u_ComEmptyListRectTransform)).gameObject)).SetActive((((num2 == 0) ? ((byte)1) : ((byte)0))) != 0);
					((YIUI_TeamEditorComponent)(self)).AddUIScrollItems(ref self.TacticBackUpDict, (num2));
					((TeamEditorPanelBase)(this)).u_ComW_BackUpLoopVerticalScrollRect.totalCount = num2;
					num = ((num3 >= num2) ? 6 : 0);
					break;
				case 2:
					self.bFirstShow = (byte)(1) != 0;
					goto IL_0115;
				case 7:
					num3 = ((UnityEngine.UI.LoopScrollRectBase)(((TeamEditorPanelBase)(this)).u_ComW_BackUpLoopVerticalScrollRect)).GetFirstItem(out num4);
					if (num2 == 0)
					{
						num = 3;
						break;
					}
					goto IL_0115;
				case 4:
					num2 = battleWorldTeam.BackUpTacticCount;
					goto IL_0121;
				case 0:
					((UnityEngine.UI.LoopScrollRectBase)(((TeamEditorPanelBase)(this)).u_ComW_BackUpLoopVerticalScrollRect)).RefillCells((num3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (num4));
					return;
				case 6:
					{
						((UnityEngine.UI.LoopScrollRectBase)(((TeamEditorPanelBase)(this)).u_ComW_BackUpLoopVerticalScrollRect)).RefillCells((num2), (((byte)(0))) != 0, (1913848805));
						return;
					}
					IL_0115:
					num = 1;
					break;
					IL_0121:
					num = 7;
					break;
				}
			}
		}

		public void OnClickCloseBtn()
		{
			((ETTask)(((TeamEditorPanel)(this)).ClickCloseBtn())).Coroutine();
		}

		[AsyncStateMachine(typeof(<ClickCloseBtn>d__15))]
		private unsafe ETTask ClickCloseBtn()
		{
			<ClickCloseBtn>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnClickCaiCaiZiSpecial_001Button()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (isClosing)
					{
						return;
					}
					break;
				case 1:
					isClosing = (byte)(1) != 0;
					((ETTask)(((TeamEditorPanel)(this)).ClickCaiCaiZiSpecial_001Button())).Coroutine();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<ClickCaiCaiZiSpecial_001Button>d__17))]
		private unsafe ETTask ClickCaiCaiZiSpecial_001Button()
		{
			<ClickCaiCaiZiSpecial_001Button>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayEffect>d__18))]
		private Task<double> PlayEffect(string path, double duration = 0.0)
		{
			<PlayEffect>d__18 stateMachine = default;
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
			((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).RemoveEffectByKey((string)(effectKey), (0), (((byte)(0))) != 0);
		}

		public void DoClosePanel(bool sendTacticChangeEnd = true)
		{
			int num = 1;
			KeyValuePair<int, Item_TacticSlot> current = default;
			Item_TacticSlot value = default;
			Item_TacticSlot value2 = default;
			KeyValuePair<int, Item_TacticSlot> current2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					YIUI_TacticHudComponent yIUI_TacticHudComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>();
					((YIUI_TacticHudComponent)(yIUI_TacticHudComponent)).SetLocalTacticChangeStatus((ELocalTacticChangeStatus)(2));
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					Evt_ChangeTacticEnd evt_ChangeTacticEnd = new Evt_ChangeTacticEnd
					{
						ChangeType = yIUI_TacticHudComponent.TacticChangeType,
						sendMsg = ((byte)(1) != 0)
					};
					TraceRt.ViewEnter((433746466));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ChangeTacticEnd));
					TraceRt.ViewExit();
					goto IL_00df;
				}
				default:
					_isClosing = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					if (sendTacticChangeEnd)
					{
						num = 2;
						break;
					}
					goto IL_00df;
				case 0:
					{
						((TeamEditorPanel)(this)).StopCloseCountDown();
						((TeamEditorPanel)(this)).StopTimeoutCountDown();
						self.animeCnt = 0;
						((VGameAudioManager)(VGameAudioManager.Instance)).PlayBtnClick();
						int num2 = self.TacticBackUpDict.Count;
						Dictionary<int, Item_TacticSlot>.Enumerator enumerator = self.TacticBackUpDict.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01ac:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0159;
										}
										num = 0;
										continue;
									default:
										current = enumerator.Current;
										value = current.Value;
										if (((Item_TacticSlot)(value)).GetView() != null)
										{
											num = 5;
											continue;
										}
										break;
									case 2:
										if (current.Key < num2)
										{
											num = 3;
											continue;
										}
										break;
									case 3:
										num2 = current.Key;
										break;
									case 5:
										if ((UnityEngine.Object)(((Item_TacticSlot)(value)).GetView().OwnerRectTransform) != (UnityEngine.Object)(null))
										{
											num = 4;
											continue;
										}
										break;
									case 4:
										if (((Item_TacticSlot)(value)).NeedExitAnime())
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_01ac;
									continue;
									end_IL_0159:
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
						switch (0)
						{
						default:
							enumerator = self.TacticBackUpDict.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0385:
									num = 4;
									while (true)
									{
										switch (num)
										{
										case 2:
											if (((Item_TacticSlot)(value2)).ExitAnime((self.TacticBackUpDict.Count), (current2.Key), (num2), (UnityAction)(new UnityAction(self.OnExitAnimeEnd)), (RectTransform)(((TeamEditorPanelBase)(this)).u_ComRT_RIghtRectTransform)))
											{
												num = 1;
												continue;
											}
											break;
										case 3:
											if ((UnityEngine.Object)(((Item_TacticSlot)(value2)).GetView().OwnerRectTransform) != (UnityEngine.Object)(null))
											{
												num = 2;
												continue;
											}
											break;
										default:
											current2 = enumerator.Current;
											value2 = current2.Value;
											if (((Item_TacticSlot)(value2)).GetView() != null)
											{
												num = 3;
												continue;
											}
											break;
										case 4:
											if (!enumerator.MoveNext())
											{
												goto end_IL_0295;
											}
											num = 0;
											continue;
										case 1:
										{
											YIUI_TeamEditorComponent yIUI_TeamEditorComponent = self;
											yIUI_TeamEditorComponent.animeCnt = ExprUtility.Add((yIUI_TeamEditorComponent.animeCnt), (1));
											break;
										}
										}
										goto IL_0385;
										continue;
										end_IL_0295:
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
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 6:
									num = ((num3 < 0) ? 8 : 9);
									break;
								case 0:
									self.animeCnt += 1;
									goto IL_0567;
								case 5:
									self.animeCnt += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_0517;
								case 2:
									if (((Item_TeamMember)(self.TeamMember[num4])).ExitAnime((num4), (UnityAction)(new UnityAction(self.OnExitAnimeEnd)), (RectTransform)(((TeamEditorPanelBase)(this)).u_ComRT_LeftRectTransform)))
									{
										num = 5;
										break;
									}
									goto IL_0517;
								case 8:
									num4 = 0;
									goto IL_04ff;
								case 10:
									num4 += 1;
									goto IL_04ff;
								case 3:
									num3 -= 1;
									goto IL_0418;
								default:
									num3 = self.TacticOnStageSlot.Count - (1);
									goto IL_0418;
								case 7:
									num = ((num4 >= self.TeamMember.Count) ? 4 : 2);
									break;
								case 9:
									if (((Item_TacticOnStageSlot)(self.TacticOnStageSlot[num3])).ExitAnime((num3), (UnityAction)(new UnityAction(self.OnExitAnimeEnd)), (RectTransform)(((TeamEditorPanelBase)(this)).u_ComRT_LeftRectTransform)))
									{
										num = 0;
										break;
									}
									goto IL_0567;
								case 4:
									{
										((UIDOTweenEx)(((TeamEditorPanelBase)(this)).u_ComUI_TeamEditorUIDOTweenEx)).RegisterCompleteEvent((string)("OnExit"), (UnityAction)(new UnityAction(self.OnExitAnimeEnd)), (((byte)(1))) != 0);
										((UIDOTweenEx)(((TeamEditorPanelBase)(this)).u_ComUI_TeamEditorUIDOTweenEx)).PlayAnime((string)("OnExit"), (943836882), (1913848805));
										self.animeCnt += 1;
										((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((774597750), (774589275))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
										((GameObject)(((UnityEngine.Component)(((TeamEditorPanelBase)(this)).u_ComRT_EmptyCoverRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
										return;
									}
									IL_0517:
									num = 10;
									break;
									IL_0567:
									num = 3;
									break;
									IL_0418:
									num = 6;
									break;
									IL_04ff:
									num = 7;
									break;
								}
							}
						}
					}
					IL_00df:
					num = 0;
					break;
				}
			}
		}

		public void OnFreashTactic(Evt_FreashTactic argv)
		{
						goto __obf_state_179_default;
			__obf_state_179_1:
				((GameObject)(((UnityEngine.Component)(((TeamEditorPanelBase)(this)).u_ComRT_EmptyCoverRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_001a;
			__obf_state_179_default:
				if (self.animeCnt <= 0)
				{
					goto __obf_state_179_1;
				}
				goto IL_001a;
			__obf_state_179_2:
				{
					((TeamEditorPanel)(this)).FreashBackUpTactic();
					((YIUI_TeamEditorComponent)(self)).FreashTeamTactic();
					return;
				}
			IL_001a:
				goto __obf_state_179_2;


		}

		public unsafe void OnBackUpItemRefresh(Transform transform, int index)
		{
			switch (0)
			{
			default:
			{
				Item_TacticSlot item_TacticSlot = self.TacticBackUpDict[index];
				TacticSlotView tacticSlotView = YIUIFactory.GetOrCreateCommon<TacticSlotView>((GameObject)(((UnityEngine.Component)(transform)).gameObject));
				UIViewContainer<Item_TacticSlot, TacticSlotView>.SetView((Item_TacticSlot)(item_TacticSlot), (TacticSlotView)(tacticSlotView));
				Dictionary<int, Item_TacticSlot>.ValueCollection.Enumerator enumerator = self.TacticBackUpDict.Values.GetEnumerator();
				int num;
				try
				{
					Item_TacticSlot current = default;
					while (true)
					{
						IL_0100:
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								if ((UnityEngine.Object)(((Item_TacticSlot)(current)).GetView().OwnerRectTransform) == (UnityEngine.Object)(transform))
								{
									num = 3;
									continue;
								}
								break;
							case 0:
								UIViewContainer<Item_TacticSlot, TacticSlotView>.Remove((Item_TacticSlot)(item_TacticSlot));
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0074;
								}
								num = 4;
								continue;
							default:
								current = enumerator.Current;
								if (((Item_TacticSlot)(current)).GetView() != null)
								{
									num = 1;
									continue;
								}
								break;
							case 3:
								if (current != item_TacticSlot)
								{
									num = 0;
									continue;
								}
								break;
							}
							goto IL_0100;
							continue;
							end_IL_0074:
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
				num = 0;
				BattleWorldTeam battleWorldTeam = default;
				EAgainstTag eAgainstTag = default;
				BattleWorldSnapshot battleWorldSnapshot = default;
								goto __obf_state_180_default;
				__obf_state_180_1:
					if (index < battleWorldTeam.BackUpTacticCount)
					{
						goto __obf_state_180_2;
					}
					goto IL_022a;
				__obf_state_180_2:
					eAgainstTag = ((BattleWorldSnapshot)(battleWorldSnapshot)).TacticInfoAt((battleWorldTeam.BackUpTacticStart + index)).type;
					goto IL_022a;
				__obf_state_180_5:
					{
						DragItemGroup dragItemGroup = ((TeamEditorPanelBase)(this)).u_ComRT_CoreRootDragItemGroup;
						((Item_TacticSlot)(item_TacticSlot)).SetData((EAgainstTag)((int)eAgainstTag), (Transform)(transform), (DragItemGroup)(dragItemGroup), (RectTransform)(((Graphic)(((TeamEditorPanelBase)(this)).u_ComW_BackUpImage)).rectTransform), (DragItem)(self.curDragTactic), (DragItem)(null));
						if (self.bWaitFirstShow)
						{
							goto __obf_state_180_4;
						}
						return;
					}
				__obf_state_180_4:
					self.bFirstShow = (byte)(1) != 0;
					return;
				__obf_state_180_3:
					if (index >= 0)
					{
						goto __obf_state_180_1;
					}
					goto IL_022a;
				__obf_state_180_default:
					{
						eAgainstTag = (EAgainstTag)(0);
						if (((TeamEditorPanel)(this)).TryMyTeam(out battleWorldSnapshot, out battleWorldTeam))
						{
							goto __obf_state_180_3;
						}
						goto IL_022a;
					}
				IL_022a:
					goto __obf_state_180_5;


			}
			}
		}

		protected override void Start()
		{
			((TeamEditorPanel)(this)).FreashBackUpTactic();
		}

		protected override void OnEnable()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_TacticChangeStatusChanged>)(new Action<Evt_TacticChangeStatusChanged>(OnTacticChangeStatusChanged)), (((byte)(0))) != 0);
					goto case 3;
				case 3:
					num = 1;
					continue;
				case 1:
					YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
					return;
				}
				_pauseCountDownTriggered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 3;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
			}
		}

		protected override void OnDisable()
		{
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_TacticChangeStatusChanged>)(new Action<Evt_TacticChangeStatusChanged>(OnTacticChangeStatusChanged)));
					goto case 0;
				case 1:
					YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
					return;
				}
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
			}
		}

		protected unsafe override void OnDestroy()
		{
			int num = 10;
			Button.ButtonClickedEvent buttonClickedEvent3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			Scene scene = default;
			YIUIComponent yIUIComponent = default;
			Scene scene2 = default;
			Button.ButtonClickedEvent buttonClickedEvent2 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					num = 6;
					break;
				case 15:
				{
					Button.ButtonClickedEvent buttonClickedEvent4 = ((Button)(((TeamEditorPanelBase)(this)).u_ComBigBtn_HackYIUIButton)).onClick;
					if (buttonClickedEvent4 == null)
					{
						buttonClickedEvent3 = buttonClickedEvent4;
						num = 0;
					}
					else
					{
						buttonClickedEvent3 = buttonClickedEvent4;
						num = 7;
					}
					break;
				}
				case 14:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId != 0)
					{
						num = 20;
						break;
					}
					goto IL_02c4;
				case 7:
					((UnityEventBase)(buttonClickedEvent3)).RemoveAllListeners();
					goto case 0;
				case 0:
					if (battleWorldSnapshot != null)
					{
						num = 11;
						break;
					}
					goto IL_00c0;
				case 22:
					((EventDispatcherComponent)(eventDispatcherComponent4)).UnRegisterEvent((Action<Evt_FreashTactic>)(new Action<Evt_FreashTactic>(OnFreashTactic)));
					goto case 9;
				case 11:
					if (!((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle)
					{
						num = 13;
						break;
					}
					goto IL_00c0;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent3 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent3 == null)
					{
						eventDispatcherComponent4 = eventDispatcherComponent3;
						num = 21;
					}
					else
					{
						eventDispatcherComponent4 = eventDispatcherComponent3;
						num = 22;
					}
					break;
				}
				case 23:
				{
					Scene scene6 = ((Entity)(yIUIComponent)).ClientScene();
					if (scene6 == null)
					{
						scene = scene6;
						num = 12;
					}
					else
					{
						scene = scene6;
						num = 3;
					}
					break;
				}
				default:
					((YIUI_TeamEditorComponent)(self)).ClearUIItems(ref self.TeamMemberSlot);
					((YIUI_TeamEditorComponent)(self)).ClearUIItems(ref self.TacticOnStageSlot);
					((YIUI_TeamEditorComponent)(self)).ClearUIItems(ref self.TeamMember);
					self.TeamMemberDic.Clear();
					if (self.curDragTacticItem != null)
					{
						num = 1;
						break;
					}
					goto IL_013f;
				case 1:
				{
					Item_TacticItem curDragTacticItem = self.curDragTacticItem;
					TraceRt.ViewEnter((24311826));
					((DisposeObject)(curDragTacticItem)).Dispose();
					TraceRt.ViewExit();
					self.curDragTacticItem = null;
					goto IL_013f;
				}
				case 5:
				{
					Scene scene5 = scene2;
					TraceRt.ViewEnter((533453255));
					BattleAPI.Resume((Scene)(scene5));
					TraceRt.ViewExit();
					goto IL_00c0;
				}
				case 13:
					if (!BattleAPI.IsNewbieOutRound((BattleWorldSnapshot)(battleWorldSnapshot)))
					{
						num = 5;
						break;
					}
					goto IL_00c0;
				case 20:
				{
					Scene scene4 = scene2;
					int num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
					TraceRt.ViewEnter((201090324));
					BattleAPI.RecordOperate((Scene)(scene4), (num2));
					TraceRt.ViewExit();
					goto IL_02c4;
				}
				case 2:
					num = 15;
					break;
				case 17:
					((UnityEventBase)(buttonClickedEvent2)).RemoveAllListeners();
					goto case 2;
				case 4:
				{
					YIUIComponent instance = YIUIComponent.Instance;
					if (instance == null)
					{
						yIUIComponent = instance;
						num = 9;
					}
					else
					{
						yIUIComponent = instance;
						num = 23;
					}
					break;
				}
				case 9:
				case 12:
				case 21:
					num = 18;
					break;
				case 8:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<Evt_BattleBubbleFinish>)(new Action<Evt_BattleBubbleFinish>(OnBattleBubbleFinish)));
					goto case 16;
				case 24:
				{
					scene2 = ((Entity)(self)).CurrentScene();
					Scene scene3 = scene2;
					TraceRt.ViewEnter((481377076));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene3));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 14;
						break;
					}
					goto IL_02c4;
				}
				case 6:
				{
					self.OnTacticDragStartAcion = null;
					Button.ButtonClickedEvent buttonClickedEvent = ((Button)(((TeamEditorPanelBase)(this)).u_ComW_CloseBtnButton)).onClick;
					if (buttonClickedEvent == null)
					{
						buttonClickedEvent2 = buttonClickedEvent;
						num = 2;
					}
					else
					{
						buttonClickedEvent2 = buttonClickedEvent;
						num = 17;
					}
					break;
				}
				case 18:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 16;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 8;
					}
					break;
				}
				case 19:
					{
						UIViewContainer<YIUI_TeamEditorComponent, TeamEditorPanel>.Remove((YIUI_TeamEditorComponent)(self));
						((TeamEditorPanel)(this)).StopEffect();
						YIUI_TeamEditorComponent yIUI_TeamEditorComponent = self;
						TraceRt.ViewEnter((ExprUtility.Add((696179456), (-440824889))));
						((DisposeObject)(yIUI_TeamEditorComponent)).Dispose();
						TraceRt.ViewExit();
						_isClosing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						return;
					}
					IL_02c4:
					num = 4;
					break;
					IL_013f:
					num = 24;
					break;
					IL_00c0:
					num = 19;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__27))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void Update()
		{
			int num = 1;
			int num4 = default;
			int num5 = default;
			Item_TacticSlot current2 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				YIUI_TeamEditorComponent yIUI_TeamEditorComponent4;
				switch (num)
				{
				default:
					((TeamEditorPanel)(this)).StartPauseCountDown();
					if (self.bFirstShow)
					{
						num = 0;
						break;
					}
					goto IL_0272;
				case 0:
					if (self.bWaitFirstShow)
					{
						num = 2;
						break;
					}
					goto IL_0272;
				case 2:
					{
						((CanvasGroup)(((TeamEditorPanelBase)(this)).u_ComW_TeamRootCanvasGroup)).alpha = (1908845755);
						((CanvasGroup)(((TeamEditorPanelBase)(this)).u_ComW_BackUpSlotCanvasGroup)).alpha = (1908845755);
						((CanvasGroup)(((TeamEditorPanelBase)(this)).u_ComW_TeamTacticCanvasGroup)).alpha = (1908845755);
						((GameObject)(((UnityEngine.Component)(((TeamEditorPanelBase)(this)).u_ComRT_EmptyCoverRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
						self.bWaitFirstShow = (byte)(0) != 0;
						Dictionary<int, Item_TacticSlot>.Enumerator enumerator = self.TacticBackUpDict.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01a2:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
									{
										KeyValuePair<int, Item_TacticSlot> current = enumerator.Current;
										if (((Item_TacticSlot)(current.Value)).ShowAnime((self.TacticBackUpDict.Count), (current.Key), (UnityAction)(new UnityAction(OnShowAnimeEnd)), (RectTransform)(((TeamEditorPanelBase)(this)).u_ComRT_RIghtRectTransform)))
										{
											num = 2;
											continue;
										}
										break;
									}
									case 2:
									{
										YIUI_TeamEditorComponent yIUI_TeamEditorComponent = self;
										yIUI_TeamEditorComponent.animeCnt = ExprUtility.Add((yIUI_TeamEditorComponent.animeCnt), (1));
										break;
									}
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0111;
									}
									goto IL_01a2;
									continue;
									end_IL_0111:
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
						num = 12;
						goto IL_01fe;
					}
					IL_01fe:
					while (true)
					{
						switch (num)
						{
						case 1:
							self.animeCnt += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_03c8;
						case 7:
							num = ((num4 < 0) ? 10 : 5);
							continue;
						case 2:
							num5 += 1;
							goto IL_029d;
						case 6:
							num4 = ExprUtility.Subtract((num4), (1));
							goto IL_0379;
						case 8:
							if (((Item_TeamMember)(self.TeamMember[num5])).ShowAnime((num5), (UnityAction)(new UnityAction(OnShowAnimeEnd)), (RectTransform)(((TeamEditorPanelBase)(this)).u_ComRT_LeftRectTransform)))
							{
								num = 1;
								continue;
							}
							goto IL_03c8;
						case 10:
							num5 = 0;
							goto IL_029d;
						case 0:
							num = ((num5 >= self.TeamMember.Count) ? 4 : 8);
							continue;
						case 11:
							if (self.animeCnt >= ExprUtility.Multiply((-1691519837), (0)))
							{
								num = 3;
								continue;
							}
							return;
						default:
							num4 = self.TacticOnStageSlot.Count - (1);
							goto IL_0379;
						case 9:
						{
							YIUI_TeamEditorComponent yIUI_TeamEditorComponent3 = self;
							yIUI_TeamEditorComponent3.animeCnt = ExprUtility.Add((yIUI_TeamEditorComponent3.animeCnt), (1));
							goto IL_0291;
						}
						case 5:
							if (((Item_TacticOnStageSlot)(self.TacticOnStageSlot[num4])).ShowAnime((self.TacticOnStageSlot.Count), (num4), (UnityAction)(new UnityAction(OnShowAnimeEnd)), (RectTransform)(((TeamEditorPanelBase)(this)).u_ComRT_LeftRectTransform)))
							{
								num = 9;
								continue;
							}
							goto IL_0291;
						case 4:
							break;
						case 3:
							{
								Dictionary<int, Item_TacticSlot>.ValueCollection.Enumerator enumerator2 = self.TacticBackUpDict.Values.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0577:
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 3:
												if ((UnityEngine.Object)(((Item_TacticSlot)(current2)).GetView().OwnerRectTransform) != (UnityEngine.Object)(null))
												{
													num = 1;
													continue;
												}
												break;
											default:
												current2 = enumerator2.Current;
												if (((Item_TacticSlot)(current2)).GetView() != null)
												{
													num = 3;
													continue;
												}
												break;
											case 2:
												if (enumerator2.MoveNext())
												{
													num = 0;
													continue;
												}
												goto end_IL_0553;
											case 1:
												LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Item_TacticSlot)(current2)).GetView().OwnerRectTransform));
												break;
											}
											goto IL_0577;
											continue;
											end_IL_0553:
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
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self.TacticOnStageSlot[num2])).GetView())).u_ComRT_AnimeRootRectTransform));
										num2 = ExprUtility.Subtract((num2), (1));
										goto IL_07a7;
									case 2:
										LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((TeamEditorPanelBase)(this)).u_ComRT_TacticRootRectTransform));
										LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((UnityEngine.Component)(((TeamEditorPanelBase)(this)).u_ComW_TeamRootCanvasGroup)).transform as RectTransform));
										if (self.animeCnt == 0)
										{
											num = 3;
											break;
										}
										return;
									case 3:
									{
										YIUI_TeamEditorComponent yIUI_TeamEditorComponent2 = self;
										yIUI_TeamEditorComponent2.animeCnt = ExprUtility.Subtract((yIUI_TeamEditorComponent2.animeCnt), (ExprUtility.Xor((-2097817526), (-2097817525))));
										return;
									}
									case 5:
										LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((TeamMemberItemBase)(((Item_TeamMember)(self.TeamMember[num3])).GetView())).u_ComW_TeamRootRectTransform));
										num3 += 1;
										goto IL_07b3;
									case 6:
										num3 = 0;
										goto IL_07b3;
									case 4:
										num = ((num3 >= self.TeamMember.Count) ? 2 : 5);
										break;
									default:
										num2 = self.TacticOnStageSlot.Count - ExprUtility.Xor((-2097817526), (-2097817525));
										goto IL_07a7;
									case 7:
										{
											num = ((num2 >= 0) ? 1 : 6);
											break;
										}
										IL_07a7:
										num = 7;
										break;
										IL_07b3:
										num = 4;
										break;
									}
								}
							}
							IL_0379:
							num = 7;
							continue;
							IL_0291:
							num = 6;
							continue;
							IL_029d:
							num = 0;
							continue;
							IL_03c8:
							num = 2;
							continue;
						}
						break;
					}
					((UIDOTweenEx)(((TeamEditorPanelBase)(this)).u_ComUI_TeamEditorUIDOTweenEx)).RegisterCompleteEvent((string)("OnShow"), (UnityAction)(new UnityAction(OnShowAnimeEnd)), (((byte)(1))) != 0);
					((UIDOTweenEx)(((TeamEditorPanelBase)(this)).u_ComUI_TeamEditorUIDOTweenEx)).PlayAnime((string)("OnShow"), (943836882), (1913848805));
					yIUI_TeamEditorComponent4 = self;
					yIUI_TeamEditorComponent4.animeCnt = ExprUtility.Add((yIUI_TeamEditorComponent4.animeCnt), (ExprUtility.Xor((-2097817526), (-2097817525))));
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((123766959), (-1434091884))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					goto IL_0272;
					IL_0272:
					num = 11;
					goto IL_01fe;
				}
			}
		}

		public void OnShowAnimeEnd()
		{
			int num = 6;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					((TeamEditorPanel)(this)).TryStartBubbleDialog();
					return;
				default:
				{
					YIUI_TeamEditorComponent yIUI_TeamEditorComponent = self;
					yIUI_TeamEditorComponent.animeCnt = ExprUtility.Subtract((yIUI_TeamEditorComponent.animeCnt), (1));
					if (self.animeCnt == 0)
					{
						num = 4;
						continue;
					}
					return;
				}
				case 7:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).RoundTotal;
					break;
				case 8:
					((ETTask)(((Item_TacticOnStageSlot)(self.TacticOnStageSlot[num3])).PlayUnLockAni())).Coroutine();
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_004a;
				case 5:
					if (num3 < num4)
					{
						num = 0;
						continue;
					}
					goto IL_0042;
				case 1:
					num4 = num5;
					num3 = 0;
					goto IL_004a;
				case 2:
					num2 = 0;
					break;
				case 0:
					if (num3 >= self.TacticOnStageSlot.Count)
					{
						goto IL_0042;
					}
					num = 8;
					continue;
				case 4:
					{
						((GameObject)(((UnityEngine.Component)(((TeamEditorPanelBase)(this)).u_ComRT_EmptyCoverRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
						Scene scene = ((Entity)(self)).CurrentScene();
						TraceRt.ViewEnter((312489895));
						BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
						TraceRt.ViewExit();
						battleWorldSnapshot2 = battleWorldSnapshot;
						num = ((battleWorldSnapshot2 == null) ? 2 : 7);
						continue;
					}
					IL_004a:
					num = 5;
					continue;
					IL_0042:
					num = 3;
					continue;
				}
				num5 = num2;
				num = 1;
			}
		}

		public bool bCheckBattleBubbleDialogue(CBattleBubbleDialogue bbd)
		{
			int num = 1;
			bool flag = default;
			Item_TeamMember current = default;
			while (true)
			{
				switch (num)
				{
				default:
					flag = (byte)(0) != 0;
					if (((CBattleBubbleDialogue)(bbd)).Target != (battleTarget)(4))
					{
						num = 3;
						continue;
					}
					goto IL_004f;
				case 2:
					flag = (byte)(1) != 0;
					break;
				case 3:
					if (((CBattleBubbleDialogue)(bbd)).Target != (battleTarget)5)
					{
						num = 0;
						continue;
					}
					goto IL_004f;
				case 0:
					{
						List<Item_TeamMember>.Enumerator enumerator = self.TeamMember.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00ca:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 1:
										flag |= ((Item_TeamMember)(current)).GetConfigId() == ((CBattleBubbleDialogue)(bbd)).TargetValue;
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 5;
											continue;
										}
										goto end_IL_00a9;
									case 0:
										flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										break;
									default:
									{
										current = enumerator.Current;
										battleTarget battleTarget2 = ((CBattleBubbleDialogue)(bbd)).Target;
										switch (battleTarget2 - (1))
										{
										case battleTarget.FixedVtype:
											num = 3;
											continue;
										case battleTarget.ExitBtn:
											num = 0;
											continue;
										case (battleTarget)0:
											num = 1;
											continue;
										case battleTarget.FixedIpid:
											num = 4;
											continue;
										}
										break;
									}
									case 4:
										flag |= current.oldIdx == ((CBattleBubbleDialogue)(bbd)).TargetValue;
										break;
									case 3:
										flag = (byte)ExprUtility.Or((flag ? 1 : 0), ((((Item_TeamMember)(current)).GetIpId() == ((CBattleBubbleDialogue)(bbd)).TargetValue) ? 1 : 0)) != 0;
										break;
									}
									goto IL_00ca;
									continue;
									end_IL_00a9:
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
						break;
					}
					IL_004f:
					num = 2;
					continue;
				}
				break;
			}
			switch (flag ? 1 : 0)
			{
			default:
				return (byte)(0) != 0;
			case 1:
			{
				List<CBttleBubbleCondition>.Enumerator enumerator2 = ((CBattleBubbleDialogue)(bbd)).Condition.GetEnumerator();
				try
				{
					int result3 = default;
					int num2 = default;
					CBttleBubbleCondition current3 = default;
					BattleWorldSnapshot battleWorldSnapshot4 = default;
					BattleWorldSnapshot battleWorldSnapshot2 = default;
					BattleWorldSnapshot battleWorldSnapshot5 = default;
					int num3 = default;
					int result = default;
					Item_TeamMember current2 = default;
					int result2 = default;
					Item_TeamMember current4 = default;
					while (true)
					{
						IL_06a5:
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							case 0:
								break;
							}
							if (!enumerator2.MoveNext())
							{
								break;
							}
							num = 1;
							while (true)
							{
								BattleWorldSnapshot battleWorldSnapshot6;
								int num4;
								List<Item_TeamMember>.Enumerator enumerator;
								switch (num)
								{
								case 4:
									if (result3 + num2 != 0)
									{
										num = 8;
										continue;
									}
									break;
								default:
								{
									current3 = enumerator2.Current;
									battleCondition battleCondition2 = ((CBttleBubbleCondition)(current3)).Condition;
									switch (ExprUtility.Subtract(((int)battleCondition2), (ExprUtility.Xor((-2097817526), (-2097817525)))))
									{
									case 1:
										break;
									case 0:
										goto IL_0401;
									case 2:
										goto IL_057b;
									default:
										goto end_IL_0260;
									}
									num = 0;
									continue;
								}
								case 7:
									battleWorldSnapshot6 = battleWorldSnapshot4;
									num4 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).MyTeamId;
									goto IL_0429;
								case 8:
									return (byte)(0) != 0;
								case 6:
									battleWorldSnapshot6 = battleWorldSnapshot4;
									num4 = 0;
									goto IL_0429;
								case 5:
									num2 = BattleAPI.GetBattleAdvantage((BattleWorldSnapshot)(battleWorldSnapshot5), (num3));
									int.TryParse(((CBttleBubbleCondition)(current3)).ConditionParam, out result3);
									if (num2 * result3 <= 0)
									{
										num = 4;
										continue;
									}
									break;
								case 0:
									int.TryParse(((CBttleBubbleCondition)(current3)).ConditionParam, out result);
									if (((CBattleBubbleDialogue)(bbd)).Target == (battleTarget)3)
									{
										num = 2;
										continue;
									}
									num = 1;
									goto IL_0517;
								case 3:
								{
									Scene scene = ((Entity)(self)).CurrentScene();
									TraceRt.ViewEnter((99565558));
									BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
									TraceRt.ViewExit();
									battleWorldSnapshot2 = battleWorldSnapshot;
									BattleWorldSnapshot battleWorldSnapshot3 = battleWorldSnapshot2;
									if (battleWorldSnapshot2 == null)
									{
										battleWorldSnapshot4 = battleWorldSnapshot3;
										num = 6;
									}
									else
									{
										battleWorldSnapshot4 = battleWorldSnapshot3;
										num = 7;
									}
									continue;
								}
								case 2:
									{
										enumerator = self.TeamMember.GetEnumerator();
										try
										{
											while (true)
											{
												IL_04aa:
												num = 0;
												while (true)
												{
													switch (num)
													{
													case 2:
														if (((Item_TeamMember)(current2)).GetConfigId() != result)
														{
															num = 3;
															continue;
														}
														goto end_IL_0453;
													case 0:
														if (!enumerator.MoveNext())
														{
															goto end_IL_0453;
														}
														num = 1;
														continue;
													case 3:
														return (byte)(0) != 0;
													}
													current2 = enumerator.Current;
													if (current2.oldIdx == ((CBattleBubbleDialogue)(bbd)).TargetValue)
													{
														num = 2;
														continue;
													}
													goto IL_04aa;
													continue;
													end_IL_0453:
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
										break;
									}
									IL_057b:
									num = 2;
									goto IL_0517;
									IL_0517:
									while (true)
									{
										switch (num)
										{
										default:
											return (byte)(0) != 0;
										case 2:
											int.TryParse(((CBttleBubbleCondition)(current3)).ConditionParam, out result2);
											if (((CBattleBubbleDialogue)(bbd)).Target == (battleTarget)3)
											{
												goto IL_0535;
											}
											goto end_IL_0517;
										case 0:
											break;
										}
										goto IL_0584;
										IL_0535:
										num = 0;
										continue;
										end_IL_0517:
										break;
									}
									goto end_IL_025e;
									IL_0584:
									enumerator = self.TeamMember.GetEnumerator();
									try
									{
										while (true)
										{
											IL_05f5:
											num = 2;
											while (true)
											{
												switch (num)
												{
												case 2:
													if (!enumerator.MoveNext())
													{
														goto end_IL_059e;
													}
													num = 1;
													continue;
												case 3:
													return (byte)(0) != 0;
												case 0:
													if (((Item_TeamMember)(current4)).GetIpId() != result2)
													{
														num = 3;
														continue;
													}
													goto end_IL_059e;
												}
												current4 = enumerator.Current;
												if (current4.oldIdx == ((CBattleBubbleDialogue)(bbd)).TargetValue)
												{
													num = 0;
													continue;
												}
												goto IL_05f5;
												continue;
												end_IL_059e:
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
									break;
									IL_0401:
									num = 3;
									continue;
									IL_0429:
									num3 = num4;
									battleWorldSnapshot5 = battleWorldSnapshot6;
									num = 5;
									continue;
									end_IL_0260:
									break;
								}
								goto IL_06a5;
								continue;
								end_IL_025e:
								break;
							}
							num = 1;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(1) != 0, 
				};
			}
			}
		}

		public unsafe void TryStartBubbleDialog()
		{
			int num = 3;
			int num4 = default;
			int num10 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num5 = default;
			int num7 = default;
			BattleStateComponent battleStateComponent = default;
			List<CBattleBubbleDialogue> list = default;
			CBattleBubbleDialogue current = default;
			CBattleBubbleDialogue current2 = default;
			while (true)
			{
				int num8;
				int num9;
				switch (num)
				{
				case 2:
					num4 = num10;
					if (battleWorldSnapshot == null)
					{
						num8 = -1;
						goto IL_0105;
					}
					num = 5;
					break;
				case 5:
					num8 = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRound;
					goto IL_0105;
				case 0:
					num9 = ((BattleWorldSnapshot)(battleWorldSnapshot)).WaitPauseTeamId;
					goto IL_00f7;
				default:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((ExprUtility.Multiply((582366879), (785496580))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 0;
						break;
					}
					num9 = -1;
					goto IL_00f7;
				}
				case 1:
					num5 = num7;
					battleStateComponent = BattleAPI.GetCurrentBattleState((Scene)(((Entity)(self)).ClientScene()));
					if (battleStateComponent == null)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					{
						VGame.Core.Pool.PooledObject<List<CBattleBubbleDialogue>> pooledObject = VGame.Core.Pool.ListPool<CBattleBubbleDialogue>.Get(out list);
						try
						{
							switch (0)
							{
							default:
							{
								int num2 = -1;
								int num3 = 0;
								List<CBattleBubbleDialogue>.Enumerator enumerator = ((TbBattleBubbleDialogue)(((Tables)(CfgManager.tables)).TbBattleBubbleDialogue)).DataList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_02c0:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 15:
												if (num4 == -1)
												{
													num = 14;
													continue;
												}
												goto IL_033d;
											case 4:
												if (((TeamEditorPanel)(this)).bCheckBattleBubbleDialogue((CBattleBubbleDialogue)(current)))
												{
													num = 6;
													continue;
												}
												goto IL_033d;
											case 0:
												if (((CBattleBubbleDialogue)(current)).Priority >= num2)
												{
													num = 3;
													continue;
												}
												break;
											case 10:
												if (((CBattleBubbleDialogue)(current)).BattleID != 0)
												{
													break;
												}
												goto IL_02cc;
											case 14:
												if (num5 == ((CBattleBubbleDialogue)(current)).StartConditionParam)
												{
													num = 4;
													continue;
												}
												goto IL_033d;
											case 1:
												if (enumerator.MoveNext())
												{
													num = 13;
													continue;
												}
												goto end_IL_0183;
											case 9:
												if (((CBattleBubbleDialogue)(current)).StartCondition == (bttleBubbleStartCondition)(1))
												{
													num = 7;
													continue;
												}
												goto IL_033d;
											case 17:
												if (((CBattleBubbleDialogue)(current)).StartCondition == (bttleBubbleStartCondition)3)
												{
													num = 0;
													continue;
												}
												break;
											default:
												current = enumerator.Current;
												if (((CBattleBubbleDialogue)(current)).BattleID != ((BattleStateComponent)(battleStateComponent)).BattleId)
												{
													num = 10;
													continue;
												}
												goto IL_02cc;
											case 11:
												if (((TeamEditorPanel)(this)).bCheckBattleBubbleDialogue((CBattleBubbleDialogue)(current)))
												{
													num = 8;
													continue;
												}
												break;
											case 8:
												if (((CBattleBubbleDialogue)(current)).Priority > num2)
												{
													num = 18;
													continue;
												}
												goto IL_03f1;
											case 12:
												list.Add(current);
												break;
											case 16:
												if (num5 == ((CBattleBubbleDialogue)(current)).StartConditionParam)
												{
													num = 11;
													continue;
												}
												break;
											case 2:
												list.Clear();
												num3 = ExprUtility.Add((num3), (((CBattleBubbleDialogue)(current)).RandWeight));
												num2 = ((CBattleBubbleDialogue)(current)).Priority;
												goto IL_03d9;
											case 7:
												if (((CBattleBubbleDialogue)(current)).Priority >= num2)
												{
													num = 15;
													continue;
												}
												goto IL_033d;
											case 3:
												if (num4 != -1)
												{
													num = 16;
													continue;
												}
												break;
											case 5:
												list.Add(current);
												goto IL_033d;
											case 18:
												list.Clear();
												num3 += ((CBattleBubbleDialogue)(current)).RandWeight;
												num2 = ((CBattleBubbleDialogue)(current)).Priority;
												goto IL_03f1;
											case 6:
												{
													if (((CBattleBubbleDialogue)(current)).Priority > num2)
													{
														num = 2;
														continue;
													}
													goto IL_03d9;
												}
												IL_03d9:
												num = 5;
												continue;
												IL_033d:
												num = 17;
												continue;
												IL_03f1:
												num = 12;
												continue;
												IL_02cc:
												num = 9;
												continue;
											}
											goto IL_02c0;
											continue;
											end_IL_0183:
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
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										if (num3 > ExprUtility.Multiply((-1691519837), (0)))
										{
											break;
										}
										return;
									case 0:
									{
										int num6 = UnityEngine.Random.Range((0), (num3));
										enumerator = list.GetEnumerator();
										try
										{
											while (true)
											{
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 1:
														if (enumerator.MoveNext())
														{
															num = 0;
															continue;
														}
														return;
													case 3:
														((ETTask)(((TeamEditorPanel)(this)).StartBubble((CBattleBubbleDialogue)(current2)))).Coroutine();
														return;
													default:
														current2 = enumerator.Current;
														num = ((num6 < ((CBattleBubbleDialogue)(current2)).RandWeight) ? 3 : 2);
														continue;
													case 2:
														break;
													}
													break;
												}
												num6 = ExprUtility.Subtract((num6), (((CBattleBubbleDialogue)(current2)).RandWeight));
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
									}
									num = 0;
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
					IL_0105:
					num7 = num8;
					num = 1;
					break;
					IL_00f7:
					num10 = num9;
					num = 2;
					break;
				}
			}
		}

		public unsafe void OnBattleBubbleFinish(Evt_BattleBubbleFinish evt)
		{
			int num = 0;
			BattleStateComponent battleStateComponent = default;
			List<CBattleBubbleDialogue> list = default;
			CBattleBubbleDialogue current = default;
			CBattleBubbleDialogue current2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					battleStateComponent = BattleAPI.GetCurrentBattleState((Scene)(((Entity)(self)).ClientScene()));
					if (battleStateComponent == null)
					{
						return;
					}
					break;
				case 1:
				{
					VGame.Core.Pool.PooledObject<List<CBattleBubbleDialogue>> pooledObject = VGame.Core.Pool.ListPool<CBattleBubbleDialogue>.Get(out list);
					try
					{
						switch (0)
						{
						default:
						{
							int num2 = -1;
							int num3 = 0;
							bInStroy = (byte)(0) != 0;
							List<CBattleBubbleDialogue>.Enumerator enumerator = ((TbBattleBubbleDialogue)(((Tables)(CfgManager.tables)).TbBattleBubbleDialogue)).DataList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_010e:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 4:
											list.Add(current);
											break;
										case 6:
											if (((CBattleBubbleDialogue)(current)).Priority >= num2)
											{
												num = 5;
												continue;
											}
											break;
										default:
											current = enumerator.Current;
											if (((CBattleBubbleDialogue)(current)).BattleID != ((BattleStateComponent)(battleStateComponent)).BattleId)
											{
												num = 1;
												continue;
											}
											goto IL_013a;
										case 1:
											if (((CBattleBubbleDialogue)(current)).BattleID != 0)
											{
												break;
											}
											goto IL_013a;
										case 9:
											if (((TeamEditorPanel)(this)).bCheckBattleBubbleDialogue((CBattleBubbleDialogue)(current)))
											{
												num = 8;
												continue;
											}
											break;
										case 0:
											if (enumerator.MoveNext())
											{
												num = 3;
												continue;
											}
											goto end_IL_00ca;
										case 2:
											if (((CBattleBubbleDialogue)(current)).StartCondition == (bttleBubbleStartCondition)2)
											{
												num = 6;
												continue;
											}
											break;
										case 7:
											list.Clear();
											num3 = ExprUtility.Add((num3), (((CBattleBubbleDialogue)(current)).RandWeight));
											num2 = ((CBattleBubbleDialogue)(current)).Priority;
											goto IL_0194;
										case 5:
											if (evt.BubbleId == ((CBattleBubbleDialogue)(current)).StartConditionParam)
											{
												num = 9;
												continue;
											}
											break;
										case 8:
											{
												if (((CBattleBubbleDialogue)(current)).Priority > num2)
												{
													num = 7;
													continue;
												}
												goto IL_0194;
											}
											IL_0194:
											num = 4;
											continue;
											IL_013a:
											num = 2;
											continue;
										}
										goto IL_010e;
										continue;
										end_IL_00ca:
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
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									if (num3 > 0)
									{
										break;
									}
									return;
								case 0:
								{
									int num4 = UnityEngine.Random.Range((ExprUtility.Multiply((-1691519837), (0))), (num3));
									enumerator = list.GetEnumerator();
									try
									{
										while (true)
										{
											num = 3;
											while (true)
											{
												switch (num)
												{
												case 1:
													break;
												case 0:
													((ETTask)(((TeamEditorPanel)(this)).StartBubble((CBattleBubbleDialogue)(current2)))).Coroutine();
													return;
												default:
													current2 = enumerator.Current;
													num = ((num4 >= ((CBattleBubbleDialogue)(current2)).RandWeight) ? 1 : 0);
													continue;
												case 3:
													if (enumerator.MoveNext())
													{
														num = 2;
														continue;
													}
													return;
												}
												break;
											}
											num4 -= ((CBattleBubbleDialogue)(current2)).RandWeight;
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
								}
								num = 0;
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
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<StartBubble>d__33))]
		public unsafe ETTask StartBubble(CBattleBubbleDialogue bbd)
		{
			<StartBubble>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.bbd = bbd;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public bool IsNewbieExitRound(CBattleBubbleDialogue bbd)
		{
			int num = 8;
			CBattleBubbleDialogue value2 = default;
			bool value = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 5:
				{
					bttleBubbleStartCondition bttleBubbleStartCondition2 = ((CBattleBubbleDialogue)(bbd)).StartCondition;
					switch (bttleBubbleStartCondition2 - (1))
					{
					default:
						num = 1;
						break;
					case bttleBubbleStartCondition.BB_Round_Pause:
						num = 0;
						break;
					case (bttleBubbleStartCondition)0:
					case bttleBubbleStartCondition.BB_BUBBLE_FINISH:
						num = 3;
						break;
					}
					break;
				}
				case 2:
					num2 = 0;
					goto IL_0187;
				case 4:
					num2 = (((TeamEditorPanel)(this)).IsNewbieExitRound((CBattleBubbleDialogue)(value2)) ? 1 : 0);
					goto IL_0187;
				case 1:
					value = (byte)(0) != 0;
					goto IL_0063;
				case 0:
					((TbBattleBubbleDialogue)(((Tables)(CfgManager.tables)).TbBattleBubbleDialogue)).DataMap.TryGetValue(((CBattleBubbleDialogue)(bbd)).StartConditionParam, out value2);
					num = ((value2 == null) ? 2 : 4);
					break;
				case 3:
					value = ((((CBattleBubbleDialogue)(bbd)).StartConditionParam < ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0ForceStopRound) ? 1 : 0) == 0;
					goto IL_0063;
				case 6:
					value = (byte)num3 != 0;
					goto IL_0063;
				default:
					if (bubbleIsNewbieExitRound.TryGetValue(((CBattleBubbleDialogue)(bbd)).ID, out value))
					{
						return value;
					}
					num = 5;
					break;
				case 7:
					{
						((Dictionary<int, bool>)(bubbleIsNewbieExitRound)).Set((((CBattleBubbleDialogue)(bbd)).ID), ((value ? ((byte)1) : ((byte)0))) != 0);
						return value;
					}
					IL_0187:
					num3 = num2;
					num = 6;
					break;
					IL_0063:
					num = 7;
					break;
				}
			}
		}

		public void OnTacticDragStart(DragItem item, Item_TacticItem LogicItem)
		{
			self.curDragTacticItem = LogicItem;
			self.curDragTactic = item;
			((Entity)(LogicItem)).ChangeParent((Entity)(self));
			((DragItem)(item)).Free();
			((UnityEventBase)(((DragItem)(item)).OnReleaseToPool)).RemoveAllListeners();
			((UnityEvent<DragItem>)(((DragItem)(item)).OnReleaseToPool)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(OnDragItemRelease)));
			((UIDOTweenEx)(((UnityEngine.Component)(((UnityEngine.Component)(item)).transform)).GetComponent<UIDOTweenEx>())).PlayAnime((string)("Drag"), (943836882), (1913848805));
			((TeamEditorPanel)(this)).FreashBackUpTactic();
			((YIUI_TeamEditorComponent)(self)).FreashTeamTactic();
		}

		public void OnDragItemRelease(DragItem item)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.curDragTacticItem != null)
					{
						break;
					}
					return;
				case 0:
				{
					Item_TacticItem curDragTacticItem = self.curDragTacticItem;
					TraceRt.ViewEnter((43211080));
					((DisposeObject)(curDragTacticItem)).Dispose();
					TraceRt.ViewExit();
					self.curDragTactic = null;
					self.curDragTacticItem = null;
					((TeamEditorPanel)(this)).FreashBackUpTactic();
					((YIUI_TeamEditorComponent)(self)).FreashTeamTactic();
					return;
				}
				}
				num = 0;
			}
		}

		private void OnTacticChangeStatusChanged(Evt_TacticChangeStatusChanged evt)
		{
			int num = 6;
			YIUI_TacticHudComponent yIUI_TacticHudComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((TeamEditorPanel)(this)).DoClosePanel((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 1:
					if (!evt.Timeout)
					{
						return;
					}
					num = 0;
					break;
				case 5:
					yIUI_TacticHudComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>();
					num = ((!((YIUI_TacticHudComponent)(yIUI_TacticHudComponent)).IsGlobalTacticChangeStatusRegistered((EGlobalTacticChangeStatus)(8))) ? 4 : 1);
					break;
				case 2:
					if (((YIUI_TacticHudComponent)(yIUI_TacticHudComponent)).IsGlobalTacticChangeStatusRegistered((EGlobalTacticChangeStatus)(4)))
					{
						num = 3;
						break;
					}
					return;
				case 3:
					((TeamEditorPanel)(this)).StartCloseCountDown((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 4:
					if (_closeCountDownId == -1)
					{
						num = 2;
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
				}
			}
		}

		private unsafe void StartCloseCountDown(bool bPause)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((TeamEditorPanel)(this)).StopCloseCountDown();
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref _closeCountDownId, (-652000555), (-690150853), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(CloseCountDownCallback)), (((byte)(0))) != 0);
					if (!bPause)
					{
						break;
					}
					return;
				case 1:
				{
					((GameObject)(((UnityEngine.Component)(((TeamEditorPanelBase)(this)).u_ComCountDownHintRectTransform)).gameObject)).Active((((byte)(1))) != 0);
					TextMeshProUGUI textMeshProUGUI = ((TeamEditorPanelBase)(this)).u_ComCountDownHintTextTextMeshProUGUI;
					double num2 = -652000555;
					((TMP_Text)(textMeshProUGUI)).text = (string)(ZString.Format((string)("对手已完成战术调整，{0}秒后强制开始回合"), (string)(num2.ToString("F0"))));
					return;
				}
				}
				num = 1;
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
					((GameObject)(((UnityEngine.Component)(((TeamEditorPanelBase)(this)).u_ComCountDownHintRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					_closeCountDownId = -1;
					return;
				}
				num = 1;
			}
		}

		private void CloseCountDownCallback(double residueTime, double elapseTime, double totalTime)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					curResidueTime = residueTime;
					float num2 = Mathf.Ceil(((float)residueTime));
					((TMP_Text)(((TeamEditorPanelBase)(this)).u_ComTxt_countdownTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}"), (num2))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((TeamEditorPanelBase)(this)).u_ComCountDownHintTextTextMeshProUGUI)).text = (string)(ZString.Format((string)("对手已完成战术调整，{0}秒后强制开始回合"), (num2)));
					return;
				}
				default:
					((TMP_Text)(((TeamEditorPanelBase)(this)).u_ComTxt_countdownTextMeshProUGUI)).text = (string)("");
					num = ((elapseTime < totalTime) ? 3 : 4);
					break;
				case 1:
					((TeamEditorPanel)(this)).StopTimeoutCountDown();
					goto IL_0026;
				case 3:
					if (curResidueTime > residueTime)
					{
						num = 5;
						break;
					}
					return;
				case 5:
					if (_timeoutCountDownId != -1)
					{
						num = 1;
						break;
					}
					goto IL_0026;
				case 4:
					{
						((TeamEditorPanel)(this)).DoClosePanel((((byte)(1))) != 0);
						return;
					}
					IL_0026:
					num = 0;
					break;
				}
			}
		}

		private void StartPauseCountDown()
		{
			int num = 4;
			BattleStateComponent battleStateComponent2 = default;
			int num3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
					if (_pauseCountDownTriggered)
					{
						return;
					}
					num = 1;
					break;
				case 6:
					num2 = (((((BattleStateComponent)(battleStateComponent2)).IsPvp() ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0161;
				case 5:
					if (num3 != 0)
					{
						num = 8;
						break;
					}
					goto IL_006f;
				case 0:
					num2 = 1;
					goto IL_0161;
				case 2:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((411335103));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 7;
					break;
				}
				case 1:
				{
					_pauseCountDownTriggered = (byte)(1) != 0;
					BattleStateComponent battleStateComponent = BattleAPI.GetCurrentBattleState((Scene)(YIUIComponent.ClientScene));
					if (battleStateComponent == null)
					{
						battleStateComponent2 = battleStateComponent;
						num = 0;
					}
					else
					{
						battleStateComponent2 = battleStateComponent;
						num = 6;
					}
					break;
				}
				case 7:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).WaitPauseTeamId == -1)
					{
						return;
					}
					num = 3;
					break;
				case 8:
					if (!((PVPArenaComponent)(((Entity)(YIUIComponent.ClientScene)).PVPArenaComp())).IsPVPBattle())
					{
						return;
					}
					goto IL_006f;
				case 3:
					{
						((TeamEditorPanel)(this)).StartCloseCountDown((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_006f:
					num = 2;
					break;
					IL_0161:
					num3 = num2;
					num = 5;
					break;
				}
			}
		}

		private unsafe void StartTimeoutCountDown()
		{
			int num = 5;
			BattleStateComponent battleStateComponent = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					num3 = 0;
					goto IL_010e;
				case 0:
					num3 = (((BattleStateComponent)(battleStateComponent)).IsPvp() ? 1 : 0);
					goto IL_010e;
				case 4:
					if (((PVPArenaComponent)(((Entity)(YIUIComponent.ClientScene)).PVPArenaComp())).IsPVPBattle())
					{
						goto IL_00d8;
					}
					return;
				case 2:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref _timeoutCountDownId, (830779308), (-690150853), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(TimeoutCountDownCallback)), (((byte)(0))) != 0);
					return;
				case 1:
					{
						if (num2 == 0)
						{
							num = 4;
							continue;
						}
						goto IL_00d8;
					}
					IL_010e:
					num2 = num3;
					num = 1;
					continue;
					IL_00d8:
					num = 2;
					continue;
				}
				((TeamEditorPanel)(this)).StopTimeoutCountDown();
				BattleStateComponent battleStateComponent2 = BattleAPI.GetCurrentBattleState((Scene)(((Entity)(self)).ClientScene()));
				if (battleStateComponent2 == null)
				{
					battleStateComponent = battleStateComponent2;
					num = 3;
				}
				else
				{
					battleStateComponent = battleStateComponent2;
					num = 0;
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
					((GameObject)(((UnityEngine.Component)(((TeamEditorPanelBase)(this)).u_ComCountDownHintRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					_timeoutCountDownId = -1;
					return;
				}
				num = 0;
			}
		}

		private void TimeoutCountDownCallback(double residueTime, double elapseTime, double totalTime)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_closeCountDownId != -1)
					{
						num = 0;
						break;
					}
					goto IL_00d2;
				default:
					((TMP_Text)(((TeamEditorPanelBase)(this)).u_ComTxt_countdownTextMeshProUGUI)).text = (string)("");
					if (!(residueTime > -652000555))
					{
						num = 2;
						break;
					}
					return;
				case 0:
					((TeamEditorPanel)(this)).StopCloseCountDown();
					goto IL_00d2;
				case 6:
					((GameObject)(((UnityEngine.Component)(((TeamEditorPanelBase)(this)).u_ComCountDownHintRectTransform)).gameObject)).Active((((byte)(1))) != 0);
					if (!(curResidueTime > residueTime))
					{
						return;
					}
					num = 3;
					break;
				case 1:
				{
					curResidueTime = residueTime;
					float num2 = Mathf.Ceil(((float)residueTime));
					((TMP_Text)(((TeamEditorPanelBase)(this)).u_ComTxt_countdownTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}"), (num2))), (((byte)(1))) != 0);
					((TMP_Text)(((TeamEditorPanelBase)(this)).u_ComCountDownHintTextTextMeshProUGUI)).text = (string)(ZString.Format((string)("战术调整超时，{0}秒后强制开始回合"), (num2)));
					return;
				}
				case 2:
					num = ((elapseTime < totalTime) ? 6 : 4);
					break;
				case 4:
					{
						((TeamEditorPanel)(this)).DoClosePanel((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_00d2:
					num = 1;
					break;
				}
			}
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add("VGameUI/Common/TeamMember/Prefabs/TeamMemberSlotItem.prefab");
			lstRes.Add("VGameUI/Common/Tactic/Prefabs/TacticOnStageSlotView.prefab");
			lstRes.Add("VGameUI/Common/TeamMember/Prefabs/TeamMemberItem.prefab");
			lstRes.Add("VGameUI/Common/Tactic/Prefabs/TacticItemView.prefab");
			lstRes.Add("VGameUI/Common/Tactic/Prefabs/TacticSlotView.prefab");
		}

		public override void OnResLoading(float progress)
		{
		}
	}
}
