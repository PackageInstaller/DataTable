namespace VGame.YIUI.LeagueRigister
{
	[PanelEvent]
	public sealed class LeagueRigisterPanel : LeagueRigisterPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LeagueRigisterPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LeagueRigisterPanel leagueRigisterPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((Animator)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComBtnCancelAnimator)).Play((UIAnimNameDefine.HideHash));
							eTTask = ((ETTask)(((Animator)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComRegisterAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0127;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0127;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0127:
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
		private struct <OnEventCommitActionAction>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LeagueRigisterPanel <>4__this;

			private ETCancellationToken <submission>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LeagueRigisterPanel leagueRigisterPanel = <>4__this;
				try
				{
					int num2 = 1;
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 0;
								continue;
							}
							break;
						case 2:
							if (leagueRigisterPanel._state == 0)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0032;
						case 0:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30008), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							if (leagueRigisterPanel._registration == null)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0032;
						case 3:
							<submission>5__2 = (leagueRigisterPanel._registration = new ETCancellationToken());
							((Selectable)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComBtnCommitButton)).interactable = (((byte)(0))) != 0;
							break;
						}
						try
						{
							num2 = ((num != 0) ? 1 : 7);
							while (true)
							{
								switch (num2)
								{
								case 3:
									((TMP_Text)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComTxtTipsTextMeshProUGUI)).text = (string)(Lang.GetText((900013), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
									eTTask = ((ETTask)(((Animator)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComBtnCommitAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_02a2;
								case 7:
									eTTask2 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0399;
								case 9:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_02a2;
								case 5:
									eTTask2 = ((ETTask<bool>)(LoginHelper.RegisterAsync((Scene)(YIUIComponent.ClientScene), (((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref leagueRigisterPanel._login.ZoneIDCache)))->Value), (string)(leagueRigisterPanel._login.ServerUrl), (string)(((TMP_InputField)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComInputNameTMP_InputField)).text), (EnumGenderType)((int)leagueRigisterPanel._curGender), (ETCancellationToken)(<submission>5__2), (Action<int>)(new Action<int>(leagueRigisterPanel.ShowRegistrationError))))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask2)).IsCompleted)
									{
										num2 = 8;
										continue;
									}
									goto IL_0399;
								case 4:
									if (!((ETTask<bool>)(eTTask2)).GetResult())
									{
										break;
									}
									num2 = 3;
									continue;
								case 8:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								default:
									num2 = ((num == (1)) ? 9 : 5);
									continue;
								case 6:
									((ETTask)(eTTask)).GetResult();
									if (!((ETCancellationToken)(<submission>5__2)).IsCancel())
									{
										num2 = 0;
										continue;
									}
									break;
								case 2:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 0:
									{
										((LeagueRigisterPanel)(leagueRigisterPanel)).SetState((ExprUtility.Xor((-2097817526), (-2097817525))));
										((Animator)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComBtnCancelAnimator)).Play((UIAnimNameDefine.ShowHash));
										((ETTask)(((LeagueRigisterPanel)(leagueRigisterPanel)).StartLoad())).Coroutine();
										break;
									}
									IL_0399:
									num2 = 4;
									continue;
									IL_02a2:
									num2 = 6;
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
								case 2:
									if (!((ETCancellationToken)(<submission>5__2)).IsCancel())
									{
										num2 = 0;
										continue;
									}
									break;
								default:
									if (num < 0)
									{
										num2 = 2;
										continue;
									}
									break;
								case 0:
									leagueRigisterPanel._registration = null;
									((LeagueRigisterPanel)(leagueRigisterPanel)).RefreshCommitBtn();
									break;
								}
								break;
							}
						}
						break;
						continue;
						end_IL_0032:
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
					<submission>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<submission>5__2 = null;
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
		private struct <OnEventFinishActionAsync>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LeagueRigisterPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LeagueRigisterPanel leagueRigisterPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							leagueRigisterPanel._bellBtnPlaying = (byte)(1) != 0;
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_CallNodeEnd
							{
								NodeName = "LeagueRigisterNode"
							}));
							eTTask = ((ETTask)(((Animator)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComPanellPopUp01Animator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01ad;
						default:
							if (leagueRigisterPanel._bellBtnPlaying)
							{
								break;
							}
							num2 = 0;
							continue;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ad;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								leagueRigisterPanel._bellBtnPlaying = (byte)(0) != 0;
								break;
							}
							IL_01ad:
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
		private struct <OnOpen>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LeagueRigisterPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LeagueRigisterPanel leagueRigisterPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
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
							goto IL_00eb;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00eb;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								leagueRigisterPanel._login = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_LoginComponent>();
								YIUI_LoginComponent login = leagueRigisterPanel._login;
								login.SelectedServerChanged = (System.Action)Delegate.Combine(login.SelectedServerChanged, new System.Action(leagueRigisterPanel.OnSelectedServerChanged));
								((LeagueRigisterPanel)(leagueRigisterPanel)).SetState((0));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00eb:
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
		private struct <OnOpenTween>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LeagueRigisterPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LeagueRigisterPanel leagueRigisterPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30199), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							((Animator)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComBtnCommitAnimator)).Play((UIAnimNameDefine.ShowHash));
							eTTask = ((ETTask)(((Animator)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComRegisterAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01ac;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ac;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_SpecialAudio evt_SpecialAudio = new Evt_SpecialAudio
								{
									stageType = (CommonState)(25),
									signalState = (SignalStateType)ExprUtility.Multiply((-1691519837), (0))
								};
								TraceRt.ViewEnter((1566820486 ^ 0x4C9A765B));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_SpecialAudio));
								TraceRt.ViewExit();
								break;
							}
							IL_01ac:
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
		private struct <PopCancelTips>d__51 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LeagueRigisterPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LeagueRigisterPanel leagueRigisterPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((Animator)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComPanelPopUp02Animator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0146;
						case 0:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02fb;
						case 5:
							((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(0), (string)("Play_ui_system_virtualregistration_error"), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
							((GameObject)(((UnityEngine.Component)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComPalPopRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							((Animator)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComPanelPopUp02Animator)).Play((UIAnimNameDefine.ShowHash));
							((TMP_Text)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComPalPopTxtMsgTextMeshProUGUI)).text = (string)(Lang.GetText((900017), (((byte)(0))) != 0));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ExprUtility.Add((1943620627), (-1943618627))), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_02fb;
						default:
							num2 = ((num == (1)) ? 4 : 5);
							continue;
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0146;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((GameObject)(((UnityEngine.Component)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComPalPopRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_0146:
							num2 = 3;
							continue;
							IL_02fb:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <StartLoad>d__47 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LeagueRigisterPanel <>4__this;

			private float <startTime>5__2;

			private float <perTime>5__3;

			private int <completeLine>5__4;

			private int <showedLines>5__5;

			private long <delay>5__6;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LeagueRigisterPanel leagueRigisterPanel = <>4__this;
				try
				{
					float num3 = default;
					int num2;
					switch (num)
					{
					default:
					{
						switch (0)
						{
						}
						((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(0), (string)("Play_ui_system_virtualregistration_loading"), ((ulong)(0)), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
						<startTime>5__2 = Time.time;
						<perTime>5__3 = leagueRigisterPanel._loadTime / (float)leagueRigisterPanel._totalLines;
						num3 = 1913848805;
						<completeLine>5__4 = ExprUtility.Multiply((-1691519837), (0));
						List<GameObject>.Enumerator enumerator = leagueRigisterPanel._loadingItems.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0120:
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
										goto end_IL_010f;
									}
									((GameObject)(enumerator.Current)).SetActive((((byte)(0))) != 0);
									goto IL_0120;
									continue;
									end_IL_010f:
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
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										goto IL_017a;
									}
									break;
								case 0:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_017a:
								num2 = 0;
							}
						}
						num2 = 0;
						break;
					}
					case 2:
						num2 = 24;
						break;
					case 0:
						num2 = 8;
						break;
					case 3:
						num2 = 18;
						break;
					case 1:
						num2 = 11;
						break;
					}
					ETTask eTTask = default;
					int num5 = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							if (<completeLine>5__4 >= <showedLines>5__5)
							{
								num2 = 25;
								continue;
							}
							goto IL_0888;
						case 13:
							((ETTask)(eTTask)).GetResult();
							goto IL_0240;
						case 21:
							<completeLine>5__4 = Math.Min((int)((Time.time - <startTime>5__2) / (<perTime>5__3 + (float)<delay>5__6 / 474423589)), leagueRigisterPanel._totalLines);
							num5 = 0;
							goto IL_0666;
						default:
							<showedLines>5__5 = ExprUtility.Multiply((-1691519837), (0));
							((ETTask)(((LeagueRigisterPanel)(leagueRigisterPanel)).StartTyper((<showedLines>5__5)))).Coroutine();
							<delay>5__6 = (long)ExprUtility.Multiply((((UnityEngine.Component)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComTxt_ValueText1MeshProUGUI)).GetComponent<TextAnimation>().delayBeforeAnim), (474423589));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((<delay>5__6), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_03a0;
						case 18:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0688;
						case 15:
							((Selectable)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComBtnCancelButton)).interactable = (((byte)(0))) != 0;
							((GameObject)(((UnityEngine.Component)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComPalPop1RectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((TMP_Text)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComPalPop1TxtMsgTextMeshProUGUI)).text = (string)(Lang.GetText((900018), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
							if (leagueRigisterPanel._state == (1))
							{
								num2 = 1;
								continue;
							}
							goto IL_027c;
						case 12:
							((ETTask)(((LeagueRigisterPanel)(leagueRigisterPanel)).StartTyper((<showedLines>5__5)))).Coroutine();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((<delay>5__6), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_02d2;
						case 14:
							if (<completeLine>5__4 < leagueRigisterPanel._totalLines)
							{
								num2 = 2;
								continue;
							}
							goto IL_06d9;
						case 19:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
						{
							((ETTask)(eTTask)).GetResult();
							int num4 = <showedLines>5__5;
							<showedLines>5__5 = num4 + (1);
							goto IL_0888;
						}
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02d2;
						case 17:
						{
							int index2 = <completeLine>5__4 * 2 + (1);
							((TMP_Text)(leagueRigisterPanel._loadTxtsUI[index2])).text = (string)(ZString.Format((string)("{0}%"), ((int)(num3 * -1148162845))));
							goto IL_03b8;
						}
						case 25:
							if (<completeLine>5__4 < leagueRigisterPanel._totalLines)
							{
								num2 = 12;
								continue;
							}
							goto IL_0888;
						case 22:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 16:
							if (<completeLine>5__4 < leagueRigisterPanel._totalLines)
							{
								num2 = 21;
								continue;
							}
							goto IL_06d9;
						case 10:
						{
							int index = ExprUtility.Add((num5 * 2), (1));
							((TMP_Text)(leagueRigisterPanel._loadTxtsUI[index])).text = (string)(ZString.Format((string)("{0}%"), (100)));
							num5 = ExprUtility.Add((num5), (1));
							goto IL_0666;
						}
						case 4:
							num2 = ((num5 >= <completeLine>5__4) ? 5 : 10);
							continue;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03a0;
						case 7:
						{
							((ETTask)(eTTask)).GetResult();
							int num4 = <showedLines>5__5;
							<showedLines>5__5 = ExprUtility.Add((num4), (1));
							goto IL_0240;
						}
						case 20:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 23:
							eTTask = ((ETTask)(((Animator)(((LeagueRigisterPanelBase)(leagueRigisterPanel)).u_ComPanellPopUp01Animator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_0688;
						case 1:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((leagueRigisterPanel._DilinlingCallSoundId), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							goto IL_027c;
						case 2:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((0x23965891 ^ 597055631), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 22;
								continue;
							}
							goto IL_05f5;
						case 3:
							num3 = (ExprUtility.Subtract((Time.time - (float)<delay>5__6 / 474423589), (<startTime>5__2)) - (<perTime>5__3 + (float)<delay>5__6 / 474423589) * (float)<completeLine>5__4) / <perTime>5__3;
							if (<completeLine>5__4 < leagueRigisterPanel._totalLines)
							{
								num2 = 17;
								continue;
							}
							goto IL_03b8;
						case 24:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05f5;
						case 26:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0688:
							num2 = 26;
							continue;
							IL_05f5:
							num2 = 13;
							continue;
							IL_0888:
							num2 = 3;
							continue;
							IL_03a0:
							num2 = 7;
							continue;
							IL_0666:
							num2 = 4;
							continue;
							IL_03b8:
							num2 = 14;
							continue;
							IL_06d9:
							num2 = 15;
							continue;
							IL_0240:
							num2 = 16;
							continue;
							IL_02d2:
							num2 = 6;
							continue;
							IL_027c:
							num2 = 23;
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
		private struct <StartTyper>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LeagueRigisterPanel <>4__this;

			public int index;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LeagueRigisterPanel leagueRigisterPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 8);
					TextAnimation textAnimation = default;
					TextAnimation[] array2 = default;
					int num3 = default;
					float num4 = default;
					ETTask eTTask = default;
					TextAnimation[] array = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							textAnimation = array2[num3];
							((TextAnimation)(textAnimation)).PlayAnimation((string)(null));
							((LeagueRigisterPanel)(leagueRigisterPanel)).SyncTyperMaterial((TextAnimation)(textAnimation));
							if (textAnimation.delayBeforeAnim > num4)
							{
								num2 = 3;
								continue;
							}
							goto IL_00db;
						case 0:
							num2 = ((num3 >= array2.Length) ? 4 : 6);
							continue;
						case 3:
							num4 = textAnimation.delayBeforeAnim;
							goto IL_00db;
						case 4:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((long)((num4 + array[2].totalAnimDuration) * 474423589)), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00cf;
						default:
							((GameObject)(leagueRigisterPanel._loadingItems[index])).SetActive((((byte)(1))) != 0);
							((LeagueRigisterPanel)(leagueRigisterPanel)).SetTyperEnable((index), (((byte)(1))) != 0);
							array = ((GameObject)(leagueRigisterPanel._loadingItems[index])).GetComponentsInChildren<TextAnimation>();
							num4 = 1913848805;
							array2 = array;
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_016d;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							num3 = ExprUtility.Add((num3), (1));
							goto IL_016d;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cf;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								((LeagueRigisterPanel)(leagueRigisterPanel)).SetTyperEnable((index), (((byte)(0))) != 0);
								break;
							}
							IL_016d:
							num2 = 0;
							continue;
							IL_00db:
							num2 = 1;
							continue;
							IL_00cf:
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

		private const string PercentFormat = "{0}%";

		private const string SfxLoading = "Play_ui_system_virtualregistration_loading";

		private const string SfxError = "Play_ui_system_virtualregistration_error";

		private List<TextMeshProUGUI> _loadTxtsUI;

		private List<GameObject> _loadingItems;

		private readonly int[] _loadTxtsID;

		private const int NameLegal = 900013;

		private const int NameUnlegal = 900015;

		private const int TextCancel = 900017;

		private const int TextBell = 900018;

		private int _state;

		private EnumGenderType _curGender;

		private float _loadTime;

		private int _totalLines;

		private float _startTipsTime;

		private bool _bellBtnPlaying;

		private YIUI_LoginComponent _login;

		private ETCancellationToken _registration;

		private int _DilinlingCallSoundId;

		private const int MaxInputChar = 10;

		private RectTransform _caretRt;

		private RectTransform caretRt
		{
			get
			{
				TMP_SelectionCaret tMP_SelectionCaret = default;
								goto __obf_state_565_default;
				__obf_state_565_3:
					tMP_SelectionCaret = ((UnityEngine.Component)(((LeagueRigisterPanelBase)(this)).u_ComInputNameTMP_InputField)).GetComponentInChildren<TMP_SelectionCaret>((((byte)(1))) != 0);
					if ((UnityEngine.Object)(tMP_SelectionCaret) != (UnityEngine.Object)(null))
					{
						goto __obf_state_565_2;
					}
					goto IL_0064;
				__obf_state_565_default:
					if ((UnityEngine.Object)(_caretRt) == (UnityEngine.Object)(null))
					{
						goto __obf_state_565_3;
					}
					goto IL_0064;
				__obf_state_565_2:
					_caretRt = ((Graphic)(tMP_SelectionCaret)).rectTransform;
					goto IL_0064;
				__obf_state_565_0:
					{
						return _caretRt;
					}
				IL_0064:
					goto __obf_state_565_0;


			}
		}

		protected override void Initialize()
		{
			int num = 4;
			Scene scene = default;
			int num2 = default;
			LocalStorageComponent localStorageComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					_totalLines = _loadingItems.Count;
					((Selectable)(((LeagueRigisterPanelBase)(this)).u_ComBtnCommitButton)).interactable = (((byte)(0))) != 0;
					scene = SceneUtil.FirstClientScene();
					if (scene != null)
					{
						num = 6;
						break;
					}
					return;
				case 2:
					num = ((num2 >= 5) ? 5 : 0);
					break;
				default:
					_loadTxtsUI = new List<TextMeshProUGUI>
					{
						((LeagueRigisterPanelBase)(this)).u_ComTitle_1TextMeshProUGUI,
						((LeagueRigisterPanelBase)(this)).u_ComTxt_ValueText1MeshProUGUI,
						((LeagueRigisterPanelBase)(this)).u_ComTitle_2TextMeshProUGUI,
						((LeagueRigisterPanelBase)(this)).u_ComTxt_ValueText2MeshProUGUI,
						((LeagueRigisterPanelBase)(this)).u_ComTitle_3TextMeshProUGUI,
						((LeagueRigisterPanelBase)(this)).u_ComTxt_ValueText3MeshProUGUI,
						((LeagueRigisterPanelBase)(this)).u_ComTitle_4TextMeshProUGUI,
						((LeagueRigisterPanelBase)(this)).u_ComTxt_ValueText4MeshProUGUI,
						((LeagueRigisterPanelBase)(this)).u_ComTitle_5TextMeshProUGUI,
						((LeagueRigisterPanelBase)(this)).u_ComTxt_ValueText5MeshProUGUI
					};
					_loadingItems = new List<GameObject>
					{
						((UnityEngine.Component)(((LeagueRigisterPanelBase)(this)).u_ComRegisterItemRectTransform)).gameObject,
						((UnityEngine.Component)(((LeagueRigisterPanelBase)(this)).u_ComRegisterItem_1RectTransform)).gameObject,
						((UnityEngine.Component)(((LeagueRigisterPanelBase)(this)).u_ComRegisterItem_2RectTransform)).gameObject,
						((UnityEngine.Component)(((LeagueRigisterPanelBase)(this)).u_ComRegisterItem_3RectTransform)).gameObject,
						((UnityEngine.Component)(((LeagueRigisterPanelBase)(this)).u_ComRegisterItem_4RectTransform)).gameObject
					};
					num2 = 0;
					goto IL_009d;
				case 6:
					localStorageComponent = ((Entity)(scene)).LocalStorageComp();
					if (localStorageComponent != null)
					{
						num = 3;
						break;
					}
					goto IL_0282;
				case 0:
				{
					int index = num2 * 2;
					((TMP_Text)(_loadTxtsUI[index])).text = (string)(Lang.GetText((_loadTxtsID[num2]), (((byte)(0))) != 0));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_009d;
				}
				case 3:
					((LocalStorageComponent)(localStorageComponent)).SetIntGlobalPref((string)("[Newbie]_PrefaceProgress"), (1), (string)("Newbie"));
					goto IL_0282;
				case 1:
					{
						((UnityEvent<string>)(((TMP_InputField)(((LeagueRigisterPanelBase)(this)).u_ComInputNameTMP_InputField)).onValueChanged)).AddListener((UnityAction<string>)(new UnityAction<string>(OnEditEnd)));
						return;
					}
					IL_0282:
					num = 1;
					break;
					IL_009d:
					num = 2;
					break;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			((LeagueRigisterPanel)(this)).UnbindRegistration();
		}

		private void UnbindRegistration()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_login == null)
					{
						return;
					}
					break;
				case 1:
				{
					YIUI_LoginComponent login = _login;
					login.SelectedServerChanged = (System.Action)Delegate.Remove(login.SelectedServerChanged, new System.Action(OnSelectedServerChanged));
					_login = null;
					((LeagueRigisterPanel)(this)).CancelRegistration();
					return;
				}
				}
				num = 1;
			}
		}

		private void OnSelectedServerChanged()
		{
			((LeagueRigisterPanel)(this)).CancelRegistration();
			((LeagueRigisterPanel)(this)).RefreshCommitBtn();
		}

		private void CancelRegistration()
		{
			int num = 0;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					return;
				}
				ETCancellationToken registration = _registration;
				_registration = null;
				if (registration == null)
				{
					eTCancellationToken = registration;
					num = 1;
				}
				else
				{
					eTCancellationToken = registration;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__31))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			((LeagueRigisterPanel)(this)).UnbindRegistration();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnUIClose
			{
				PanelName = "LeagueRigisterPanel"
			}));
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__33))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__34))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventRandomAction()
		{
			((TMP_InputField)(((LeagueRigisterPanelBase)(this)).u_ComInputNameTMP_InputField)).text = (string)(((LeagueRigisterPanel)(this)).GetRandomName());
		}

		protected override void OnEventCancelAction()
		{
			((ETTask)(((LeagueRigisterPanel)(this)).PopCancelTips())).Coroutine();
		}

		protected override void OnEventFinishAction()
		{
			((ETTask)(((LeagueRigisterPanel)(this)).OnEventFinishActionAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnEventFinishActionAsync>d__38))]
		private unsafe ETTask OnEventFinishActionAsync()
		{
			<OnEventFinishActionAsync>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventToggle1Action(bool p1)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					_curGender = (EnumGenderType)(1);
					((Toggle)(((LeagueRigisterPanelBase)(this)).u_ComToggle0Toggle)).SetIsOnWithoutNotify((((byte)(0))) != 0);
					goto IL_00d7;
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					num = ((!p1) ? 0 : 2);
					break;
				case 0:
					((Toggle)(((LeagueRigisterPanelBase)(this)).u_ComToggle1Toggle)).SetIsOnWithoutNotify((((byte)(1))) != 0);
					goto IL_00d7;
				case 3:
					{
						((LeagueRigisterPanel)(this)).RefreshCommitBtn();
						return;
					}
					IL_00d7:
					num = 3;
					break;
				}
			}
		}

		protected override void OnEventToggle0Action(bool p1)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					_curGender = (EnumGenderType)2;
					((Toggle)(((LeagueRigisterPanelBase)(this)).u_ComToggle1Toggle)).SetIsOnWithoutNotify((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_00eb;
				case 0:
					((Toggle)(((LeagueRigisterPanelBase)(this)).u_ComToggle0Toggle)).SetIsOnWithoutNotify((((byte)(1))) != 0);
					goto IL_00eb;
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((-440005752), (-439997305))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					num = ((!p1) ? 0 : 1);
					break;
				case 2:
					{
						((LeagueRigisterPanel)(this)).RefreshCommitBtn();
						return;
					}
					IL_00eb:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnEventCommitActionAction>d__41))]
		protected unsafe override ETTask OnEventCommitActionAction()
		{
			<OnEventCommitActionAction>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnEditEnd(string text)
		{
						goto __obf_state_566_default;
			__obf_state_566_2:
				{
					TMP_Text tMP_Text = ((TMP_InputField)(((LeagueRigisterPanelBase)(this)).u_ComInputNameTMP_InputField)).textComponent;
					((TMP_Text)(tMP_Text)).ForceMeshUpdate((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
					RectTransform rectTransform = ((TMP_Text)(tMP_Text)).rectTransform;
					Vector2 vector2 = ((RectTransform)(rectTransform)).anchoredPosition;
					((RectTransform)(rectTransform)).anchoredPosition = (new Vector2(1913848805, vector2.y));
					if ((UnityEngine.Object)(((LeagueRigisterPanel)(this)).caretRt) != (UnityEngine.Object)(null))
					{
						goto __obf_state_566_0;
					}
					goto IL_0154;
				}
			__obf_state_566_default:
				((GameObject)(((UnityEngine.Component)(((LeagueRigisterPanelBase)(this)).u_ComNameTipsPanelRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				if (text.Length > 10)
				{
					goto __obf_state_566_4;
				}
				goto IL_010c;
			__obf_state_566_0:
				{
					Vector2 vector = ((RectTransform)(((LeagueRigisterPanel)(this)).caretRt)).anchoredPosition;
					((RectTransform)(((LeagueRigisterPanel)(this)).caretRt)).anchoredPosition = (new Vector2(1913848805, vector.y));
					goto IL_0154;
				}
			__obf_state_566_4:
				((TMP_InputField)(((LeagueRigisterPanelBase)(this)).u_ComInputNameTMP_InputField)).SetTextWithoutNotify((string)(text.Substring(0, 10)));
				goto IL_010c;
			__obf_state_566_3:
				{
					((LeagueRigisterPanel)(this)).RefreshCommitBtn();
					return;
				}
			IL_0154:
				goto __obf_state_566_3;
			IL_010c:
				goto __obf_state_566_2;


		}

		private void RefreshCommitBtn()
		{
			int num = 0;
			UIButton uIButton3 = default;
			UIButton uIButton = default;
			int num2 = default;
			while (true)
			{
				UIButton uIButton2;
				UIButton uIButton4;
				int num3;
				switch (num)
				{
				case 2:
					uIButton2 = uIButton3;
					if (((TMP_InputField)(((LeagueRigisterPanelBase)(this)).u_ComInputNameTMP_InputField)).text != "")
					{
						uIButton3 = uIButton2;
						num = 1;
						break;
					}
					goto IL_00c6;
				default:
					uIButton2 = ((LeagueRigisterPanelBase)(this)).u_ComBtnCommitButton;
					if (_registration == null)
					{
						uIButton3 = uIButton2;
						num = 5;
						break;
					}
					goto IL_00c6;
				case 1:
					uIButton4 = uIButton3;
					num3 = (((uint)_curGender > (uint)ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_00d2;
				case 4:
					uIButton4 = uIButton3;
					num3 = 0;
					goto IL_00d2;
				case 5:
					uIButton2 = uIButton3;
					if (_state == 0)
					{
						uIButton3 = uIButton2;
						num = 2;
						break;
					}
					goto IL_00c6;
				case 3:
					{
						((Selectable)(uIButton)).interactable = (((byte)num2)) != 0;
						return;
					}
					IL_00d2:
					num2 = num3;
					uIButton = uIButton4;
					num = 3;
					break;
					IL_00c6:
					uIButton3 = uIButton2;
					num = 4;
					break;
				}
			}
		}

		private void ShowRegistrationError(int code)
		{
			int num = 4;
			string text = default;
			object obj4 = default;
			SvrErrorCode svrErrorCode = default;
			object obj3 = default;
			CErrorInfo cErrorInfo2 = default;
			while (true)
			{
				object obj;
				object obj2;
				switch (num)
				{
				case 8:
					text = (string)obj4;
					goto IL_0197;
				case 0:
					num = ((svrErrorCode != (SvrErrorCode)-300119) ? 9 : 5);
					break;
				case 3:
					if (svrErrorCode != (SvrErrorCode)(-300120))
					{
						num = 0;
						break;
					}
					goto IL_0041;
				case 5:
					text = Lang.GetText((900015), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0197;
				case 1:
					obj = obj3;
					if (obj == null)
					{
						obj4 = obj;
						num = 7;
						break;
					}
					goto IL_01ea;
				case 6:
					obj2 = ((CErrorInfo)(cErrorInfo2)).Text;
					goto IL_01d0;
				case 10:
				{
					CErrorInfo cErrorInfo = ((TbErrorInfo)(((Tables)(CfgManager.tables)).TbErrorInfo)).GetOrDefault((code));
					if (cErrorInfo == null)
					{
						cErrorInfo2 = cErrorInfo;
						num = 2;
					}
					else
					{
						cErrorInfo2 = cErrorInfo;
						num = 6;
					}
					break;
				}
				case 2:
					obj2 = null;
					goto IL_01d0;
				default:
					svrErrorCode = (SvrErrorCode)code;
					if ((uint)ExprUtility.Subtract(((int)svrErrorCode), (-700003)) > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_0041;
				case 9:
				{
					string text2 = ZString.Format((string)("登录失败，其他问题 {0}"), (code));
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((48971723));
					UIHelper.ShowTips((string)(text2), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 7:
					obj = string.Empty;
					goto IL_01ea;
				case 11:
					{
						((GameObject)(((UnityEngine.Component)(((LeagueRigisterPanelBase)(this)).u_ComNameTipsPanelRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
						((TMP_Text)(((LeagueRigisterPanelBase)(this)).u_ComTxtTipsTextMeshProUGUI)).text = (string)(text);
						return;
					}
					IL_0197:
					num = 11;
					break;
					IL_0041:
					num = 10;
					break;
					IL_01d0:
					obj3 = obj2;
					num = 1;
					break;
					IL_01ea:
					obj4 = obj;
					num = 8;
					break;
				}
			}
		}

		private void SetState(int state)
		{
			int num2 = default;
						goto __obf_state_567_default;
			__obf_state_567_1:
				{
					int index = num2 * 2 + (1);
					((TMP_Text)(_loadTxtsUI[index])).text = (string)(ZString.Format((string)("{0}%"), (0)));
					num2 += 1;
					goto IL_023c;
				}
			__obf_state_567_default:
				_state = state;
				((GameObject)(((UnityEngine.Component)(((LeagueRigisterPanelBase)(this)).u_ComPal1RectTransform)).gameObject)).SetActive((((_state == 0) ? ((byte)1) : ((byte)0))) != 0);
				((GameObject)(((UnityEngine.Component)(((LeagueRigisterPanelBase)(this)).u_ComPal2RectTransform)).gameObject)).SetActive((((_state == ExprUtility.Xor((-2097817526), (-2097817525))) ? ((byte)1) : ((byte)0))) != 0);
				((TMP_InputField)(((LeagueRigisterPanelBase)(this)).u_ComInputNameTMP_InputField)).text = (string)("");
				((GameObject)(((UnityEngine.Component)(((LeagueRigisterPanelBase)(this)).u_ComNameTipsPanelRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				((TMP_Text)(((LeagueRigisterPanelBase)(this)).u_ComTxtTipsTextMeshProUGUI)).text = (string)("");
				((Toggle)(((LeagueRigisterPanelBase)(this)).u_ComToggle0Toggle)).isOn = (((byte)(0))) != 0;
				((Toggle)(((LeagueRigisterPanelBase)(this)).u_ComToggle1Toggle)).isOn = (((byte)(0))) != 0;
				_curGender = (EnumGenderType)ExprUtility.Multiply((-1691519837), (0));
				((LeagueRigisterPanel)(this)).RefreshCommitBtn();
				((Selectable)(((LeagueRigisterPanelBase)(this)).u_ComBtnCancelButton)).interactable = (((byte)(1))) != 0;
				((GameObject)(((UnityEngine.Component)(((LeagueRigisterPanelBase)(this)).u_ComPalPopRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((GameObject)(((UnityEngine.Component)(((LeagueRigisterPanelBase)(this)).u_ComPalPop1RectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				num2 = 0;
				goto IL_023c;
			__obf_state_567_2:
				{
					if (num2 >= _totalLines)
					{
						return;
					}
					goto __obf_state_567_1;
				}
			IL_023c:
				goto __obf_state_567_2;


		}

		private string GetRandomName()
		{
			return "随机";
		}

		[AsyncStateMachine(typeof(<StartLoad>d__47))]
		private unsafe ETTask StartLoad()
		{
			<StartLoad>d__47 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<StartTyper>d__48))]
		private unsafe ETTask StartTyper(int index)
		{
			<StartTyper>d__48 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.index = index;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetTyperEnable(int index, bool b)
		{
			int num = 4;
			TextAnimation textAnimation = default;
			TextAnimation[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					textAnimation = array[num2];
					((Behaviour)(textAnimation)).enabled = ((b ? ((byte)1) : ((byte)0))) != 0;
					if (!b)
					{
						num = 1;
						continue;
					}
					goto IL_0093;
				case 2:
					num2 += 1;
					break;
				case 0:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					((LeagueRigisterPanel)(this)).SyncTyperMaterial((TextAnimation)(textAnimation));
					goto IL_0093;
				default:
					{
						array = ((GameObject)(_loadingItems[index])).GetComponentsInChildren<TextAnimation>();
						num2 = ExprUtility.Multiply((-1691519837), (0));
						break;
					}
					IL_0093:
					num = 2;
					continue;
				}
				num = 0;
			}
		}

		private void SyncTyperMaterial(TextAnimation typer)
		{
			int num = 7;
			Material material = default;
			Material material2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if ((UnityEngine.Object)(material) != (UnityEngine.Object)(material2))
					{
						num = 10;
						continue;
					}
					goto IL_009f;
				case 0:
					num = ((!((Material)(material2)).IsKeywordEnabled((string)("_HORIZONTAL_ON"))) ? 9 : 4);
					continue;
				case 10:
					num = (((Material)(material2)).IsKeywordEnabled((string)("_VERTICAL_ON")) ? 5 : 6);
					continue;
				case 6:
					((Material)(material)).DisableKeyword((string)("_VERTICAL_ON"));
					goto IL_0125;
				case 1:
					((Material)(material)).SetFloat((string)("_OffsetValue"), (((Material)(material2)).GetFloat((string)("_OffsetValue"))));
					goto IL_009f;
				case 4:
					((Material)(material)).EnableKeyword((string)("_HORIZONTAL_ON"));
					goto IL_0180;
				case 2:
					if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 8;
					continue;
				case 5:
					((Material)(material)).EnableKeyword((string)("_VERTICAL_ON"));
					goto IL_0125;
				case 9:
					((Material)(material)).DisableKeyword((string)("_HORIZONTAL_ON"));
					goto IL_0180;
				case 3:
					{
						((Graphic)(textMeshProUGUI)).SetMaterialDirty();
						return;
					}
					IL_009f:
					num = 3;
					continue;
					IL_0180:
					num = 1;
					continue;
					IL_0125:
					num = 0;
					continue;
				}
				textMeshProUGUI = ((UnityEngine.Component)(typer)).GetComponent<TextMeshProUGUI>();
				material2 = ((TMP_Text)(textMeshProUGUI)).fontSharedMaterial;
				material = ((Graphic)(textMeshProUGUI)).materialForRendering;
				if (!(UnityEngine.Object)(material2) == (UnityEngine.Object)(null))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<PopCancelTips>d__51))]
		private unsafe ETTask PopCancelTips()
		{
			<PopCancelTips>d__51 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public LeagueRigisterPanel()
		{
			int[] array = new int[5];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.BC96AB585EEF2531C1B8703CAB6BD4CCD7E2439BC3223292C55556BD9C2A4BF2), 20, 41, 2073997577);
			_loadTxtsID = array;
			_loadTime = -2146324607;
			_DilinlingCallSoundId = 30003;
			base..ctor();
		}
	}
}
