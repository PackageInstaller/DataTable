namespace VGame.YIUI.Phone
{
	[PanelEvent]
	public sealed class PhonePanel : PhonePanelBase, IYIUIOpen, IYIUIOpen<int, bool, OpenPhoneExtentParams>, IYIUIOpen<EPhonePanelViewEnum>, IYIUIOpen<Evt_SendChatInfoToMe>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClickSkipPhoneMsgCallback>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<ETTask> closeAction;

			public MessageBoxStyle style;

			public PhonePanel <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				PhonePanel phonePanel = <>4__this;
				try
				{
					int num = 6;
					Func<ETTask> func2 = default;
					PhoneStoryInfo phoneStoryInfo = default;
					StoryComponent storyComponent = default;
					while (true)
					{
						switch (num)
						{
						case 7:
							if (CallPhoneNodeHandler.TryBlockByReview((2)))
							{
								break;
							}
							num = 1;
							continue;
						case 5:
							num = (((PhonePanel)(phonePanel))._isCallPhone ? 7 : 8);
							continue;
						default:
						{
							Func<ETTask> func = closeAction;
							if (func == null)
							{
								func2 = func;
								num = 9;
							}
							else
							{
								func2 = func;
								num = 2;
							}
							continue;
						}
						case 9:
							num = 4;
							continue;
						case 4:
							if (style != (MessageBoxStyle)(1))
							{
								break;
							}
							num = 11;
							continue;
						case 1:
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_AnswerCallPhone
							{
								AnswerCallPhone = 2
							}));
							goto IL_00b9;
						case 2:
							func2();
							goto case 9;
						case 0:
							phoneStoryInfo = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo();
							num = ((phoneStoryInfo.StoryID != 0) ? 5 : 3);
							continue;
						case 12:
							((BasePanel)(phonePanel)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
							break;
						case 8:
							((StoryComponent)(storyComponent)).SetPhoneStoryStatus((phoneStoryInfo.StoryID), (EPhoneStoryStatus)(4));
							goto IL_00b9;
						case 3:
							((BasePanel)(phonePanel)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
							break;
						case 11:
							phonePanel.CancelNightHealth = (byte)(0) != 0;
							storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
							num = ((storyComponent == null) ? 12 : 0);
							continue;
						case 10:
							{
								((PhonePanel)(phonePanel)).SimulateAndRecordPhoneSkipPath();
								PhoneSkipHelper.HandleSkipCurrentPhoneMsg();
								((BasePanel)(phonePanel)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
								break;
							}
							IL_00b9:
							num = 10;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseForReviewAbort>d__67 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PhonePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PhonePanel phonePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 7);
					StoryComponent storyComponent = default;
					PhoneStoryInfo phoneStoryInfo = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							phonePanel.CancelNightHealth = (byte)(0) != 0;
							if (((UIBase)(phonePanel)).ActiveSelf)
							{
								num2 = 8;
								break;
							}
							goto end_IL_0037;
						case 0:
							((StoryComponent)(storyComponent)).SetPhoneStoryStatus((phoneStoryInfo.StoryID), (EPhoneStoryStatus)(4));
							goto IL_0147;
						case 9:
							phoneStoryInfo = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo();
							if (phoneStoryInfo.StoryID != 0)
							{
								num2 = 3;
								break;
							}
							goto IL_0147;
						default:
							storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
							if (storyComponent != null)
							{
								num2 = 9;
								break;
							}
							goto IL_0147;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 3:
							if (phoneStoryInfo.Status != EPhoneStoryStatus.None)
							{
								num2 = 4;
								break;
							}
							goto IL_0147;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask = ((ETTask)(((BasePanel)(phonePanel)).CloseAsync((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								break;
							}
							goto IL_0169;
						case 4:
							if (phoneStoryInfo.Status != (EPhoneStoryStatus)(4))
							{
								num2 = 0;
								break;
							}
							goto IL_0147;
						case 2:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0169;
							}
							IL_0169:
							num2 = 1;
							break;
							IL_0147:
							num2 = 6;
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
		private struct <OnCloseTween>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PhonePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PhonePanel phonePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0238;
						case 0:
							((PhonePanel)(phonePanel)).PlayCameraAnim((string)("Emote_Camera_End_Cam01"));
							goto IL_0198;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = ((ETTask)(((Animator)(((PhonePanelBase)(phonePanel)).u_ComPhone02_1052Animator)).PlayAndWaitAnimationEnd((((PhonePanel)(phonePanel)).GetPhoneEndHash()), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0238;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_0074;
						case 5:
							if ((UnityEngine.Object)(((PhonePanelBase)(phonePanel)).u_ComPhone02_1052Animator))
							{
								num2 = 4;
								continue;
							}
							goto IL_0074;
						case 8:
							if (phonePanel._curPhoneMode != (EOpenPhoneMode)2)
							{
								num2 = 0;
								continue;
							}
							goto IL_0198;
						case 9:
							((PhonePanel)(phonePanel)).BlendCamera();
							goto IL_01d1;
						default:
							((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).TryCloseSkip((string)("PhonePanel"));
							phonePanel.phoneComponent.IsOpen = (byte)(0) != 0;
							((UIEventP0)(((CallDuringPhoneViewBase)(((PhonePanelBase)(phonePanel)).u_UICallDuringPhoneView)).u_EventCloseDuring)).Invoke();
							if (!phonePanel._skipAnim)
							{
								num2 = 8;
								continue;
							}
							goto IL_01d1;
						case 3:
							{
								phonePanel._skipAnim = (byte)(0) != 0;
								((Selectable)(((PhonePanelBase)(phonePanel)).u_ComCloseBtnButton)).interactable = (((byte)(0))) != 0;
								break;
							}
							IL_01d1:
							num2 = 3;
							continue;
							IL_0198:
							num2 = 5;
							continue;
							IL_0074:
							num2 = 9;
							continue;
							IL_0238:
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
		private struct <OnOpen>d__47 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PhonePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PhonePanel phonePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007e;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((ETTask)(((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).ShowSkip((new SkipData("PhonePanel", 900002, 10, phonePanel.OnSkipEvent, (SkipPanelStyle)(1), 0))))).Coroutine();
							phonePanel._curPhoneMode = (EOpenPhoneMode)(0);
							((YIUI_PhoneComponent)(phonePanel.phoneComponent)).ChangePhoneView((EPhonePanelViewEnum)(ExprUtility.Xor((-2097817526), (-2097817525))));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_007e;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_007e:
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
		private struct <OnOpen>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public bool showSkip;

			public PhonePanel <>4__this;

			public OpenPhoneExtentParams extentParams;

			public int p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PhonePanel phonePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							phonePanel._curPhoneMode = (EOpenPhoneMode)ExprUtility.Multiply((-1691519837), (0));
							((UIBase)(((PhonePanelBase)(phonePanel)).u_UICallPhoneView)).SetActive((((byte)(0))) != 0);
							((UIBase)(((PhonePanelBase)(phonePanel)).u_UICallDuringPhoneView)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((GameObject)(((UnityEngine.Component)(((PhonePanelBase)(phonePanel)).u_ComFriendViewParentRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_01db;
						case 9:
							num2 = ((extentParams.OpenPhoneMode != (EOpenPhoneMode)2) ? 6 : 11);
							continue;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01db;
						case 2:
							((CallPhoneView)(((PhonePanelBase)(phonePanel)).u_UICallPhoneView)).Update((p1));
							goto IL_0380;
						case 14:
							phonePanel._curPhoneMode = (EOpenPhoneMode)(1);
							((GameObject)(((UnityEngine.Component)(((PhonePanelBase)(phonePanel)).u_ComFriendViewParentRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							((UIBase)(((PhonePanelBase)(phonePanel)).u_UICallDuringPhoneView)).SetActive(((extentParams.EnterCallDuringView ? ((byte)1) : ((byte)0))) != 0);
							((UIBase)(((PhonePanelBase)(phonePanel)).u_UICallPhoneView)).SetActive(((((extentParams.EnterCallDuringView ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
							num2 = ((!extentParams.EnterCallDuringView) ? 2 : 12);
							continue;
						case 11:
							((PhonePanel)(phonePanel)).SwitchToScanView((string)(null), (EPhotoOrientation)(ExprUtility.Multiply((-1691519837), (0))), ((extentParams.PlayScanOpenAnim ? ((byte)1) : ((byte)0))) != 0);
							flag = (byte)(1) != 0;
							break;
						case 10:
							((ETTask)(eTTask)).GetResult();
							if (((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((p1)) != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0153;
						case 0:
							if (p1 != PhoneCommon.SelfId)
							{
								num2 = 15;
								continue;
							}
							goto IL_0153;
						default:
							num2 = ((!showSkip) ? 16 : 8);
							continue;
						case 15:
							((BindableProperty<int>)(((YIUI_PhoneComponent)(phonePanel.phoneComponent)).GetCurDirectoryId())).Value = (p1);
							Log.LogInfo((string)("OnOpen p1={0} CurDirectoryId={1}"), (p1), (((BindableProperty<int>)(((YIUI_PhoneComponent)(phonePanel.phoneComponent)).GetCurDirectoryId())).Value));
							((YIUI_PhoneComponent)(phonePanel.phoneComponent)).ChangePhoneView((EPhonePanelViewEnum)(2));
							flag = (byte)(1) != 0;
							break;
						case 4:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 12:
							((CallDuringPhoneView)(((PhonePanelBase)(phonePanel)).u_UICallDuringPhoneView)).Update((p1), (List<int>)(null));
							goto IL_0380;
						case 5:
							num2 = ((extentParams.OpenPhoneMode == (EOpenPhoneMode)(1)) ? 14 : 9);
							continue;
						case 16:
							((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).TryCloseSkip((string)("PhonePanel"));
							goto IL_0087;
						case 8:
							((ETTask)(((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).ShowSkip((new SkipData("PhonePanel", 900002, 10, phonePanel.OnSkipEvent, (SkipPanelStyle)(1), 0))))).Coroutine();
							goto IL_0087;
						case 3:
							{
								((YIUI_PhoneComponent)(phonePanel.phoneComponent)).ChangePhoneView((EPhonePanelViewEnum)(1));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0087:
							num2 = 5;
							continue;
							IL_01db:
							num2 = 10;
							continue;
							IL_0380:
							num2 = 4;
							continue;
							IL_0153:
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
		private struct <OnOpen>d__51 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PhonePanel <>4__this;

			public Evt_SendChatInfoToMe p2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PhonePanel phonePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0116;
						default:
							((YIUI_PhoneComponent)(phonePanel.phoneComponent)).OnEvt_SendChatInfoToMe((p2));
							((YIUI_PhoneComponent)(phonePanel.phoneComponent)).ChangePhoneView((EPhonePanelViewEnum)(ExprUtility.Xor((-2097817526), (-2097817525))));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0116;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0116:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpen>d__52 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PhonePanel <>4__this;

			public EPhonePanelViewEnum p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PhonePanel phonePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d1;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00d1;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((YIUI_PhoneComponent)(phonePanel.phoneComponent)).ChangePhoneView((EPhonePanelViewEnum)((int)p1));
								flag = (byte)(1) != 0;
								break;
							}
							IL_00d1:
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
		private struct <OnOpenTween>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PhonePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PhonePanel phonePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							phonePanel.phoneComponent.IsOpen = (byte)(1) != 0;
							((PhonePanel)(phonePanel)).ChangeCamera();
							if (phonePanel._curPhoneMode != (EOpenPhoneMode)2)
							{
								num2 = 5;
								continue;
							}
							goto IL_01db;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto IL_01cf;
						case 1:
							((PhonePanel)(phonePanel)).RegisterEvent();
							if ((UnityEngine.Object)(((PhonePanelBase)(phonePanel)).u_ComPhone02_1052Animator))
							{
								num2 = 8;
								continue;
							}
							goto IL_01cf;
						case 8:
							eTTask = ((ETTask)(((Animator)(((PhonePanelBase)(phonePanel)).u_ComPhone02_1052Animator)).PlayAndWaitAnimationEnd((((PhonePanel)(phonePanel)).GetPhoneStartHash()), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00b2;
						case 7:
							((ETTask)(((PhonePanel)(phonePanel)).ReturnCamera())).Coroutine();
							goto IL_01db;
						case 5:
							if (!((PhonePanel)(phonePanel)).PlayCameraAnim((string)("Emote_Camera_Start_Cam01")))
							{
								num2 = 7;
								continue;
							}
							goto IL_01db;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b2;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((Selectable)(((PhonePanelBase)(phonePanel)).u_ComCloseBtnButton)).interactable = (((byte)(1))) != 0;
								break;
							}
							IL_01cf:
							num2 = 2;
							continue;
							IL_00b2:
							num2 = 4;
							continue;
							IL_01db:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ReturnCamera>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PhonePanel <>4__this;

			private GameObject <camera>5__2;

			private TaskAwaiter <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PhonePanel phonePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					TaskAwaiter taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							taskAwaiter.GetResult();
							UnityEngine.Object.Destroy((UnityEngine.Object)(<camera>5__2));
							<camera>5__2 = null;
							break;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 0:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_0083;
						case 4:
							<camera>5__2 = phonePanel.phoneCameraRoot;
							phonePanel.phoneCameraRoot = null;
							((GameObject)(<camera>5__2)).SetActive((((byte)(0))) != 0);
							taskAwaiter = System.Threading.Tasks.Task.Delay(500).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0083;
						default:
							{
								if ((UnityEngine.Object)(phonePanel.phoneCameraRoot))
								{
									num2 = 4;
									continue;
								}
								break;
							}
							IL_0083:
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

		private YIUI_PhoneComponent phoneComponent;

		private bool CancelNightHealth;

		private bool _skipAnim;

		private EOpenPhoneMode _curPhoneMode;

		private Vector2 _phoneRootInitPos;

		private bool _phoneRootInitPosCached;

		public const int NormalSkipTxtID = 900002;

		public const int SpecialSkipTxtID = 900008;

		private const int SkipPriority = 10;

		private const int CloseBtnSound = 9999;

		private const string ScanPhoneStartAnim = "Emote_Camera_Photo_Phone02_Start_Phone02_51051";

		private const string ScanPhoneEndAnim = "Emote_Camera_Photo_Phone02_End_Phone02_51051";

		private const string PhoneChatToScanAnim = "Emote_Camera_Photo_Phone02_Loop02_Phone02_51051";

		private const string PhoneScanToChatAnim = "Emote_Camera_Photo_Phone02_Loop01_Phone02_51051";

		private static readonly int ScanPhoneStartHash = Animator.StringToHash((string)("Emote_Camera_Photo_Phone02_Start_Phone02_51051"));

		private static readonly int ScanPhoneEndHash = Animator.StringToHash((string)("Emote_Camera_Photo_Phone02_End_Phone02_51051"));

		private static readonly int PhoneChatToScanHash = Animator.StringToHash((string)("Emote_Camera_Photo_Phone02_Loop02_Phone02_51051"));

		private static readonly int PhoneScanToChatHash = Animator.StringToHash((string)("Emote_Camera_Photo_Phone02_Loop01_Phone02_51051"));

		private ALoader _cameraAnimLoader;

		private long _cameraAnimLoaderLeaseId;

		private CinemachineVirtualCamera phoneCamera;

		private GameObject phoneCameraRoot;

		private bool _isCallPhone => _curPhoneMode == (EOpenPhoneMode)(1);

		private ALoader CameraAnimLoader
		{
			get
			{
				int num = 1;
				PhonePanel phonePanel2 = default;
				ALoader aLoader = default;
				LoaderComponent loaderComponent = default;
				PhonePanel phonePanel3 = default;
				long cameraAnimLoaderLeaseId = default;
				while (true)
				{
					PhonePanel phonePanel;
					long num2;
					switch (num)
					{
					case 3:
						phonePanel = phonePanel2;
						num2 = aLoader.LeaseId;
						goto IL_00e4;
					default:
						loaderComponent = ET.Singleton<LoaderComponent>.Instance;
						if (!((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(_cameraAnimLoader), (_cameraAnimLoaderLeaseId)))
						{
							num = 5;
							break;
						}
						goto IL_002e;
					case 5:
					{
						_cameraAnimLoader = ((LoaderComponent)(loaderComponent)).Get((string)("PhonePanel"), (((byte)(1))) != 0, (((byte)(0))) != 0);
						ALoader cameraAnimLoader = _cameraAnimLoader;
						if (cameraAnimLoader == null)
						{
							aLoader = cameraAnimLoader;
							phonePanel2 = this;
							num = 0;
						}
						else
						{
							aLoader = cameraAnimLoader;
							phonePanel2 = this;
							num = 3;
						}
						break;
					}
					case 2:
						phonePanel3._cameraAnimLoaderLeaseId = cameraAnimLoaderLeaseId;
						goto IL_002e;
					case 0:
						phonePanel = phonePanel2;
						num2 = 0;
						goto IL_00e4;
					case 4:
						{
							return _cameraAnimLoader;
						}
						IL_002e:
						num = 4;
						break;
						IL_00e4:
						cameraAnimLoaderLeaseId = num2;
						phonePanel3 = phonePanel;
						num = 2;
						break;
					}
				}
			}
		}

		private int GetPhoneStartHash()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((YIUI_PhoneComponent)(phoneComponent)).startHash;
				}
				if (_curPhoneMode != (EOpenPhoneMode)2)
				{
					num = 0;
					continue;
				}
				return ScanPhoneStartHash;
			}
		}

		private int GetPhoneEndHash()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((YIUI_PhoneComponent)(phoneComponent)).endHash;
				}
				if (_curPhoneMode != (EOpenPhoneMode)2)
				{
					num = 1;
					continue;
				}
				return ScanPhoneEndHash;
			}
		}

		protected override void Initialize()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					_phoneRootInitPos = ((RectTransform)(((PhonePanelBase)(this)).u_ComRootTransform)).anchoredPosition;
					_phoneRootInitPosCached = (byte)(1) != 0;
					return;
				}
				((Selectable)(((PhonePanelBase)(this)).u_ComCloseBtnButton)).interactable = (((byte)(0))) != 0;
				phoneComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>();
				((BindableProperty<EPhonePanelViewEnum>)(phoneComponent.CurrentView)).RegisterWithInitValue((Action<EPhonePanelViewEnum>)(new Action<EPhonePanelViewEnum>(OnCurrentViewChange)));
				CancelNightHealth = (byte)(0) != 0;
				if ((UnityEngine.Object)(((PhonePanelBase)(this)).u_ComRootTransform) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void RegisterEvent()
		{
			EventDispatcherComponent eventDispatcherComponent = YIUIComponent.EventDispatcher;
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CallPhone>)(new Action<Evt_CallPhone>(CallPhone)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CallDuringPhone>)(new Action<Evt_CallDuringPhone>(CallDuringPhone)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent<Evt_ClosePhone>((System.Action)(new System.Action(OnClosePhoneEvt)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent<Evt_CancelNightHealthPhone>((System.Action)(new System.Action(FirePhoneCancelNightHealthEvt)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent<Evt_DialogueSkip>((System.Action)(new System.Action(Skip)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_ScanMove>)(new Action<Evt_ScanMove>(OnEvt_ScanMove)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_ShowPhonePicture>)(new Action<Evt_ShowPhonePicture>(OnEvt_ShowPhonePicture)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PhoneLinkClickScanObject>)(new Action<Evt_PhoneLinkClickScanObject>(OnEvt_PhoneLinkClickScanObject)), (((byte)(0))) != 0);
		}

		private void UnRegisterEvent()
		{
			EventDispatcherComponent eventDispatcherComponent = YIUIComponent.EventDispatcher;
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CallPhone>)(new Action<Evt_CallPhone>(CallPhone)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CallDuringPhone>)(new Action<Evt_CallDuringPhone>(CallDuringPhone)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent<Evt_ClosePhone>((System.Action)(new System.Action(OnClosePhoneEvt)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent<Evt_CancelNightHealthPhone>((System.Action)(new System.Action(FirePhoneCancelNightHealthEvt)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent<Evt_DialogueSkip>((System.Action)(new System.Action(Skip)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_ScanMove>)(new Action<Evt_ScanMove>(OnEvt_ScanMove)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_ShowPhonePicture>)(new Action<Evt_ShowPhonePicture>(OnEvt_ShowPhonePicture)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PhoneLinkClickScanObject>)(new Action<Evt_PhoneLinkClickScanObject>(OnEvt_PhoneLinkClickScanObject)));
		}

		private void OnEvt_ScanMove(Evt_ScanMove evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((PhonePanelBase)(this)).u_ComRootTransform) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
				{
					RectTransform rectTransform = ((PhonePanelBase)(this)).u_ComRootTransform;
					((RectTransform)(rectTransform)).anchoredPosition = ((((RectTransform)(rectTransform)).anchoredPosition) + ((Vector2.right) * (evt.Offset)));
					return;
				}
				}
				num = 1;
			}
		}

		private void OnEvt_ShowPhonePicture(Evt_ShowPhonePicture evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PhonePanelBase)(this)).u_UILinkView == null)
					{
						return;
					}
					break;
				case 0:
					((UIBase)(((PhonePanelBase)(this)).u_UIScanView)).SetActive((((byte)(0))) != 0);
					((UIBase)(((PhonePanelBase)(this)).u_UILinkView)).SetActive((((byte)(1))) != 0);
					((LinkView)(((PhonePanelBase)(this)).u_UILinkView)).ShowLink((string)(evt.PicturePath));
					return;
				}
				num = 0;
			}
		}

		private void OnEvt_PhoneLinkClickScanObject(Evt_PhoneLinkClickScanObject evt)
		{
			((PhonePanel)(this)).SwitchToScanView((string)(evt.PhotoTag), (EPhotoOrientation)(evt.PhotoOrientation), ((evt.PlayOpenAnim ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SwitchToScanView(string photoTag = null, EPhotoOrientation photoOrientation = EPhotoOrientation.Horizontal, bool playOpenAnim = true)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if ((UnityEngine.Object)(((PhonePanelBase)(this)).u_ComPhone02_1052Animator))
					{
						num = 0;
						break;
					}
					return;
				case 0:
					((ETTask)(((Animator)(((PhonePanelBase)(this)).u_ComPhone02_1052Animator)).PlayAndWaitAnimationEnd((PhoneChatToScanHash), (1913848805), (1908845755), (0)))).Coroutine();
					return;
				case 5:
					((ScanView)(((PhonePanelBase)(this)).u_UIScanView)).EnterScanMode(((playOpenAnim ? ((byte)1) : ((byte)0))) != 0);
					goto IL_009e;
				case 3:
					if (phoneComponent.IsOpen)
					{
						num = 1;
						break;
					}
					return;
				default:
					_curPhoneMode = (EOpenPhoneMode)2;
					((UIBase)(((PhonePanelBase)(this)).u_UIScanView)).SetActive((((byte)(1))) != 0);
					num = (string.IsNullOrEmpty(photoTag) ? 5 : 4);
					break;
				case 4:
					{
						((ScanView)(((PhonePanelBase)(this)).u_UIScanView)).EnterPhotoMode((string)(photoTag), (EPhotoOrientation)((int)photoOrientation), ((playOpenAnim ? ((byte)1) : ((byte)0))) != 0);
						goto IL_009e;
					}
					IL_009e:
					num = 3;
					break;
				}
			}
		}

		public void BackToChatFromScan()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((ETTask)(((Animator)(((PhonePanelBase)(this)).u_ComPhone02_1052Animator)).PlayAndWaitAnimationEnd((PhoneScanToChatHash), (1913848805), (1908845755), (0)))).Coroutine();
					return;
				case 0:
					if ((UnityEngine.Object)(((PhonePanelBase)(this)).u_ComPhone02_1052Animator))
					{
						num = 2;
						continue;
					}
					return;
				}
				_curPhoneMode = (EOpenPhoneMode)ExprUtility.Multiply((-1691519837), (0));
				((UIBase)(((PhonePanelBase)(this)).u_UIScanView)).SetActive((((byte)(0))) != 0);
				if (phoneComponent.IsOpen)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnCurrentViewChange(EPhonePanelViewEnum ePhonePanelViewEnum)
		{
			((ETTask<BaseView>)(((BasePanel)(this)).OpenViewAsync((string)(ePhonePanelViewEnum.ToString())))).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__31))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__32))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			int num = 13;
			EPhoneStoryStatus status = default;
			StoryComponent storyComponent = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (((UIBase)(((PhonePanelBase)(this)).u_UILinkView)).ActiveSelf)
					{
						num = 8;
						break;
					}
					goto IL_0072;
				case 11:
					status = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo().Status;
					if (status != EPhoneStoryStatus.None)
					{
						num = 5;
						break;
					}
					goto IL_0240;
				default:
					((ETTask)(((PhonePanel)(this)).ReturnCamera())).Coroutine();
					((PhonePanel)(this)).UnRegisterEvent();
					((PhonePanel)(this)).SavePhoneChat();
					flag = (byte)(1) != 0;
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					num = ((YIUIComponent.EventDispatcher != null && storyComponent != null) ? 11 : 7);
					break;
				case 0:
					((PhonePanel)(this)).FirePhoneCloseEvt();
					if (flag)
					{
						num = 2;
						break;
					}
					return;
				case 10:
					if (status != (EPhoneStoryStatus)3)
					{
						num = 3;
						break;
					}
					goto IL_0240;
				case 6:
					((ETTask)(((ScanView)(((PhonePanelBase)(this)).u_UIScanView)).PlayCloseAndHide())).Coroutine();
					goto IL_01bc;
				case 1:
					if (((UIBase)(((PhonePanelBase)(this)).u_UIScanView)).ActiveSelf)
					{
						num = 6;
						break;
					}
					goto IL_01bc;
				case 5:
					if (status != (EPhoneStoryStatus)(4))
					{
						num = 10;
						break;
					}
					goto IL_0240;
				case 4:
					if (((PhonePanelBase)(this)).u_UILinkView != null)
					{
						num = 9;
						break;
					}
					goto IL_0072;
				case 12:
					if (((PhonePanelBase)(this)).u_UIScanView != null)
					{
						num = 1;
						break;
					}
					goto IL_01bc;
				case 8:
					((ETTask)(((LinkView)(((PhonePanelBase)(this)).u_UILinkView)).PlayCloseAndHide())).Coroutine();
					goto IL_0072;
				case 2:
					((PhonePanel)(this)).StopStory();
					return;
				case 7:
					flag = (byte)(0) != 0;
					goto IL_0240;
				case 3:
					{
						flag = (byte)(0) != 0;
						goto IL_0240;
					}
					IL_0240:
					num = 4;
					break;
					IL_01bc:
					num = 0;
					break;
					IL_0072:
					num = 12;
					break;
				}
			}
		}

		protected override void OnEnable()
		{
			int num = 5;
			PanelMgr panelMgr2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((RenderManager)(RenderManager.Instance)).SpecialFallBackForDLSS();
					goto IL_007a;
				case 3:
					((PanelMgr)(panelMgr2)).SetUICameraPerspective((string)("PhonePanel"));
					goto case 1;
				case 2:
				{
					PanelMgr panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
					if (panelMgr == null)
					{
						panelMgr2 = panelMgr;
						num = 1;
					}
					else
					{
						panelMgr2 = panelMgr;
						num = 3;
					}
					break;
				}
				default:
					if ((UnityEngine.Object)(RenderManager.Instance) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_007a;
				case 1:
					num = 0;
					break;
				case 0:
					{
						((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_OnPhoneVisibleChange
						{
							IsVisible = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
						}));
						return;
					}
					IL_007a:
					num = 2;
					break;
				}
			}
		}

		protected override void OnDisable()
		{
			int num = 3;
			PanelMgr panelMgr = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = 2;
					break;
				default:
					if ((UnityEngine.Object)(RenderManager.Instance) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0053;
				case 1:
				{
					PanelMgr panelMgr2 = YIUIFramework.Singleton<PanelMgr>.Inst;
					if (panelMgr2 == null)
					{
						panelMgr = panelMgr2;
						num = 5;
					}
					else
					{
						panelMgr = panelMgr2;
						num = 4;
					}
					break;
				}
				case 4:
					((PanelMgr)(panelMgr)).SetUICameraOrthographic((string)("PhonePanel"));
					goto case 5;
				case 0:
					((RenderManager)(RenderManager.Instance)).RevertToDLSS();
					goto IL_0053;
				case 2:
					{
						((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_OnPhoneVisibleChange
						{
							IsVisible = ((byte)(0) != 0)
						}));
						return;
					}
					IL_0053:
					num = 1;
					break;
				}
			}
		}

		private bool PlayCameraAnim(string animName)
		{
			int num = 1;
			AnimancerComponent animancerComponent = default;
			AnimationClip animationClip = default;
			ALoader aLoader = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					Transform transform = ((Transform)(((GameObject)(phoneCameraRoot)).transform)).Find((string)(PhoneConst.PHONE_ANIM_NODE_NAME));
					((UnityEngine.Component)(transform)).GetOrAddComponent<Animator>();
					animancerComponent = ((UnityEngine.Component)(transform)).GetOrAddComponent<AnimancerComponent>();
					animationClip = ((ALoader)(aLoader)).Load<AnimationClip>((string)(animName));
					num = ((UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null) ? 0 : 2);
					break;
				}
				case 3:
					return (byte)(0) != 0;
				default:
					aLoader = ((PhonePanel)(this)).CameraAnimLoader;
					num = ((aLoader != null) ? 4 : 3);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					((AnimancerComponent)(animancerComponent)).Play((AnimationClip)(animationClip));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		private unsafe void ChangeCamera()
		{
			GameObject gameObject = default;
			Camera camera = default;
			CinemachineBrain cinemachineBrain = default;
						goto __obf_state_411_default;
			__obf_state_411_0:
				phoneCameraRoot = new GameObject();
				gameObject = new GameObject(PhoneConst.PHONE_ANIM_NODE_NAME);
				((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GameObject)(phoneCameraRoot)).transform), (((byte)(0))) != 0);
				((Transform)(((GameObject)(phoneCameraRoot)).transform)).SetParent((Transform)(OwnerRectTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((Transform)(((GameObject)(phoneCameraRoot)).transform)).position = (((Transform)(((UnityEngine.Component)(camera)).transform)).position);
				((Transform)(((GameObject)(phoneCameraRoot)).transform)).rotation = (((Transform)(((UnityEngine.Component)(camera)).transform)).rotation);
				if (((UnityEngine.Component)(camera)).TryGetComponent(out cinemachineBrain))
				{
					goto __obf_state_411_3;
				}
				goto IL_010e;
			__obf_state_411_1:
				cinemachineBrain.m_DefaultBlend.m_Style = (CinemachineBlendDefinition.Style)(0);
				goto IL_010e;
			__obf_state_411_3:
				if ((UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null))
				{
					goto __obf_state_411_1;
				}
				goto IL_010e;
			__obf_state_411_default:
				camera = ((UICameraMgr)(UICameraMgr.Instance)).GetMainCamera();
				if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_411_0;
			__obf_state_411_4:
				{
					phoneCamera = ((GameObject)(new GameObject())).AddComponent<CinemachineVirtualCamera>();
					((Transform)(((UnityEngine.Component)(phoneCamera)).transform)).SetParent((Transform)(((GameObject)(gameObject)).transform), (((byte)(0))) != 0);
					phoneCamera.m_Lens.FieldOfView = ((Camera)(camera)).fieldOfView;
					phoneCamera.m_Lens.NearClipPlane = ((Camera)(camera)).nearClipPlane;
					phoneCamera.m_Lens.FarClipPlane = ((Camera)(camera)).farClipPlane;
					((Transform)(((UnityEngine.Component)(phoneCamera)).transform)).localPosition = (Vector3.zero);
					((Transform)(((UnityEngine.Component)(phoneCamera)).transform)).localRotation = (Quaternion.identity);
					GlobalUtil.SyncCameraShakeToGlobal((CinemachineVirtualCameraBase)(phoneCamera));
					GlobalUtil.AlignRootToShakeFreePose((Transform)(((GameObject)(phoneCameraRoot)).transform), (CinemachineBrain)(cinemachineBrain), (CinemachineVirtualCameraBase)(phoneCamera));
					((CinemachineVirtualCameraBase)(phoneCamera)).Priority = (ExprUtility.Multiply((-1393431985), (-46309109)));
					return;
				}
			IL_010e:
				goto __obf_state_411_4;


		}

		private unsafe void BlendCamera()
		{
			Camera camera = default;
			CinemachineBrain cinemachineBrain = default;
						goto __obf_state_412_default;
			__obf_state_412_3:
				if (((UnityEngine.Component)(camera)).TryGetComponent(out cinemachineBrain))
				{
					goto __obf_state_412_0;
				}
				goto IL_0077;
			__obf_state_412_default:
				camera = ((UICameraMgr)(UICameraMgr.Instance)).GetMainCamera();
				if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
				{
					goto __obf_state_412_3;
				}
				goto IL_0077;
			__obf_state_412_1:
				if ((UnityEngine.Object)(phoneCameraRoot))
				{
					goto __obf_state_412_2;
				}
				return;
			__obf_state_412_4:
				cinemachineBrain.m_DefaultBlend.m_Style = (CinemachineBlendDefinition.Style)(1);
				cinemachineBrain.m_DefaultBlend.m_Time = -1530698754;
				goto IL_0077;
			__obf_state_412_0:
				if ((UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null))
				{
					goto __obf_state_412_4;
				}
				goto IL_0077;
			__obf_state_412_2:
				{
					((GameObject)(phoneCameraRoot)).SetActive((((byte)(0))) != 0);
					return;
				}
			IL_0077:
				goto __obf_state_412_1;


		}

		[AsyncStateMachine(typeof(<ReturnCamera>d__45))]
		private unsafe ETTask ReturnCamera()
		{
			<ReturnCamera>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnDestroy()
		{
			int num = 1;
			YIUI_PhoneComponent yIUI_PhoneComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 5;
					continue;
				case 3:
					((BindableProperty<EPhonePanelViewEnum>)(yIUI_PhoneComponent.CurrentView)).UnRegister((Action<EPhonePanelViewEnum>)(new Action<EPhonePanelViewEnum>(OnCurrentViewChange)));
					goto case 2;
				case 4:
					UnityEngine.Object.Destroy((UnityEngine.Object)(phoneCameraRoot));
					phoneCameraRoot = null;
					goto IL_004c;
				case 5:
					if ((UnityEngine.Object)(phoneCameraRoot))
					{
						num = 4;
						continue;
					}
					goto IL_004c;
				case 0:
					{
						phoneCamera = null;
						return;
					}
					IL_004c:
					num = 0;
					continue;
				}
				YIUI_PhoneComponent yIUI_PhoneComponent2 = phoneComponent;
				if (yIUI_PhoneComponent2 == null)
				{
					yIUI_PhoneComponent = yIUI_PhoneComponent2;
					num = 2;
				}
				else
				{
					yIUI_PhoneComponent = yIUI_PhoneComponent2;
					num = 3;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__47))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__47 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__48))]
		public unsafe ETTask<bool> OnOpen(int p1, bool showSkip, OpenPhoneExtentParams extentParams)
		{
			<OnOpen>d__48 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.showSkip = showSkip;
			obj.extentParams = extentParams;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void CallPhone(Evt_CallPhone p2)
		{
			((UIBase)(((PhonePanelBase)(this)).u_UICallPhoneView)).SetActive((((byte)(1))) != 0);
			((CallPhoneView)(((PhonePanelBase)(this)).u_UICallPhoneView)).Update((p2.DirectoryId));
		}

		public void CallDuringPhone(Evt_CallDuringPhone p2)
		{
			((UIBase)(((PhonePanelBase)(this)).u_UICallDuringPhoneView)).SetActive((((byte)(1))) != 0);
			((CallDuringPhoneView)(((PhonePanelBase)(this)).u_UICallDuringPhoneView)).Update((p2.DirectoryId), (List<int>)(p2.DialogContent));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__51))]
		public unsafe ETTask<bool> OnOpen(Evt_SendChatInfoToMe p2)
		{
			<OnOpen>d__51 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p2 = p2;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__52))]
		public unsafe ETTask<bool> OnOpen(EPhonePanelViewEnum p1)
		{
			<OnOpen>d__52 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PopUpSkipPhoneDialog()
		{
			int num = 3;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 0:
					text = Lang.GetText((ExprUtility.Add((-1192479093), (1193379101))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0094;
				default:
					num = ((!PhoneSkipHelper.CheckHasImportant()) ? 2 : 0);
					break;
				case 2:
					text = Lang.GetText((900002), (((byte)(0))) != 0);
					goto IL_0094;
				case 1:
					{
						string contentText = (string)obj;
						MessageBoxStyle style = (MessageBoxStyle)3;
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						Evt_ShowUIPanel<OutBattlePopupData> evt_ShowUIPanel = new Evt_ShowUIPanel<OutBattlePopupData>
						{
							PanelName = "OutBattlePopupPanel",
							p1 = new OutBattlePopupData
							{
								PopupState = (CommonPopupState)(1),
								Title = "",
								Style = style,
								ContentText = contentText,
								Callback = ClickSkipPhoneMsgCallback
							}
						};
						TraceRt.ViewEnter((65372363));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
						TraceRt.ViewExit();
						return;
					}
					IL_0094:
					obj = text;
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<ClickSkipPhoneMsgCallback>d__54))]
		private unsafe ETTask ClickSkipPhoneMsgCallback(MessageBoxStyle style, Func<ETTask> closeAction)
		{
			<ClickSkipPhoneMsgCallback>d__54 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.style = style;
			obj.closeAction = closeAction;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnClosePhoneEvt()
		{
			((PhonePanel)(this)).DoCloseAction((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		protected override void OnEventClickCloseAction()
		{
			((PhonePanel)(this)).DoCloseAction((((byte)(1))) != 0);
		}

		private void SavePhoneChat()
		{
			int num = 4;
			StoryComponent storyComponent = default;
			YIUI_PhoneComponent yIUI_PhoneComponent = default;
			EPhoneStoryStatus status = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					EventDispatcherComponent eventDispatcherComponent = YIUIComponent.EventDispatcher;
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (eventDispatcherComponent != null && storyComponent != null)
					{
						num = 1;
						break;
					}
					return;
				}
				case 3:
					((YIUI_PhoneComponent)(yIUI_PhoneComponent)).SaveAllHistory();
					goto case 6;
				case 2:
					if (status != (EPhoneStoryStatus)ExprUtility.Add((2018297415), (-2018297411)))
					{
						return;
					}
					goto IL_00e0;
				case 0:
				{
					((YIUI_PhoneComponent)(phoneComponent)).RemoveChatOptionItemDatas();
					((YIUI_PhoneComponent)(phoneComponent)).ClearChatInfo();
					((YIUI_PhoneComponent)(phoneComponent)).ClearRedPoint();
					YIUI_PhoneComponent yIUI_PhoneComponent2 = phoneComponent;
					if (yIUI_PhoneComponent2 == null)
					{
						yIUI_PhoneComponent = yIUI_PhoneComponent2;
						num = 6;
					}
					else
					{
						yIUI_PhoneComponent = yIUI_PhoneComponent2;
						num = 3;
					}
					break;
				}
				case 1:
					status = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo().Status;
					if (status != EPhoneStoryStatus.None)
					{
						num = 2;
						break;
					}
					goto IL_00e0;
				case 6:
					num = 5;
					break;
				case 5:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						Evt_SaveDirectoryChat evt_SaveDirectoryChat = new Evt_SaveDirectoryChat
						{
							directoryId = ((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).GetCurDirectoryId())).Value
						};
						TraceRt.ViewEnter((95705959));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_SaveDirectoryChat));
						TraceRt.ViewExit();
						return;
					}
					IL_00e0:
					num = 0;
					break;
				}
			}
		}

		private void StopStory()
		{
			int num = 2;
			StoryComponent storyComponent = default;
			PhoneStoryInfo phoneStoryInfo = default;
			Story story = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((StoryComponent)(storyComponent)).DisposeStory((phoneStoryInfo.StoryID));
					return;
				case 3:
					num = 4;
					continue;
				case 4:
					if (CancelNightHealth)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					((Story)(story)).StopTrigger((0), (0));
					goto case 3;
				}
				storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
				phoneStoryInfo = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo();
				Story story2 = ((StoryComponent)(storyComponent)).GetStory((phoneStoryInfo.StoryID));
				if (story2 == null)
				{
					story = story2;
					num = 3;
				}
				else
				{
					story = story2;
					num = 1;
				}
			}
		}

		private void SimulateAndRecordPhoneSkipPath()
		{
			int num = 8;
			Story story = default;
			PhoneStoryInfo phoneStoryInfo = default;
			StoryComponent storyComponent = default;
			StoryPhoneComponent storyPhoneComponent2 = default;
			TriggerNode triggerNode = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					if (((Story)(story)).IsReviewing)
					{
						return;
					}
					num = 2;
					break;
				case 4:
					phoneStoryInfo = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo();
					if (phoneStoryInfo.StoryID == 0)
					{
						return;
					}
					num = 7;
					break;
				case 0:
					obj = ((StoryPhoneComponent)(storyPhoneComponent2)).CurrentPhoneNode;
					goto IL_012a;
				case 5:
					obj = null;
					goto IL_012a;
				case 6:
					triggerNode = obj2 as TriggerNode;
					if (triggerNode == null)
					{
						return;
					}
					num = 3;
					break;
				case 7:
					story = ((StoryComponent)(storyComponent)).GetStory((phoneStoryInfo.StoryID));
					if (story == null)
					{
						return;
					}
					num = 1;
					break;
				case 2:
				{
					StoryPhoneComponent storyPhoneComponent = ((Entity)(storyComponent)).GetComponent<StoryPhoneComponent>();
					if (storyPhoneComponent == null)
					{
						storyPhoneComponent2 = storyPhoneComponent;
						num = 5;
					}
					else
					{
						storyPhoneComponent2 = storyPhoneComponent;
						num = 0;
					}
					break;
				}
				default:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent == null)
					{
						return;
					}
					num = 4;
					break;
				case 3:
					{
						((Story)(story)).SimulateAndRecordSkipPath((TriggerNode)(triggerNode));
						return;
					}
					IL_012a:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}

		private void FirePhoneCloseEvt()
		{
			EventDispatcherComponent eventDispatcherComponent = default;
			StoryComponent storyComponent = default;
						goto __obf_state_413_default;
			__obf_state_413_default:
				eventDispatcherComponent = YIUIComponent.EventDispatcher;
				storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
				if (eventDispatcherComponent != null && storyComponent != null)
				{
					goto __obf_state_413_0;
				}
				goto IL_0093;
			__obf_state_413_0:
				{
					int storyID = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo().StoryID;
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_PhoneClose
					{
						StoryID = storyID,
						CancelNightHealth = CancelNightHealth
					}));
					goto IL_0093;
				}
			__obf_state_413_1:
				if (((PhonePanel)(this))._isCallPhone)
				{
					goto __obf_state_413_3;
				}
				return;
			__obf_state_413_3:
				{
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_AnswerCallPhone
					{
						AnswerCallPhone = 2
					}));
					return;
				}
			IL_0093:
				goto __obf_state_413_1;


		}

		private void FirePhoneCancelNightHealthEvt()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					CancelNightHealth = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
				EventDispatcherComponent eventDispatcherComponent = YIUIComponent.EventDispatcher;
				StoryComponent storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
				if (eventDispatcherComponent != null && storyComponent != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void OnSkipEvent(SkipOperation skipOperation, SkipData skipData)
		{
			if (skipOperation == SkipOperation.Skip)
			{
				switch (0)
				{
				}
				((PhonePanel)(this)).TrySkip();
			}
		}

		public void Skip()
		{
			((PhonePanel)(this)).Skip((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void Skip(bool skipAnim)
		{
			int num = 11;
			EPhoneStoryStatus status = default;
			StoryComponent storyComponent = default;
			PhoneStoryInfo phoneStoryInfo = default;
			int storyID = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					if (((UIBase)(((PhonePanelBase)(this)).u_UICallDuringPhoneView)).ActiveSelf)
					{
						num = 18;
						break;
					}
					goto IL_015d;
				case 13:
					if (!((PhonePanel)(this))._isCallPhone)
					{
						return;
					}
					num = 15;
					break;
				case 19:
					((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
					CancelNightHealth = (byte)(0) != 0;
					return;
				case 16:
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 17:
					num = ((status != (EPhoneStoryStatus)(4)) ? 14 : 19);
					break;
				case 3:
					CancelNightHealth = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					PhoneSkipHelper.HandleSkipCurrentPhoneMsg();
					((StoryComponent)(storyComponent)).SetPhoneStoryStatus((phoneStoryInfo.StoryID), (EPhoneStoryStatus)(4));
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 10:
					((StoryComponent)(storyComponent)).SetPhoneStoryStatus((storyID), (EPhoneStoryStatus)(4));
					((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
					CancelNightHealth = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				case 8:
					status = phoneStoryInfo.Status;
					storyID = phoneStoryInfo.StoryID;
					num = ((status != EPhoneStoryStatus.None) ? 17 : 13);
					break;
				case 6:
					if (((UIBase)(((PhonePanelBase)(this)).u_UICallPhoneView)).ActiveSelf)
					{
						num = 12;
						break;
					}
					goto IL_046c;
				case 5:
					num = ((status != (EPhoneStoryStatus)3) ? 20 : 10);
					break;
				case 1:
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					return;
				case 12:
					((CallPhoneView)(((PhonePanelBase)(this)).u_UICallPhoneView)).TriggerSkip();
					goto IL_046c;
				case 2:
					((StoryComponent)(storyComponent)).SetPhoneStoryStatus((storyID), (EPhoneStoryStatus)(4));
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
					CancelNightHealth = (byte)(0) != 0;
					return;
				case 14:
					if (status != (EPhoneStoryStatus)2)
					{
						num = 4;
						break;
					}
					goto IL_01fe;
				case 9:
					((PhonePanel)(this)).SimulateAndRecordPhoneSkipPath();
					num = ((!PhoneSkipHelper.CheckHasImportant()) ? 2 : 3);
					break;
				case 4:
					if (status != (EPhoneStoryStatus)(1))
					{
						num = 5;
						break;
					}
					goto IL_01fe;
				case 7:
					((StoryComponent)(storyComponent)).SetPhoneStoryStatus((phoneStoryInfo.StoryID), (EPhoneStoryStatus)(ExprUtility.Add((2018297415), (-2018297411))));
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					return;
				case 0:
					phoneStoryInfo = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo();
					num = ((phoneStoryInfo.StoryID != 0) ? 8 : 1);
					break;
				case 18:
					((CallDuringPhoneView)(((PhonePanelBase)(this)).u_UICallDuringPhoneView)).TriggerSkip();
					goto IL_015d;
				default:
					_skipAnim = skipAnim;
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					num = ((storyComponent != null) ? 0 : 16);
					break;
				case 20:
					{
						((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
						return;
					}
					IL_046c:
					num = 7;
					break;
					IL_01fe:
					num = 9;
					break;
					IL_015d:
					num = 6;
					break;
				}
			}
		}

		public void TrySkip()
		{
			int num = 6;
			PhoneStoryInfo phoneStoryInfo = default;
			StoryComponent storyComponent = default;
			EPhoneStoryStatus status = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					phoneStoryInfo = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo();
					num = ((phoneStoryInfo.StoryID != 0) ? 7 : 8);
					break;
				case 4:
					((PhonePanel)(this)).Skip((((byte)(0))) != 0);
					return;
				case 5:
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					return;
				case 7:
					status = phoneStoryInfo.Status;
					if (status != (EPhoneStoryStatus)2)
					{
						num = 3;
						break;
					}
					goto IL_004e;
				default:
					num = (((PhonePanel)(this)).IsSkipNeedPopup() ? 0 : 4);
					break;
				case 3:
					if (status == (EPhoneStoryStatus)(1))
					{
						goto IL_004e;
					}
					return;
				case 0:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					num = ((storyComponent == null) ? 5 : 2);
					break;
				case 8:
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 1:
					{
						((PhonePanel)(this)).PopUpSkipPhoneDialog();
						return;
					}
					IL_004e:
					num = 1;
					break;
				}
			}
		}

		private bool IsSkipNeedPopup()
		{
			int num = 4;
			PhoneStoryInfo phoneStoryInfo = default;
			StoryComponent storyComponent = default;
			EPhoneStoryStatus status = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					phoneStoryInfo = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo();
					num = ((phoneStoryInfo.StoryID != 0) ? 6 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
					status = phoneStoryInfo.Status;
					if (status != (EPhoneStoryStatus)2)
					{
						num = 1;
						break;
					}
					goto IL_0074;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					num = ((storyComponent != null) ? 7 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					if (status != (EPhoneStoryStatus)(1))
					{
						num = 0;
						break;
					}
					goto IL_0074;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_0074:
					num = 5;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<CloseForReviewAbort>d__67))]
		public unsafe ETTask CloseForReviewAbort()
		{
			<CloseForReviewAbort>d__67 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void DoCloseAction(bool considerAllowClosePhoneDelay = false)
		{
			PhoneStoryInfo phoneStoryInfo = default;
			EPhoneStoryStatus status = default;
						goto __obf_state_414_default;
			__obf_state_414_2:
				phoneStoryInfo = ((StoryComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>())).GetPhoneStoryInfo();
				status = phoneStoryInfo.Status;
				if (((PhonePanel)(this))._isCallPhone && status == EPhoneStoryStatus.None)
				{
					return;
				}
				if (considerAllowClosePhoneDelay)
				{
					goto __obf_state_414_4;
				}
				goto IL_0073;
			__obf_state_414_default:
				if (((PhonePanel)(this)).IsSkipNeedPopup())
				{
					return;
				}
				goto __obf_state_414_2;
			__obf_state_414_4:
				if (status == (EPhoneStoryStatus)3)
				{
					goto __obf_state_414_1;
				}
				goto IL_0073;
			__obf_state_414_1:
				if (Time.realtimeSinceStartup - phoneStoryInfo.WaitingPanelCloseToFinsihEnterTime < YIUI_PhoneComponent.PhoneFinishAllowClosePhoneDelay)
				{
					return;
				}
				goto IL_0073;
			__obf_state_414_0:
				{
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					((PhonePanel)(this)).Skip((((byte)(0))) != 0);
					return;
				}
			IL_0073:
				goto __obf_state_414_0;


		}
	}
}
