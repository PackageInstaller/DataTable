namespace VGame.YIUI.LoadingAnimation
{
	[PanelEvent]
	public sealed class LoadingAnimationPanel : LoadingAnimationPanelBase, IYIUIOpen<string, string, string, bool>, IYIUIOpen, IYIUIOpen<List<string>>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LoadingAnimationPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoadingAnimationPanel loadingAnimationPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 8, 
						0 => 19, 
						4 => 1, 
						3 => 17, 
						2 => 14, 
						_ => 7, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 23:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0536;
						case 2:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((loadingAnimationPanel._stage4SoundId), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							eTTask = ((ETTask)(((BeforeBattleAnimationPanel)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<BeforeBattleAnimationPanel>())).PlayAniShow())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_07f7;
						case 12:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<EBeforeLoadingAnimationMode> evt_ShowUIPanel = new Evt_ShowUIPanel<EBeforeLoadingAnimationMode>
							{
								PanelName = "BeforeBattleAnimationPanel",
								p1 = (EBeforeLoadingAnimationMode)(0)
							};
							TraceRt.ViewEnter((11747084));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(clientScene2), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_0536;
						}
						case 18:
							((ETTask)(eTTask)).GetResult();
							if (((ETCancellationToken)(loadingAnimationPanel._animToken)).IsCancel())
							{
								break;
							}
							num2 = 13;
							continue;
						case 22:
						{
							ET.EventSystem eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene4 = YIUIComponent.ClientScene;
							YIUI_LoadingAnimationComponent.Evt_BattleLoadingStage evt_BattleLoadingStage2 = new YIUI_LoadingAnimationComponent.Evt_BattleLoadingStage
							{
								Stage = 3
							};
							TraceRt.ViewEnter((ExprUtility.Xor((-1283322908), (-1140528657))));
							((ET.EventSystem)(eventSystem4)).Publish((Scene)(clientScene4), (evt_BattleLoadingStage2));
							TraceRt.ViewExit();
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((loadingAnimationPanel._stage3SoundId), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							Log.LogInfo((string)("[Loading][Battle] 界面 LoadingAnimationPanel 关闭动画，开始播放 Close Stage2"));
							eTTask = ((ETTask)(((UIAnimationAdapter)(((LoadingAnimationPanelBase)(loadingAnimationPanel)).u_ComLoadingAnimationPanelUIAnimationAdapter)).Play((string)("UI_LoadingAnimation_Show_04"), (((byte)(1))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(loadingAnimationPanel._animToken), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_071e;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_07f7;
						case 0:
							Log.LogInfo((string)("[Loading][Battle] 界面 LoadingAnimationPanel 关闭动画，开始播放 Close Stage3"));
							eTTask = ((ETTask)(((UIAnimationAdapter)(((LoadingAnimationPanelBase)(loadingAnimationPanel)).u_ComLoadingAnimationPanelUIAnimationAdapter)).Play((string)("UI_LoadingAnimation_Hide_05"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(loadingAnimationPanel._animToken), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_084c;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_071e;
						case 10:
							Log.LogInfo((string)("[Loading][Battle] 界面 LoadingAnimationPanel 关闭动画，结束"));
							break;
						case 16:
							num2 = ((!loadingAnimationPanel.isStarted) ? 9 : 10);
							continue;
						case 9:
						{
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene3 = YIUIComponent.ClientScene;
							YIUI_LoadingAnimationComponent.Evt_BattleLoadingStage evt_BattleLoadingStage = new YIUI_LoadingAnimationComponent.Evt_BattleLoadingStage
							{
								Stage = 2
							};
							TraceRt.ViewEnter((ExprUtility.Xor((-1925656701), (-1917779357))));
							((ET.EventSystem)(eventSystem3)).Publish((Scene)(clientScene3), (evt_BattleLoadingStage));
							TraceRt.ViewExit();
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((loadingAnimationPanel._stage2SoundId), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							Log.LogInfo((string)("[Loading][Battle] 界面 LoadingAnimationPanel 关闭动画，开始播放 Close Stage1"));
							eTTask = ((ETTask)(((UIAnimationAdapter)(((LoadingAnimationPanelBase)(loadingAnimationPanel)).u_ComLoadingAnimationPanelUIAnimationAdapter)).Play((string)("UI_LoadingAnimation_Show_03"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(loadingAnimationPanel._animToken), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 23;
								continue;
							}
							goto IL_04f5;
						}
						case 6:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 19:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04f5;
						case 11:
							((ETTask)(eTTask)).GetResult();
							if (((ETCancellationToken)(loadingAnimationPanel._animToken)).IsCancel())
							{
								break;
							}
							num2 = 12;
							continue;
						case 20:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 21:
							((ETTask)(eTTask)).GetResult();
							if (((ETCancellationToken)(loadingAnimationPanel._animToken)).IsCancel())
							{
								break;
							}
							num2 = 4;
							continue;
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (!((ETCancellationToken)(loadingAnimationPanel._animToken)).IsCancel())
							{
								num2 = 0;
								continue;
							}
							break;
						case 15:
							num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 17:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_084c;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (!((ETCancellationToken)(loadingAnimationPanel._animToken)).IsCancel())
							{
								num2 = 22;
								continue;
							}
							break;
						default:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30243), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							if (((ETCancellationToken)(loadingAnimationPanel._animToken)).IsCancel())
							{
								break;
							}
							num2 = 16;
							continue;
						case 4:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
								{
									PanelName = "BeforeBattleAnimationPanel"
								};
								TraceRt.ViewEnter((512941543));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseUIPanel));
								TraceRt.ViewExit();
								Log.LogInfo((string)("[Loading][Battle] 界面 LoadingAnimationPanel 关闭动画，结束"));
								break;
							}
							IL_071e:
							num2 = 11;
							continue;
							IL_0536:
							num2 = 5;
							continue;
							IL_04f5:
							num2 = 3;
							continue;
							IL_07f7:
							num2 = 21;
							continue;
							IL_084c:
							num2 = 18;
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
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LoadingAnimationPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoadingAnimationPanel loadingAnimationPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00df;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00df;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								loadingAnimationPanel._animToken = new ETCancellationToken();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00df:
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
		private struct <OnOpen>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LoadingAnimationPanel <>4__this;

			public string p1;

			public string p2;

			public string p3;

			public bool p4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoadingAnimationPanel loadingAnimationPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0078;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0078;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								loadingAnimationPanel._animToken = new ETCancellationToken();
								((GameObject)(((UnityEngine.Component)(((LoadingAnimationPanelBase)(loadingAnimationPanel)).u_ComTxt_1TextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
								((TMP_Text)(((LoadingAnimationPanelBase)(loadingAnimationPanel)).u_ComTxt_Team)).text = (string)(p1);
								((TMP_Text)(((LoadingAnimationPanelBase)(loadingAnimationPanel)).u_ComTxt_Zone)).text = (string)(p2);
								((TMP_Text)(((LoadingAnimationPanelBase)(loadingAnimationPanel)).u_ComTxt_Schedule)).text = (string)(p3);
								loadingAnimationPanel.isStarted = p4;
								flag = (byte)(1) != 0;
								break;
							}
							IL_0078:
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
		private struct <OnOpen>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LoadingAnimationPanel <>4__this;

			public List<string> p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoadingAnimationPanel loadingAnimationPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0153;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0153;
						case 5:
							((ETTask)(eTTask)).GetResult();
							loadingAnimationPanel._animToken = new ETCancellationToken();
							((GameObject)(((UnityEngine.Component)(((LoadingAnimationPanelBase)(loadingAnimationPanel)).u_ComTxt_1TextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
							num2 = ((p1.Count >= 4) ? 4 : 1);
							continue;
						case 1:
							flag = (byte)(0) != 0;
							break;
						case 4:
							{
								((TMP_Text)(((LoadingAnimationPanelBase)(loadingAnimationPanel)).u_ComTxt_Team)).text = (string)(p1[ExprUtility.Multiply((-1691519837), (0))]);
								((TMP_Text)(((LoadingAnimationPanelBase)(loadingAnimationPanel)).u_ComTxt_Zone)).text = (string)(p1[1]);
								((TMP_Text)(((LoadingAnimationPanelBase)(loadingAnimationPanel)).u_ComTxt_Schedule)).text = (string)(p1[2]);
								loadingAnimationPanel.isStarted = p1[3] == "true";
								flag = (byte)(1) != 0;
								break;
							}
							IL_0153:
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
		private struct <OnOpenTween>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LoadingAnimationPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoadingAnimationPanel loadingAnimationPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 9);
					ETTask eTTask = default;
					DungeonComponent dungeonComponent = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 11);
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cd;
						case 11:
							if (((ETCancellationToken)(loadingAnimationPanel._animToken)).IsCancel())
							{
								break;
							}
							num2 = 4;
							continue;
						case 4:
							num2 = (loadingAnimationPanel.isStarted ? 5 : 0);
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0091;
						case 12:
							((ETTask)(eTTask)).GetResult();
							break;
						case 10:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_BattleAudio evt_BattleAudio = new Evt_BattleAudio
							{
								stageType = (CommonState)3,
								dungeonID = ((DungeonComponent)(dungeonComponent)).GetDungeonID(),
								signalState = (SignalStateType)(0)
							};
							TraceRt.ViewEnter((350630958));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_BattleAudio));
							TraceRt.ViewExit();
							goto IL_0221;
						}
						case 2:
							((ETTask)(eTTask)).GetResult();
							if (!((ETCancellationToken)(loadingAnimationPanel._animToken)).IsCancel())
							{
								num2 = 8;
								continue;
							}
							break;
						case 1:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							YIUI_LoadingAnimationComponent.Evt_BattleLoadingStage evt_BattleLoadingStage = new YIUI_LoadingAnimationComponent.Evt_BattleLoadingStage
							{
								Stage = (1)
							};
							TraceRt.ViewEnter((133208183));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_BattleLoadingStage));
							TraceRt.ViewExit();
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((loadingAnimationPanel._stage1SoundId), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							Log.LogInfo((string)("[Loading][Battle] 界面 LoadingAnimationPanel 打开动画，开始播放 Show Stage1"));
							eTTask = ((ETTask)(((UIAnimationAdapter)(((LoadingAnimationPanelBase)(loadingAnimationPanel)).u_ComLoadingAnimationPanelUIAnimationAdapter)).Play((string)("UI_LoadingAnimation_Show_01"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(loadingAnimationPanel._animToken), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_00cd;
						}
						case 5:
							Log.LogInfo((string)("[Loading][Battle] 界面 LoadingAnimationPanel 打开动画，开始播放 Stage0"));
							eTTask = ((ETTask)(((UIAnimationAdapter)(((LoadingAnimationPanelBase)(loadingAnimationPanel)).u_ComLoadingAnimationPanelUIAnimationAdapter)).Play((string)("UI_LoadingAnimation_Show_00"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(loadingAnimationPanel._animToken), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0091;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<DungeonComponent>();
							if (dungeonComponent != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_0221;
						case 8:
							{
								Log.LogInfo((string)("[Loading][Battle] 界面 LoadingAnimationPanel 打开动画，开始播放 Show Loop"));
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30241), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
								((ETTask)(((UIAnimationAdapter)(((LoadingAnimationPanelBase)(loadingAnimationPanel)).u_ComLoadingAnimationPanelUIAnimationAdapter)).Play((string)("UI_LoadingAnimation_Loop_02"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(loadingAnimationPanel._animToken), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
								Log.LogInfo((string)("[Loading][Battle] 界面 LoadingAnimationPanel 打开动画，结束"));
								break;
							}
							IL_00cd:
							num2 = 2;
							continue;
							IL_0221:
							num2 = 1;
							continue;
							IL_0091:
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

		private const string ShowAnimStage0 = "UI_LoadingAnimation_Show_00";

		private const string ShowAnimStage1 = "UI_LoadingAnimation_Show_01";

		private const string ShowAnimLoop = "UI_LoadingAnimation_Loop_02";

		private const string CloseAnimStage1 = "UI_LoadingAnimation_Show_03";

		private const string CloseAnimStage2 = "UI_LoadingAnimation_Show_04";

		private const string CloseAnimStage3 = "UI_LoadingAnimation_Hide_05";

		private int _stage1SoundId = 30004;

		private int _stage2SoundId = 30006;

		private int _stage3SoundId = ExprUtility.Add((-1370518742), (1370548919));

		private int _stage4SoundId = 30094;

		private const int LoopSoundId = 30241;

		private const int LoopEndId = 30243;

		private bool isStarted;

		private ETCancellationToken _animToken = new ETCancellationToken();

		protected override void OnDestroy()
		{
			((UIBase)(this)).OnDestroy();
			((ETCancellationToken)(_animToken)).Cancel();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__16))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__17))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnable()
		{
			((UIBase)(this)).OnEnable();
			((UnityEngine.UI.Slider)(((LoadingAnimationPanelBase)(this)).u_ComSliderSlider)).value = (1913848805);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_LoadingProgress>)(new Action<Evt_LoadingProgress>(OnLoadingProgress)), (((byte)(0))) != 0);
		}

		private void ShowText(Evt_ShowSubTitle obj)
		{
		}

		protected override void OnDisable()
		{
			((UIBase)(this)).OnDisable();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_LoadingProgress>)(new Action<Evt_LoadingProgress>(OnLoadingProgress)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__21))]
		public unsafe ETTask<bool> OnOpen(string p1, string p2, string p3, bool p4)
		{
			<OnOpen>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.p2 = p2;
			obj.p3 = p3;
			obj.p4 = p4;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__22))]
		public unsafe ETTask<bool> OnOpen(List<string> p1)
		{
			<OnOpen>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnLoadingProgress(Evt_LoadingProgress loadingProgress)
		{
			int num = 3;
			float percent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (percent <= ((UnityEngine.UI.Slider)(((LoadingAnimationPanelBase)(this)).u_ComSliderSlider)).value)
					{
						return;
					}
					num = 0;
					continue;
				case 1:
					if (percent > 1908845755)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
					((UnityEngine.UI.Slider)(((LoadingAnimationPanelBase)(this)).u_ComSliderSlider)).value = (percent);
					return;
				}
				percent = loadingProgress.Percent;
				if (percent < 1913848805)
				{
					return;
				}
				num = 1;
			}
		}
	}
}
