namespace VGame.YIUI.MonoUI.Phone
{
	public class Phone_Mono : VGameMonoUIBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AutoDestroyAfterDisableAsync>d__96 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Phone_Mono <>4__this;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Phone_Mono phone_Mono = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 1);
					TimerComponent timerComponent = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (((GameObject)(((UnityEngine.Component)(phone_Mono)).gameObject)).activeInHierarchy)
							{
								break;
							}
							num2 = 10;
							continue;
						default:
							timerComponent = ET.Singleton<TimerComponent>.Instance;
							if (timerComponent == null)
							{
								break;
							}
							num2 = 0;
							continue;
						case 3:
							if ((object)Phone_Mono.Instance != phone_Mono)
							{
								break;
							}
							num2 = 8;
							continue;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f8;
						case 5:
							if (phone_Mono._disableAutoDestroyVersion != version)
							{
								break;
							}
							num2 = 3;
							continue;
						case 0:
							eTTask = ((ETTask)(((TimerComponent)(timerComponent)).WaitAsync((10000), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00f8;
						case 7:
							if ((UnityEngine.Object)(((UnityEngine.Component)(phone_Mono)).gameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 2;
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							((ETTask)(eTTask)).GetResult();
							if (!(UnityEngine.Object)(phone_Mono) == (UnityEngine.Object)(null))
							{
								num2 = 7;
								continue;
							}
							break;
						case 10:
							if (phone_Mono._isDestroying)
							{
								break;
							}
							num2 = 5;
							continue;
						case 8:
							{
								Phone_Mono.DestroyPhone();
								break;
							}
							IL_00f8:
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
		private struct <ClickSkipPhoneMsgCallback>d__116 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<ETTask> closeAction;

			public MessageBoxStyle style;

			public Phone_Mono <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				Phone_Mono phone_Mono = <>4__this;
				try
				{
					int num = 2;
					PhoneStoryInfo phoneStoryInfo = default;
					StoryComponent storyComponent = default;
					Func<ETTask> func = default;
					while (true)
					{
						switch (num)
						{
						case 1:
							((Phone_Mono)(phone_Mono)).Close((((byte)(1))) != 0);
							break;
						case 4:
							if (CallPhoneNodeHandler.TryBlockByReview((2)))
							{
								break;
							}
							num = 10;
							continue;
						case 7:
							phoneStoryInfo = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo();
							num = ((phoneStoryInfo.StoryID != 0) ? 9 : 11);
							continue;
						default:
						{
							Func<ETTask> func2 = closeAction;
							if (func2 == null)
							{
								func = func2;
								num = 6;
							}
							else
							{
								func = func2;
								num = 12;
							}
							continue;
						}
						case 10:
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_AnswerCallPhone
							{
								AnswerCallPhone = 2
							}));
							goto IL_0074;
						case 6:
							num = 5;
							continue;
						case 9:
							num = (((Phone_Mono)(phone_Mono))._isCallPhone ? 4 : 8);
							continue;
						case 0:
							phone_Mono.CancelNightHealth = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
							num = ((storyComponent != null) ? 7 : 1);
							continue;
						case 11:
							((Phone_Mono)(phone_Mono)).Close((((byte)(1))) != 0);
							break;
						case 5:
							if (style == (MessageBoxStyle)(1))
							{
								num = 0;
								continue;
							}
							break;
						case 8:
							((StoryComponent)(storyComponent)).SetPhoneStoryStatus((phoneStoryInfo.StoryID), (EPhoneStoryStatus)(4));
							goto IL_0074;
						case 12:
							func();
							goto case 6;
						case 3:
							{
								((Phone_Mono)(phone_Mono)).SimulateAndRecordPhoneSkipPath();
								PhoneSkipHelper.HandleSkipCurrentPhoneMsg();
								((Phone_Mono)(phone_Mono)).Close((((byte)(1))) != 0);
								break;
							}
							IL_0074:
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
		private struct <CloseAsync>d__114 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Phone_Mono <>4__this;

			public bool tween;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Phone_Mono phone_Mono = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((VGameMonoUIBase)(phone_Mono)).InternalCloseTween(((tween ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_009f;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009f;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((VGameMonoUIBase)(phone_Mono)).Opened = (((byte)(0))) != 0;
								((VGameMonoUIBase)(phone_Mono)).OnClose();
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
		private struct <CloseForReviewAbort>d__129 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Phone_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Phone_Mono phone_Mono = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 9);
					PhoneStoryInfo phoneStoryInfo = default;
					ETTask eTTask = default;
					StoryComponent storyComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							if (phoneStoryInfo.Status != (EPhoneStoryStatus)ExprUtility.Add((2018297415), (-2018297411)))
							{
								num2 = 3;
								break;
							}
							goto IL_011c;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015a;
						case 6:
							if (phoneStoryInfo.Status != EPhoneStoryStatus.None)
							{
								num2 = 5;
								break;
							}
							goto IL_011c;
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = ((ETTask)(((Phone_Mono)(phone_Mono)).CloseAsync((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								break;
							}
							goto IL_015a;
						default:
							storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
							if (storyComponent != null)
							{
								num2 = 4;
								break;
							}
							goto IL_011c;
						case 3:
							((StoryComponent)(storyComponent)).SetPhoneStoryStatus((phoneStoryInfo.StoryID), (EPhoneStoryStatus)(4));
							goto IL_011c;
						case 8:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 0:
							phone_Mono.CancelNightHealth = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							if (((VGameMonoUIBase)(phone_Mono)).ActiveSelf)
							{
								num2 = 1;
								break;
							}
							goto end_IL_0037;
						case 4:
							{
								phoneStoryInfo = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo();
								if (phoneStoryInfo.StoryID != 0)
								{
									num2 = 6;
									break;
								}
								goto IL_011c;
							}
							IL_011c:
							num2 = 0;
							break;
							IL_015a:
							num2 = 8;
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
		private struct <OnCloseTween>d__90 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Phone_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Phone_Mono phone_Mono = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							if ((UnityEngine.Object)(phone_Mono.u_ComPhone02_1052Animator))
							{
								num2 = 7;
								continue;
							}
							goto IL_0074;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							((Phone_Mono)(phone_Mono)).BlendCamera();
							goto IL_021b;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto IL_0074;
						default:
							phone_Mono._canClickClose = (byte)(0) != 0;
							((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).TryCloseSkip((string)("PhonePanel"));
							phone_Mono.phoneComponent.IsOpen = (byte)(0) != 0;
							((CallDuringPhoneView_Mono)(phone_Mono.u_UICallDuringPhoneView)).OnEventCloseDuringAction();
							if (!phone_Mono._skipAnim)
							{
								num2 = 5;
								continue;
							}
							goto IL_021b;
						case 7:
							eTTask = ((ETTask)(((Animator)(phone_Mono.u_ComPhone02_1052Animator)).PlayAndWaitAnimationEnd((((Phone_Mono)(phone_Mono)).GetPhoneEndHash()), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_016c;
						case 2:
							((Phone_Mono)(phone_Mono)).PlayCameraAnim((string)("Emote_Camera_End_Cam01"));
							goto IL_00cc;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016c;
						case 5:
							if (phone_Mono._curPhoneMode != (EOpenPhoneMode)2)
							{
								num2 = 2;
								continue;
							}
							goto IL_00cc;
						case 6:
							{
								phone_Mono._skipAnim = (byte)(0) != 0;
								break;
							}
							IL_00cc:
							num2 = 8;
							continue;
							IL_016c:
							num2 = 3;
							continue;
							IL_0074:
							num2 = 9;
							continue;
							IL_021b:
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
		private struct <OnOpen>d__109 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Phone_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Phone_Mono phone_Mono = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					Evt_OpenPhoneNew evt_OpenPhoneNew = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_029a;
						case 1:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							num2 = (PhoneOpenData.TryConsume(out evt_OpenPhoneNew) ? 7 : 0);
							continue;
						default:
							num2 = ((num != (1)) ? 6 : 9);
							continue;
						case 4:
							flag = ((ETTask<bool>)(eTTask2)).GetResult();
							break;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02b2;
						case 7:
							eTTask2 = ((ETTask<bool>)(((Phone_Mono)(phone_Mono)).OnOpen((evt_OpenPhoneNew)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_029a;
						case 0:
							((ETTask)(((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).ShowSkip((new SkipData("PhonePanel", 900002, 10, phone_Mono.OnSkipEvent, (SkipPanelStyle)ExprUtility.Xor((-2097817526), (-2097817525)), 0))))).Coroutine();
							phone_Mono._curPhoneMode = (EOpenPhoneMode)(0);
							((YIUI_PhoneComponent)(phone_Mono.phoneComponent)).ChangePhoneView((EPhonePanelViewEnum)(ExprUtility.Xor((-2097817526), (-2097817525))));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_02b2;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_02b2:
							num2 = 8;
							continue;
							IL_029a:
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
		private struct <OnOpen>d__110 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Evt_OpenPhoneNew args;

			public Phone_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Phone_Mono phone_Mono = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						2 => 2, 
						1 => 21, 
						0 => 9, 
						_ => 6, 
					};
					ETTask eTTask = default;
					int directoryId = default;
					OpenPhoneExtentParams extentParams = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							((ETTask)(eTTask)).GetResult();
							flag = (byte)(1) != 0;
							break;
						case 16:
							((ETTask)(eTTask)).GetResult();
							flag = (byte)(1) != 0;
							break;
						case 19:
							if (directoryId != PhoneCommon.SelfId)
							{
								num2 = 17;
								continue;
							}
							goto IL_013b;
						case 15:
							((Phone_Mono)(phone_Mono)).SwitchToScanView((string)(args.PhotoTag), (EPhotoOrientation)(0), ((extentParams.PlayScanOpenAnim ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01c8;
						case 13:
							((CallPhoneView_Mono)(phone_Mono.u_UICallPhoneView)).UpdateData((args.DirectoryId));
							goto IL_0377;
						case 8:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							directoryId = args.DirectoryId;
							if (((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((directoryId)) != null)
							{
								num2 = 19;
								continue;
							}
							goto IL_013b;
						default:
							num2 = ((!args.ShowSkip) ? 12 : 14);
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012f;
						case 18:
							phone_Mono._curPhoneMode = (EOpenPhoneMode)(0);
							((VGameMonoUIBase)(phone_Mono.u_UIChatView)).SetActive((((byte)(1))) != 0);
							((VGameMonoUIBase)(phone_Mono.u_UICallPhoneView)).SetActive((((byte)(0))) != 0);
							((VGameMonoUIBase)(phone_Mono.u_UICallDuringPhoneView)).SetActive((((byte)(0))) != 0);
							((GameObject)(((UnityEngine.Component)(phone_Mono.u_ComFriendViewParentRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_012f;
						case 10:
							num2 = ((extentParams.OpenPhoneMode != (EOpenPhoneMode)2) ? 18 : 15);
							continue;
						case 14:
							((ETTask)(((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).ShowSkip((new SkipData("PhonePanel", 900002, ExprUtility.Add((-201418147), (201418157)), phone_Mono.OnSkipEvent, (SkipPanelStyle)(1), 0))))).Coroutine();
							goto IL_0528;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0250;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0250;
						case 21:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c8;
						case 22:
							extentParams = args.ExtentParams;
							num2 = ((extentParams.OpenPhoneMode == (EOpenPhoneMode)ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 10);
							continue;
						case 20:
							((CallDuringPhoneView_Mono)(phone_Mono.u_UICallDuringPhoneView)).UpdateData((args.DirectoryId), (List<int>)(null));
							goto IL_0377;
						case 3:
							phone_Mono._curPhoneMode = (EOpenPhoneMode)(1);
							((GameObject)(((UnityEngine.Component)(phone_Mono.u_ComFriendViewParentRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((VGameMonoUIBase)(phone_Mono.u_UICallDuringPhoneView)).SetActive(((extentParams.EnterCallDuringView ? ((byte)1) : ((byte)0))) != 0);
							((VGameMonoUIBase)(phone_Mono.u_UIChatView)).SetActive((((byte)(0))) != 0);
							((VGameMonoUIBase)(phone_Mono.u_UICallPhoneView)).SetActive(((((extentParams.EnterCallDuringView ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
							num2 = (extentParams.EnterCallDuringView ? 20 : 13);
							continue;
						case 17:
							((BindableProperty<int>)(((YIUI_PhoneComponent)(phone_Mono.phoneComponent)).GetCurDirectoryId())).Value = (directoryId);
							Log.LogInfo((string)("OnOpen directoryId={0} CurDirectoryId={1}"), (directoryId), (((BindableProperty<int>)(((YIUI_PhoneComponent)(phone_Mono.phoneComponent)).GetCurDirectoryId())).Value));
							((YIUI_PhoneComponent)(phone_Mono.phoneComponent)).ChangePhoneView((EPhonePanelViewEnum)(2));
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 12:
							((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).TryCloseSkip((string)("PhonePanel"));
							goto IL_0528;
						case 7:
							{
								((YIUI_PhoneComponent)(phone_Mono.phoneComponent)).ChangePhoneView((EPhonePanelViewEnum)(1));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0377:
							num2 = 5;
							continue;
							IL_0250:
							num2 = 4;
							continue;
							IL_0528:
							num2 = 22;
							continue;
							IL_01c8:
							num2 = 16;
							continue;
							IL_012f:
							num2 = 0;
							continue;
							IL_013b:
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
		private struct <OnOpenTween>d__89 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Phone_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Phone_Mono phone_Mono = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							if (!((Phone_Mono)(phone_Mono)).PlayCameraAnim((string)("Emote_Camera_Start_Cam01")))
							{
								num2 = 8;
								continue;
							}
							goto IL_00b0;
						case 8:
							((ETTask)(((Phone_Mono)(phone_Mono)).ReturnCamera())).Coroutine();
							goto IL_00b0;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto IL_0087;
						case 2:
							((Phone_Mono)(phone_Mono)).RegisterEvent();
							if ((UnityEngine.Object)(phone_Mono.u_ComPhone02_1052Animator))
							{
								num2 = 6;
								continue;
							}
							goto IL_0087;
						default:
							phone_Mono.phoneComponent.IsOpen = (byte)(1) != 0;
							((Phone_Mono)(phone_Mono)).ChangeCamera();
							if (phone_Mono._curPhoneMode != (EOpenPhoneMode)2)
							{
								num2 = 3;
								continue;
							}
							goto IL_00b0;
						case 6:
							eTTask = ((ETTask)(((Animator)(phone_Mono.u_ComPhone02_1052Animator)).PlayAndWaitAnimationEnd((((Phone_Mono)(phone_Mono)).GetPhoneStartHash()), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0067;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0067;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								phone_Mono._canClickClose = (byte)(1) != 0;
								break;
							}
							IL_0067:
							num2 = 7;
							continue;
							IL_00b0:
							num2 = 2;
							continue;
							IL_0087:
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
		private struct <OpenAsync>d__47 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Phone_Mono> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Phone_Mono phone_Mono;
				try
				{
					int num2 = ((num != 0) ? 15 : 0);
					Phone_Mono phone_Mono2 = default;
					Camera camera = default;
					ETTask eTTask = default;
					GameObject gameObject = default;
					ETTask<GameObject> eTTask2 = default;
					GameObject gameObject2 = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							UnityEngine.Debug.LogError(("[Phone_Mono] 打开失败，缓存中找不到资源 path=VGameUI/Phone_New/Prefabs/PhoneRoot.prefab"));
							Phone_Mono.ReleasePendingLease();
							phone_Mono = null;
							break;
						case 12:
							phone_Mono2._fovCompensation = CameraFovCompensation.Attach((Camera)(camera), (Transform)(((UnityEngine.Component)(phone_Mono2)).transform), (phone_Mono2.referenceFov));
							goto IL_02bb;
						case 19:
							((VGameMonoUIBase)(phone_Mono2)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto IL_01c8;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0455;
						case 17:
							((ETTask)(eTTask)).GetResult();
							goto IL_00cc;
						case 2:
							num2 = (((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_lease)))->IsValid ? 24 : 16);
							continue;
						case 10:
							if (!phone_Mono2._openRequested)
							{
								num2 = 19;
								continue;
							}
							goto IL_01c8;
						case 8:
							num2 = (AssetScopeBinder.Bind((UnityEngine.Component)(((GameObject)(gameObject)).transform), (s_lease)) ? 18 : 5);
							continue;
						case 3:
							eTTask2 = (ETTask<GameObject>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0103;
						case 21:
							if ((UnityEngine.Object)(Phone_Mono.Instance) != (UnityEngine.Object)(null))
							{
								num2 = 14;
								continue;
							}
							if (!s_Preloaded)
							{
								num2 = 20;
								continue;
							}
							goto IL_00cc;
						case 7:
							UnityEngine.Debug.LogError(("[Phone_Mono] 预制体上没有 Phone_Mono 组件 path=VGameUI/Phone_New/Prefabs/PhoneRoot.prefab"));
							VGameMonoUIBase.DestroyUI((GameObject)(gameObject));
							Phone_Mono.ClearPreloadState();
							phone_Mono = null;
							break;
						case 14:
							((VGameMonoUIBase)(Phone_Mono.Instance)).SetActive((((byte)(1))) != 0);
							phone_Mono = Phone_Mono.Instance;
							break;
						case 16:
							UnityEngine.Debug.LogError(("[Phone_Mono] 打开失败：预载未完成或已失败"));
							Phone_Mono.ReleasePendingLease();
							phone_Mono = null;
							break;
						default:
							num2 = ((num == (1)) ? 3 : 21);
							continue;
						case 5:
							UnityEngine.Debug.LogError(("[Phone_Mono] 绑定资源作用域失败 path=VGameUI/Phone_New/Prefabs/PhoneRoot.prefab"));
							Phone_Mono.ReleasePendingLease();
							UnityEngine.Object.Destroy((UnityEngine.Object)(gameObject));
							phone_Mono = null;
							break;
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Phone_Mono>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							camera = Camera.main;
							if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
							{
								num2 = 12;
								continue;
							}
							goto IL_02bb;
						case 4:
							UnityEngine.Debug.LogError(("[Phone_Mono] 实例化失败 path=VGameUI/Phone_New/Prefabs/PhoneRoot.prefab"));
							Phone_Mono.ReleasePendingLease();
							phone_Mono = null;
							break;
						case 18:
							phone_Mono2 = ((GameObject)(gameObject)).GetComponent<Phone_Mono>();
							num2 = (((object)phone_Mono2 != null) ? 9 : 7);
							continue;
						case 22:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<Phone_Mono>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 24:
							gameObject2 = AssetCache.GetCachedAsset<GameObject>((string)("VGameUI/Phone_New/Prefabs/PhoneRoot.prefab"));
							num2 = ((!(UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null)) ? 13 : 6);
							continue;
						case 13:
							eTTask2 = ((ETTask<GameObject>)(ResManager.InstantiatePrefabAsync((GameObject)(gameObject2), (Transform)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask<GameObject>)(eTTask2)).IsCompleted)
							{
								num2 = 22;
								continue;
							}
							goto IL_0103;
						case 23:
							gameObject = ((ETTask<GameObject>)(eTTask2)).GetResult();
							num2 = ((!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null)) ? 8 : 4);
							continue;
						case 20:
							eTTask = ((ETTask)(Phone_Mono.PreloadAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0455;
						case 1:
							{
								phone_Mono = phone_Mono2;
								break;
							}
							IL_0103:
							num2 = 23;
							continue;
							IL_01c8:
							num2 = 1;
							continue;
							IL_02bb:
							num2 = 10;
							continue;
							IL_00cc:
							num2 = 2;
							continue;
							IL_0455:
							num2 = 17;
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
					((ETAsyncTaskMethodBuilder<Phone_Mono>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<Phone_Mono>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((Phone_Mono)(phone_Mono));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Phone_Mono>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenOnEnableAsync>d__93 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Phone_Mono <>4__this;

			private ETTask <tweenTask>5__2;

			private bool <success>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Phone_Mono phone_Mono = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 8);
					Phone_Mono phone_Mono3 = default;
					Evt_OpenPhoneNew evt_OpenPhoneNew = default;
					ETTask eTTask2 = default;
					ETTask<bool> eTTask = default;
					Phone_Mono phone_Mono4 = default;
					int curPhoneMode = default;
					while (true)
					{
						Phone_Mono phone_Mono2;
						int num3;
						switch (num2)
						{
						case 10:
							phone_Mono2 = phone_Mono3;
							num3 = 0;
							goto IL_02e3;
						case 0:
							phone_Mono2 = phone_Mono3;
							num3 = (int)evt_OpenPhoneNew.ExtentParams.OpenPhoneMode;
							goto IL_02e3;
						case 5:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0262;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((ETTask)(eTTask2)).GetResult();
							num2 = ((!<success>5__3) ? 4 : 2);
							continue;
						default:
							num2 = ((num == (1)) ? 5 : 1);
							continue;
						case 1:
							phone_Mono._openRequested = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							if (!PhoneOpenData.TryPeek(out evt_OpenPhoneNew))
							{
								phone_Mono3 = phone_Mono;
								num2 = 10;
							}
							else
							{
								phone_Mono3 = phone_Mono;
								num2 = 0;
							}
							continue;
						case 11:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 12:
							phone_Mono4._curPhoneMode = (EOpenPhoneMode)curPhoneMode;
							<tweenTask>5__2 = ((VGameMonoUIBase)(phone_Mono)).InternalOpenTween((((byte)(1))) != 0);
							eTTask = ((ETTask<bool>)(((VGameMonoUIBase)(phone_Mono)).OnOpen())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0089;
						case 6:
						{
							bool flag = ((ETTask<bool>)(eTTask)).GetResult();
							<success>5__3 = flag;
							eTTask2 = ((ETTask)(<tweenTask>5__2)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0262;
						}
						case 4:
							((Phone_Mono)(phone_Mono)).Close((((byte)(0))) != 0);
							break;
						case 9:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0089;
						case 2:
							{
								((VGameMonoUIBase)(phone_Mono)).Opened = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
								break;
							}
							IL_02e3:
							curPhoneMode = num3;
							phone_Mono4 = phone_Mono2;
							num2 = 12;
							continue;
							IL_0089:
							num2 = 6;
							continue;
							IL_0262:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<tweenTask>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<tweenTask>5__2 = null;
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
		private struct <OpenViewAsync>d__88 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public EPhonePanelViewEnum viewEnum;

			public Phone_Mono <>4__this;

			private VGameMonoUIBase <view>5__2;

			private ETTask <tweenTask>5__3;

			private bool <success>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Phone_Mono phone_Mono = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 5, 
						0 => 2, 
						1 => 19, 
						_ => 9, 
					};
					VGameMonoUIBase vGameMonoUIBase = default;
					ETTask<bool> eTTask = default;
					ETTask eTTask2 = default;
					EPhonePanelViewEnum ePhonePanelViewEnum = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
							vGameMonoUIBase = phone_Mono.u_UIFriendView;
							goto IL_022a;
						case 1:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 19:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 16:
						{
							bool flag = ((ETTask<bool>)(eTTask)).GetResult();
							<success>5__4 = flag;
							eTTask2 = ((ETTask)(<tweenTask>5__3)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_01bf;
						}
						case 6:
							((ETTask)(eTTask2)).GetResult();
							((VGameMonoUIBase)(phone_Mono._currentView)).OnClose();
							goto IL_0448;
						default:
							ePhonePanelViewEnum = viewEnum;
							num2 = ((ePhonePanelViewEnum == (EPhonePanelViewEnum)(1)) ? 11 : 13);
							continue;
						case 2:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01df;
						case 12:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 4:
							UnityEngine.Debug.LogError(($"[Phone_Mono] 未配置的子界面 {viewEnum}"));
							goto end_IL_0037;
						case 17:
							if ((UnityEngine.Object)(phone_Mono._currentView) != (UnityEngine.Object)(null))
							{
								num2 = 8;
								continue;
							}
							goto IL_0448;
						case 18:
							((VGameMonoUIBase)(<view>5__2)).Opened = (((byte)(1))) != 0;
							goto end_IL_0037;
						case 3:
							((ETTask)(eTTask2)).GetResult();
							if (<success>5__4)
							{
								num2 = 18;
								continue;
							}
							goto end_IL_0037;
						case 13:
							if (ePhonePanelViewEnum != (EPhonePanelViewEnum)2)
							{
								vGameMonoUIBase = null;
								goto IL_022a;
							}
							num2 = 14;
							continue;
						case 14:
							vGameMonoUIBase = phone_Mono.u_UIChatView;
							goto IL_022a;
						case 8:
							((VGameMonoUIBase)(phone_Mono._currentView)).Opened = (((byte)(0))) != 0;
							eTTask2 = ((ETTask)(((VGameMonoUIBase)(phone_Mono._currentView)).InternalCloseTween((((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01df;
						case 5:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01bf;
						case 10:
							if ((object)phone_Mono._currentView != <view>5__2)
							{
								num2 = 17;
								continue;
							}
							goto IL_0448;
						case 15:
							<view>5__2 = vGameMonoUIBase;
							num2 = ((!(UnityEngine.Object)(<view>5__2) == (UnityEngine.Object)(null)) ? 10 : 4);
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 7:
							{
								phone_Mono._currentView = <view>5__2;
								((VGameMonoUIBase)(<view>5__2)).SetActive((((byte)(1))) != 0);
								<tweenTask>5__3 = ((VGameMonoUIBase)(<view>5__2)).InternalOpenTween((((byte)(1))) != 0);
								eTTask = ((ETTask<bool>)(((VGameMonoUIBase)(<view>5__2)).OnOpen())).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							IL_0448:
							num2 = 7;
							continue;
							IL_022a:
							num2 = 15;
							continue;
							IL_01bf:
							num2 = 3;
							continue;
							IL_01df:
							num2 = 6;
							continue;
						}
						num2 = 16;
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
					<view>5__2 = null;
					<tweenTask>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<view>5__2 = null;
				<tweenTask>5__3 = null;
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
		private struct <PreloadAsync>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private AssetScopeBinder.LoaderLease <lease>5__2;

			private ALoader <loader>5__3;

			private VGame.Core.Pool.PooledObject<List<string>> <__deps>5__4;

			private VGame.Core.Pool.PooledObject<HashSet<string>> <__paths>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 4 : 5);
					List<string> list = default;
					ETTask eTTask = default;
					GameObject gameObject = default;
					HashSet<string> hashSet = default;
					int num3 = default;
					string text = default;
					VGameMonoUIBase vGameMonoUIBase = default;
					bool flag = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							<__deps>5__4 = VGame.Core.Pool.ListPool<string>.Get(out list);
							break;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0130;
						case 3:
							<lease>5__2 = AssetScopeBinder.AcquireLoader((string)("MonoUI.Phone"));
							num2 = (((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <lease>5__2)))->IsValid ? 1 : 2);
							continue;
						case 8:
							if (((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_lease)))->IsValid)
							{
								Phone_Mono.ReleasePendingLease();
							}
							num2 = 3;
							continue;
						case 6:
							UnityEngine.Debug.LogError(("[Phone_Mono] 手机预制体加载失败 path=VGameUI/Phone_New/Prefabs/PhoneRoot.prefab"));
							AssetScopeBinder.Release((<lease>5__2));
							goto end_IL_0030;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							UnityEngine.Debug.LogError(("[Phone_Mono] 预载失败，loader 不可用"));
							goto end_IL_0030;
						default:
							if (num == (1))
							{
								break;
							}
							if (s_Preloaded)
							{
								goto end_IL_0030;
							}
							num2 = 8;
							continue;
						case 9:
							((ETTask)(eTTask)).GetResult();
							gameObject = AssetCache.GetCachedAsset<GameObject>((string)("VGameUI/Phone_New/Prefabs/PhoneRoot.prefab"));
							num2 = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 6 : 7);
							continue;
						case 1:
							{
								<loader>5__3 = <lease>5__2.Loader;
								((ALoader)(<loader>5__3)).AddLoadTask<GameObject>((string)("VGameUI/Phone_New/Prefabs/PhoneRoot.prefab"));
								eTTask = ((ETTask)(((ALoader)(<loader>5__3)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0130;
							}
							IL_0130:
							num2 = 9;
							continue;
						}
						try
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
									{
										goto IL_02ae;
									}
									break;
								case 0:
									<__paths>5__5 = VGame.Core.Pool.HashSetPool<string>.Get(out hashSet);
									break;
								}
								break;
								IL_02ae:
								num2 = 0;
							}
							try
							{
								num2 = 5;
								while (true)
								{
									switch (num2)
									{
									case 12:
										num3 += ExprUtility.Xor((-2097817526), (-2097817525));
										goto IL_03d9;
									case 0:
										eTTask = ((ETTask)(((ALoader)(<loader>5__3)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 9;
											continue;
										}
										goto IL_0330;
									case 11:
										((ETTask)(eTTask)).GetResult();
										goto IL_03aa;
									case 8:
										if (((HashSet<string>)(hashSet)).Add((string)(text)))
										{
											num2 = 4;
											continue;
										}
										goto IL_048b;
									case 13:
										((VGameMonoUIBase)(vGameMonoUIBase)).GetDependentRes((List<string>)(list));
										goto IL_03e5;
									case 4:
										((ALoader)(<loader>5__3)).AddLoadTask((string)(text));
										flag = (byte)(1) != 0;
										goto IL_048b;
									case 10:
										text = list[num3];
										if (!string.IsNullOrEmpty(text))
										{
											num2 = 8;
											continue;
										}
										goto IL_048b;
									default:
										num2 = ((num == (1)) ? 2 : 7);
										continue;
									case 9:
										num = (<>1__state = 1);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 2:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0330;
									case 3:
										if (num3 >= list.Count)
										{
											if (flag)
											{
												num2 = 0;
												continue;
											}
											goto IL_03aa;
										}
										num2 = 10;
										continue;
									case 7:
										vGameMonoUIBase = ((GameObject)(gameObject)).GetComponent<VGameMonoUIBase>();
										if ((object)vGameMonoUIBase != null)
										{
											num2 = 13;
											continue;
										}
										goto IL_03e5;
									case 6:
										((HashSet<string>)(hashSet)).Add((string)("VGameUI/Phone_New/Prefabs/PhoneRoot.prefab"));
										flag = (byte)(0) != 0;
										num3 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_03d9;
									case 1:
										{
											s_lease = <lease>5__2;
											s_Preloaded = (byte)(1) != 0;
											break;
										}
										IL_048b:
										num2 = 12;
										continue;
										IL_03aa:
										num2 = 1;
										continue;
										IL_03d9:
										num2 = 3;
										continue;
										IL_0330:
										num2 = 11;
										continue;
										IL_03e5:
										num2 = 6;
										continue;
									}
									break;
								}
							}
							finally
							{
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 1:
										((IDisposable)<__paths>5__5/*cast due to constrained. prefix*/).Dispose();
										break;
									default:
										if (num < 0)
										{
											num2 = 1;
											continue;
										}
										break;
									}
									break;
								}
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									((IDisposable)<__deps>5__4/*cast due to constrained. prefix*/).Dispose();
									break;
								default:
									if (num < 0)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						break;
						continue;
						end_IL_0030:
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
					<lease>5__2 = default;
					<loader>5__3 = null;
					<__deps>5__4 = default;
					<__paths>5__5 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<lease>5__2 = default;
				<loader>5__3 = null;
				<__deps>5__4 = default;
				<__paths>5__5 = default;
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
		private struct <ReturnCamera>d__107 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Phone_Mono <>4__this;

			private GameObject <camera>5__2;

			private TaskAwaiter <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Phone_Mono phone_Mono = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					TaskAwaiter taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_0154;
						case 2:
							<camera>5__2 = phone_Mono.phoneCameraRoot;
							phone_Mono.phoneCameraRoot = null;
							((GameObject)(<camera>5__2)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							taskAwaiter = System.Threading.Tasks.Task.Delay(500).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0154;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						default:
							if ((UnityEngine.Object)(phone_Mono.phoneCameraRoot))
							{
								num2 = 2;
								continue;
							}
							break;
						case 4:
							{
								taskAwaiter.GetResult();
								UnityEngine.Object.Destroy((UnityEngine.Object)(<camera>5__2));
								<camera>5__2 = null;
								break;
							}
							IL_0154:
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

		public const string ResPath = "VGameUI/Phone_New/Prefabs/PhoneRoot.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "Phone";

		public static string ChatEmojiItem = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatEmojiItem_Mono.prefab";

		public static string ChatEmojiItemSelf = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatEmojiItemSelf_Mono.prefab";

		public static string ChatEndItem = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatEndItem_Mono.prefab";

		public static string ChatImageItem = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatImageItem_Mono.prefab";

		public static string ChatImageItemSelf = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatImageItemSelf_Mono.prefab";

		public static string ChatItem = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatItem_Mono.prefab";

		public static string ChatItemOtherSide = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatItemOtherSide_Mono.prefab";

		public static string ChatLineItem = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatLineItem_Mono.prefab";

		public static string ChatLinkItem = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatLinkItem_Mono.prefab";

		public static string ChatLinkItemSelf = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatLinkItemSelf_Mono.prefab";

		public static string ChatOptionItem = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatOptionItem_Mono.prefab";

		public static string ChatSystemItem = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatSystemItem_Mono.prefab";

		public static string ChatWithdrawItem = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatWithdrawItem_Mono.prefab";

		public static string FriendHeadIconItem = "VGameUI/Phone_New/Prefabs/DependentRes/Item/FriendHeadIconItem_Mono.prefab";

		public static string FriendViewItem = "VGameUI/Phone_New/Prefabs/DependentRes/Item/FriendViewItem_Mono.prefab";

		public static string PhoneBgItem = "VGameUI/Phone_New/Prefabs/DependentRes/Item/PhoneBgItem_Mono.prefab";

		public const int NormalSkipTxtID = 900002;

		public const int SpecialSkipTxtID = 900008;

		private const int SkipPriority = 10;

		private const int CloseBtnSound = 9999;

		public Transform u_ComRootTransform;

		public Animator u_ComPhone02_1052Animator;

		public RectTransform u_ComFriendViewParentRectTransform;

		public CallPhoneView_Mono u_UICallPhoneView;

		public CallDuringPhoneView_Mono u_UICallDuringPhoneView;

		public ScanView_Mono u_UIScanView;

		public LinkView_Mono u_UILinkView;

		public BoxCollider phoneCollider;

		public float referenceFov = 1608264047;

		private CameraFovCompensation _fovCompensation;

		public FriendView_Mono u_UIFriendView;

		public ChatView_Mono u_UIChatView;

		private const string LoaderName = "MonoUI.Phone";

		private static bool s_Preloaded;

		private static AssetScopeBinder.LoaderLease s_lease;

		private YIUI_PhoneComponent phoneComponent;

		private bool CancelNightHealth;

		private bool _skipAnim;

		private EOpenPhoneMode _curPhoneMode;

		private Vector3 _phoneRootInitPos;

		private bool _phoneRootInitPosCached;

		private bool _openRequested;

		private const long DisableAutoDestroyDelayMs = 10000L;

		private int _disableAutoDestroyVersion;

		private bool _isDestroying;

		private VGameMonoUIBase _currentView;

		private const string ScanPhoneStartAnim = "Emote_Camera_Photo_Phone02_Start_Phone02_51051";

		private const string ScanPhoneEndAnim = "Emote_Camera_Photo_Phone02_End_Phone02_51051";

		private const string PhoneChatToScanAnim = "Emote_Camera_Photo_Phone02_Loop02_Phone02_51051";

		private const string PhoneScanToChatAnim = "Emote_Camera_Photo_Phone02_Loop01_Phone02_51051";

		private static readonly int ScanPhoneStartHash = Animator.StringToHash((string)("Emote_Camera_Photo_Phone02_Start_Phone02_51051"));

		private static readonly int ScanPhoneEndHash = Animator.StringToHash((string)("Emote_Camera_Photo_Phone02_End_Phone02_51051"));

		private static readonly int PhoneChatToScanHash = Animator.StringToHash((string)("Emote_Camera_Photo_Phone02_Loop02_Phone02_51051"));

		private static readonly int PhoneScanToChatHash = Animator.StringToHash((string)("Emote_Camera_Photo_Phone02_Loop01_Phone02_51051"));

		private bool _canClickClose;

		private ALoader _cameraAnimLoader;

		private long _cameraAnimLoaderLeaseId;

		private CinemachineVirtualCamera phoneCamera;

		private GameObject phoneCameraRoot;

		public static Phone_Mono Instance { get; private set; }

		private bool _isCallPhone => _curPhoneMode == (EOpenPhoneMode)ExprUtility.Xor((-2097817526), (-2097817525));

		private ALoader CameraAnimLoader
		{
			get
			{
				int num = 5;
				Phone_Mono phone_Mono = default;
				Phone_Mono phone_Mono3 = default;
				long cameraAnimLoaderLeaseId = default;
				LoaderComponent loaderComponent = default;
				ALoader aLoader = default;
				while (true)
				{
					Phone_Mono phone_Mono2;
					long num2;
					switch (num)
					{
					case 3:
						phone_Mono2 = phone_Mono;
						num2 = 0;
						goto IL_00e7;
					case 4:
						phone_Mono3._cameraAnimLoaderLeaseId = cameraAnimLoaderLeaseId;
						goto IL_0026;
					default:
						loaderComponent = ET.Singleton<LoaderComponent>.Instance;
						if (!((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(_cameraAnimLoader), (_cameraAnimLoaderLeaseId)))
						{
							num = 1;
							break;
						}
						goto IL_0026;
					case 0:
						phone_Mono2 = phone_Mono;
						num2 = aLoader.LeaseId;
						goto IL_00e7;
					case 1:
					{
						_cameraAnimLoader = ((LoaderComponent)(loaderComponent)).Get((string)("Phone"), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						ALoader cameraAnimLoader = _cameraAnimLoader;
						if (cameraAnimLoader == null)
						{
							aLoader = cameraAnimLoader;
							phone_Mono = this;
							num = 3;
						}
						else
						{
							aLoader = cameraAnimLoader;
							phone_Mono = this;
							num = 0;
						}
						break;
					}
					case 2:
						{
							return _cameraAnimLoader;
						}
						IL_0026:
						num = 2;
						break;
						IL_00e7:
						cameraAnimLoaderLeaseId = num2;
						phone_Mono3 = phone_Mono2;
						num = 4;
						break;
					}
				}
			}
		}

		public override void GetDependentRes(List<string> lstRes)
		{
			((VGameMonoUIBase)(this)).GetDependentRes((List<string>)(lstRes));
			Phone_Mono.StaticGetDependentRes((List<string>)(lstRes));
		}

		public static void StaticGetDependentRes(List<string> lstRes)
		{
			lstRes.Add(ChatEmojiItem);
			lstRes.Add(ChatEmojiItemSelf);
			lstRes.Add(ChatEndItem);
			lstRes.Add(ChatImageItem);
			lstRes.Add(ChatImageItemSelf);
			lstRes.Add(ChatItem);
			lstRes.Add(ChatItemOtherSide);
			lstRes.Add(ChatLineItem);
			lstRes.Add(ChatLinkItem);
			lstRes.Add(ChatLinkItemSelf);
			lstRes.Add(ChatOptionItem);
			lstRes.Add(ChatSystemItem);
			lstRes.Add(ChatWithdrawItem);
			lstRes.Add(FriendHeadIconItem);
			lstRes.Add(FriendViewItem);
			lstRes.Add(PhoneBgItem);
		}

		private static void ClearPreloadState()
		{
			s_lease = default;
			s_Preloaded = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private unsafe static void ReleasePendingLease()
		{
						goto __obf_state_1178_default;
			__obf_state_1178_0:
				AssetScopeBinder.Release((s_lease));
				goto IL_004e;
			__obf_state_1178_default:
				if (((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_lease)))->IsValid)
				{
					goto __obf_state_1178_0;
				}
				goto IL_004e;
			__obf_state_1178_2:
				{
					Phone_Mono.ClearPreloadState();
					return;
				}
			IL_004e:
				goto __obf_state_1178_2;


		}

		[AsyncStateMachine(typeof(<PreloadAsync>d__46))]
		public unsafe static ETTask PreloadAsync()
		{
			<PreloadAsync>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenAsync>d__47))]
		public unsafe static ETTask<Phone_Mono> OpenAsync()
		{
			<OpenAsync>d__47 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Phone_Mono>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Phone_Mono>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<Phone_Mono>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public unsafe static void DestroyPhone()
		{
			LoaderComponent loaderComponent = default;
						goto __obf_state_1179_default;
			__obf_state_1179_default:
				if ((UnityEngine.Object)(Phone_Mono.Instance) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1179_2;
				}
				Phone_Mono.ReleasePendingLease();
				goto IL_00f9;
			__obf_state_1179_2:
				Phone_Mono.Instance._isDestroying = (byte)(1) != 0;
				((Phone_Mono)(Phone_Mono.Instance)).CancelDisableAutoDestroy();
				VGameMonoUIBase.DestroyUI((VGameMonoUIBase)(Phone_Mono.Instance));
				loaderComponent = ET.Singleton<LoaderComponent>.Instance;
				if (((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_lease)))->IsValid && loaderComponent != null)
				{
					goto __obf_state_1179_0;
				}
				goto IL_00d3;
			__obf_state_1179_0:
				if (((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(s_lease.Loader), (s_lease.LeaseId)))
				{
					goto __obf_state_1179_1;
				}
				goto IL_00d3;
			__obf_state_1179_1:
				AssetScopeBinder.Release((s_lease));
				goto IL_00d3;
			__obf_state_1179_4:
				Phone_Mono.ClearPreloadState();
				goto IL_00f9;
			__obf_state_1179_3:
				{
					Phone_Mono.Instance = (Phone_Mono)(null);
					return;
				}
			IL_00d3:
				goto __obf_state_1179_4;
			IL_00f9:
				goto __obf_state_1179_3;


		}

		private int GetPhoneStartHash()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_curPhoneMode != (EOpenPhoneMode)2)
					{
						break;
					}
					return ScanPhoneStartHash;
				case 1:
					return ((YIUI_PhoneComponent)(phoneComponent)).startHash;
				}
				num = 1;
			}
		}

		private int GetPhoneEndHash()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((YIUI_PhoneComponent)(phoneComponent)).endHash;
				}
				if (_curPhoneMode != (EOpenPhoneMode)2)
				{
					num = 0;
					continue;
				}
				return ScanPhoneEndHash;
			}
		}

		protected override void UIBind()
		{
		}

		protected override void Initialize()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					Phone_Mono.Instance = (Phone_Mono)(this);
					_canClickClose = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					phoneComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>();
					((BindableProperty<EPhonePanelViewEnum>)(phoneComponent.CurrentView)).RegisterWithInitValue((Action<EPhonePanelViewEnum>)(new Action<EPhonePanelViewEnum>(OnCurrentViewChange)));
					CancelNightHealth = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if ((UnityEngine.Object)(u_ComRootTransform) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					_phoneRootInitPos = ((Transform)(u_ComRootTransform)).localPosition;
					_phoneRootInitPosCached = (byte)(1) != 0;
					return;
				}
				num = 1;
			}
		}

		private void Update()
		{
			Vector2 vector = default;
						goto __obf_state_1180_default;
			__obf_state_1180_4:
				vector = (Vector2)(Input.mousePosition);
				if (!Phone_Mono.IsPointerOverUI((vector)))
				{
					goto __obf_state_1180_3;
				}
				return;
			__obf_state_1180_default:
				if (_canClickClose)
				{
					goto __obf_state_1180_2;
				}
				return;
			__obf_state_1180_3:
				if (((Phone_Mono)(this)).IsPointerOnPhone((vector)))
				{
					return;
				}
				goto __obf_state_1180_1;
			__obf_state_1180_2:
				if (Input.GetMouseButtonDown((0)))
				{
					goto __obf_state_1180_4;
				}
				return;
			__obf_state_1180_1:
				((Phone_Mono)(this)).OnEventClickCloseAction();
				return;


		}

		private unsafe static bool IsPointerOverUI(Vector2 screenPosition)
		{
			int num = 1;
			UnityEngine.EventSystems.EventSystem eventSystem = default;
			List<RaycastResult> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					eventSystem = UnityEngine.EventSystems.EventSystem.current;
					num = ((!(UnityEngine.Object)(eventSystem) == (UnityEngine.Object)(null)) ? 2 : 0);
					break;
				case 2:
				{
					VGame.Core.Pool.PooledObject<List<RaycastResult>> pooledObject = VGame.Core.Pool.ListPool<RaycastResult>.Get(out list);
					try
					{
						num = 5;
						while (true)
						{
							switch (num)
							{
							default:
							{
								PointerEventData pointerEventData = new PointerEventData(eventSystem);
								((PointerEventData)(pointerEventData)).position = (screenPosition);
								PointerEventData pointerEventData2 = pointerEventData;
								((UnityEngine.EventSystems.EventSystem)(eventSystem)).RaycastAll((PointerEventData)(pointerEventData2), (List<RaycastResult>)(list));
								num2 = 0;
								goto IL_009c;
							}
							case 3:
								num2 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_009c;
							case 0:
								return (byte)(1) != 0;
							case 1:
								num = ((num2 >= list.Count) ? 4 : 2);
								break;
							case 2:
								num = ((list[num2].module is GraphicRaycaster) ? 0 : 3);
								break;
							case 4:
								{
									return (byte)(0) != 0;
								}
								IL_009c:
								num = 1;
								break;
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
		}

		private unsafe bool IsPointerOnPhone(Vector2 screenPosition)
		{
			int num = 1;
			UICameraMgr uICameraMgr = default;
			Camera camera = default;
			object obj = default;
			RaycastHit raycastHit = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					UnityEngine.Debug.LogError(("[Phone_Mono] 未配置 phoneCollider，无法判定手机内/外点击"));
					return (byte)(1) != 0;
				case 4:
					obj2 = null;
					goto IL_00f7;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					obj2 = ((UICameraMgr)(uICameraMgr)).GetMainCamera();
					goto IL_00f7;
				case 2:
				{
					UICameraMgr uICameraMgr2 = UICameraMgr.Instance;
					if (uICameraMgr2 == null)
					{
						uICameraMgr = uICameraMgr2;
						num = 4;
					}
					else
					{
						uICameraMgr = uICameraMgr2;
						num = 7;
					}
					break;
				}
				default:
					num = ((UnityEngine.Object)(phoneCollider) == (UnityEngine.Object)(null) ? 5 : 2);
					break;
				case 0:
					camera = (Camera)obj;
					num = ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null) ? 3 : 6);
					break;
				case 6:
					{
						Ray ray = ((Camera)(camera)).ScreenPointToRay(((Vector3)(screenPosition)));
						return ((Collider)(phoneCollider)).Raycast((ray), out raycastHit, (((Camera)(camera)).farClipPlane));
					}
					IL_00f7:
					obj = obj2;
					num = 0;
					break;
				}
			}
		}

		private void RegisterEvent()
		{
			EventDispatcherComponent eventDispatcherComponent = YIUIComponent.EventDispatcher;
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CallPhone>)(new Action<Evt_CallPhone>(CallPhone)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CallDuringPhone>)(new Action<Evt_CallDuringPhone>(CallDuringPhone)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent<Evt_ClosePhone>((System.Action)(new System.Action(OnClosePhoneEvt)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent<Evt_CancelNightHealthPhone>((System.Action)(new System.Action(FirePhoneCancelNightHealthEvt)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent<Evt_DialogueSkip>((System.Action)(new System.Action(Skip)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_ScanMove>)(new Action<Evt_ScanMove>(OnEvt_ScanMove)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_ShowPhonePicture>)(new Action<Evt_ShowPhonePicture>(OnEvt_ShowPhonePicture)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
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

		private unsafe void OnEvt_ScanMove(Evt_ScanMove evt)
		{
			int num = 2;
			UICameraMgr uICameraMgr = default;
			Camera camera = default;
			object obj2 = default;
			Vector3 vector = default;
			RawImage rawImage = default;
			object obj3 = default;
			while (true)
			{
				object obj4;
				object obj;
				switch (num)
				{
				case 1:
				{
					UICameraMgr uICameraMgr2 = UICameraMgr.Instance;
					if (uICameraMgr2 == null)
					{
						uICameraMgr = uICameraMgr2;
						num = 4;
					}
					else
					{
						uICameraMgr = uICameraMgr2;
						num = 12;
					}
					break;
				}
				case 9:
					obj4 = u_UIScanView.u_ComRenderimgRawImage;
					goto IL_0210;
				case 10:
					num = ((!(UnityEngine.Object)(phoneCollider) != (UnityEngine.Object)(null)) ? 3 : 5);
					break;
				case 6:
					camera = (Camera)obj2;
					if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 13;
					break;
				case 13:
					if (!(UnityEngine.Object)(u_UIScanView) != (UnityEngine.Object)(null))
					{
						obj4 = null;
						goto IL_0210;
					}
					num = 9;
					break;
				case 5:
				{
					Bounds bounds = ((Collider)(phoneCollider)).bounds;
					vector = ((Bounds*)((nint)(&bounds)))->center;
					goto IL_0143;
				}
				case 7:
					rawImage = (RawImage)obj3;
					num = ((!(UnityEngine.Object)(rawImage) != (UnityEngine.Object)(null)) ? 10 : 0);
					break;
				case 4:
					obj = null;
					goto IL_0202;
				case 11:
					if (Mathf.Approximately((evt.Offset), (1913848805)))
					{
						return;
					}
					num = 1;
					break;
				default:
					if (!(UnityEngine.Object)(u_ComRootTransform) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					return;
				case 3:
					vector = ((Transform)(u_ComRootTransform)).position;
					goto IL_0143;
				case 0:
					vector = ((Transform)(((UnityEngine.Component)(rawImage)).transform)).position;
					goto IL_0143;
				case 12:
					obj = ((UICameraMgr)(uICameraMgr)).GetMainCamera();
					goto IL_0202;
				case 8:
					{
						float num2 = evt.Offset * Phone_Mono.ScreenPixelToWorldScale((Camera)(camera), (vector));
						((Transform)(u_ComRootTransform)).Translate(((((Transform)(((UnityEngine.Component)(camera)).transform)).right) * (num2)), (Space)(0));
						return;
					}
					IL_0202:
					obj2 = obj;
					num = 6;
					break;
					IL_0143:
					num = 8;
					break;
					IL_0210:
					obj3 = obj4;
					num = 7;
					break;
				}
			}
		}

		private static float ScreenPixelToWorldScale(Camera camera, Vector3 worldPosition)
		{
			int num = 3;
			float num3 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = Mathf.Max((1908845755), (Screen.height));
					num = ((!((Camera)(camera)).orthographic) ? 0 : 2);
					break;
				case 0:
					num2 = Vector3.Dot(((worldPosition) - (((Transform)(((UnityEngine.Component)(camera)).transform)).position)), (((Transform)(((UnityEngine.Component)(camera)).transform)).forward));
					if (!(num2 <= 1913848805))
					{
						num = 1;
						break;
					}
					return 1913848805;
				case 2:
					return ExprUtility.Multiply((((Camera)(camera)).orthographicSize), (-1492999995)) / num3;
				case 1:
					return -1492999995 * num2 * Mathf.Tan((((Camera)(camera)).fieldOfView * -1119894113)) / num3;
				}
			}
		}

		public void ResetPhoneRootPosition()
		{
						goto __obf_state_1181_default;
			__obf_state_1181_0:
				if (!_phoneRootInitPosCached)
				{
					return;
				}
				goto __obf_state_1181_1;
			__obf_state_1181_default:
				if ((UnityEngine.Object)(u_ComRootTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1181_0;
			__obf_state_1181_1:
				((Transform)(u_ComRootTransform)).localPosition = (_phoneRootInitPos);
				return;


		}

		private void OnEvt_ShowPhonePicture(Evt_ShowPhonePicture evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(u_UILinkView) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((VGameMonoUIBase)(u_UIScanView)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((VGameMonoUIBase)(u_UILinkView)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((LinkView_Mono)(u_UILinkView)).ShowLink((string)(evt.PicturePath));
					return;
				}
				num = 1;
			}
		}

		private void OnEvt_PhoneLinkClickScanObject(Evt_PhoneLinkClickScanObject evt)
		{
			((Phone_Mono)(this)).SwitchToScanView((string)(evt.PhotoTag), (EPhotoOrientation)(evt.PhotoOrientation), ((evt.PlayOpenAnim ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void SwitchToScanView(string photoTag = null, EPhotoOrientation photoOrientation = EPhotoOrientation.Horizontal, bool playOpenAnim = true, bool playPhoneAnim = true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 5:
					((ScanView_Mono)(u_UIScanView)).EnterScanMode(((playOpenAnim ? ((byte)1) : ((byte)0))) != 0);
					goto IL_007b;
				case 4:
					if (phoneComponent.IsOpen)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					if ((UnityEngine.Object)(u_ComPhone02_1052Animator))
					{
						num = 3;
						break;
					}
					return;
				case 3:
					((ETTask)(((Animator)(u_ComPhone02_1052Animator)).PlayAndWaitAnimationEnd((PhoneChatToScanHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				default:
					_curPhoneMode = (EOpenPhoneMode)2;
					((VGameMonoUIBase)(u_UIScanView)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num = ((!string.IsNullOrEmpty(photoTag)) ? 2 : 5);
					break;
				case 2:
					{
						((ScanView_Mono)(u_UIScanView)).EnterPhotoMode((string)(photoTag), (EPhotoOrientation)((int)photoOrientation), ((playOpenAnim ? ((byte)1) : ((byte)0))) != 0);
						goto IL_007b;
					}
					IL_007b:
					if (playPhoneAnim)
					{
						num = 4;
						break;
					}
					return;
				}
			}
		}

		public void BackToChatFromScan()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(u_ComPhone02_1052Animator))
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((ETTask)(((Animator)(u_ComPhone02_1052Animator)).PlayAndWaitAnimationEnd((PhoneScanToChatHash), (1913848805), (1908845755), (0)))).Coroutine();
					return;
				}
				_curPhoneMode = (EOpenPhoneMode)ExprUtility.Multiply((-1691519837), (0));
				((VGameMonoUIBase)(u_UIScanView)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				if (phoneComponent.IsOpen)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		private void OnCurrentViewChange(EPhonePanelViewEnum ePhonePanelViewEnum)
		{
			((ETTask)(((Phone_Mono)(this)).OpenViewAsync((EPhonePanelViewEnum)((int)ePhonePanelViewEnum)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<OpenViewAsync>d__88))]
		public unsafe ETTask OpenViewAsync(EPhonePanelViewEnum viewEnum)
		{
			<OpenViewAsync>d__88 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.viewEnum = viewEnum;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__89))]
		public unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__89 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__90))]
		public unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__90 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void OnClose()
		{
			int num = 6;
			bool flag = default;
			EPhoneStoryStatus status = default;
			StoryComponent storyComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((VGameMonoUIBase)(u_UIScanView)).ActiveSelf)
					{
						num = 5;
						break;
					}
					goto IL_009d;
				case 10:
					((Phone_Mono)(this)).StopStory();
					return;
				case 2:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0092;
				case 4:
					((Phone_Mono)(this)).FirePhoneCloseEvt();
					if (flag)
					{
						num = 10;
						break;
					}
					return;
				case 7:
					if (status != (EPhoneStoryStatus)3)
					{
						num = 12;
						break;
					}
					goto IL_0092;
				case 12:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0092;
				case 5:
					((ETTask)(((ScanView_Mono)(u_UIScanView)).PlayCloseAndHide())).Coroutine();
					goto IL_009d;
				case 8:
					if ((UnityEngine.Object)(u_UIScanView) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_009d;
				case 13:
					if (status != (EPhoneStoryStatus)(4))
					{
						num = 7;
						break;
					}
					goto IL_0092;
				default:
					((ETTask)(((Phone_Mono)(this)).ReturnCamera())).Coroutine();
					((Phone_Mono)(this)).UnRegisterEvent();
					((Phone_Mono)(this)).SavePhoneChat();
					flag = (byte)(1) != 0;
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					num = ((YIUIComponent.EventDispatcher == null || storyComponent == null) ? 2 : 3);
					break;
				case 0:
					if ((UnityEngine.Object)(u_UILinkView) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_011c;
				case 3:
					status = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo().Status;
					if (status != EPhoneStoryStatus.None)
					{
						num = 13;
						break;
					}
					goto IL_0092;
				case 11:
					if (((VGameMonoUIBase)(u_UILinkView)).ActiveSelf)
					{
						num = 9;
						break;
					}
					goto IL_011c;
				case 9:
					{
						((ETTask)(((LinkView_Mono)(u_UILinkView)).PlayCloseAndHide())).Coroutine();
						goto IL_011c;
					}
					IL_011c:
					num = 8;
					break;
					IL_009d:
					num = 4;
					break;
					IL_0092:
					num = 0;
					break;
				}
			}
		}

		protected override void OnEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					_isDestroying = (byte)(0) != 0;
					((Phone_Mono)(this)).CancelDisableAutoDestroy();
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_OnPhoneVisibleChange
					{
						IsVisible = ((byte)(1) != 0)
					}));
					if (!_openRequested)
					{
						break;
					}
					return;
				case 1:
					((ETTask)(((Phone_Mono)(this)).OpenOnEnableAsync())).Coroutine();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<OpenOnEnableAsync>d__93))]
		private unsafe ETTask OpenOnEnableAsync()
		{
			<OpenOnEnableAsync>d__93 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void CancelDisableAutoDestroy()
		{
			_disableAutoDestroyVersion += ExprUtility.Xor((-2097817526), (-2097817525));
		}

		private void ScheduleDisableAutoDestroy()
		{
						goto __obf_state_1182_default;
			__obf_state_1182_default:
				if (_isDestroying)
				{
					return;
				}
				goto __obf_state_1182_2;
			__obf_state_1182_2:
				if (ET.Singleton<TimerComponent>.Instance == null)
				{
					return;
				}
				goto __obf_state_1182_0;
			__obf_state_1182_0:
				((ETTask)(((Phone_Mono)(this)).AutoDestroyAfterDisableAsync((_disableAutoDestroyVersion += 1)))).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<AutoDestroyAfterDisableAsync>d__96))]
		private unsafe ETTask AutoDestroyAfterDisableAsync(int version)
		{
			<AutoDestroyAfterDisableAsync>d__96 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnDisable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_OnPhoneVisibleChange
					{
						IsVisible = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
					}));
					_openRequested = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (!_isDestroying)
					{
						break;
					}
					return;
				case 0:
					((Phone_Mono)(this)).ScheduleDisableAutoDestroy();
					return;
				}
				num = 0;
			}
		}

		private bool PlayCameraAnim(string animName)
		{
			int num = 3;
			ALoader aLoader = default;
			AnimancerComponent animancerComponent = default;
			AnimationClip animationClip = default;
			while (true)
			{
				switch (num)
				{
				default:
					aLoader = ((Phone_Mono)(this)).CameraAnimLoader;
					num = ((aLoader == null) ? 4 : 1);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
				{
					Transform transform = ((Transform)(((GameObject)(phoneCameraRoot)).transform)).Find((string)(PhoneConst.PHONE_ANIM_NODE_NAME));
					((UnityEngine.Component)(transform)).GetOrAddComponent<Animator>();
					animancerComponent = ((UnityEngine.Component)(transform)).GetOrAddComponent<AnimancerComponent>();
					animationClip = ((ALoader)(aLoader)).Load<AnimationClip>((string)(animName));
					num = ((UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null) ? 0 : 2);
					break;
				}
				case 2:
					((AnimancerComponent)(animancerComponent)).Play((AnimationClip)(animationClip));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		private unsafe void ChangeCamera()
		{
			CinemachineBrain cinemachineBrain = default;
			GameObject gameObject = default;
			Camera camera = default;
						goto __obf_state_1183_default;
			__obf_state_1183_3:
				cinemachineBrain.m_DefaultBlend.m_Style = (CinemachineBlendDefinition.Style)(0);
				goto IL_0045;
			__obf_state_1183_2:
				phoneCameraRoot = new GameObject();
				gameObject = new GameObject(PhoneConst.PHONE_ANIM_NODE_NAME);
				((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GameObject)(phoneCameraRoot)).transform), (((byte)(0))) != 0);
				((Transform)(((GameObject)(phoneCameraRoot)).transform)).SetParent((Transform)(((Transform)(((UnityEngine.Component)(camera)).transform)).parent), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((Transform)(((GameObject)(phoneCameraRoot)).transform)).position = (((Transform)(((UnityEngine.Component)(camera)).transform)).position);
				((Transform)(((GameObject)(phoneCameraRoot)).transform)).rotation = (((Transform)(((UnityEngine.Component)(camera)).transform)).rotation);
				if (((UnityEngine.Component)(camera)).TryGetComponent(out cinemachineBrain))
				{
					goto __obf_state_1183_1;
				}
				goto IL_0045;
			__obf_state_1183_1:
				if ((UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1183_3;
				}
				goto IL_0045;
			__obf_state_1183_default:
				camera = ((UICameraMgr)(UICameraMgr.Instance)).GetMainCamera();
				if (!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1183_2;
				}
				return;
			__obf_state_1183_0:
				{
					phoneCamera = ((GameObject)(new GameObject())).AddComponent<CinemachineVirtualCamera>();
					((Transform)(((UnityEngine.Component)(phoneCamera)).transform)).SetParent((Transform)(((GameObject)(gameObject)).transform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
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
			IL_0045:
				goto __obf_state_1183_0;


		}

		private unsafe void BlendCamera()
		{
			CinemachineBrain cinemachineBrain = default;
			Camera camera = default;
						goto __obf_state_1184_default;
			__obf_state_1184_0:
				if ((UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1184_4;
				}
				goto IL_0026;
			__obf_state_1184_2:
				if (((UnityEngine.Component)(camera)).TryGetComponent(out cinemachineBrain))
				{
					goto __obf_state_1184_0;
				}
				goto IL_0026;
			__obf_state_1184_5:
				((GameObject)(phoneCameraRoot)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			__obf_state_1184_default:
				camera = ((UICameraMgr)(UICameraMgr.Instance)).GetMainCamera();
				if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1184_2;
				}
				goto IL_0026;
			__obf_state_1184_4:
				cinemachineBrain.m_DefaultBlend.m_Style = (CinemachineBlendDefinition.Style)ExprUtility.Xor((-2097817526), (-2097817525));
				cinemachineBrain.m_DefaultBlend.m_Time = -1530698754;
				goto IL_0026;
			__obf_state_1184_1:
				{
					if ((UnityEngine.Object)(phoneCameraRoot))
					{
						goto __obf_state_1184_5;
					}
					return;
				}
			IL_0026:
				goto __obf_state_1184_1;


		}

		[AsyncStateMachine(typeof(<ReturnCamera>d__107))]
		private unsafe ETTask ReturnCamera()
		{
			<ReturnCamera>d__107 obj = default;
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
				case 3:
					((BindableProperty<EPhonePanelViewEnum>)(yIUI_PhoneComponent.CurrentView)).UnRegister((Action<EPhonePanelViewEnum>)(new Action<EPhonePanelViewEnum>(OnCurrentViewChange)));
					goto case 5;
				case 9:
					phoneCamera = null;
					if ((UnityEngine.Object)(_fovCompensation))
					{
						num = 8;
						continue;
					}
					goto IL_00a3;
				case 5:
					num = 0;
					continue;
				case 8:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(_fovCompensation)).gameObject));
					goto IL_00a3;
				case 7:
					UnityEngine.Object.Destroy((UnityEngine.Object)(phoneCameraRoot));
					phoneCameraRoot = null;
					goto IL_0039;
				case 0:
					if ((UnityEngine.Object)(phoneCameraRoot))
					{
						num = 7;
						continue;
					}
					goto IL_0039;
				case 4:
					_fovCompensation = null;
					if ((object)Phone_Mono.Instance == this)
					{
						num = 6;
						continue;
					}
					goto IL_0067;
				case 6:
					Phone_Mono.Instance = (Phone_Mono)(null);
					goto IL_0067;
				case 2:
					{
						((VGameMonoUIBase)(this)).OnDestroy();
						return;
					}
					IL_0067:
					num = 2;
					continue;
					IL_0039:
					num = 9;
					continue;
					IL_00a3:
					num = 4;
					continue;
				}
				_isDestroying = (byte)(1) != 0;
				((Phone_Mono)(this)).CancelDisableAutoDestroy();
				YIUI_PhoneComponent yIUI_PhoneComponent2 = phoneComponent;
				if (yIUI_PhoneComponent2 == null)
				{
					yIUI_PhoneComponent = yIUI_PhoneComponent2;
					num = 5;
				}
				else
				{
					yIUI_PhoneComponent = yIUI_PhoneComponent2;
					num = 3;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__109))]
		public unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__109 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__110))]
		public unsafe ETTask<bool> OnOpen(Evt_OpenPhoneNew args)
		{
			<OnOpen>d__110 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void CallPhone(Evt_CallPhone p2)
		{
			((VGameMonoUIBase)(u_UIChatView)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((VGameMonoUIBase)(u_UICallPhoneView)).SetActive((((byte)(1))) != 0);
			((CallPhoneView_Mono)(u_UICallPhoneView)).UpdateData((p2.DirectoryId));
		}

		public void CallDuringPhone(Evt_CallDuringPhone p2)
		{
			((VGameMonoUIBase)(u_UICallDuringPhoneView)).SetActive((((byte)(1))) != 0);
			((CallDuringPhoneView_Mono)(u_UICallDuringPhoneView)).UpdateData((p2.DirectoryId), (List<int>)(p2.DialogContent));
		}

		public void Close(bool tween = true)
		{
			((ETTask)(((Phone_Mono)(this)).CloseAsync(((tween ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
		}

		[AsyncStateMachine(typeof(<CloseAsync>d__114))]
		public unsafe ETTask CloseAsync(bool tween = true)
		{
			<CloseAsync>d__114 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.tween = tween;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PopUpSkipPhoneDialog()
		{
			int num = 2;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 1:
					text = Lang.GetText((900002), (((byte)(0))) != 0);
					goto IL_009a;
				default:
					num = ((!PhoneSkipHelper.CheckHasImportant()) ? 1 : 0);
					break;
				case 0:
					text = Lang.GetText((ExprUtility.Add((-1192479093), (1193379101))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_009a;
				case 3:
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
						TraceRt.ViewEnter((350390355));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
						TraceRt.ViewExit();
						return;
					}
					IL_009a:
					obj = text;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<ClickSkipPhoneMsgCallback>d__116))]
		private unsafe ETTask ClickSkipPhoneMsgCallback(MessageBoxStyle style, Func<ETTask> closeAction)
		{
			<ClickSkipPhoneMsgCallback>d__116 obj = default;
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
			((Phone_Mono)(this)).DoCloseAction((((byte)(0))) != 0);
		}

		public void OnEventClickCloseAction()
		{
			((Phone_Mono)(this)).DoCloseAction((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private void SavePhoneChat()
		{
			int num = 1;
			EPhoneStoryStatus status = default;
			StoryComponent storyComponent = default;
			YIUI_PhoneComponent yIUI_PhoneComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (status != (EPhoneStoryStatus)(4))
					{
						return;
					}
					goto IL_00dc;
				case 5:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_SaveDirectoryChat evt_SaveDirectoryChat = new Evt_SaveDirectoryChat
					{
						directoryId = ((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).GetCurDirectoryId())).Value
					};
					TraceRt.ViewEnter((ExprUtility.Xor((-462525707), (-18304233))));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_SaveDirectoryChat));
					TraceRt.ViewExit();
					return;
				}
				case 6:
					status = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo().Status;
					if (status != EPhoneStoryStatus.None)
					{
						num = 2;
						break;
					}
					goto IL_00dc;
				case 3:
					((YIUI_PhoneComponent)(yIUI_PhoneComponent2)).SaveAllHistory();
					goto case 0;
				default:
				{
					EventDispatcherComponent eventDispatcherComponent = YIUIComponent.EventDispatcher;
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (eventDispatcherComponent != null && storyComponent != null)
					{
						num = 6;
						break;
					}
					return;
				}
				case 4:
				{
					((YIUI_PhoneComponent)(phoneComponent)).RemoveChatOptionItemDatas();
					((YIUI_PhoneComponent)(phoneComponent)).ClearChatInfo();
					((YIUI_PhoneComponent)(phoneComponent)).ClearRedPoint();
					YIUI_PhoneComponent yIUI_PhoneComponent = phoneComponent;
					if (yIUI_PhoneComponent == null)
					{
						yIUI_PhoneComponent2 = yIUI_PhoneComponent;
						num = 0;
					}
					else
					{
						yIUI_PhoneComponent2 = yIUI_PhoneComponent;
						num = 3;
					}
					break;
				}
				case 0:
					{
						num = 5;
						break;
					}
					IL_00dc:
					num = 4;
					break;
				}
			}
		}

		private void StopStory()
		{
			int num = 3;
			Story story = default;
			StoryComponent storyComponent = default;
			PhoneStoryInfo phoneStoryInfo = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 2;
					continue;
				case 2:
					if (CancelNightHealth)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					((Story)(story)).StopTrigger((ExprUtility.Multiply((-1691519837), (0))), (0));
					goto case 1;
				case 4:
					((StoryComponent)(storyComponent)).DisposeStory((phoneStoryInfo.StoryID));
					return;
				}
				storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
				phoneStoryInfo = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo();
				Story story2 = ((StoryComponent)(storyComponent)).GetStory((phoneStoryInfo.StoryID));
				if (story2 == null)
				{
					story = story2;
					num = 1;
				}
				else
				{
					story = story2;
					num = 0;
				}
			}
		}

		private void SimulateAndRecordPhoneSkipPath()
		{
			int num = 0;
			StoryPhoneComponent storyPhoneComponent2 = default;
			Story story = default;
			TriggerNode triggerNode = default;
			object obj = default;
			StoryComponent storyComponent = default;
			PhoneStoryInfo phoneStoryInfo = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = null;
					goto IL_012a;
				case 4:
					obj2 = ((StoryPhoneComponent)(storyPhoneComponent2)).CurrentPhoneNode;
					goto IL_012a;
				case 3:
					if (((Story)(story)).IsReviewing)
					{
						return;
					}
					num = 6;
					break;
				case 8:
					triggerNode = obj as TriggerNode;
					if (triggerNode == null)
					{
						return;
					}
					num = 2;
					break;
				case 6:
				{
					StoryPhoneComponent storyPhoneComponent = ((Entity)(storyComponent)).GetComponent<StoryPhoneComponent>();
					if (storyPhoneComponent == null)
					{
						storyPhoneComponent2 = storyPhoneComponent;
						num = 1;
					}
					else
					{
						storyPhoneComponent2 = storyPhoneComponent;
						num = 4;
					}
					break;
				}
				case 7:
					phoneStoryInfo = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo();
					if (phoneStoryInfo.StoryID != 0)
					{
						num = 5;
						break;
					}
					return;
				default:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent != null)
					{
						num = 7;
						break;
					}
					return;
				case 5:
					story = ((StoryComponent)(storyComponent)).GetStory((phoneStoryInfo.StoryID));
					if (story != null)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					{
						((Story)(story)).SimulateAndRecordSkipPath((TriggerNode)(triggerNode));
						return;
					}
					IL_012a:
					obj = obj2;
					num = 8;
					break;
				}
			}
		}

		private void FirePhoneCloseEvt()
		{
			StoryComponent storyComponent = default;
			EventDispatcherComponent eventDispatcherComponent = default;
						goto __obf_state_1185_default;
			__obf_state_1185_2:
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_AnswerCallPhone
				{
					AnswerCallPhone = 2
				}));
				return;
			__obf_state_1185_3:
				if (((Phone_Mono)(this))._isCallPhone)
				{
					goto __obf_state_1185_2;
				}
				return;
			__obf_state_1185_1:
				{
					int storyID = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo().StoryID;
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_PhoneClose
					{
						StoryID = storyID,
						CancelNightHealth = CancelNightHealth
					}));
					goto IL_0064;
				}
			__obf_state_1185_default:
				{
					eventDispatcherComponent = YIUIComponent.EventDispatcher;
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (eventDispatcherComponent != null && storyComponent != null)
					{
						goto __obf_state_1185_1;
					}
					goto IL_0064;
				}
			IL_0064:
				goto __obf_state_1185_3;


		}

		private void FirePhoneCancelNightHealthEvt()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					CancelNightHealth = (byte)(1) != 0;
					return;
				}
				EventDispatcherComponent eventDispatcherComponent = YIUIComponent.EventDispatcher;
				StoryComponent storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
				if (eventDispatcherComponent != null && storyComponent != null)
				{
					num = 1;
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
				((Phone_Mono)(this)).TrySkip();
			}
		}

		public void Skip()
		{
			((Phone_Mono)(this)).Skip((((byte)(1))) != 0);
		}

		public void Skip(bool skipAnim)
		{
			int num = 3;
			StoryComponent storyComponent = default;
			PhoneStoryInfo phoneStoryInfo = default;
			EPhoneStoryStatus status = default;
			int storyID = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					((Phone_Mono)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 2:
					((Phone_Mono)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					CancelNightHealth = (byte)(0) != 0;
					return;
				case 20:
					CancelNightHealth = (byte)(0) != 0;
					PhoneSkipHelper.HandleSkipCurrentPhoneMsg();
					((StoryComponent)(storyComponent)).SetPhoneStoryStatus((phoneStoryInfo.StoryID), (EPhoneStoryStatus)(4));
					((Phone_Mono)(this)).Close((((byte)(1))) != 0);
					return;
				case 15:
					((Phone_Mono)(this)).Close((((byte)(1))) != 0);
					return;
				case 16:
					if (((VGameMonoUIBase)(u_UICallDuringPhoneView)).ActiveSelf)
					{
						num = 6;
						break;
					}
					goto IL_0189;
				case 1:
					if (!((Phone_Mono)(this))._isCallPhone)
					{
						return;
					}
					num = 16;
					break;
				case 9:
					num = ((status == (EPhoneStoryStatus)(4)) ? 2 : 4);
					break;
				case 8:
					status = phoneStoryInfo.Status;
					storyID = phoneStoryInfo.StoryID;
					num = ((status != EPhoneStoryStatus.None) ? 9 : 1);
					break;
				case 11:
					((StoryComponent)(storyComponent)).SetPhoneStoryStatus((storyID), (EPhoneStoryStatus)(ExprUtility.Add((2018297415), (-2018297411))));
					((Phone_Mono)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					CancelNightHealth = (byte)(0) != 0;
					return;
				case 14:
					((Phone_Mono)(this)).SimulateAndRecordPhoneSkipPath();
					num = (PhoneSkipHelper.CheckHasImportant() ? 20 : 10);
					break;
				case 17:
					((StoryComponent)(storyComponent)).SetPhoneStoryStatus((phoneStoryInfo.StoryID), (EPhoneStoryStatus)(ExprUtility.Add((2018297415), (-2018297411))));
					((Phone_Mono)(this)).Close((((byte)(1))) != 0);
					return;
				default:
					_skipAnim = skipAnim;
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					num = ((storyComponent != null) ? 13 : 12);
					break;
				case 19:
					((CallPhoneView_Mono)(u_UICallPhoneView)).TriggerSkip();
					goto IL_0166;
				case 4:
					if (status != (EPhoneStoryStatus)2)
					{
						num = 18;
						break;
					}
					goto IL_0325;
				case 18:
					if (status != (EPhoneStoryStatus)(1))
					{
						num = 7;
						break;
					}
					goto IL_0325;
				case 10:
					((StoryComponent)(storyComponent)).SetPhoneStoryStatus((storyID), (EPhoneStoryStatus)(ExprUtility.Add((2018297415), (-2018297411))));
					((Phone_Mono)(this)).Close((((byte)(1))) != 0);
					CancelNightHealth = (byte)(0) != 0;
					return;
				case 13:
					phoneStoryInfo = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo();
					num = ((phoneStoryInfo.StoryID == 0) ? 15 : 8);
					break;
				case 6:
					((CallDuringPhoneView_Mono)(u_UICallDuringPhoneView)).TriggerSkip();
					goto IL_0189;
				case 7:
					num = ((status != (EPhoneStoryStatus)3) ? 5 : 11);
					break;
				case 0:
					if (((VGameMonoUIBase)(u_UICallPhoneView)).ActiveSelf)
					{
						num = 19;
						break;
					}
					goto IL_0166;
				case 5:
					{
						((Phone_Mono)(this)).Close((((byte)(1))) != 0);
						return;
					}
					IL_0189:
					num = 0;
					break;
					IL_0325:
					num = 14;
					break;
					IL_0166:
					num = 17;
					break;
				}
			}
		}

		public void TrySkip()
		{
			int num = 0;
			PhoneStoryInfo phoneStoryInfo = default;
			StoryComponent storyComponent = default;
			EPhoneStoryStatus status = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					phoneStoryInfo = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo();
					num = ((phoneStoryInfo.StoryID == 0) ? 7 : 2);
					break;
				case 5:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					num = ((storyComponent == null) ? 3 : 4);
					break;
				case 6:
					if (status == (EPhoneStoryStatus)(1))
					{
						goto IL_00bf;
					}
					return;
				case 3:
					((Phone_Mono)(this)).Close((((byte)(1))) != 0);
					return;
				case 1:
					((Phone_Mono)(this)).Skip((((byte)(0))) != 0);
					return;
				case 8:
					((Phone_Mono)(this)).PopUpSkipPhoneDialog();
					return;
				case 2:
					status = phoneStoryInfo.Status;
					if (status != (EPhoneStoryStatus)2)
					{
						num = 6;
						break;
					}
					goto IL_00bf;
				case 7:
					((Phone_Mono)(this)).Close((((byte)(1))) != 0);
					return;
				default:
					{
						num = (((Phone_Mono)(this)).IsSkipNeedPopup() ? 5 : 1);
						break;
					}
					IL_00bf:
					num = 8;
					break;
				}
			}
		}

		private bool IsSkipNeedPopup()
		{
			int num = 0;
			EPhoneStoryStatus status = default;
			PhoneStoryInfo phoneStoryInfo = default;
			StoryComponent storyComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 1:
					if (status == (EPhoneStoryStatus)(1))
					{
						goto IL_0063;
					}
					num = 7;
					break;
				case 4:
					status = phoneStoryInfo.Status;
					if (status != (EPhoneStoryStatus)2)
					{
						num = 1;
						break;
					}
					goto IL_0063;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					num = ((storyComponent == null) ? 5 : 6);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					phoneStoryInfo = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo();
					num = ((phoneStoryInfo.StoryID != 0) ? 4 : 2);
					break;
				case 7:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0063:
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<CloseForReviewAbort>d__129))]
		public unsafe ETTask CloseForReviewAbort()
		{
			<CloseForReviewAbort>d__129 obj = default;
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
						goto __obf_state_1186_default;
			__obf_state_1186_3:
				phoneStoryInfo = ((StoryComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>())).GetPhoneStoryInfo();
				status = phoneStoryInfo.Status;
				if (((Phone_Mono)(this))._isCallPhone && status == EPhoneStoryStatus.None)
				{
					return;
				}
				if (considerAllowClosePhoneDelay)
				{
					goto __obf_state_1186_4;
				}
				goto IL_0039;
			__obf_state_1186_1:
				if (Time.realtimeSinceStartup - phoneStoryInfo.WaitingPanelCloseToFinsihEnterTime < YIUI_PhoneComponent.PhoneFinishAllowClosePhoneDelay)
				{
					return;
				}
				goto IL_0039;
			__obf_state_1186_4:
				if (status == (EPhoneStoryStatus)3)
				{
					goto __obf_state_1186_1;
				}
				goto IL_0039;
			__obf_state_1186_default:
				if (!((Phone_Mono)(this)).IsSkipNeedPopup())
				{
					goto __obf_state_1186_3;
				}
				return;
			__obf_state_1186_0:
				{
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((-440005752), (-439997305))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					((Phone_Mono)(this)).Skip((((byte)(0))) != 0);
					return;
				}
			IL_0039:
				goto __obf_state_1186_0;


		}
	}
}
