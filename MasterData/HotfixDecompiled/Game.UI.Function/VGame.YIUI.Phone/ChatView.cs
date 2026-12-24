namespace VGame.YIUI.Phone
{
	public sealed class ChatView : ChatViewBase, UnityEngine.UI.YIUILoopScrollRect.LoopScrollPrefabSource, UnityEngine.UI.YIUILoopScrollRect.LoopScrollMultiDataSource, UnityEngine.UI.YIUILoopScrollRect.LoopScrollSizeHelper
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			public ChatView <>4__this;

			public int key;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass26_0
		{
			public ChatView <>4__this;

			public WaitForMsgData data;

			internal void <OnWaitMsgTimePropertyChange>b__0(double _, double _, double _)
			{
				<>4__this.timerId = ExprUtility.Multiply((-1691519837), (0));
				((ChatView)(<>4__this)).StartWaitMsgTime((data));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass31_0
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
		private struct <ClickSkipPhoneMsgCallback>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<ETTask> closeAction;

			public MessageBoxStyle style;

			public ChatView <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				ChatView chatView = <>4__this;
				try
				{
					int num = 1;
					Func<ETTask> func2 = default;
					PhoneStoryInfo phoneStoryInfo = default;
					StoryComponent storyComponent = default;
					while (true)
					{
						switch (num)
						{
						case 2:
							num = 3;
							continue;
						case 6:
							func2();
							goto case 2;
						default:
						{
							Func<ETTask> func = closeAction;
							if (func == null)
							{
								func2 = func;
								num = 2;
							}
							else
							{
								func2 = func;
								num = 6;
							}
							continue;
						}
						case 3:
							if (style != (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								break;
							}
							num = 0;
							continue;
						case 5:
							phoneStoryInfo = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo();
							if (phoneStoryInfo.StoryID == 0)
							{
								break;
							}
							num = 4;
							continue;
						case 0:
							((ChatView)(chatView)).CancelWaitMsgTimer();
							((ChatView)(chatView)).OnWaitMsgTimeOver();
							PhoneSkipHelper.HandleSkipCurrentPhoneMsg();
							storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
							if (storyComponent == null)
							{
								break;
							}
							num = 5;
							continue;
						case 4:
							((StoryComponent)(storyComponent)).SetPhoneStoryStatus((phoneStoryInfo.StoryID), (EPhoneStoryStatus)(ExprUtility.Add((2018297415), (-2018297411))));
							((ChatView)(chatView)).SaveHistory();
							((TMP_InputField)(((ChatViewBase)(chatView)).u_ComInputGroupTextTMP_InputField)).text = (string)(string.Empty);
							Log.LogInfo((string)("OnEventBackAction  directoryID={0}"), (((BindableProperty<int>)(((YIUI_PhoneComponent)(chatView.phoneComponent)).GetCurDirectoryId())).Value));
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
		private struct <HideOptionGroupAndFinish>d__47 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChatView <>4__this;

			public int idx;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatView chatView = <>4__this;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num == 0) ? 1 : 3);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								default:
									eTTask = ((ETTask)(((ChatOptionGroup)(((ChatViewBase)(chatView)).u_UIChatOptionGroup)).HideOptionsAsync())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_0113;
								case 0:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 1:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0113;
								case 2:
									{
										((ETTask)(eTTask)).GetResult();
										((GameObject)(((ChatViewBase)(chatView)).u_UIChatOptionGroup.OwnerGameObject)).SetActive((((byte)(0))) != 0);
										Rect rect = ((RectTransform)(((ChatViewBase)(chatView)).u_ComChatMsgGroupRectTransform)).rect;
										float num3 = ExprUtility.Subtract((((Rect*)((nint)(&rect)))->size.y), (((RectTransform)(((ChatViewBase)(chatView)).u_ComInputGroupOptionsRectTransform)).sizeDelta.y));
										((LayoutElement)(((ChatViewBase)(chatView)).u_ComContentLayoutElement)).minHeight = (num3);
										((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_SendChatInfoToFriend
										{
											SelectIdx = idx
										}));
										((BindableProperty<int>)(((YIUI_PhoneComponent)(chatView.phoneComponent)).OptionSelectIdx)).Value = (-1);
										break;
									}
									IL_0113:
									num2 = 2;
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
										goto IL_0242;
									}
									break;
								case 0:
									chatView._isSending = (byte)(0) != 0;
									break;
								}
								break;
								IL_0242:
								num2 = 0;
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
		private struct <OnOpen>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ChatView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatView chatView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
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
							goto IL_009f;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009f;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((BindableProperty<int>)(((YIUI_PhoneComponent)(chatView.phoneComponent)).OptionSelectIdx)).Value = (-1);
								((ChatViewBase)(chatView)).u_ComScrollRectLoopVerticalScrollRectMulti.totalCount = chatView.phoneComponent.currnetChatItemDataList.Count;
								((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ChatViewBase)(chatView)).u_ComScrollRectLoopVerticalScrollRectMulti)).RefillCells((ExprUtility.Multiply((-1691519837), (0))), (1913848805));
								flag = (byte)(1) != 0;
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
		private struct <SetOpstionState>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChatView <>4__this;

			public long optionsDelayMS;

			public int directoryId;

			public int curDirectoryId;

			private List<ChatOptionItemData> <chatOptionItemDatas>5__2;

			private bool <hasOptions>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatView chatView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 23 : 18);
					ETTask eTTask = default;
					float num5 = default;
					ref <SetOpstionState>d__37 reference2 = default;
					object obj2 = default;
					ChatOptionGroup chatOptionGroup = default;
					ref <SetOpstionState>d__37 reference4 = default;
					int num4 = default;
					while (true)
					{
						ref <SetOpstionState>d__37 reference;
						int num3;
						ref <SetOpstionState>d__37 reference3;
						object obj;
						switch (num2)
						{
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03c4;
						case 15:
							if (!((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ChatViewBase)(chatView)).u_ComScrollRectLoopVerticalScrollRectMulti)).IsDragging())
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0037;
						case 23:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_045c;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto IL_01f6;
						case 4:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((optionsDelayMS), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 21;
								continue;
							}
							goto IL_045c;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 16 : 11);
							continue;
						case 22:
						{
							Rect rect = ((RectTransform)(((ChatViewBase)(chatView)).u_ComChatMsgGroupRectTransform)).rect;
							num5 = ExprUtility.Subtract((((Rect*)((nint)(&rect)))->size.y), (((RectTransform)(((ChatViewBase)(chatView)).u_ComInputGroupOptionsRectTransform)).sizeDelta.y));
							num2 = ((!<hasOptions>5__3) ? 12 : 9);
							continue;
						}
						case 14:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = ((ETTask)(((ChatOptionGroup)(((ChatViewBase)(chatView)).u_UIChatOptionGroup)).ShowOptionsAsync((List<ChatOptionItemData>)(<chatOptionItemDatas>5__2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_03c4;
						case 1:
							reference = ref reference2;
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_05be;
						case 8:
						{
							LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((UnityEngine.Component)(((ChatViewBase)(chatView)).u_ComContentLayoutElement)).GetComponent<RectTransform>()));
							bool flag = ((<hasOptions>5__3 == ((GameObject)(((ChatViewBase)(chatView)).u_UIChatOptionGroup.OwnerGameObject)).activeSelf) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
							((GameObject)(((ChatViewBase)(chatView)).u_UIChatOptionGroup.OwnerGameObject)).SetActive(((<hasOptions>5__3 ? ((byte)1) : ((byte)0))) != 0);
							chatView.phoneComponent.HasShowOption = (byte)(1) != 0;
							if (flag)
							{
								num2 = 15;
								continue;
							}
							goto end_IL_0037;
						}
						case 9:
						{
							float num6 = (float)<chatOptionItemDatas>5__2.Count * -943444452;
							float num7 = ExprUtility.Subtract((num5), (num6));
							((LayoutElement)(((ChatViewBase)(chatView)).u_ComContentLayoutElement)).minHeight = (num7);
							goto IL_0250;
						}
						case 19:
							<chatOptionItemDatas>5__2 = ((YIUI_PhoneComponent)(chatView.phoneComponent)).GetChatOptionItemDatas();
							reference3 = ref this;
							if (<chatOptionItemDatas>5__2 != null)
							{
								reference2 = ref reference3;
								num2 = 20;
								continue;
							}
							goto IL_05b0;
						case 10:
							obj = null;
							break;
						case 12:
							((LayoutElement)(((ChatViewBase)(chatView)).u_ComContentLayoutElement)).minHeight = (num5);
							goto IL_0250;
						case 17:
							if ((UnityEngine.Object)(obj2) == (UnityEngine.Object)(null))
							{
								goto end_IL_0037;
							}
							goto IL_016e;
						case 3:
						{
							((ETTask)(eTTask)).GetResult();
							ChatOptionGroup chatOptionGroup2 = ((ChatViewBase)(chatView)).u_UIChatOptionGroup;
							if (chatOptionGroup2 == null)
							{
								chatOptionGroup = chatOptionGroup2;
								num2 = 10;
							}
							else
							{
								chatOptionGroup = chatOptionGroup2;
								num2 = 6;
							}
							continue;
						}
						case 6:
							obj = chatOptionGroup.OwnerGameObject;
							break;
						case 16:
							chatView.phoneComponent.HasShowOption = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							if (optionsDelayMS > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 4;
								continue;
							}
							goto IL_01f6;
						case 21:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							reference4.<hasOptions>5__3 = (byte)num4 != 0;
							if (<hasOptions>5__3)
							{
								num2 = 0;
								continue;
							}
							goto IL_016e;
						case 20:
							reference3 = ref reference2;
							if (<chatOptionItemDatas>5__2.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								reference2 = ref reference3;
								num2 = 5;
								continue;
							}
							goto IL_05b0;
						case 2:
							((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ChatViewBase)(chatView)).u_ComScrollRectLoopVerticalScrollRectMulti)).RefillCells((0), (1913848805));
							goto end_IL_0037;
						case 5:
							{
								reference = ref reference2;
								num3 = ((directoryId == curDirectoryId) ? 1 : 0);
								goto IL_05be;
							}
							IL_045c:
							num2 = 7;
							continue;
							IL_03c4:
							num2 = 3;
							continue;
							IL_016e:
							num2 = 22;
							continue;
							IL_05b0:
							reference2 = ref reference3;
							num2 = 1;
							continue;
							IL_0250:
							num2 = 8;
							continue;
							IL_05be:
							num4 = num3;
							reference4 = ref reference;
							num2 = 13;
							continue;
							IL_01f6:
							num2 = 19;
							continue;
						}
						obj2 = obj;
						num2 = 17;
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
					<chatOptionItemDatas>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<chatOptionItemDatas>5__2 = null;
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
		private struct <TimerAsync>d__15 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 3 : 0);
					TaskAwaiter awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (action != null)
							{
								num2 = 1;
								break;
							}
							goto end_IL_002c;
						default:
							delay = Math.Max(0, delay);
							if (delay > 0)
							{
								num2 = 4;
								break;
							}
							goto IL_00d7;
						case 0:
							awaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_0149;
						case 1:
							action();
							goto end_IL_002c;
						case 4:
							awaiter = System.Threading.Tasks.Task.Delay(delay).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num2 = 5;
								break;
							}
							goto IL_0149;
						case 5:
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							IL_00d7:
							num2 = 2;
							break;
							IL_0149:
							awaiter.GetResult();
							goto IL_00d7;
						}
						continue;
						end_IL_002c:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <TryConfirmSeen>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChatItemData data;

			public ChatView <>4__this;

			public bool delay;

			private <>c__DisplayClass31_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatView chatView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 8);
					ETTask eTTask = default;
					RectTransform rectTransform = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01f6;
						default:
							<>8__1 = new <>c__DisplayClass31_0();
							if (data != null)
							{
								num2 = 7;
								continue;
							}
							break;
						case 3:
							if (!((HashSet<ulong>)(chatView.phoneComponent.PendingSeenChangeMsgIds)).Contains((data.ID)))
							{
								break;
							}
							num2 = 1;
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto IL_012f;
						case 9:
							rectTransform = ((ChatView)(chatView)).GetChatItemAtContent((ChatItemData)(data));
							if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 4;
							continue;
						case 7:
							if (chatView.phoneComponent != null)
							{
								num2 = 3;
								continue;
							}
							break;
						case 4:
							if (!((ChatView)(chatView)).IsOnScreen((RectTransform)(rectTransform)))
							{
								break;
							}
							num2 = 10;
							continue;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f6;
						case 1:
							if (delay)
							{
								num2 = 2;
								continue;
							}
							goto IL_012f;
						case 10:
							{
								((HashSet<ulong>)(chatView.phoneComponent.PendingSeenChangeMsgIds)).Remove((data.ID));
								<>8__1.id = data.ID;
								((ChatView)(chatView)).TimerAsync((System.Action)((System.Action)(() =>
								{
									((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_MsgChangeSeen
									{
										MsgId = <>8__1.id
									}));
								})), (1));
								break;
							}
							IL_01f6:
							num2 = 0;
							continue;
							IL_012f:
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
					<>1__state = -2;
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private Dictionary<ChatItemData, float> ChatItemHeigtDic = new Dictionary<ChatItemData, float>();

		private Dictionary<int, Queue<IChatItem>> poolDic = new Dictionary<int, Queue<IChatItem>>();

		private Dictionary<int, bool> ChatItemRejectedDic = new Dictionary<int, bool>();

		private Dictionary<int, ChatItemData> ChatItemRejectedObjDic = new Dictionary<int, ChatItemData>();

		private YIUI_PhoneComponent phoneComponent;

		private bool _isSending;

		private int timerId;

		private const float SeenCoverageThreshold = 0.8f;

		public GameObject GetObject(int index)
		{
			int num = 0;
			IChatItem chatItem = default;
			ChatItemData chatItemData = default;
			UIBase uIBase = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((IChatItem)(chatItem)).UpdateSize((ChatItemHeigtDic[chatItemData]));
					goto IL_005f;
				case 2:
					return null;
				case 1:
				{
					UIBase obj = chatItem as UIBase;
					if (obj == null)
					{
						uIBase = obj;
						num = 2;
					}
					else
					{
						uIBase = obj;
						num = 3;
					}
					break;
				}
				default:
				{
					chatItemData = phoneComponent.currnetChatItemDataList[index];
					ChatItemType itemType = chatItemData.ItemType;
					ChatParty chatParty = ChatView.GetChatPart((chatItemData.directory.FriendId));
					chatItem = ((ChatView)(this)).GetChatItem((ChatItemType)((int)itemType), (ChatParty)((int)chatParty));
					if (ChatItemHeigtDic.ContainsKey(chatItemData))
					{
						num = 4;
						break;
					}
					goto IL_005f;
				}
				case 3:
					{
						return uIBase.OwnerGameObject;
					}
					IL_005f:
					num = 1;
					break;
				}
			}
		}

		private static ChatParty GetChatPart(int friendId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (ChatParty)ExprUtility.Xor((-2097817526), (-2097817525));
				case 0:
					return (ChatParty)(0);
				}
				num = ((friendId == PhoneCommon.SelfId) ? 0 : 2);
			}
		}

		public int GetPoolKey(ChatParty chatParty, ChatItemType chatItemType)
		{
			return ((int)chatItemType << 2) | (int)chatParty;
		}

		public IChatItem GetChatItem(ChatItemType chatItemType, ChatParty chatParty)
		{
			int num = 0;
			Queue<IChatItem> queue = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((ChatView)(this)).CreateChatItemByType((ChatItemType)((int)chatItemType), (ChatParty)((int)chatParty));
				case 1:
					return queue.Dequeue();
				}
				IChatItem chatItem = null;
				queue = ((ChatView)(this)).GetPool((ChatItemType)((int)chatItemType), (ChatParty)((int)chatParty));
				num = ((queue.Count > 0) ? 1 : 2);
			}
		}

		public IChatItem CreateChatItemByType(ChatItemType chatItemType, ChatParty chatParty)
		{
			int num = 9;
			IChatItem result;
			while (true)
			{
				switch (num)
				{
				case 0:
					result = ((ChatView)(this)).CreateItemByParty<ChatEmojiItem>((Transform)(OwnerRectTransform), (ChatParty)((int)chatParty), (string)(PhonePanelBase.ChatEmojiItemSelf), (string)(PhonePanelBase.ChatEmojiItem));
					break;
				case 4:
					result = ((ChatView)(this)).CreateItem<ChatWithdrawItem>((Transform)(OwnerRectTransform), (string)("VGameUI/Phone/Prefabs/DependentRes/Item/ChatWithdrawItem.prefab"));
					break;
				case 8:
					result = ((ChatView)(this)).CreateItem<ChatEndItem>((Transform)(OwnerRectTransform), (string)(PhonePanelBase.ChatEndItem));
					break;
				case 6:
					result = ((ChatView)(this)).CreateItem<ChatSystemItem>((Transform)(OwnerRectTransform), (string)("VGameUI/Phone/Prefabs/DependentRes/Item/ChatSystemItem.prefab"));
					break;
				case 3:
					result = ((ChatView)(this)).CreateItem<ChatLineItem>((Transform)(OwnerRectTransform), (string)("VGameUI/Phone/Prefabs/DependentRes/Item/ChatLineItem.prefab"));
					break;
				case 2:
					result = ((ChatView)(this)).CreateItem<ChatItemOtherSide>((Transform)(OwnerRectTransform), (string)(PhonePanelBase.ChatItemOtherSide));
					break;
				default:
					result = null;
					switch (chatItemType)
					{
					case ChatItemType.System:
						num = 6;
						continue;
					case ChatItemType.Image:
						num = 1;
						continue;
					case ChatItemType.Link:
						num = 7;
						continue;
					case ChatItemType.End:
						num = 8;
						continue;
					case ChatItemType.Characters:
						num = ((chatParty == ChatParty.Self) ? 5 : 2);
						continue;
					case ChatItemType.Withdraw:
						num = 4;
						continue;
					case ChatItemType.Line:
						num = 3;
						continue;
					case ChatItemType.Emoji:
						num = 0;
						continue;
					}
					break;
				case 7:
					result = ((ChatView)(this)).CreateItemByParty<ChatLinkItem>((Transform)(OwnerRectTransform), (ChatParty)((int)chatParty), (string)(PhonePanelBase.ChatLinkItemSelf), (string)(PhonePanelBase.ChatLinkItem));
					break;
				case 5:
					result = ((ChatView)(this)).CreateItem<ChatItem>((Transform)(OwnerRectTransform), (string)(PhonePanelBase.ChatItem));
					break;
				case 1:
					result = ((ChatView)(this)).CreateItemByParty<ChatImageItem>((Transform)(OwnerRectTransform), (ChatParty)((int)chatParty), (string)(PhonePanelBase.ChatImageItemSelf), (string)(PhonePanelBase.ChatImageItem));
					break;
				}
				break;
			}
			return result;
		}

		public IChatItem CreateItemByParty<T>(Transform parent, ChatParty chatParty, string selfPath, string otherPath) where T : UIBase, IUIBasePoolable, IChatItem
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
						goto __obf_state_403_default;
			__obf_state_403_1:
				poolDic[key] = new Queue<IChatItem>();
				goto IL_005b;
			__obf_state_403_default:
				key = ((ChatView)(this)).GetPoolKey((ChatParty)((int)chatParty), (ChatItemType)((int)chatItemType));
				if (!poolDic.ContainsKey(key))
				{
					goto __obf_state_403_1;
				}
				goto IL_005b;
			__obf_state_403_2:
				{
					return poolDic[key];
				}
			IL_005b:
				goto __obf_state_403_2;


		}

		private T CreateItem<T>(Transform parent, string assPath) where T : UIBase
		{
			GameObject gameObject = ((YIUILoader)(YIUILoader.Instance)).InstantiateGameObject((string)(assPath));
			((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(parent), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			return YIUIFactory.CreateCommon<T>(gameObject);
		}

		public void ReturnObject(Transform transform)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Transform)(transform)).parent) == (UnityEngine.Object)(((ChatViewBase)(this)).u_ComScrollItemCacheRectTransform))
					{
						return;
					}
					break;
				case 1:
				{
					UIBase uIBase = ((UnityEngine.Component)(transform)).GetComponent<UIBindCDETable>().UIBase;
					((UIBase)(uIBase)).UIResLoadPath;
					((Transform)(transform)).SetParent((Transform)(((ChatViewBase)(this)).u_ComScrollItemCacheRectTransform), (((byte)(0))) != 0);
					IChatItem chatItem = uIBase as IChatItem;
					((ChatView)(this)).GetPool((ChatItemType)((int)((IChatItem)(chatItem)).ChatItemData.ItemType), (ChatParty)((int)ChatView.GetChatPart((((IChatItem)(chatItem)).ChatItemData.directory.FriendId)))).Enqueue(chatItem);
					((IChatItem)(chatItem)).OnRelease();
					return;
				}
				}
				num = 1;
			}
		}

		public void ProvideData(Transform transform, int index)
		{
			int num = 9;
			<>c__DisplayClass13_0 CS$<>8__locals14 = default;
			ChatItemData chatItemData = default;
			IChatItem chatItem = default;
			YIUI_PhoneComponent yIUI_PhoneComponent = default;
			List<ChatItemData> currnetChatItemDataList = default;
			ChatItemData chatItemData3 = default;
			ChatItemData chatItemData4 = default;
			int endItem = default;
			while (true)
			{
				ChatItemData chatItemData2;
				int num2;
				switch (num)
				{
				default:
					CS$<>8__locals14 = new <>c__DisplayClass13_0();
					CS$<>8__locals14.<>4__this = this;
					chatItemData = phoneComponent.currnetChatItemDataList[index];
					chatItem = ((UnityEngine.Component)(transform)).GetComponent<UIBindCDETable>().UIBase as IChatItem;
					((IChatItem)(chatItem)).ChatItemData = (ChatItemData)(chatItemData);
					((IChatItem)(chatItem)).ChatItemData.IsRead = (byte)(1) != 0;
					CS$<>8__locals14.key = chatItemData.GetHashCode();
					ChatItemRejectedObjDic[CS$<>8__locals14.key] = chatItemData;
					yIUI_PhoneComponent = phoneComponent;
					if (yIUI_PhoneComponent != null)
					{
						num = 10;
						break;
					}
					goto IL_02d1;
				case 14:
					if (((IChatItem)(chatItem)).ChatItemData.NoticeRejectDelay != 0)
					{
						num = 2;
						break;
					}
					goto IL_0135;
				case 0:
					if (!ChatItemHeigtDic.ContainsKey(chatItemData))
					{
						num = 13;
						break;
					}
					goto IL_00ee;
				case 13:
					ChatItemHeigtDic[chatItemData] = (int)((IChatItem)(chatItem)).GetSize();
					((IChatItem)(chatItem)).UpdateSize((ChatItemHeigtDic[chatItemData]));
					goto IL_00ee;
				case 10:
					currnetChatItemDataList = yIUI_PhoneComponent.currnetChatItemDataList;
					if (currnetChatItemDataList != null)
					{
						num = 7;
						break;
					}
					goto IL_02d1;
				case 11:
					((IChatItem)(chatItem)).SetIdx((index));
					((IChatItem)(chatItem)).SetData();
					if (((IChatItem)(chatItem)).ChatItemData.Reject)
					{
						num = 15;
						break;
					}
					goto IL_0135;
				case 15:
					if (ChatItemRejectedDic.ContainsKey(CS$<>8__locals14.key))
					{
						num = 1;
						break;
					}
					goto IL_00fa;
				case 2:
					if (!ChatItemRejectedDic.ContainsKey(CS$<>8__locals14.key))
					{
						num = 5;
						break;
					}
					goto IL_0135;
				case 5:
					((ChatView)(this)).AddRejectedItem((CS$<>8__locals14.key), (System.Action)(new System.Action(SetItemReject)), (((IChatItem)(chatItem)).ChatItemData.NoticeRejectDelay));
					goto IL_0135;
				case 4:
					chatItemData2 = chatItemData3;
					num2 = ((((IChatItem)(chatItem)).ChatItemData == ((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(phoneComponent)).NewMsgProperty)).Value) ? 1 : 0);
					goto IL_032c;
				case 3:
				{
					ChatItemData chatItemData5 = ((IChatItem)(chatItem)).ChatItemData;
					if (((YIUI_PhoneComponent)(phoneComponent)).NewMsgProperty != null)
					{
						chatItemData3 = chatItemData5;
						num = 4;
					}
					else
					{
						chatItemData3 = chatItemData5;
						num = 6;
					}
					break;
				}
				case 1:
					if (!ChatItemRejectedDic[CS$<>8__locals14.key])
					{
						goto IL_00fa;
					}
					goto IL_0135;
				case 7:
					if (currnetChatItemDataList.Count > 0)
					{
						num = 3;
						break;
					}
					goto IL_02d1;
				case 8:
					chatItemData4.EndItem = (byte)endItem != 0;
					goto IL_02d1;
				case 6:
					chatItemData2 = chatItemData3;
					num2 = 1;
					goto IL_032c;
				case 12:
					{
						((ETTask)(((ChatView)(this)).TryConfirmSeen((ChatItemData)(chatItemData), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
						return;
					}
					IL_032c:
					endItem = num2;
					chatItemData4 = chatItemData2;
					num = 8;
					break;
					IL_00ee:
					num = 12;
					break;
					IL_00fa:
					num = 14;
					break;
					IL_02d1:
					num = 11;
					break;
					IL_0135:
					num = 0;
					break;
				}
			}
		}

		private void AddRejectedItem(int id, System.Action action, int delay)
		{
			ChatItemRejectedDic.Add(id, (byte)(0) != 0);
			((ChatView)(this)).TimerAsync((System.Action)(action), (delay));
		}

		[AsyncStateMachine(typeof(<TimerAsync>d__15))]
		private void TimerAsync(System.Action action, int delay)
		{
			<TimerAsync>d__15 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.action = action;
			stateMachine.delay = delay;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		public Vector2 GetItemsSize(int itemsCount)
		{
			int num = 0;
			Vector2 vector = default;
			int num3 = default;
			float y = default;
			int num2 = default;
			int count = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					vector = (vector) + ((num3) * (new Vector2(1913848805, y)));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00f9;
				case 4:
					if (num2 >= count)
					{
						break;
					}
					num = 2;
					continue;
				case 1:
					num3 = (itemsCount - (1) - num2) / count + ExprUtility.Xor((-2097817526), (-2097817525));
					y = 1913848805;
					if (ChatItemHeigtDic.ContainsKey(phoneComponent.currnetChatItemDataList[num2]))
					{
						num = 7;
						continue;
					}
					goto IL_0105;
				default:
					num = ((itemsCount > 0) ? 6 : 3);
					continue;
				case 7:
					y = ChatItemHeigtDic[phoneComponent.currnetChatItemDataList[num2]];
					goto IL_0105;
				case 6:
					count = phoneComponent.currnetChatItemDataList.Count;
					vector = new Vector2(733751414, 1913848805);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f9;
				case 3:
					return default;
				case 2:
					{
						if (itemsCount > num2)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0105:
					num = 5;
					continue;
					IL_00f9:
					num = 4;
					continue;
				}
				break;
			}
			return vector;
		}

		protected override void Initialize()
		{
			phoneComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>();
			((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(phoneComponent)).NewMsgProperty)).Register((Action<ChatItemData>)(new Action<ChatItemData>(OnAddNewMsg)));
			((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).OptionSelectIdx)).Register((Action<int>)(new Action<int>(OnSelectIdx)));
			((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).GetCurDirectoryId())).RegisterWithInitValue((Action<int>)(new Action<int>(OnChatDirectoryIdChange)));
			((BindableProperty<ChatInfo>)(((YIUI_PhoneComponent)(phoneComponent)).ChatInfoProperty)).RegisterWithInitValue((Action<ChatInfo>)(new Action<ChatInfo>(OnChatInfoChange)));
			((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(phoneComponent)).LinkPreviewProperty)).Register((Action<ChatItemData>)(new Action<ChatItemData>(OnLinkPreviewChange)));
			((BindableProperty<WaitForMsgData>)(phoneComponent.WaitMsgTimeProperty)).Register((Action<WaitForMsgData>)(new Action<WaitForMsgData>(OnWaitMsgTimePropertyChange)));
			((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(phoneComponent)).MsgChangeProperty)).Register((Action<ChatItemData>)(new Action<ChatItemData>(OnMsgChange)));
			((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti)).SetOnDragCB((Action<PointerEventData>)(new Action<PointerEventData>(OnScrollRectDrag)));
			((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti.prefabSource = this;
			((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti.dataSource = this;
			((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti.sizeHelper = this;
			((GameObject)(((UnityEngine.Component)(((ChatViewBase)(this)).u_ComImageRedPointRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PhoneRename>)(new Action<Evt_PhoneRename>(OnEvt_PhoneRename)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PhoneJoinGroup>)(new Action<Evt_PhoneJoinGroup>(OnEvt_PhoneJoinGroup)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PhoneLeaveGroup>)(new Action<Evt_PhoneLeaveGroup>(OnEvt_PhoneLeaveGroup)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void OnScrollRectDrag(PointerEventData obj)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (phoneComponent == null)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					if (((HashSet<ulong>)(phoneComponent.PendingSeenChangeMsgIds)).Count != 0)
					{
						num = 2;
						break;
					}
					return;
				case 2:
				{
					Dictionary<ChatItemData, float>.KeyCollection.Enumerator enumerator = ChatItemHeigtDic.Keys.GetEnumerator();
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
								}
								break;
							}
							ChatItemData current = enumerator.Current;
							((ETTask)(((ChatView)(this)).TryConfirmSeen((ChatItemData)(current), (((byte)(0))) != 0))).Coroutine();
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
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).GetCurDirectoryId())).Value;
					if (evt.GroupId != num2)
					{
						return;
					}
					break;
				case 0:
					((TMP_Text)(((ChatViewBase)(this)).u_ComText_FriendNameTextMeshProUGUI)).text = (string)(((YIUI_PhoneComponent)(phoneComponent)).GetDirectoryName((num2)));
					return;
				}
				num = 0;
			}
		}

		private void OnEvt_PhoneJoinGroup(Evt_PhoneJoinGroup evt)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).GetCurDirectoryId())).Value;
					if (evt.GroupId != num2)
					{
						return;
					}
					break;
				case 0:
					((TMP_Text)(((ChatViewBase)(this)).u_ComText_FriendNameTextMeshProUGUI)).text = (string)(((YIUI_PhoneComponent)(phoneComponent)).GetDirectoryName((num2)));
					return;
				}
				num = 0;
			}
		}

		private void OnEvt_PhoneLeaveGroup(Evt_PhoneLeaveGroup evt)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).GetCurDirectoryId())).Value;
					if (evt.GroupId != num2)
					{
						return;
					}
					break;
				case 0:
					((TMP_Text)(((ChatViewBase)(this)).u_ComText_FriendNameTextMeshProUGUI)).text = (string)(((YIUI_PhoneComponent)(phoneComponent)).GetDirectoryName((num2)));
					return;
				}
				num = 0;
			}
		}

		private void CancelWaitMsgTimer()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (timerId != 0)
					{
						break;
					}
					return;
				case 0:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((timerId));
					timerId = ExprUtility.Multiply((-1691519837), (0));
					return;
				}
				num = 0;
			}
		}

		private unsafe void OnWaitMsgTimePropertyChange(WaitForMsgData data)
		{
			int num = 2;
			<>c__DisplayClass26_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogInfo((string)("ZY: OnWaitMsgTimePropertyChange"));
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref timerId, (ExprUtility.Divide((obj.data.WaitInputTime), (-1748121018))), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(obj.<OnWaitMsgTimePropertyChange>b__0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 1:
					((ChatView)(this)).StartWaitMsgTime((obj.data));
					return;
				}
				obj = new <>c__DisplayClass26_0();
				obj.<>4__this = this;
				obj.data = data;
				((ChatView)(this)).CancelWaitMsgTimer();
				((ChatView)(this)).OnWaitMsgTimeOver();
				num = ((obj.data.WaitInputTime <= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
			}
		}

		private unsafe void StartWaitMsgTime(WaitForMsgData data)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					((TMP_Text)(((ChatViewBase)(this)).u_ComText_FriendProfileTextMeshProUGUI)).text = (string)("正在输入中……");
					goto IL_006a;
				default:
					Log.LogInfo((string)("ZY: StartWaitMsgTime"));
					num = ((data.WaitTime <= 0) ? 4 : 1);
					break;
				case 1:
					if (data.SenderID != PhoneCommon.SelfId)
					{
						num = 0;
						break;
					}
					goto IL_006a;
				case 4:
					((ChatView)(this)).OnWaitMsgTimeOver();
					return;
				case 2:
					{
						((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref timerId, (ExprUtility.Divide((data.WaitTime), (-1748121018))), (CountDownMgr.TimerCallback)((CountDownMgr.TimerCallback)((double residueTime, double elapseTime, double totalTime) =>
						{
							timerId = 0;
							((ChatView)(this)).OnWaitMsgTimeOver();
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
			int num = 0;
			object obj2 = default;
			PhoneDirectory phoneDirectory2 = default;
			object obj4 = default;
			object obj5 = default;
			PhoneDirectory phoneDirectory = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 5:
					obj = obj2;
					obj3 = phoneDirectory2.ToString();
					goto IL_00ed;
				case 2:
					Log.LogInfo((string)((string)obj4 + (string)obj5));
					num = ((phoneDirectory != null) ? 4 : 3);
					continue;
				case 1:
					obj = obj2;
					obj3 = null;
					goto IL_00ed;
				case 3:
					((TMP_Text)(((ChatViewBase)(this)).u_ComText_FriendProfileTextMeshProUGUI)).text = (string)(string.Empty);
					return;
				case 4:
					{
						Log.LogInfo((string)("ZY: OnWaitMsgTimeOver" + ((PhoneDirectory)(phoneDirectory)).Profile));
						((TMP_Text)(((ChatViewBase)(this)).u_ComText_FriendProfileTextMeshProUGUI)).text = (string)(((PhoneDirectory)(phoneDirectory)).Profile);
						return;
					}
					IL_00ed:
					obj5 = obj3;
					obj4 = obj;
					num = 2;
					continue;
				}
				int num2 = ((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).GetCurDirectoryId())).Value;
				phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((num2));
				PhoneDirectory phoneDirectory3 = phoneDirectory;
				if (phoneDirectory3 == null)
				{
					phoneDirectory2 = phoneDirectory3;
					obj2 = "ZY: OnWaitMsgTimeOver";
					num = 1;
				}
				else
				{
					phoneDirectory2 = phoneDirectory3;
					obj2 = "ZY: OnWaitMsgTimeOver";
					num = 5;
				}
			}
		}

		private void OnLinkPreviewChange(ChatItemData itemData)
		{
			((PhoneLinkPreview)(((ChatViewBase)(this)).u_UIPhoneLinkPreview)).OnOpen((ChatItemData)(itemData));
		}

		private void OnMsgChange(ChatItemData target)
		{
			if (target == null)
			{
				return;
			}
			int num = 7;
			UIBindCDETable uIBindCDETable2 = default;
			RectTransform rectTransform = default;
			YIUI_PhoneComponent yIUI_PhoneComponent = default;
			IChatItem chatItem = default;
			object obj4 = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				object obj;
				switch (num)
				{
				case 5:
					obj3 = null;
					goto IL_015e;
				case 0:
					obj = uIBindCDETable2.UIBase;
					goto IL_0185;
				case 1:
					ChatItemHeigtDic.Remove(target);
					rectTransform = ((ChatView)(this)).GetChatItemAtContent((ChatItemData)(target));
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 9;
					break;
				case 10:
					obj3 = yIUI_PhoneComponent.currnetChatItemDataList;
					goto IL_015e;
				case 2:
					chatItem = obj4 as IChatItem;
					if (chatItem != null)
					{
						num = 4;
						break;
					}
					goto IL_013b;
				case 9:
				{
					UIBindCDETable uIBindCDETable = ((UnityEngine.Component)(rectTransform)).GetComponent<UIBindCDETable>();
					if ((object)uIBindCDETable == null)
					{
						uIBindCDETable2 = uIBindCDETable;
						num = 8;
					}
					else
					{
						uIBindCDETable2 = uIBindCDETable;
						num = 0;
					}
					break;
				}
				default:
				{
					YIUI_PhoneComponent yIUI_PhoneComponent2 = phoneComponent;
					if (yIUI_PhoneComponent2 == null)
					{
						yIUI_PhoneComponent = yIUI_PhoneComponent2;
						num = 5;
					}
					else
					{
						yIUI_PhoneComponent = yIUI_PhoneComponent2;
						num = 10;
					}
					break;
				}
				case 4:
					((IChatItem)(chatItem)).SetData();
					ChatItemHeigtDic[target] = (int)((IChatItem)(chatItem)).GetSize();
					((IChatItem)(chatItem)).UpdateSize((ChatItemHeigtDic[target]));
					goto IL_013b;
				case 3:
					if (obj2 != null)
					{
						num = 1;
						break;
					}
					return;
				case 8:
					obj = null;
					goto IL_0185;
				case 6:
					{
						((ETTask)(((ChatView)(this)).TryConfirmSeen((ChatItemData)(target), (((byte)(1))) != 0))).Coroutine();
						return;
					}
					IL_015e:
					obj2 = obj3;
					num = 3;
					break;
					IL_0185:
					obj4 = obj;
					num = 2;
					break;
					IL_013b:
					num = 6;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<TryConfirmSeen>d__31))]
		private unsafe ETTask TryConfirmSeen(ChatItemData data, bool delay = true)
		{
			<TryConfirmSeen>d__31 obj = default;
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
			int num = 1;
			UIBindCDETable uIBindCDETable = default;
			RectTransform rectTransform = default;
			IChatItem chatItem = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti)).content) == (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 0:
				{
					IEnumerator enumerator = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti)).content.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0108:
							num = 3;
							while (true)
							{
								object obj;
								switch (num)
								{
								case 0:
									obj = uIBindCDETable.UIBase;
									goto IL_0143;
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0077;
									}
									num = 4;
									continue;
								default:
								{
									rectTransform = (RectTransform)enumerator.Current;
									UIBindCDETable uIBindCDETable2 = ((UnityEngine.Component)(rectTransform)).GetComponent<UIBindCDETable>();
									if ((object)uIBindCDETable2 == null)
									{
										uIBindCDETable = uIBindCDETable2;
										num = 1;
									}
									else
									{
										uIBindCDETable = uIBindCDETable2;
										num = 0;
									}
									continue;
								}
								case 2:
									return rectTransform;
								case 6:
									if (((IChatItem)(chatItem)).ChatItemData == target)
									{
										num = 2;
										continue;
									}
									break;
								case 5:
									chatItem = obj2 as IChatItem;
									if (chatItem != null)
									{
										num = 6;
										continue;
									}
									break;
								case 1:
									{
										obj = null;
										goto IL_0143;
									}
									IL_0143:
									obj2 = obj;
									num = 5;
									continue;
								}
								goto IL_0108;
								continue;
								end_IL_0077:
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
				num = 0;
			}
		}

		private unsafe bool IsOnScreen(RectTransform target)
		{
			int num = 0;
			Rect rect2 = default;
			Rect rect = default;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					float num5 = Mathf.Max((((Rect*)((nint)(&rect2)))->xMin), (((Rect*)((nint)(&rect)))->xMin));
					float num6 = Mathf.Max((((Rect*)((nint)(&rect2)))->yMin), (((Rect*)((nint)(&rect)))->yMin));
					float num7 = Mathf.Min((((Rect*)((nint)(&rect2)))->xMax), (((Rect*)((nint)(&rect)))->xMax));
					float num8 = Mathf.Min((((Rect*)((nint)(&rect2)))->yMax), (((Rect*)((nint)(&rect)))->yMax));
					num2 = num7 - num5;
					num3 = num8 - num6;
					if (!(num2 <= 1913848805))
					{
						num = 3;
						break;
					}
					goto IL_00da;
				}
				default:
					rect = ChatView.GetWorldRect((RectTransform)(((UnityEngine.Component)(((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti)).GetComponent<RectTransform>()));
					rect2 = ChatView.GetWorldRect((RectTransform)(target));
					num4 = ExprUtility.Multiply((((Rect*)((nint)(&rect2)))->width), (((Rect*)((nint)(&rect2)))->height));
					num = ((num4 <= 1913848805) ? 5 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 3:
					if (num3 <= 1913848805)
					{
						goto IL_00da;
					}
					num = 1;
					break;
				case 1:
					{
						return ((!(ExprUtility.Divide((ExprUtility.Multiply((num2), (num3))), (num4)) >= 1852678144)) ? 1 : 0) == 0;
					}
					IL_00da:
					num = 4;
					break;
				}
			}
		}

		private static Rect GetWorldRect(RectTransform rt)
		{
			Vector3[] array = new Vector3[4];
			((RectTransform)(rt)).GetWorldCorners((array));
			return new Rect(array[ExprUtility.Multiply((-1691519837), (0))].x, array[0].y, ExprUtility.Subtract((array[2].x), (array[0].x)), array[2].y - array[0].y);
		}

		private void OnChatInfoChange(ChatInfo chatInfo)
		{
			if (chatInfo != null)
			{
				switch (0)
				{
				}
				ChatItemData chatItemData = chatInfo.chatItemData;
				_ = chatInfo.chatOptionItemDatas;
				((ETTask)(((ChatView)(this)).SetOpstionState((chatItemData.directory.DirectoryId), (((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).GetCurDirectoryId())).Value), (chatInfo.OptionsDelayMS)))).Coroutine();
			}
		}

		[AsyncStateMachine(typeof(<SetOpstionState>d__37))]
		private unsafe ETTask SetOpstionState(int directoryId, int curDirectoryId, long optionsDelayMS = 0L)
		{
			<SetOpstionState>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.directoryId = directoryId;
			obj.curDirectoryId = curDirectoryId;
			obj.optionsDelayMS = optionsDelayMS;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnAddNewMsg(ChatItemData chatItemData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 5:
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti)).NewItemAtEnd((((((phoneComponent.currnetChatItemDataList.Count == (1)) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti)).ScrollToCell((-1), (((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti)).content)).sizeDelta.y * 479382049), (1913848805), (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase.ScrollMode)(0), (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase.ScrollCurve)(0));
					goto IL_016b;
				case 4:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((PhoneConst.Play_ui_system_phone_message_receive_inside), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				default:
					((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti.totalCount += 1;
					num = ((((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti.totalCount > phoneComponent.currnetChatItemDataList.Count) ? 3 : 5);
					break;
				case 3:
					((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti.totalCount = phoneComponent.currnetChatItemDataList.Count;
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti)).RefillCells((0), (1913848805));
					goto IL_016b;
				case 2:
					if (phoneComponent.IsOpen)
					{
						num = 4;
						break;
					}
					return;
				case 1:
					{
						if (phoneComponent != null)
						{
							num = 2;
							break;
						}
						return;
					}
					IL_016b:
					num = 1;
					break;
				}
			}
		}

		private void OnSelectIdx(int idx)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((TMP_InputField)(((ChatViewBase)(this)).u_ComInputGroupTextTMP_InputField)).text = (string)(string.Empty);
					((ChatOptionGroup)(((ChatViewBase)(this)).u_UIChatOptionGroup)).ClearSelect();
					return;
				default:
					num = ((idx < 0) ? 2 : 1);
					break;
				case 1:
				{
					ChatOptionItemData chatOptionItemData = ((YIUI_PhoneComponent)(phoneComponent)).GetChatOptionItemDatas()[idx];
					((TMP_InputField)(((ChatViewBase)(this)).u_ComInputGroupTextTMP_InputField)).text = (string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(chatOptionItemData.chatItemData.PhoneMsg))));
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((PhoneConst.Play_ui_system_phone_message_select_inside), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				}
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
			((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(phoneComponent)).NewMsgProperty)).UnRegister((Action<ChatItemData>)(new Action<ChatItemData>(OnAddNewMsg)));
			((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).OptionSelectIdx)).UnRegister((Action<int>)(new Action<int>(OnSelectIdx)));
			((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).GetCurDirectoryId())).UnRegister((Action<int>)(new Action<int>(OnChatDirectoryIdChange)));
			((BindableProperty<ChatInfo>)(((YIUI_PhoneComponent)(phoneComponent)).ChatInfoProperty)).UnRegister((Action<ChatInfo>)(new Action<ChatInfo>(OnChatInfoChange)));
			((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(phoneComponent)).LinkPreviewProperty)).UnRegister((Action<ChatItemData>)(new Action<ChatItemData>(OnLinkPreviewChange)));
			((BindableProperty<WaitForMsgData>)(phoneComponent.WaitMsgTimeProperty)).UnRegister((Action<WaitForMsgData>)(new Action<WaitForMsgData>(OnWaitMsgTimePropertyChange)));
			((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(phoneComponent)).MsgChangeProperty)).UnRegister((Action<ChatItemData>)(new Action<ChatItemData>(OnMsgChange)));
			EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PhoneRename>)(new Action<Evt_PhoneRename>(OnEvt_PhoneRename)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PhoneJoinGroup>)(new Action<Evt_PhoneJoinGroup>(OnEvt_PhoneJoinGroup)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PhoneLeaveGroup>)(new Action<Evt_PhoneLeaveGroup>(OnEvt_PhoneLeaveGroup)));
			((ChatView)(this)).CancelWaitMsgTimer();
		}

		private void OnChatDirectoryIdChange(int directoryId)
		{
			int num = 0;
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
				case 1:
					Log.LogInfo((string)((string)obj5 + (string)obj4));
					num = ((phoneDirectory == null) ? 5 : 3);
					continue;
				case 5:
					Log.LogInfo((string)("ZY: FriendConfig == null"));
					((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti.totalCount = 0;
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti)).RefillCells((0), (1913848805));
					((TMP_Text)(((ChatViewBase)(this)).u_ComText_FriendNameTextMeshProUGUI)).text = (string)(string.Empty);
					((TMP_Text)(((ChatViewBase)(this)).u_ComText_FriendProfileTextMeshProUGUI)).text = (string)(string.Empty);
					return;
				case 2:
					obj = obj2;
					obj3 = null;
					goto IL_0176;
				case 4:
					obj = obj2;
					obj3 = phoneDirectory2.ToString();
					goto IL_0176;
				case 3:
					{
						phoneComponent.currnetChatItemDataList = ((ChatDatasManager)(ChatDatasManager.Instance)).GetChatDatas((directoryId));
						((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti.totalCount = phoneComponent.currnetChatItemDataList.Count;
						((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti)).RefillCells((0), (1913848805));
						Log.LogInfo((string)("ZY:  FriendConfig == " + directoryId));
						((TMP_Text)(((ChatViewBase)(this)).u_ComText_FriendNameTextMeshProUGUI)).text = (string)(((YIUI_PhoneComponent)(phoneComponent)).GetDirectoryName((directoryId)));
						((GameObject)(((UnityEngine.Component)(((ChatViewBase)(this)).u_ComText_FriendProfileTextMeshProUGUI)).gameObject)).SetActive((((((PhoneDirectory)(phoneDirectory)).Type == (DirectoryType)(0)) ? ((byte)1) : ((byte)0))) != 0);
						((TMP_Text)(((ChatViewBase)(this)).u_ComText_FriendProfileTextMeshProUGUI)).text = (string)(((PhoneDirectory)(phoneDirectory)).Profile);
						return;
					}
					IL_0176:
					obj4 = obj3;
					obj5 = obj;
					num = 1;
					continue;
				}
				((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).OptionSelectIdx)).Value = (-1);
				((ETTask)(((ChatView)(this)).SetOpstionState((directoryId), (directoryId), (0)))).Coroutine();
				phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((directoryId));
				PhoneDirectory phoneDirectory3 = phoneDirectory;
				if (phoneDirectory3 == null)
				{
					phoneDirectory2 = phoneDirectory3;
					obj2 = "ZY: FriendConfig";
					num = 2;
				}
				else
				{
					phoneDirectory2 = phoneDirectory3;
					obj2 = "ZY: FriendConfig";
					num = 4;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__45))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickSendAction()
		{
			int num = 0;
			int num2 = default;
			int num4 = default;
			List<ChatOptionItemData> list = default;
			int num5 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 >= 0)
					{
						num = 19;
						break;
					}
					goto IL_020a;
				case 8:
					if (string.IsNullOrWhiteSpace(((TMP_InputField)(((ChatViewBase)(this)).u_ComInputGroupTextTMP_InputField)).text))
					{
						num = 6;
						break;
					}
					goto IL_0244;
				case 10:
					num = ((num4 < 0) ? 3 : 16);
					break;
				case 12:
					if (list.Count > 0)
					{
						num = 17;
						break;
					}
					goto IL_0084;
				case 5:
					list = ((YIUI_PhoneComponent)(phoneComponent)).GetChatOptionItemDatas();
					num2 = ((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).OptionSelectIdx)).Value;
					if (!phoneComponent.HasShowOption)
					{
						return;
					}
					num = 21;
					break;
				case 6:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<TipsPanel, string, TipsMode>((string)("消息为空"), (TipsMode)(ExprUtility.Xor((-2097817526), (-2097817525))), (EWindowOpenOption)(0)))).Coroutine();
					return;
				case 25:
					if (num5 >= list.Count)
					{
						if (flag)
						{
							num = 10;
							break;
						}
						goto IL_0084;
					}
					num = 4;
					break;
				case 2:
					if (list[num2].ReviewBlockReason == 0)
					{
						goto IL_0084;
					}
					goto IL_01c1;
				case 17:
					num4 = -1;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num5 = 0;
					goto IL_0446;
				case 21:
					if (num2 < ExprUtility.Multiply((-1691519837), (0)) && list != null)
					{
						num = 18;
						break;
					}
					goto IL_0250;
				case 18:
					if (list.Count == (1))
					{
						num = 23;
						break;
					}
					goto IL_0250;
				case 16:
					if (num2 >= 0)
					{
						num = 13;
						break;
					}
					goto IL_01c1;
				case 13:
					if (num2 < list.Count)
					{
						num = 2;
						break;
					}
					goto IL_01c1;
				case 14:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0084;
				case 20:
					num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 24 : 15);
					break;
				case 19:
					if (num2 < list.Count)
					{
						goto IL_0084;
					}
					goto IL_020a;
				case 22:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_03bb;
				case 9:
					num5 += 1;
					goto IL_0446;
				case 24:
					if (((GameObject)(((ChatViewBase)(this)).u_UIChatOptionGroup.OwnerGameObject)).activeSelf)
					{
						num = 8;
						break;
					}
					goto IL_0244;
				case 11:
					((TMP_InputField)(((ChatViewBase)(this)).u_ComInputGroupTextTMP_InputField)).text = (string)(string.Empty);
					return;
				case 23:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0250;
				case 7:
					if (num4 < ExprUtility.Multiply((-1691519837), (0)))
					{
						num4 = num5;
					}
					goto IL_03bb;
				case 4:
					num = ((list[num5].ReviewBlockReason != 0) ? 22 : 7);
					break;
				default:
					if (_isSending)
					{
						return;
					}
					num = 5;
					break;
				case 1:
					num2 = num4;
					goto IL_0084;
				case 15:
					{
						ChatItemData chatItemData = list[num2].chatItemData;
						int num3 = ((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).GetCurDirectoryId())).Value;
						TraceRt.ViewEnter((223297224));
						DirectoryFriend directory = (DirectoryFriend)(num3);
						TraceRt.ViewExit();
						chatItemData.directory = directory;
						chatItemData.directory.FriendId = PhoneCommon.SelfId;
						chatItemData.isSendOver = (byte)(1) != 0;
						_isSending = (byte)(1) != 0;
						((YIUI_PhoneComponent)(phoneComponent)).RemoveChatOptionItemDatas();
						((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_OnChoiceSelected
						{
							SelectIdx = num2,
							chatItemData = chatItemData
						}));
						((ETTask)(((ChatView)(this)).HideOptionGroupAndFinish((num2)))).Coroutine();
						return;
					}
					IL_0446:
					num = 25;
					break;
					IL_01c1:
					num = 1;
					break;
					IL_03bb:
					num = 9;
					break;
					IL_0244:
					num = 11;
					break;
					IL_020a:
					num = 14;
					break;
					IL_0250:
					if (list != null)
					{
						num = 12;
						break;
					}
					goto IL_0084;
					IL_0084:
					num = 20;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<HideOptionGroupAndFinish>d__47))]
		private unsafe ETTask HideOptionGroupAndFinish(int idx)
		{
			<HideOptionGroupAndFinish>d__47 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.idx = idx;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventBackAction()
		{
			((TMP_InputField)(((ChatViewBase)(this)).u_ComInputGroupTextTMP_InputField)).text = (string)(string.Empty);
			((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).OptionSelectIdx)).Value = (-1);
			((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).GetCurDirectoryId())).Value = (-1);
			Log.LogInfo((string)("OnEventBackAction  directoryID={0}"), (((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).GetCurDirectoryId())).Value));
			((YIUI_PhoneComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>())).ChangePhoneView((EPhonePanelViewEnum)(1));
		}

		private void PopUpSkipPhoneDialog()
		{
			int num = 0;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 2:
					text = Lang.GetText((900002), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_008e;
				case 1:
					text = Lang.GetText((900008), (((byte)(0))) != 0);
					goto IL_008e;
				default:
					num = (PhoneSkipHelper.CheckHasImportant() ? 1 : 2);
					break;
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
						TraceRt.ViewEnter((ExprUtility.Multiply((-1663756459), (1118967919))));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
						TraceRt.ViewExit();
						return;
					}
					IL_008e:
					obj = text;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<ClickSkipPhoneMsgCallback>d__50))]
		private unsafe ETTask ClickSkipPhoneMsgCallback(MessageBoxStyle style, Func<ETTask> closeAction)
		{
			<ClickSkipPhoneMsgCallback>d__50 obj = default;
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
			int num = 1;
			YIUI_PhoneComponent yIUI_PhoneComponent = default;
			StoryComponent storyComponent = default;
			EPhoneStoryStatus status = default;
			while (true)
			{
				switch (num)
				{
				case 2:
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
				case 6:
					num = 0;
					break;
				default:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent == null)
					{
						return;
					}
					num = 5;
					break;
				case 3:
					((YIUI_PhoneComponent)(yIUI_PhoneComponent)).SaveAllHistory();
					goto case 6;
				case 5:
					status = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo().Status;
					if (status != EPhoneStoryStatus.None)
					{
						num = 4;
						break;
					}
					goto IL_0096;
				case 4:
					if (status != (EPhoneStoryStatus)ExprUtility.Add((2018297415), (-2018297411)))
					{
						return;
					}
					goto IL_0096;
				case 0:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						Evt_SaveDirectoryChat evt_SaveDirectoryChat = new Evt_SaveDirectoryChat
						{
							directoryId = ((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).GetCurDirectoryId())).Value
						};
						TraceRt.ViewEnter((ExprUtility.Add((1689194680), (-1588842777))));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_SaveDirectoryChat));
						TraceRt.ViewExit();
						return;
					}
					IL_0096:
					num = 2;
					break;
				}
			}
		}
	}
}
