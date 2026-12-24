namespace VGame.YIUI.MonoUI.Phone
{
	public class ChatView_Mono : VGameMonoUIBase, UnityEngine.UI.YIUILoopScrollRect.LoopScrollPrefabSource, UnityEngine.UI.YIUILoopScrollRect.LoopScrollMultiDataSource, UnityEngine.UI.YIUILoopScrollRect.LoopScrollSizeHelper
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass32_0
		{
			public ChatView_Mono <>4__this;

			public int key;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass48_0
		{
			public ChatView_Mono <>4__this;

			public WaitForMsgData data;

			internal void <OnWaitMsgTimePropertyChange>b__0(double _, double _, double _)
			{
				<>4__this.timerId = 0;
				((ChatView_Mono)(<>4__this)).StartWaitMsgTime((data));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass53_0
		{
			public ulong id;

			internal void <TryConfirmSeen>b__0()
			{
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_MsgChangeSeen
				{
					MsgId = id
				}));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClickSkipPhoneMsgCallback>d__85 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<ETTask> closeAction;

			public MessageBoxStyle style;

			public ChatView_Mono <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				ChatView_Mono chatView_Mono = <>4__this;
				try
				{
					int num = 4;
					PhoneStoryInfo phoneStoryInfo = default;
					StoryComponent storyComponent = default;
					Func<ETTask> func2 = default;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (style != (MessageBoxStyle)(1))
							{
								break;
							}
							num = 1;
							continue;
						case 6:
							phoneStoryInfo = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo();
							if (phoneStoryInfo.StoryID != 0)
							{
								num = 3;
								continue;
							}
							break;
						case 2:
							func2();
							goto case 5;
						case 5:
							num = 0;
							continue;
						case 1:
							((ChatView_Mono)(chatView_Mono)).CancelWaitMsgTimer();
							((ChatView_Mono)(chatView_Mono)).OnWaitMsgTimeOver();
							PhoneSkipHelper.HandleSkipCurrentPhoneMsg();
							storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
							if (storyComponent == null)
							{
								break;
							}
							num = 6;
							continue;
						default:
						{
							Func<ETTask> func = closeAction;
							if (func == null)
							{
								func2 = func;
								num = 5;
							}
							else
							{
								func2 = func;
								num = 2;
							}
							continue;
						}
						case 3:
							((StoryComponent)(storyComponent)).SetPhoneStoryStatus((phoneStoryInfo.StoryID), (EPhoneStoryStatus)(4));
							((ChatView_Mono)(chatView_Mono)).SaveHistory();
							((ChatView_Mono)(chatView_Mono)).SetInputText((string)(string.Empty));
							Log.LogInfo((string)("OnEventBackAction  directoryID={0}"), (((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(chatView_Mono)).phoneComponent)).GetCurDirectoryId())).Value));
							((YIUI_PhoneComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>())).ChangePhoneView((EPhonePanelViewEnum)(1));
							break;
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
		private struct <HideOptionGroupAndFinish>d__82 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChatView_Mono <>4__this;

			public int idx;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatView_Mono chatView_Mono = <>4__this;
				try
				{
					switch (0)
					{
					default:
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
									goto IL_0105;
								default:
									((LayoutElement)(chatView_Mono.u_UIChatOptionGroup.u_ComChatOptionGroupLayoutElement)).ignoreLayout = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
									((ChatView_Mono)(chatView_Mono)).RefreshContentMinHeight();
									eTTask = ((ETTask)(((ChatOptionGroup_Mono)(chatView_Mono.u_UIChatOptionGroup)).HideOptionsAsync())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_0105;
								case 3:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 2:
									{
										((ETTask)(eTTask)).GetResult();
										((GameObject)(((VGameMonoUIBase)(chatView_Mono.u_UIChatOptionGroup)).OwnerGameObject)).SetActive((((byte)(0))) != 0);
										((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_SendChatInfoToFriend
										{
											SelectIdx = idx
										}));
										((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(chatView_Mono)).phoneComponent)).OptionSelectIdx)).Value = (-1);
										break;
									}
									IL_0105:
									num2 = 2;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									chatView_Mono._isSending = (byte)(0) != 0;
									break;
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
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
		private struct <OnOpen>d__76 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ChatView_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatView_Mono chatView_Mono = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0064;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0064;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((ChatView_Mono)(chatView_Mono)).OnChatDirectoryIdChange((((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(chatView_Mono)).phoneComponent)).GetCurDirectoryId())).Value));
								((ChatView_Mono)(chatView_Mono)).PrewarmChatMsgFontCharacters();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0064:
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
		private struct <RetryMinHeightNextFrame>d__64 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChatView_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatView_Mono chatView_Mono = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 5);
					float num3 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							chatView_Mono._minHeightPending = (byte)(0) != 0;
							((ChatView_Mono)(chatView_Mono)).ApplyContentMinHeight((num3));
							break;
						case 2:
							if (!chatView_Mono._minHeightPending)
							{
								break;
							}
							num2 = 1;
							continue;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_005c;
						case 3:
							((ETTask)(eTTask)).GetResult();
							chatView_Mono._minHeightRetryScheduled = (byte)(0) != 0;
							if ((UnityEngine.Object)(chatView_Mono) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 2;
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005c;
						case 1:
							{
								if (((ChatView_Mono)(chatView_Mono)).TryGetViewportHeight(out num3))
								{
									num2 = 4;
									continue;
								}
								break;
							}
							IL_005c:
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
		private struct <SetOpstionState>d__59 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChatView_Mono <>4__this;

			public long optionsDelayMS;

			public int directoryId;

			public int curDirectoryId;

			private bool <hasOptions>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatView_Mono chatView_Mono = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 5);
					ChatOptionGroup_Mono chatOptionGroup_Mono = default;
					ETTask eTTask = default;
					object obj2 = default;
					List<ChatOptionItemData> list = default;
					ref <SetOpstionState>d__59 reference2 = default;
					ref <SetOpstionState>d__59 reference4 = default;
					int num4 = default;
					while (true)
					{
						object obj;
						ref <SetOpstionState>d__59 reference;
						ref <SetOpstionState>d__59 reference3;
						int num3;
						switch (num2)
						{
						case 11:
							obj = ((VGameMonoUIBase)(chatOptionGroup_Mono)).OwnerGameObject;
							break;
						case 1:
						{
							((ETTask)(eTTask)).GetResult();
							ChatOptionGroup_Mono u_UIChatOptionGroup = chatView_Mono.u_UIChatOptionGroup;
							if ((object)u_UIChatOptionGroup == null)
							{
								chatOptionGroup_Mono = u_UIChatOptionGroup;
								num2 = 13;
							}
							else
							{
								chatOptionGroup_Mono = u_UIChatOptionGroup;
								num2 = 11;
							}
							continue;
						}
						case 17:
							((ETTask)(eTTask)).GetResult();
							goto IL_0327;
						case 8:
							if ((UnityEngine.Object)(obj2) == (UnityEngine.Object)(null))
							{
								goto end_IL_0037;
							}
							goto IL_01b5;
						default:
							num2 = ((num != (1)) ? 19 : 4);
							continue;
						case 15:
							list = ((YIUI_PhoneComponent)(((ChatView_Mono)(chatView_Mono)).phoneComponent)).GetChatOptionItemDatas();
							reference = ref this;
							if (list != null)
							{
								reference2 = ref reference;
								num2 = 16;
								continue;
							}
							goto IL_04a1;
						case 6:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011c;
						case 19:
							((ChatView_Mono)(chatView_Mono)).phoneComponent.HasShowOption = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							if (optionsDelayMS > 0)
							{
								num2 = 9;
								continue;
							}
							goto IL_0327;
						case 7:
						{
							bool flag = ((<hasOptions>5__2 == ((GameObject)(((VGameMonoUIBase)(chatView_Mono.u_UIChatOptionGroup)).OwnerGameObject)).activeSelf) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
							((GameObject)(((VGameMonoUIBase)(chatView_Mono.u_UIChatOptionGroup)).OwnerGameObject)).SetActive(((<hasOptions>5__2 ? ((byte)1) : ((byte)0))) != 0);
							((ChatView_Mono)(chatView_Mono)).phoneComponent.HasShowOption = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							((ChatView_Mono)(chatView_Mono)).RefreshContentMinHeight();
							if (flag)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0037;
						}
						case 20:
							((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(chatView_Mono.u_ComScrollRectLoopVerticalScrollRectMulti)).RefillCells((ExprUtility.Multiply((-1691519837), (0))), (1913848805));
							goto end_IL_0037;
						case 18:
							reference3 = ref reference2;
							num3 = ((directoryId == curDirectoryId) ? 1 : 0);
							goto IL_04af;
						case 10:
							reference4.<hasOptions>5__2 = (byte)num4 != 0;
							if (<hasOptions>5__2)
							{
								num2 = 14;
								continue;
							}
							goto IL_01b5;
						case 3:
							if (!((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(chatView_Mono.u_ComScrollRectLoopVerticalScrollRectMulti)).IsDragging())
							{
								num2 = 20;
								continue;
							}
							goto end_IL_0037;
						case 14:
							eTTask = ((ETTask)(((ChatOptionGroup_Mono)(chatView_Mono.u_UIChatOptionGroup)).ShowOptionsAsync((List<ChatOptionItemData>)(list)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_011c;
						case 9:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((optionsDelayMS), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0156;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0156;
						case 12:
							reference3 = ref reference2;
							num3 = 0;
							goto IL_04af;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							obj = null;
							break;
						case 16:
							{
								reference = ref reference2;
								if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
								{
									reference2 = ref reference;
									num2 = 18;
									continue;
								}
								goto IL_04a1;
							}
							IL_04a1:
							reference2 = ref reference;
							num2 = 12;
							continue;
							IL_0156:
							num2 = 17;
							continue;
							IL_04af:
							num4 = num3;
							reference4 = ref reference3;
							num2 = 10;
							continue;
							IL_01b5:
							num2 = 7;
							continue;
							IL_011c:
							num2 = 1;
							continue;
							IL_0327:
							num2 = 15;
							continue;
						}
						obj2 = obj;
						num2 = 8;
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
		private struct <TimerAsync>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public int delay;

			public System.Action action;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					TaskAwaiter awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (action != null)
							{
								num2 = 5;
								continue;
							}
							break;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 0:
							awaiter = System.Threading.Tasks.Task.Delay(delay).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00f5;
						default:
							delay = Math.Max(ExprUtility.Multiply((-1691519837), (0)), delay);
							if (delay > 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_005c;
						case 3:
							awaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_00f5;
						case 5:
							{
								action();
								break;
							}
							IL_00f5:
							awaiter.GetResult();
							goto IL_005c;
							IL_005c:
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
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
		private struct <TryConfirmSeen>d__53 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChatItemData data;

			public ChatView_Mono <>4__this;

			public bool delay;

			private <>c__DisplayClass53_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatView_Mono chatView_Mono = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 1);
					RectTransform rectTransform = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							if (!((ChatView_Mono)(chatView_Mono)).IsOnScreen((RectTransform)(rectTransform)))
							{
								break;
							}
							num2 = 5;
							continue;
						case 8:
							if (((ChatView_Mono)(chatView_Mono)).phoneComponent == null)
							{
								break;
							}
							num2 = 4;
							continue;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							if (delay)
							{
								num2 = 3;
								continue;
							}
							goto IL_0170;
						case 9:
							rectTransform = ((ChatView_Mono)(chatView_Mono)).GetChatItemAtContent((ChatItemData)(data));
							if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 7;
							continue;
						case 3:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_00f0;
						case 4:
							if (((HashSet<ulong>)(((ChatView_Mono)(chatView_Mono)).phoneComponent.PendingSeenChangeMsgIds)).Contains((data.ID)))
							{
								num2 = 0;
								continue;
							}
							break;
						default:
							<>8__1 = new <>c__DisplayClass53_0();
							if (data == null)
							{
								break;
							}
							num2 = 8;
							continue;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_0170;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f0;
						case 5:
							{
								((HashSet<ulong>)(((ChatView_Mono)(chatView_Mono)).phoneComponent.PendingSeenChangeMsgIds)).Remove((data.ID));
								<>8__1.id = data.ID;
								((ChatView_Mono)(chatView_Mono)).TimerAsync((System.Action)((System.Action)(() =>
								{
									((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_MsgChangeSeen
									{
										MsgId = <>8__1.id
									}));
								})), (1));
								break;
							}
							IL_0170:
							num2 = 9;
							continue;
							IL_00f0:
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

		public const string ResPath = "VGameUI/Phone_New/Prefabs/ChatView_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "ChatView";

		public TMP_InputField u_ComInputGroupTextTMP_InputField;

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRectMulti u_ComScrollRectLoopVerticalScrollRectMulti;

		public TextMeshProUGUI u_ComText_FriendNameTextMeshProUGUI;

		public TextMeshProUGUI u_ComText_FriendProfileTextMeshProUGUI;

		public RectTransform u_ComInputGroupOptionsRectTransform;

		public RectTransform u_ComScrollItemCacheRectTransform;

		public LayoutElement u_ComContentLayoutElement;

		public RectTransform u_ComChatMsgGroupRectTransform;

		public UIButton u_ComBtn_addUIButton;

		public UIButton u_ComBtn_emojiUIButton;

		public UIButton u_ComButton_CloseUIButton;

		public RectTransform u_ComImageRedPointRectTransform;

		public ChatOptionGroup_Mono u_UIChatOptionGroup;

		public PhoneLinkPreview_Mono u_UIPhoneLinkPreview;

		[Header("Mono 化新增：原 YIUI 的 u_EventClickSend / u_EventBack 事件载体按钮")]
		public UIButton u_ComBtnSendUIButton;

		public UIButton u_ComBtnBackUIButton;

		private Dictionary<ChatItemData, float> ChatItemHeigtDic = new Dictionary<ChatItemData, float>();

		private Dictionary<int, Queue<IChatItem>> poolDic = new Dictionary<int, Queue<IChatItem>>();

		private Dictionary<int, bool> ChatItemRejectedDic = new Dictionary<int, bool>();

		private Dictionary<int, ChatItemData> ChatItemRejectedObjDic = new Dictionary<int, ChatItemData>();

		private YIUI_PhoneComponent _phoneComponent;

		private bool _isSending;

		private int timerId;

		private const float SeenCoverageThreshold = 0.8f;

		private bool _minHeightPending;

		private bool _minHeightRetryScheduled;

		private const string InputEllipsis = "......";

		private string _inputFullText = string.Empty;

		private YIUI_PhoneComponent phoneComponent
		{
			get
			{
								goto __obf_state_1160_default;
				__obf_state_1160_0:
					_phoneComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>();
					goto IL_0041;
				__obf_state_1160_default:
					if (_phoneComponent == null)
					{
						goto __obf_state_1160_0;
					}
					goto IL_0041;
				__obf_state_1160_2:
					{
						return _phoneComponent;
					}
				IL_0041:
					goto __obf_state_1160_2;


			}
		}

		public GameObject GetObject(int index)
		{
			int num = 3;
			IChatItem chatItem = default;
			ChatItemData chatItemData = default;
			VGameMonoUIBase vGameMonoUIBase = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 0:
					((IChatItem)(chatItem)).UpdateSize((ChatItemHeigtDic[chatItemData]));
					goto IL_00b1;
				default:
				{
					chatItemData = ((ChatView_Mono)(this)).phoneComponent.currnetChatItemDataList[index];
					ChatItemType itemType = chatItemData.ItemType;
					ChatParty chatParty = ChatView_Mono.GetChatPart((chatItemData.directory.FriendId));
					chatItem = ((ChatView_Mono)(this)).GetChatItem((ChatItemType)((int)itemType), (ChatParty)((int)chatParty));
					if (ChatItemHeigtDic.ContainsKey(chatItemData))
					{
						num = 0;
						break;
					}
					goto IL_00b1;
				}
				case 4:
				{
					VGameMonoUIBase obj = chatItem as VGameMonoUIBase;
					if ((object)obj == null)
					{
						vGameMonoUIBase = obj;
						num = 1;
					}
					else
					{
						vGameMonoUIBase = obj;
						num = 2;
					}
					break;
				}
				case 2:
					{
						return ((VGameMonoUIBase)(vGameMonoUIBase)).OwnerGameObject;
					}
					IL_00b1:
					num = 4;
					break;
				}
			}
		}

		private static ChatParty GetChatPart(int friendId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (ChatParty)(1);
				case 1:
					return (ChatParty)(0);
				}
				num = ((friendId != PhoneCommon.SelfId) ? 2 : 1);
			}
		}

		public int GetPoolKey(ChatParty chatParty, ChatItemType chatItemType)
		{
			return ((int)chatItemType << 2) | (int)chatParty;
		}

		public IChatItem GetChatItem(ChatItemType chatItemType, ChatParty chatParty)
		{
			int num = 2;
			Queue<IChatItem> queue = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return queue.Dequeue();
				case 0:
					return ((ChatView_Mono)(this)).CreateChatItemByType((ChatItemType)((int)chatItemType), (ChatParty)((int)chatParty));
				}
				IChatItem chatItem = null;
				queue = ((ChatView_Mono)(this)).GetPool((ChatItemType)((int)chatItemType), (ChatParty)((int)chatParty));
				num = ((queue.Count > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
			}
		}

		public IChatItem CreateChatItemByType(ChatItemType chatItemType, ChatParty chatParty)
		{
			int num = 5;
			IChatItem result;
			while (true)
			{
				switch (num)
				{
				default:
					result = null;
					switch (chatItemType)
					{
					case ChatItemType.Characters:
						num = ((chatParty != ChatParty.Self) ? 7 : 1);
						continue;
					case ChatItemType.System:
						num = 0;
						continue;
					case ChatItemType.Link:
						num = 8;
						continue;
					case ChatItemType.Line:
						num = 6;
						continue;
					case ChatItemType.Withdraw:
						num = 4;
						continue;
					case ChatItemType.End:
						num = 3;
						continue;
					case ChatItemType.Image:
						num = 9;
						continue;
					case ChatItemType.Emoji:
						num = 2;
						continue;
					}
					break;
				case 3:
					result = ((ChatView_Mono)(this)).CreateItem<ChatEndItem_Mono>((Transform)(((VGameMonoUIBase)(this)).OwnerRectTransform), (string)(Phone_Mono.ChatEndItem));
					break;
				case 8:
					result = ((ChatView_Mono)(this)).CreateItemByParty<ChatLinkItem_Mono>((Transform)(((VGameMonoUIBase)(this)).OwnerRectTransform), (ChatParty)((int)chatParty), (string)(Phone_Mono.ChatLinkItemSelf), (string)(Phone_Mono.ChatLinkItem));
					break;
				case 2:
					result = ((ChatView_Mono)(this)).CreateItemByParty<ChatEmojiItem_Mono>((Transform)(((VGameMonoUIBase)(this)).OwnerRectTransform), (ChatParty)((int)chatParty), (string)(Phone_Mono.ChatEmojiItemSelf), (string)(Phone_Mono.ChatEmojiItem));
					break;
				case 1:
					result = ((ChatView_Mono)(this)).CreateItem<ChatItem_Mono>((Transform)(((VGameMonoUIBase)(this)).OwnerRectTransform), (string)(Phone_Mono.ChatItem));
					break;
				case 0:
					result = ((ChatView_Mono)(this)).CreateItem<ChatSystemItem_Mono>((Transform)(((VGameMonoUIBase)(this)).OwnerRectTransform), (string)(Phone_Mono.ChatSystemItem));
					break;
				case 7:
					result = ((ChatView_Mono)(this)).CreateItem<ChatItemOtherSide_Mono>((Transform)(((VGameMonoUIBase)(this)).OwnerRectTransform), (string)(Phone_Mono.ChatItemOtherSide));
					break;
				case 6:
					result = ((ChatView_Mono)(this)).CreateItem<ChatLineItem_Mono>((Transform)(((VGameMonoUIBase)(this)).OwnerRectTransform), (string)(Phone_Mono.ChatLineItem));
					break;
				case 4:
					result = ((ChatView_Mono)(this)).CreateItem<ChatWithdrawItem_Mono>((Transform)(((VGameMonoUIBase)(this)).OwnerRectTransform), (string)(Phone_Mono.ChatWithdrawItem));
					break;
				case 9:
					result = ((ChatView_Mono)(this)).CreateItemByParty<ChatImageItem_Mono>((Transform)(((VGameMonoUIBase)(this)).OwnerRectTransform), (ChatParty)((int)chatParty), (string)(Phone_Mono.ChatImageItemSelf), (string)(Phone_Mono.ChatImageItem));
					break;
				}
				break;
			}
			return result;
		}

		public IChatItem CreateItemByParty<T>(Transform parent, ChatParty chatParty, string selfPath, string otherPath) where T : VGameMonoUIBase, IChatItem
		{
			if (chatParty == ChatParty.Self)
			{
				return CreateItem<T>(parent, selfPath);
			}
			return CreateItem<T>(parent, otherPath);
		}

		private Queue<IChatItem> GetPool(ChatItemType chatItemType, ChatParty chatParty)
		{
			int key = default;
						goto __obf_state_1161_default;
			__obf_state_1161_default:
				key = ((ChatView_Mono)(this)).GetPoolKey((ChatParty)((int)chatParty), (ChatItemType)((int)chatItemType));
				if (!poolDic.ContainsKey(key))
				{
					goto __obf_state_1161_0;
				}
				goto IL_0022;
			__obf_state_1161_0:
				poolDic[key] = new Queue<IChatItem>();
				goto IL_0022;
			__obf_state_1161_2:
				{
					return poolDic[key];
				}
			IL_0022:
				goto __obf_state_1161_2;


		}

		private T CreateItem<T>(Transform parent, string assPath) where T : VGameMonoUIBase
		{
			return VGameMonoUIBase.Instantiate<T>(assPath, parent);
		}

		public void ReturnObject(Transform transform)
		{
			int num = 4;
			IChatItem chatItem = default;
			VGameMonoUIBase vGameMonoUIBase = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = ((IChatItem)(chatItem)).ChatItemData;
					goto IL_00d5;
				case 1:
					((Transform)(transform)).SetParent((Transform)(u_ComScrollItemCacheRectTransform), (((byte)(0))) != 0);
					chatItem = vGameMonoUIBase as IChatItem;
					if (chatItem != null)
					{
						num = 0;
						break;
					}
					obj = null;
					goto IL_00d5;
				default:
					if ((UnityEngine.Object)(((Transform)(transform)).parent) == (UnityEngine.Object)(u_ComScrollItemCacheRectTransform))
					{
						return;
					}
					num = 3;
					break;
				case 2:
					if (obj2 == null)
					{
						return;
					}
					num = 5;
					break;
				case 3:
					vGameMonoUIBase = ((UnityEngine.Component)(transform)).GetComponent<VGameMonoUIBase>();
					if (!(UnityEngine.Object)(vGameMonoUIBase) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 5:
					{
						((ChatView_Mono)(this)).GetPool((ChatItemType)((int)((IChatItem)(chatItem)).ChatItemData.ItemType), (ChatParty)((int)ChatView_Mono.GetChatPart((((IChatItem)(chatItem)).ChatItemData.directory.FriendId)))).Enqueue(chatItem);
						((IChatItem)(chatItem)).OnRelease();
						return;
					}
					IL_00d5:
					obj2 = obj;
					num = 2;
					break;
				}
			}
		}

		public void ProvideData(Transform transform, int index)
		{
			int num = 2;
			ChatItemData chatItemData5 = default;
			IChatItem chatItem = default;
			ChatItemData chatItemData = default;
			<>c__DisplayClass32_0 CS$<>8__locals14 = default;
			YIUI_PhoneComponent yIUI_PhoneComponent = default;
			List<ChatItemData> currnetChatItemDataList = default;
			ChatItemData chatItemData2 = default;
			int endItem = default;
			while (true)
			{
				ChatItemData chatItemData3;
				int num2;
				switch (num)
				{
				case 6:
					chatItemData3 = chatItemData5;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0381;
				case 0:
					((IChatItem)(chatItem)).ChatItemData = (ChatItemData)(chatItemData);
					((IChatItem)(chatItem)).ChatItemData.IsRead = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					CS$<>8__locals14.key = chatItemData.GetHashCode();
					ChatItemRejectedObjDic[CS$<>8__locals14.key] = chatItemData;
					yIUI_PhoneComponent = ((ChatView_Mono)(this)).phoneComponent;
					if (yIUI_PhoneComponent != null)
					{
						num = 1;
						break;
					}
					goto IL_0173;
				case 7:
				{
					ChatItemData chatItemData4 = ((IChatItem)(chatItem)).ChatItemData;
					if (((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).NewMsgProperty != null)
					{
						chatItemData5 = chatItemData4;
						num = 14;
					}
					else
					{
						chatItemData5 = chatItemData4;
						num = 6;
					}
					break;
				}
				case 5:
					if (!ChatItemRejectedDic.ContainsKey(CS$<>8__locals14.key))
					{
						num = 8;
						break;
					}
					goto IL_0057;
				case 9:
					if (ChatItemRejectedDic[CS$<>8__locals14.key])
					{
						goto IL_0057;
					}
					goto IL_021a;
				case 1:
					currnetChatItemDataList = yIUI_PhoneComponent.currnetChatItemDataList;
					if (currnetChatItemDataList != null)
					{
						num = 12;
						break;
					}
					goto IL_0173;
				case 4:
					if (!ChatItemHeigtDic.ContainsKey(chatItemData))
					{
						num = 16;
						break;
					}
					goto IL_02a6;
				case 15:
					((IChatItem)(chatItem)).SetIdx((index));
					((IChatItem)(chatItem)).SetData();
					if (((IChatItem)(chatItem)).ChatItemData.Reject)
					{
						num = 11;
						break;
					}
					goto IL_0057;
				case 14:
					chatItemData3 = chatItemData5;
					num2 = ((((IChatItem)(chatItem)).ChatItemData == ((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).NewMsgProperty)).Value) ? 1 : 0);
					goto IL_0381;
				case 12:
					if (currnetChatItemDataList.Count > 0)
					{
						num = 7;
						break;
					}
					goto IL_0173;
				case 13:
					if (((IChatItem)(chatItem)).ChatItemData.NoticeRejectDelay != 0)
					{
						num = 5;
						break;
					}
					goto IL_0057;
				case 8:
					((ChatView_Mono)(this)).AddRejectedItem((CS$<>8__locals14.key), (System.Action)(new System.Action(SetItemReject)), (((IChatItem)(chatItem)).ChatItemData.NoticeRejectDelay));
					goto IL_0057;
				default:
					CS$<>8__locals14 = new <>c__DisplayClass32_0();
					CS$<>8__locals14.<>4__this = this;
					chatItemData = ((ChatView_Mono)(this)).phoneComponent.currnetChatItemDataList[index];
					chatItem = ((UnityEngine.Component)(transform)).GetComponent<VGameMonoUIBase>() as IChatItem;
					if (chatItem == null)
					{
						return;
					}
					num = 0;
					break;
				case 11:
					if (ChatItemRejectedDic.ContainsKey(CS$<>8__locals14.key))
					{
						num = 9;
						break;
					}
					goto IL_021a;
				case 16:
					ChatItemHeigtDic[chatItemData] = (int)((IChatItem)(chatItem)).GetSize();
					((IChatItem)(chatItem)).UpdateSize((ChatItemHeigtDic[chatItemData]));
					goto IL_02a6;
				case 3:
					chatItemData2.EndItem = (byte)endItem != 0;
					goto IL_0173;
				case 10:
					{
						((ETTask)(((ChatView_Mono)(this)).TryConfirmSeen((ChatItemData)(chatItemData), (((byte)(1))) != 0))).Coroutine();
						return;
					}
					IL_0381:
					endItem = num2;
					chatItemData2 = chatItemData3;
					num = 3;
					break;
					IL_0057:
					num = 4;
					break;
					IL_0173:
					num = 15;
					break;
					IL_02a6:
					num = 10;
					break;
					IL_021a:
					num = 13;
					break;
				}
			}
		}

		private void AddRejectedItem(int id, System.Action action, int delay)
		{
			ChatItemRejectedDic.Add(id, (byte)(0) != 0);
			((ChatView_Mono)(this)).TimerAsync((System.Action)(action), (delay));
		}

		[AsyncStateMachine(typeof(<TimerAsync>d__34))]
		private void TimerAsync(System.Action action, int delay)
		{
			<TimerAsync>d__34 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.action = action;
			stateMachine.delay = delay;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		public Vector2 GetItemsSize(int itemsCount)
		{
			int num = 3;
			Vector2 vector = default;
			int num3 = default;
			float y = default;
			int num2 = default;
			int count = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					vector = (vector) + ((num3) * (new Vector2(1913848805, y)));
					num2 += 1;
					goto IL_0161;
				case 7:
					num3 = ExprUtility.Add((ExprUtility.Divide((itemsCount - (1) - num2), (count))), (ExprUtility.Xor((-2097817526), (-2097817525))));
					y = 1913848805;
					if (ChatItemHeigtDic.ContainsKey(((ChatView_Mono)(this)).phoneComponent.currnetChatItemDataList[num2]))
					{
						num = 1;
						continue;
					}
					goto IL_0117;
				case 1:
					y = ChatItemHeigtDic[((ChatView_Mono)(this)).phoneComponent.currnetChatItemDataList[num2]];
					goto IL_0117;
				case 4:
					return default;
				default:
					num = ((itemsCount <= 0) ? 4 : 0);
					continue;
				case 2:
					if (num2 < count)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					if (itemsCount > num2)
					{
						num = 7;
						continue;
					}
					break;
				case 0:
					{
						count = ((ChatView_Mono)(this)).phoneComponent.currnetChatItemDataList.Count;
						vector = new Vector2(733751414, 1913848805);
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0161;
					}
					IL_0161:
					num = 2;
					continue;
					IL_0117:
					num = 6;
					continue;
				}
				break;
			}
			return vector;
		}

		protected override void UIBind()
		{
						goto __obf_state_1162_default;
			__obf_state_1162_default:
				if ((UnityEngine.Object)(u_ComBtnSendUIButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1162_2;
				}
				goto IL_0033;
			__obf_state_1162_0:
				if ((UnityEngine.Object)(u_ComBtnBackUIButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1162_1;
				}
				return;
			__obf_state_1162_1:
				((UnityEngine.Events.UnityEvent)(((Button)(u_ComBtnBackUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventBackAction)));
				return;
			__obf_state_1162_2:
				{
					((UnityEngine.Events.UnityEvent)(((Button)(u_ComBtnSendUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventClickSendAction)));
					goto IL_0033;
				}
			IL_0033:
				goto __obf_state_1162_0;


		}

		protected override void Initialize()
		{
			((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).NewMsgProperty)).Register((Action<ChatItemData>)(new Action<ChatItemData>(OnAddNewMsg)));
			((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).OptionSelectIdx)).Register((Action<int>)(new Action<int>(OnSelectIdx)));
			((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).GetCurDirectoryId())).RegisterWithInitValue((Action<int>)(new Action<int>(OnChatDirectoryIdChange)));
			((BindableProperty<ChatInfo>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).ChatInfoProperty)).RegisterWithInitValue((Action<ChatInfo>)(new Action<ChatInfo>(OnChatInfoChange)));
			((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).LinkPreviewProperty)).Register((Action<ChatItemData>)(new Action<ChatItemData>(OnLinkPreviewChange)));
			((BindableProperty<WaitForMsgData>)(((ChatView_Mono)(this)).phoneComponent.WaitMsgTimeProperty)).Register((Action<WaitForMsgData>)(new Action<WaitForMsgData>(OnWaitMsgTimePropertyChange)));
			((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).MsgChangeProperty)).Register((Action<ChatItemData>)(new Action<ChatItemData>(OnMsgChange)));
			((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(u_ComScrollRectLoopVerticalScrollRectMulti)).SetOnDragCB((Action<PointerEventData>)(new Action<PointerEventData>(OnScrollRectDrag)));
			u_ComScrollRectLoopVerticalScrollRectMulti.prefabSource = this;
			u_ComScrollRectLoopVerticalScrollRectMulti.dataSource = this;
			u_ComScrollRectLoopVerticalScrollRectMulti.sizeHelper = this;
			((GameObject)(((UnityEngine.Component)(u_ComImageRedPointRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PhoneRename>)(new Action<Evt_PhoneRename>(OnEvt_PhoneRename)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PhoneJoinGroup>)(new Action<Evt_PhoneJoinGroup>(OnEvt_PhoneJoinGroup)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PhoneLeaveGroup>)(new Action<Evt_PhoneLeaveGroup>(OnEvt_PhoneLeaveGroup)), (((byte)(0))) != 0);
		}

		private void OnScrollRectDrag(PointerEventData obj)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((HashSet<ulong>)(((ChatView_Mono)(this)).phoneComponent.PendingSeenChangeMsgIds)).Count == 0)
					{
						return;
					}
					num = 1;
					break;
				default:
					if (((ChatView_Mono)(this)).phoneComponent == null)
					{
						return;
					}
					num = 2;
					break;
				case 1:
				{
					Dictionary<ChatItemData, float>.KeyCollection.Enumerator enumerator = ChatItemHeigtDic.Keys.GetEnumerator();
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
							ChatItemData current = enumerator.Current;
							((ETTask)(((ChatView_Mono)(this)).TryConfirmSeen((ChatItemData)(current), (((byte)(0))) != 0))).Coroutine();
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
			}
		}

		private void OnEvt_PhoneRename(Evt_PhoneRename evt)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).GetCurDirectoryId())).Value;
					if (evt.GroupId != num2)
					{
						return;
					}
					break;
				case 1:
					((TMP_Text)(u_ComText_FriendNameTextMeshProUGUI)).text = (string)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).GetDirectoryName((num2)));
					return;
				}
				num = 1;
			}
		}

		private void OnEvt_PhoneJoinGroup(Evt_PhoneJoinGroup evt)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).GetCurDirectoryId())).Value;
					if (evt.GroupId != num2)
					{
						return;
					}
					break;
				case 1:
					((TMP_Text)(u_ComText_FriendNameTextMeshProUGUI)).text = (string)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).GetDirectoryName((num2)));
					return;
				}
				num = 1;
			}
		}

		private void OnEvt_PhoneLeaveGroup(Evt_PhoneLeaveGroup evt)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).GetCurDirectoryId())).Value;
					if (evt.GroupId != num2)
					{
						return;
					}
					break;
				case 1:
					((TMP_Text)(u_ComText_FriendNameTextMeshProUGUI)).text = (string)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).GetDirectoryName((num2)));
					return;
				}
				num = 1;
			}
		}

		private void CancelWaitMsgTimer()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((timerId));
					timerId = ExprUtility.Multiply((-1691519837), (0));
					return;
				}
				if (timerId != 0)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private unsafe void OnWaitMsgTimePropertyChange(WaitForMsgData data)
		{
			int num = 2;
			<>c__DisplayClass48_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.LogInfo((string)("ZY: OnWaitMsgTimePropertyChange"));
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref timerId, (ExprUtility.Divide((obj.data.WaitInputTime), (-1748121018))), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(obj.<OnWaitMsgTimePropertyChange>b__0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 0:
					((ChatView_Mono)(this)).StartWaitMsgTime((obj.data));
					return;
				}
				obj = new <>c__DisplayClass48_0();
				obj.<>4__this = this;
				obj.data = data;
				((ChatView_Mono)(this)).CancelWaitMsgTimer();
				((ChatView_Mono)(this)).OnWaitMsgTimeOver();
				num = ((obj.data.WaitInputTime <= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 1);
			}
		}

		private unsafe void StartWaitMsgTime(WaitForMsgData data)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ChatView_Mono)(this)).OnWaitMsgTimeOver();
					return;
				default:
					Log.LogInfo((string)("ZY: StartWaitMsgTime"));
					num = ((data.WaitTime <= 0) ? 0 : 4);
					break;
				case 4:
					if (data.SenderID != PhoneCommon.SelfId)
					{
						num = 3;
						break;
					}
					goto IL_006a;
				case 3:
					((TMP_Text)(u_ComText_FriendProfileTextMeshProUGUI)).text = (string)("正在输入中……");
					goto IL_006a;
				case 2:
					{
						((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref timerId, (ExprUtility.Divide((data.WaitTime), (-1748121018))), (CountDownMgr.TimerCallback)((CountDownMgr.TimerCallback)((double residueTime, double elapseTime, double totalTime) =>
						{
							timerId = 0;
							((ChatView_Mono)(this)).OnWaitMsgTimeOver();
						})), (((byte)(0))) != 0);
						return;
					}
					IL_006a:
					num = 2;
					break;
				}
			}
		}

		private void OnWaitMsgTimeOver()
		{
			int num = 4;
			object obj5 = default;
			object obj4 = default;
			PhoneDirectory phoneDirectory = default;
			object obj2 = default;
			PhoneDirectory phoneDirectory2 = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 0:
					Log.LogInfo((string)((string)obj5 + (string)obj4));
					num = ((phoneDirectory == null) ? 2 : 5);
					continue;
				case 1:
					obj = obj2;
					obj3 = phoneDirectory2.ToString();
					goto IL_00ea;
				case 2:
					((TMP_Text)(u_ComText_FriendProfileTextMeshProUGUI)).text = (string)(string.Empty);
					return;
				case 3:
					obj = obj2;
					obj3 = null;
					goto IL_00ea;
				case 5:
					{
						Log.LogInfo((string)("ZY: OnWaitMsgTimeOver" + ((PhoneDirectory)(phoneDirectory)).Profile));
						((TMP_Text)(u_ComText_FriendProfileTextMeshProUGUI)).text = (string)(((PhoneDirectory)(phoneDirectory)).Profile);
						return;
					}
					IL_00ea:
					obj4 = obj3;
					obj5 = obj;
					num = 0;
					continue;
				}
				int num2 = ((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).GetCurDirectoryId())).Value;
				phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((num2));
				PhoneDirectory phoneDirectory3 = phoneDirectory;
				if (phoneDirectory3 == null)
				{
					phoneDirectory2 = phoneDirectory3;
					obj2 = "ZY: OnWaitMsgTimeOver";
					num = 3;
				}
				else
				{
					phoneDirectory2 = phoneDirectory3;
					obj2 = "ZY: OnWaitMsgTimeOver";
					num = 1;
				}
			}
		}

		private void OnLinkPreviewChange(ChatItemData itemData)
		{
			((PhoneLinkPreview_Mono)(u_UIPhoneLinkPreview)).OnOpen((ChatItemData)(itemData));
		}

		private void OnMsgChange(ChatItemData target)
		{
			if (target == null)
			{
				return;
			}
			int num = 0;
			YIUI_PhoneComponent yIUI_PhoneComponent = default;
			IChatItem chatItem = default;
			RectTransform rectTransform = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					obj = null;
					goto IL_0132;
				default:
				{
					YIUI_PhoneComponent yIUI_PhoneComponent2 = ((ChatView_Mono)(this)).phoneComponent;
					if (yIUI_PhoneComponent2 == null)
					{
						yIUI_PhoneComponent = yIUI_PhoneComponent2;
						num = 2;
					}
					else
					{
						yIUI_PhoneComponent = yIUI_PhoneComponent2;
						num = 4;
					}
					break;
				}
				case 1:
					((IChatItem)(chatItem)).SetData();
					ChatItemHeigtDic[target] = (int)((IChatItem)(chatItem)).GetSize();
					((IChatItem)(chatItem)).UpdateSize((ChatItemHeigtDic[target]));
					goto IL_00e8;
				case 3:
					ChatItemHeigtDic.Remove(target);
					rectTransform = ((ChatView_Mono)(this)).GetChatItemAtContent((ChatItemData)(target));
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 6:
					chatItem = ((UnityEngine.Component)(rectTransform)).GetComponent<VGameMonoUIBase>() as IChatItem;
					if (chatItem != null)
					{
						num = 1;
						break;
					}
					goto IL_00e8;
				case 7:
					if (obj2 == null)
					{
						return;
					}
					num = 3;
					break;
				case 4:
					obj = yIUI_PhoneComponent.currnetChatItemDataList;
					goto IL_0132;
				case 5:
					{
						((ETTask)(((ChatView_Mono)(this)).TryConfirmSeen((ChatItemData)(target), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
						return;
					}
					IL_0132:
					obj2 = obj;
					num = 7;
					break;
					IL_00e8:
					num = 5;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<TryConfirmSeen>d__53))]
		private unsafe ETTask TryConfirmSeen(ChatItemData data, bool delay = true)
		{
			<TryConfirmSeen>d__53 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.delay = delay;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private RectTransform GetChatItemAtContent(ChatItemData target)
		{
			int num = 0;
			IChatItem chatItem = default;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(u_ComScrollRectLoopVerticalScrollRectMulti)).content) == (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 1:
				{
					IEnumerator enumerator = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(u_ComScrollRectLoopVerticalScrollRectMulti)).content.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00e0:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_006a;
									}
									num = 1;
									continue;
								case 2:
									if (((IChatItem)(chatItem)).ChatItemData == target)
									{
										num = 3;
										continue;
									}
									break;
								case 3:
									return rectTransform;
								default:
									rectTransform = (RectTransform)enumerator.Current;
									chatItem = ((UnityEngine.Component)(rectTransform)).GetComponent<VGameMonoUIBase>() as IChatItem;
									if (chatItem != null)
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_00e0;
								continue;
								end_IL_006a:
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
							if (enumerator is IDisposable disposable)
							{
								disposable.Dispose();
							}
							break;
						}
					}
					return null;
				}
				}
				num = 1;
			}
		}

		private unsafe bool IsOnScreen(RectTransform target)
		{
			int num = 3;
			Rect rect2 = default;
			Rect rect = default;
			float num4 = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					rect2 = ChatView_Mono.GetWorldRect((RectTransform)(((UnityEngine.Component)(u_ComScrollRectLoopVerticalScrollRectMulti)).GetComponent<RectTransform>()));
					rect = ChatView_Mono.GetWorldRect((RectTransform)(target));
					num4 = ExprUtility.Multiply((((Rect*)((nint)(&rect)))->width), (((Rect*)((nint)(&rect)))->height));
					num = ((num4 <= 1913848805) ? 0 : 4);
					break;
				case 4:
				{
					float num5 = Mathf.Max((((Rect*)((nint)(&rect)))->xMin), (((Rect*)((nint)(&rect2)))->xMin));
					float num6 = Mathf.Max((((Rect*)((nint)(&rect)))->yMin), (((Rect*)((nint)(&rect2)))->yMin));
					float num7 = Mathf.Min((((Rect*)((nint)(&rect)))->xMax), (((Rect*)((nint)(&rect2)))->xMax));
					float num8 = Mathf.Min((((Rect*)((nint)(&rect)))->yMax), (((Rect*)((nint)(&rect2)))->yMax));
					num2 = num7 - num5;
					num3 = num8 - num6;
					if (!(num2 <= 1913848805))
					{
						num = 2;
						break;
					}
					goto IL_008b;
				}
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					if (!(num3 <= 1913848805))
					{
						num = 1;
						break;
					}
					goto IL_008b;
				case 0:
					return (byte)(0) != 0;
				case 1:
					{
						return ((!(ExprUtility.Divide((ExprUtility.Multiply((num2), (num3))), (num4)) >= 1852678144)) ? 1 : 0) == 0;
					}
					IL_008b:
					num = 5;
					break;
				}
			}
		}

		private static Rect GetWorldRect(RectTransform rt)
		{
			Vector3[] array = new Vector3[ExprUtility.Add((2018297415), (-2018297411))];
			((RectTransform)(rt)).GetWorldCorners((array));
			return new Rect(array[ExprUtility.Multiply((-1691519837), (0))].x, array[ExprUtility.Multiply((-1691519837), (0))].y, array[2].x - array[0].x, array[2].y - array[0].y);
		}

		private void OnChatInfoChange(ChatInfo chatInfo)
		{
			if (chatInfo != null)
			{
				switch (0)
				{
				}
				ChatItemData chatItemData = chatInfo.chatItemData;
				((ETTask)(((ChatView_Mono)(this)).SetOpstionState((chatItemData.directory.DirectoryId), (((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).GetCurDirectoryId())).Value), (chatInfo.OptionsDelayMS)))).Coroutine();
			}
		}

		[AsyncStateMachine(typeof(<SetOpstionState>d__59))]
		private unsafe ETTask SetOpstionState(int directoryId, int curDirectoryId, long optionsDelayMS = 0L)
		{
			<SetOpstionState>d__59 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.directoryId = directoryId;
			obj.curDirectoryId = curDirectoryId;
			obj.optionsDelayMS = optionsDelayMS;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void RefreshContentMinHeight()
		{
			int num = 7;
			float num2 = default;
			while (true)
			{
				Rect rect;
				switch (num)
				{
				case 5:
				{
					float num3 = num2;
					rect = ((RectTransform)(((VGameMonoUIBase)(u_UIChatOptionGroup)).OwnerRectTransform)).rect;
					num2 = num3 - ((Rect*)((nint)(&rect)))->height;
					goto IL_00dd;
				}
				case 2:
					_minHeightPending = (byte)(0) != 0;
					goto IL_00e8;
				case 3:
				{
					rect = ((RectTransform)(u_ComChatMsgGroupRectTransform)).rect;
					float num4 = ((Rect*)((nint)(&rect)))->height;
					rect = ((RectTransform)(u_ComInputGroupOptionsRectTransform)).rect;
					num2 = ExprUtility.Subtract((num4), (((Rect*)((nint)(&rect)))->height));
					if ((UnityEngine.Object)(u_UIChatOptionGroup) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00dd;
				}
				case 1:
					if ((UnityEngine.Object)(((VGameMonoUIBase)(u_UIChatOptionGroup)).OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00dd;
				case 6:
					num2 = Mathf.Max((1913848805), (num2));
					_minHeightPending = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((ChatView_Mono)(this)).ScheduleMinHeightRetry();
					goto IL_00e8;
				default:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(u_ComChatMsgGroupRectTransform));
					num = (((ChatView_Mono)(this)).TryGetViewportHeight(out num2) ? 2 : 3);
					break;
				case 0:
					if (((GameObject)(((VGameMonoUIBase)(u_UIChatOptionGroup)).OwnerGameObject)).activeSelf)
					{
						num = 5;
						break;
					}
					goto IL_00dd;
				case 4:
					{
						((ChatView_Mono)(this)).ApplyContentMinHeight((num2));
						return;
					}
					IL_00dd:
					num = 6;
					break;
					IL_00e8:
					num = 4;
					break;
				}
			}
		}

		private void ScheduleMinHeightRetry()
		{
						goto __obf_state_1163_default;
			__obf_state_1163_default:
				if (_minHeightRetryScheduled)
				{
					return;
				}
				goto __obf_state_1163_1;
			__obf_state_1163_1:
				if (!((Behaviour)(this)).isActiveAndEnabled)
				{
					return;
				}
				goto __obf_state_1163_0;
			__obf_state_1163_0:
				_minHeightRetryScheduled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				((ETTask)(((ChatView_Mono)(this)).RetryMinHeightNextFrame())).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<RetryMinHeightNextFrame>d__64))]
		private unsafe ETTask RetryMinHeightNextFrame()
		{
			<RetryMinHeightNextFrame>d__64 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((VGameMonoUIBase)(this)).OnEnable();
					if (_minHeightPending)
					{
						break;
					}
					return;
				case 0:
					((ChatView_Mono)(this)).ScheduleMinHeightRetry();
					return;
				}
				num = 0;
			}
		}

		private unsafe bool TryGetViewportHeight(out float height)
		{
			int num = 1;
			RectTransform rectTransform2 = default;
			UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRectMulti loopVerticalScrollRectMulti = default;
			while (true)
			{
				RectTransform rectTransform;
				switch (num)
				{
				case 0:
					return height > 1913848805;
				case 4:
				{
					RectTransform rectTransform3 = rectTransform2;
					Rect rect = ((RectTransform)(rectTransform3)).rect;
					height = ((Rect*)((nint)(&rect)))->height;
					num = (((Behaviour)(loopVerticalScrollRectMulti)).isActiveAndEnabled ? 0 : 2);
					break;
				}
				default:
					loopVerticalScrollRectMulti = u_ComScrollRectLoopVerticalScrollRectMulti;
					num = ((!(UnityEngine.Object)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopVerticalScrollRectMulti)).viewport) != (UnityEngine.Object)(null)) ? 3 : 5);
					break;
				case 3:
					rectTransform = (RectTransform)((UnityEngine.Component)(loopVerticalScrollRectMulti)).transform;
					goto IL_00cd;
				case 5:
					rectTransform = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopVerticalScrollRectMulti)).viewport;
					goto IL_00cd;
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00cd:
					rectTransform2 = rectTransform;
					num = 4;
					break;
				}
			}
		}

		private void ApplyContentMinHeight(float height)
		{
			((LayoutElement)(u_ComContentLayoutElement)).minHeight = (height);
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)((RectTransform)((UnityEngine.Component)(u_ComContentLayoutElement)).transform));
		}

		private void OnAddNewMsg(ChatItemData chatItemData)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 5:
					u_ComScrollRectLoopVerticalScrollRectMulti.totalCount = ((ChatView_Mono)(this)).phoneComponent.currnetChatItemDataList.Count;
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(u_ComScrollRectLoopVerticalScrollRectMulti)).RefillCells((0), (1913848805));
					goto IL_0031;
				case 4:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((PhoneConst.Play_ui_system_phone_message_receive_inside), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				case 1:
					if (((ChatView_Mono)(this)).phoneComponent != null)
					{
						num = 0;
						break;
					}
					return;
				default:
					u_ComScrollRectLoopVerticalScrollRectMulti.totalCount += ExprUtility.Xor((-2097817526), (-2097817525));
					num = ((u_ComScrollRectLoopVerticalScrollRectMulti.totalCount > ((ChatView_Mono)(this)).phoneComponent.currnetChatItemDataList.Count) ? 5 : 2);
					break;
				case 0:
					if (((ChatView_Mono)(this)).phoneComponent.IsOpen)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					{
						((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(u_ComScrollRectLoopVerticalScrollRectMulti)).NewItemAtEnd((((((((ChatView_Mono)(this)).phoneComponent.currnetChatItemDataList.Count == (1)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
						((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(u_ComScrollRectLoopVerticalScrollRectMulti)).ScrollToCell((-1), (ExprUtility.Multiply((((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(u_ComScrollRectLoopVerticalScrollRectMulti)).content)).sizeDelta.y), (479382049))), (1913848805), (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase.ScrollMode)(0), (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase.ScrollCurve)(0));
						goto IL_0031;
					}
					IL_0031:
					num = 1;
					break;
				}
			}
		}

		private void OnSelectIdx(int idx)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((ChatView_Mono)(this)).SetInputText((string)(string.Empty));
					((ChatOptionGroup_Mono)(u_UIChatOptionGroup)).ClearSelect();
					return;
				default:
					num = ((idx < 0) ? 2 : 0);
					break;
				case 0:
					((ChatView_Mono)(this)).SetInputText((string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).GetChatOptionItemDatas()[idx].chatItemData.PhoneMsg)))));
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((PhoneConst.Play_ui_system_phone_message_select_inside), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				}
			}
		}

		private void SetInputText(string text)
		{
			int num = 1;
			ChatView_Mono chatView_Mono = default;
			object inputFullText = default;
			while (true)
			{
				ChatView_Mono chatView_Mono2;
				string text2;
				switch (num)
				{
				case 2:
					chatView_Mono2 = chatView_Mono;
					text2 = string.Empty;
					goto IL_0066;
				default:
					chatView_Mono2 = this;
					text2 = text;
					if (text2 == null)
					{
						inputFullText = text2;
						chatView_Mono = chatView_Mono2;
						num = 2;
						break;
					}
					goto IL_0066;
				case 3:
					chatView_Mono._inputFullText = (string)inputFullText;
					if ((UnityEngine.Object)(u_ComInputGroupTextTMP_InputField) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 0:
					{
						((TMP_InputField)(u_ComInputGroupTextTMP_InputField)).lineType = (TMP_InputField.LineType)(ExprUtility.Multiply((-1691519837), (0)));
						((TMP_InputField)(u_ComInputGroupTextTMP_InputField)).text = (string)(((ChatView_Mono)(this)).TruncateToSingleLine((string)(_inputFullText)));
						return;
					}
					IL_0066:
					inputFullText = text2;
					chatView_Mono = chatView_Mono2;
					num = 3;
					break;
				}
			}
		}

		private unsafe string TruncateToSingleLine(string text)
		{
			int num = 1;
			int num4 = default;
			RectTransform rectTransform2 = default;
			float num3 = default;
			TMP_Text tMP_Text = default;
			int num6 = default;
			int num5 = default;
			float num2 = default;
			while (true)
			{
				RectTransform rectTransform;
				switch (num)
				{
				case 3:
					if (num4 > 0)
					{
						num = 0;
						break;
					}
					goto IL_0346;
				case 5:
				{
					Rect rect = ((RectTransform)(rectTransform2)).rect;
					num3 = ExprUtility.Subtract((ExprUtility.Subtract((((Rect*)((nint)(&rect)))->width), (((TMP_Text)(tMP_Text)).margin.x))), (((TMP_Text)(tMP_Text)).margin.z));
					if (!(num3 <= 1913848805))
					{
						num = 2;
						break;
					}
					return text;
				}
				case 4:
					num4 = ExprUtility.Subtract((num4), (1));
					goto IL_0346;
				case 16:
					num4 = num6;
					goto IL_02c6;
				case 14:
					rectTransform = ((TMP_InputField)(u_ComInputGroupTextTMP_InputField)).textViewport;
					goto IL_03c7;
				case 8:
					num6 = ExprUtility.Add((num4), (num5)) + ExprUtility.Xor((-2097817526), (-2097817525)) >> ExprUtility.Xor((-2097817526), (-2097817525));
					num = ((((TMP_Text)(tMP_Text)).GetPreferredValues((string)(text.Substring(ExprUtility.Multiply((-1691519837), (0)), num6)), (1913848805), (1913848805)).x <= num2) ? 16 : 10);
					break;
				case 0:
					if (num4 < text.Length)
					{
						num = 6;
						break;
					}
					goto IL_0346;
				case 10:
					num5 = num6 - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02c6;
				case 11:
					num = ((num4 < num5) ? 8 : 3);
					break;
				case 7:
					rectTransform = ((TMP_Text)(tMP_Text)).rectTransform;
					goto IL_03c7;
				case 9:
					return text.Substring(0, num4) + "......";
				case 18:
					tMP_Text = ((TMP_InputField)(u_ComInputGroupTextTMP_InputField)).textComponent;
					if (!(UnityEngine.Object)(tMP_Text) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					return text;
				default:
					if (string.IsNullOrEmpty(text))
					{
						return string.Empty;
					}
					num = 18;
					break;
				case 6:
					if (char.IsHighSurrogate(text[num4 - (1)]))
					{
						num = 4;
						break;
					}
					goto IL_0346;
				case 15:
					num4 = 0;
					num5 = text.Length;
					goto IL_02c6;
				case 17:
					if (num4 > 0)
					{
						num = 9;
						break;
					}
					return "......";
				case 12:
					num = ((UnityEngine.Object)(((TMP_InputField)(u_ComInputGroupTextTMP_InputField)).textViewport) != (UnityEngine.Object)(null) ? 14 : 7);
					break;
				case 2:
					if (!(((TMP_Text)(tMP_Text)).GetPreferredValues((string)(text), (1913848805), (1913848805)).x <= num3))
					{
						num = 13;
						break;
					}
					return text;
				case 13:
					{
						num2 = num3 - ((TMP_Text)(tMP_Text)).GetPreferredValues((string)("......"), (1913848805), (1913848805)).x;
						if (!(num2 <= 1913848805))
						{
							num = 15;
							break;
						}
						return "......";
					}
					IL_02c6:
					num = 11;
					break;
					IL_0346:
					num = 17;
					break;
					IL_03c7:
					rectTransform2 = rectTransform;
					num = 5;
					break;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 3;
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 7;
					}
					else
					{
						scene = clientScene;
						num = 1;
					}
					break;
				}
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PhoneRename>)(new Action<Evt_PhoneRename>(OnEvt_PhoneRename)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PhoneJoinGroup>)(new Action<Evt_PhoneJoinGroup>(OnEvt_PhoneJoinGroup)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PhoneLeaveGroup>)(new Action<Evt_PhoneLeaveGroup>(OnEvt_PhoneLeaveGroup)));
					goto IL_0031;
				case 6:
					((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).NewMsgProperty)).UnRegister((Action<ChatItemData>)(new Action<ChatItemData>(OnAddNewMsg)));
					((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).OptionSelectIdx)).UnRegister((Action<int>)(new Action<int>(OnSelectIdx)));
					((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).GetCurDirectoryId())).UnRegister((Action<int>)(new Action<int>(OnChatDirectoryIdChange)));
					((BindableProperty<ChatInfo>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).ChatInfoProperty)).UnRegister((Action<ChatInfo>)(new Action<ChatInfo>(OnChatInfoChange)));
					((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).LinkPreviewProperty)).UnRegister((Action<ChatItemData>)(new Action<ChatItemData>(OnLinkPreviewChange)));
					((BindableProperty<WaitForMsgData>)(((ChatView_Mono)(this)).phoneComponent.WaitMsgTimeProperty)).UnRegister((Action<WaitForMsgData>)(new Action<WaitForMsgData>(OnWaitMsgTimePropertyChange)));
					((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).MsgChangeProperty)).UnRegister((Action<ChatItemData>)(new Action<ChatItemData>(OnMsgChange)));
					goto IL_01c5;
				case 7:
					obj2 = null;
					goto IL_0229;
				case 1:
					obj2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					goto IL_0229;
				default:
					if (((ChatView_Mono)(this)).phoneComponent != null)
					{
						num = 6;
						break;
					}
					goto IL_01c5;
				case 4:
					eventDispatcherComponent = (EventDispatcherComponent)obj;
					if (eventDispatcherComponent != null)
					{
						num = 2;
						break;
					}
					goto IL_0031;
				case 0:
					{
						((ChatView_Mono)(this)).CancelWaitMsgTimer();
						((VGameMonoUIBase)(this)).OnDestroy();
						return;
					}
					IL_0031:
					num = 0;
					break;
					IL_0229:
					obj = obj2;
					num = 4;
					break;
					IL_01c5:
					num = 5;
					break;
				}
			}
		}

		private void OnChatDirectoryIdChange(int directoryId)
		{
			int num = 4;
			object obj2 = default;
			object obj4 = default;
			object obj5 = default;
			PhoneDirectory phoneDirectory = default;
			PhoneDirectory phoneDirectory2 = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 3:
					obj = obj2;
					obj3 = null;
					goto IL_017f;
				case 0:
					Log.LogInfo((string)((string)obj4 + (string)obj5));
					num = ((phoneDirectory == null) ? 1 : 5);
					continue;
				case 2:
					obj = obj2;
					obj3 = phoneDirectory2.ToString();
					goto IL_017f;
				case 1:
					Log.LogInfo((string)("ZY: FriendConfig == null"));
					u_ComScrollRectLoopVerticalScrollRectMulti.totalCount = 0;
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(u_ComScrollRectLoopVerticalScrollRectMulti)).RefillCells((0), (1913848805));
					((TMP_Text)(u_ComText_FriendNameTextMeshProUGUI)).text = (string)(string.Empty);
					((TMP_Text)(u_ComText_FriendProfileTextMeshProUGUI)).text = (string)(string.Empty);
					return;
				case 5:
					{
						((ChatView_Mono)(this)).phoneComponent.currnetChatItemDataList = ((ChatDatasManager)(ChatDatasManager.Instance)).GetChatDatas((directoryId));
						u_ComScrollRectLoopVerticalScrollRectMulti.totalCount = ((ChatView_Mono)(this)).phoneComponent.currnetChatItemDataList.Count;
						((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(u_ComScrollRectLoopVerticalScrollRectMulti)).RefillCells((0), (1913848805));
						Log.LogInfo((string)("ZY:  FriendConfig == " + directoryId));
						((TMP_Text)(u_ComText_FriendNameTextMeshProUGUI)).text = (string)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).GetDirectoryName((directoryId)));
						((GameObject)(((UnityEngine.Component)(u_ComText_FriendProfileTextMeshProUGUI)).gameObject)).SetActive((((((PhoneDirectory)(phoneDirectory)).Type == (DirectoryType)(0)) ? ((byte)1) : ((byte)0))) != 0);
						((TMP_Text)(u_ComText_FriendProfileTextMeshProUGUI)).text = (string)(((PhoneDirectory)(phoneDirectory)).Profile);
						return;
					}
					IL_017f:
					obj5 = obj3;
					obj4 = obj;
					num = 0;
					continue;
				}
				((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).OptionSelectIdx)).Value = (-1);
				((ETTask)(((ChatView_Mono)(this)).SetOpstionState((directoryId), (directoryId), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
				phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((directoryId));
				PhoneDirectory phoneDirectory3 = phoneDirectory;
				if (phoneDirectory3 == null)
				{
					phoneDirectory2 = phoneDirectory3;
					obj2 = "ZY: FriendConfig";
					num = 3;
				}
				else
				{
					phoneDirectory2 = phoneDirectory3;
					obj2 = "ZY: FriendConfig";
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__76))]
		public unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__76 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PrewarmChatMsgFontCharacters()
		{
			try
			{
				switch (0)
				{
				}
				((ChatView_Mono)(this)).PrewarmChatMsgFontCharactersInternal();
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.LogWarning((string)("[Chat] 预加字体字形失败：{0}"), (Exception)(ex2));
			}
		}

		private unsafe void PrewarmChatMsgFontCharactersInternal()
		{
			int num = 11;
			List<ChatItemData> list = default;
			object obj = default;
			RectTransform rectTransform = default;
			YIUI_PhoneComponent yIUI_PhoneComponent2 = default;
			HashSet<char> hashSet = default;
			ChatItemData chatItemData = default;
			int num2 = default;
			RectTransform rectTransform2 = default;
			string text2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 7:
					list = (List<ChatItemData>)obj;
					rectTransform = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(u_ComScrollRectLoopVerticalScrollRectMulti)).content;
					if (list != null)
					{
						num = 8;
						break;
					}
					return;
				default:
				{
					YIUI_PhoneComponent yIUI_PhoneComponent = ((ChatView_Mono)(this)).phoneComponent;
					if (yIUI_PhoneComponent == null)
					{
						yIUI_PhoneComponent2 = yIUI_PhoneComponent;
						num = 13;
					}
					else
					{
						yIUI_PhoneComponent2 = yIUI_PhoneComponent;
						num = 5;
					}
					break;
				}
				case 9:
					ChatView_Mono.CollectCharacters((HashSet<char>)(hashSet), (PhoneTxt)(chatItemData.PhoneMsg));
					if (chatItemData.ItemType == (ChatItemType)3)
					{
						num = 1;
						break;
					}
					goto IL_00b1;
				case 3:
					hashSet = new HashSet<char>();
					num2 = 0;
					goto IL_00de;
				case 2:
					num2 += 1;
					goto IL_00de;
				case 0:
					if (((HashSet<char>)(hashSet)).Count != 0)
					{
						num = 10;
						break;
					}
					return;
				case 6:
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 5:
					obj2 = yIUI_PhoneComponent2.currnetChatItemDataList;
					goto IL_0206;
				case 13:
					obj2 = null;
					goto IL_0206;
				case 4:
					chatItemData = list[num2];
					if (chatItemData != null)
					{
						num = 9;
						break;
					}
					goto IL_00b1;
				case 8:
					if (list.Count != 0)
					{
						num = 6;
						break;
					}
					return;
				case 12:
					num = ((num2 >= list.Count) ? 0 : 4);
					break;
				case 1:
					ChatView_Mono.CollectCharacters((HashSet<char>)(hashSet), (PhoneTxt)(chatItemData.titleTxt));
					ChatView_Mono.CollectCharacters((HashSet<char>)(hashSet), (PhoneTxt)(chatItemData.ShareTxt));
					ChatView_Mono.CollectCharacters((HashSet<char>)(hashSet), (PhoneTxt)(chatItemData.ShareSourceTxt));
					goto IL_00b1;
				case 10:
					{
						char[] array = new char[((HashSet<char>)(hashSet)).Count];
						((HashSet<char>)(hashSet)).CopyTo((array), (ExprUtility.Multiply((-1691519837), (0))));
						string text = new string(array);
						HashSet<TMP_FontAsset> hashSet2 = new HashSet<TMP_FontAsset>();
						IEnumerator enumerator = rectTransform.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0283:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										ChatView_Mono.CollectDynamicFonts((Transform)(rectTransform2), (HashSet<TMP_FontAsset>)(hashSet2));
										break;
									default:
										rectTransform2 = (RectTransform)enumerator.Current;
										if (((UnityEngine.Component)(rectTransform2)).GetComponent<VGameMonoUIBase>() is IChatItem)
										{
											num = 2;
											continue;
										}
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0265;
									}
									goto IL_0283;
									continue;
									end_IL_0265:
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
								if (enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
						}
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (((HashSet<TMP_FontAsset>)(hashSet2)).Count == 0)
								{
									num = 2;
									break;
								}
								goto IL_0329;
							case 2:
								ChatView_Mono.CollectDynamicFonts((Transform)(((VGameMonoUIBase)(this)).OwnerRectTransform), (HashSet<TMP_FontAsset>)(hashSet2));
								goto IL_0329;
							case 1:
								{
									HashSet<TMP_FontAsset>.Enumerator enumerator2 = hashSet2.GetEnumerator();
									try
									{
										while (true)
										{
											IL_03dc:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (((HashSet<TMP_FontAsset>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
													{
														num = 0;
														continue;
													}
													goto end_IL_037f;
												}
												((TMP_FontAsset)(((HashSet<TMP_FontAsset>.Enumerator*)((nint)(&enumerator2)))->Current)).TryAddCharacters((string)(text), out text2, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
												goto IL_03dc;
												continue;
												end_IL_037f:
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
									switch (0)
									{
									}
									Log.LogInfo((string)("[Chat] 预加字体字形 chars={0} fonts={1}"), (((HashSet<char>)(hashSet)).Count), (((HashSet<TMP_FontAsset>)(hashSet2)).Count));
									return;
								}
								IL_0329:
								num = 1;
								break;
							}
						}
					}
					IL_00de:
					num = 12;
					break;
					IL_0206:
					obj = obj2;
					num = 7;
					break;
					IL_00b1:
					num = 2;
					break;
				}
			}
		}

		private static void CollectDynamicFonts(Transform root, HashSet<TMP_FontAsset> fonts)
		{
			int num = 4;
			int num2 = default;
			TMP_Text[] array = default;
			TMP_FontAsset tMP_FontAsset = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 7;
					continue;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_011a;
				case 5:
					if (((TMP_FontAsset)(tMP_FontAsset)).atlasPopulationMode == (AtlasPopulationMode)(1))
					{
						num = 0;
						continue;
					}
					goto IL_002e;
				case 7:
					if (!(UnityEngine.Object)(array[num2]) != (UnityEngine.Object)(null))
					{
						obj = null;
						break;
					}
					num = 2;
					continue;
				default:
					array = ((UnityEngine.Component)(root)).GetComponentsInChildren<TMP_Text>((((byte)(1))) != 0);
					num2 = 0;
					goto IL_011a;
				case 1:
					tMP_FontAsset = (TMP_FontAsset)obj2;
					if (!(UnityEngine.Object)(tMP_FontAsset) == (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_002e;
				case 2:
					obj = ((TMP_Text)(array[num2])).font;
					break;
				case 0:
					{
						((HashSet<TMP_FontAsset>)(fonts)).Add((TMP_FontAsset)(tMP_FontAsset));
						goto IL_002e;
					}
					IL_002e:
					num = 3;
					continue;
					IL_011a:
					num = 6;
					continue;
				}
				obj2 = obj;
				num = 1;
			}
		}

		private static void CollectCharacters(HashSet<char> chars, PhoneTxt txt)
		{
			int num = 0;
			string text = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((HashSet<char>)(chars)).Add((char)((text[num2])));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0057;
				case 2:
					num2 = 0;
					goto IL_0057;
				case 1:
					{
						if (num2 < text.Length)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_0057:
					num = 1;
					continue;
				}
				text = EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(txt)));
				if (!string.IsNullOrEmpty(text))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		public void OnEventClickSendAction()
		{
			int num = 15;
			int num2 = default;
			int num5 = default;
			List<ChatOptionItemData> list = default;
			bool flag = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = num5;
					goto IL_0399;
				case 8:
					((ChatView_Mono)(this)).SetInputText((string)(string.Empty));
					return;
				case 22:
					if (list[num2].ReviewBlockReason != 0)
					{
						goto IL_0278;
					}
					goto IL_0399;
				case 10:
					if (num2 >= 0)
					{
						num = 18;
						break;
					}
					goto IL_0381;
				case 12:
					if (list.Count > 0)
					{
						num = 7;
						break;
					}
					goto IL_0399;
				case 24:
					num = ((num5 < 0) ? 10 : 19);
					break;
				case 6:
					if (list.Count == (1))
					{
						num = 16;
						break;
					}
					goto IL_0090;
				case 7:
					num5 = -1;
					flag = (byte)(0) != 0;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0306;
				case 25:
					if (num2 < list.Count)
					{
						num = 22;
						break;
					}
					goto IL_0278;
				case 17:
					num2 = 0;
					goto IL_0399;
				case 21:
					list = ((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).GetChatOptionItemDatas();
					num2 = ((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).OptionSelectIdx)).Value;
					if (!((ChatView_Mono)(this)).phoneComponent.HasShowOption)
					{
						return;
					}
					num = 3;
					break;
				case 23:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<TipsPanel, string, TipsMode>((string)("消息为空"), (TipsMode)(ExprUtility.Xor((-2097817526), (-2097817525))), (EWindowOpenOption)(0)))).Coroutine();
					return;
				case 13:
					if (string.IsNullOrWhiteSpace(_inputFullText))
					{
						num = 23;
						break;
					}
					goto IL_0284;
				case 18:
					if (num2 >= list.Count)
					{
						goto IL_0381;
					}
					goto IL_0399;
				default:
					if (_isSending)
					{
						return;
					}
					num = 21;
					break;
				case 19:
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 25;
						break;
					}
					goto IL_0278;
				case 0:
					if (((GameObject)(((VGameMonoUIBase)(u_UIChatOptionGroup)).OwnerGameObject)).activeSelf)
					{
						num = 13;
						break;
					}
					goto IL_0284;
				case 20:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0306;
				case 9:
					flag = (byte)(1) != 0;
					goto IL_0150;
				case 3:
					if (num2 < 0 && list != null)
					{
						num = 6;
						break;
					}
					goto IL_0090;
				case 2:
					num = ((num2 >= 0) ? 11 : 0);
					break;
				case 14:
					if (num5 < 0)
					{
						num5 = num4;
					}
					goto IL_0150;
				case 4:
					num = ((list[num4].ReviewBlockReason != 0) ? 9 : 14);
					break;
				case 1:
					if (num4 < list.Count)
					{
						num = 4;
						break;
					}
					if (flag)
					{
						num = 24;
						break;
					}
					goto IL_0399;
				case 16:
					num2 = 0;
					goto IL_0090;
				case 11:
					{
						ChatItemData chatItemData = list[num2].chatItemData;
						int num3 = ((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).GetCurDirectoryId())).Value;
						TraceRt.ViewEnter((105108063));
						DirectoryFriend directory = (DirectoryFriend)(num3);
						TraceRt.ViewExit();
						chatItemData.directory = directory;
						chatItemData.directory.FriendId = PhoneCommon.SelfId;
						chatItemData.isSendOver = (byte)(1) != 0;
						_isSending = (byte)(1) != 0;
						((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).RemoveChatOptionItemDatas();
						((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_OnChoiceSelected
						{
							SelectIdx = num2,
							chatItemData = chatItemData
						}));
						((ETTask)(((ChatView_Mono)(this)).HideOptionGroupAndFinish((num2)))).Coroutine();
						return;
					}
					IL_0399:
					num = 2;
					break;
					IL_0306:
					num = 1;
					break;
					IL_0381:
					num = 17;
					break;
					IL_0090:
					if (list != null)
					{
						num = 12;
						break;
					}
					goto IL_0399;
					IL_0150:
					num = 20;
					break;
					IL_0278:
					num = 5;
					break;
					IL_0284:
					num = 8;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<HideOptionGroupAndFinish>d__82))]
		private unsafe ETTask HideOptionGroupAndFinish(int idx)
		{
			<HideOptionGroupAndFinish>d__82 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.idx = idx;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnEventBackAction()
		{
			((ChatView_Mono)(this)).SetInputText((string)(string.Empty));
			((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).OptionSelectIdx)).Value = (-1);
			((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).GetCurDirectoryId())).Value = (-1);
			Log.LogInfo((string)("OnEventBackAction  directoryID={0}"), (((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).GetCurDirectoryId())).Value));
			((YIUI_PhoneComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>())).ChangePhoneView((EPhonePanelViewEnum)(1));
		}

		private void PopUpSkipPhoneDialog()
		{
			int num = 1;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 3:
					text = Lang.GetText((900008), (((byte)(0))) != 0);
					goto IL_0082;
				case 2:
					text = Lang.GetText((900002), (((byte)(0))) != 0);
					goto IL_0082;
				default:
					num = ((!PhoneSkipHelper.CheckHasImportant()) ? 2 : 3);
					break;
				case 0:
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
						TraceRt.ViewEnter((362084378));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
						TraceRt.ViewExit();
						return;
					}
					IL_0082:
					obj = text;
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<ClickSkipPhoneMsgCallback>d__85))]
		private unsafe ETTask ClickSkipPhoneMsgCallback(MessageBoxStyle style, Func<ETTask> closeAction)
		{
			<ClickSkipPhoneMsgCallback>d__85 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.style = style;
			obj.closeAction = closeAction;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SaveHistory()
		{
			int num = 3;
			EPhoneStoryStatus status = default;
			StoryComponent storyComponent = default;
			YIUI_PhoneComponent yIUI_PhoneComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					status = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo().Status;
					if (status != EPhoneStoryStatus.None)
					{
						num = 6;
						break;
					}
					goto IL_00ae;
				case 0:
				{
					((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).RemoveChatOptionItemDatas();
					((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).ClearChatInfo();
					((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).ClearRedPoint();
					YIUI_PhoneComponent yIUI_PhoneComponent2 = ((ChatView_Mono)(this)).phoneComponent;
					if (yIUI_PhoneComponent2 == null)
					{
						yIUI_PhoneComponent = yIUI_PhoneComponent2;
						num = 5;
					}
					else
					{
						yIUI_PhoneComponent = yIUI_PhoneComponent2;
						num = 2;
					}
					break;
				}
				case 6:
					if (status != (EPhoneStoryStatus)ExprUtility.Add((2018297415), (-2018297411)))
					{
						return;
					}
					goto IL_00ae;
				case 5:
					num = 1;
					break;
				default:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent != null)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					((YIUI_PhoneComponent)(yIUI_PhoneComponent)).SaveAllHistory();
					goto case 5;
				case 1:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						Evt_SaveDirectoryChat evt_SaveDirectoryChat = new Evt_SaveDirectoryChat
						{
							directoryId = ((BindableProperty<int>)(((YIUI_PhoneComponent)(((ChatView_Mono)(this)).phoneComponent)).GetCurDirectoryId())).Value
						};
						TraceRt.ViewEnter((155299651));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_SaveDirectoryChat));
						TraceRt.ViewExit();
						return;
					}
					IL_00ae:
					num = 0;
					break;
				}
			}
		}
	}
}
