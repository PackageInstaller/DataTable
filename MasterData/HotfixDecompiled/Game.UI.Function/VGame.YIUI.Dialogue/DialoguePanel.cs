namespace VGame.YIUI.Dialogue
{
	[PanelEvent]
	public sealed class DialoguePanel : DialoguePanelBase, IYIUIOpen<DialogueText, int, bool>, IYIUIOpen, IYIUIUpdate, IYIUIOpen<TagTrack.Subtitles>, IYIUIOpen<DialogueText, int, bool, EDialogueSubtitleLayer>, IYIUIOpen<DialogueText, int, bool, DialogueChoiceOpenArgs, bool>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass62_0
		{
			public IntPrefs skipReminderAgain;

			public bool isReminderAgain;

			internal unsafe void <OnAutoSkipAction>b__1(CommonPopupCallbackData data)
			{
								goto __obf_state_985_default;
				__obf_state_985_default:
					if (data.style == (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						goto __obf_state_985_1;
					}
					return;
				__obf_state_985_1:
					if (isReminderAgain)
					{
						goto __obf_state_985_2;
					}
					goto IL_001e;
				__obf_state_985_3:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					return;
				__obf_state_985_2:
					{
						((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref skipReminderAgain)))->Value = (ExprUtility.Xor((-2097817526), (-2097817525)));
						goto IL_001e;
					}
				IL_001e:
					goto __obf_state_985_3;


			}

			internal void <OnAutoSkipAction>b__2(bool toggle)
			{
				isReminderAgain = toggle;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass62_1
		{
			public Node currentNode;

			internal void <OnAutoSkipAction>b__0(CommonPopupCallbackData data)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (data.style == (MessageBoxStyle)(1))
						{
							break;
						}
						return;
					case 0:
						Log.LogInfo((string)("[DialoguePanel-AUTO] 用户确认跳过重要剧情，开始保存手机消息"));
						PhoneSkipHelper.SaveSkipPhoneMessages((Node)(currentNode));
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<PhonePanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
						Log.LogInfo((string)("[DialoguePanel-AUTO] 跳过流程完成"));
						return;
					}
					num = 0;
				}
			}
		}

		[CompilerGenerated]
		private sealed class <DisplayText>d__75 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public DialoguePanel <>4__this;

			public string fullText;

			private int <index>5__2;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <DisplayText>d__75(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 16;
				int num4 = default;
				int num6 = default;
				DialoguePanel dialoguePanel = default;
				UIType uIType = default;
				DialoguePanel dialoguePanel3 = default;
				DialoguePanel dialoguePanel4 = default;
				int num5 = default;
				while (true)
				{
					DialoguePanel dialoguePanel2;
					int num3;
					switch (num)
					{
					case 13:
						num4 = fullText.IndexOf((char)(62), <index>5__2);
						num = ((num4 == -1) ? 12 : 1);
						break;
					case 8:
						<>1__state = -1;
						goto IL_03da;
					case 6:
						num = ((num6 == (1)) ? 8 : 5);
						break;
					case 11:
					{
						<>1__state = -1;
						DialoguePanel dialoguePanel5 = dialoguePanel;
						uIType = ((DialogueText)(dialoguePanel.dialogueTextCfg)).UI;
						if (uIType != (UIType)(1))
						{
							dialoguePanel3 = dialoguePanel5;
							num = 15;
						}
						else
						{
							dialoguePanel3 = dialoguePanel5;
							num = 17;
						}
						break;
					}
					case 17:
						dialoguePanel2 = dialoguePanel3;
						num3 = 0;
						goto IL_044c;
					default:
						num6 = <>1__state;
						dialoguePanel = <>4__this;
						num = ((num6 != 0) ? 6 : 11);
						break;
					case 3:
						((ETTask)(((DialoguePanel)(dialoguePanel4)).SetClickSkipAble((((num5 == 0) ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0, (((byte)(1))) != 0))).Coroutine();
						dialoguePanel.currentText.Clear();
						<index>5__2 = 0;
						dialoguePanel.currentText.Append(dialoguePanel._nameText);
						goto IL_03da;
					case 4:
						((ETTask)(((DialoguePanel)(dialoguePanel)).SetClickSkipAble((((((DialogueText)(dialoguePanel.dialogueTextCfg)).UI == (UIType)(0)) ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0, (((byte)(1))) != 0))).Coroutine();
						((DialoguePanel)(dialoguePanel)).ShowOptions();
						if (dialoguePanel.mDownCountFull > 1913848805)
						{
							num = 7;
							break;
						}
						goto IL_020d;
					case 5:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 14:
						num = ((fullText[<index>5__2] == 60) ? 13 : 0);
						break;
					case 7:
						dialoguePanel.mIsDowncounting = (byte)(1) != 0;
						goto IL_020d;
					case 10:
						num = ((<index>5__2 < fullText.Length) ? 14 : 4);
						break;
					case 9:
						((TMP_Text)(((DialoguePanelBase)(dialoguePanel)).u_ComMessageTextMeshProUGUI)).text = (string)(dialoguePanel.currentText.ToString());
						<>2__current = Timing.WaitForSeconds((dialoguePanel.textSpeed));
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 1:
						dialoguePanel.currentText.Append(fullText.Substring(<index>5__2, num4 - <index>5__2 + ExprUtility.Xor((-2097817526), (-2097817525))));
						<index>5__2 = num4 + ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0260;
					case 15:
						dialoguePanel2 = dialoguePanel3;
						num3 = (((uint)uIType > (uint)ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
						goto IL_044c;
					case 12:
					{
						dialoguePanel.currentText.Append(fullText[<index>5__2]);
						int num2 = <index>5__2;
						<index>5__2 = num2 + (1);
						goto IL_0260;
					}
					case 0:
					{
						dialoguePanel.currentText.Append(fullText[<index>5__2]);
						int num2 = <index>5__2;
						<index>5__2 = num2 + (1);
						goto IL_0260;
					}
					case 2:
						{
							return (byte)(0) != 0;
						}
						IL_0260:
						num = 9;
						break;
						IL_044c:
						num5 = num3;
						dialoguePanel4 = dialoguePanel2;
						num = 3;
						break;
						IL_020d:
						num = 2;
						break;
						IL_03da:
						num = 10;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TagTrack.Subtitles subtitles;

			public DialoguePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialoguePanel dialoguePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 12);
					int num3 = default;
					ETTask eTTask = default;
					while (true)
					{
						int num4;
						switch (num2)
						{
						case 11:
							flag = (byte)num3 != 0;
							break;
						case 4:
							if (dialoguePanel._tagSubtitles == null)
							{
								num2 = 1;
								continue;
							}
							goto IL_00a2;
						case 8:
							num2 = (dialoguePanel._topLayerActive ? 7 : 2);
							continue;
						case 2:
							num4 = (dialoguePanel._bottomLayerActive ? 1 : 0);
							goto IL_0232;
						case 6:
							if (!dialoguePanel._bottomLayerActive)
							{
								goto IL_00a2;
							}
							goto IL_00ab;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (((TagTrack.Subtitles)(subtitles)).Top == null)
							{
								num2 = 9;
								continue;
							}
							goto IL_0156;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_0162;
						case 7:
							num4 = 1;
							goto IL_0232;
						case 9:
							if (((TagTrack.Subtitles)(subtitles)).Bottom == null)
							{
								num2 = 8;
								continue;
							}
							goto IL_0156;
						case 10:
							flag = (byte)(1) != 0;
							break;
						case 1:
							if (!dialoguePanel._topLayerActive)
							{
								num2 = 6;
								continue;
							}
							goto IL_00ab;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0162;
						case 5:
							{
								((DialoguePanel)(dialoguePanel)).ReleaseTagSubtitles();
								dialoguePanel._tagSubtitles = subtitles;
								((TagTrack.Subtitles)(subtitles)).Refresh = (System.Action)(new System.Action(dialoguePanel.RefreshTagSubtitles));
								dialoguePanel._pendingCloseFrames = -1;
								((DialoguePanel)(dialoguePanel)).ResetBottomLayerVisual();
								((GameObject)(((UnityEngine.Component)(((DialoguePanelBase)(dialoguePanel)).u_ComBackgroundRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
								((CanvasGroup)(((DialoguePanelBase)(dialoguePanel)).u_ComDialoguePanelCanvasGroup)).blocksRaycasts = (((byte)(0))) != 0;
								((DialoguePanel)(dialoguePanel)).RefreshTagSubtitles();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00a2:
							num2 = 5;
							continue;
							IL_0162:
							num2 = 3;
							continue;
							IL_0156:
							num2 = 4;
							continue;
							IL_00ab:
							num2 = 10;
							continue;
							IL_0232:
							num3 = num4;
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
		private struct <OnOpen>d__51 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DialoguePanel <>4__this;

			public DialogueText p1;

			public int slotID;

			public bool isPlayOpenAnim;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialoguePanel dialoguePanel = <>4__this;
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
							goto IL_01c0;
						default:
							((DialoguePanel)(dialoguePanel)).RestorePanelRaycast();
							((GameObject)(((UnityEngine.Component)(((DialoguePanelBase)(dialoguePanel)).u_ComTipsTextRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((ETTask)(((DialoguePanel)(dialoguePanel)).SetClickSkipAble((((byte)(0))) != 0, (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
							Log.Info((string)("[Story][DialoguePanel] OnOpen, clear pending close frames"));
							dialoguePanel._pendingCloseFrames = -1;
							dialoguePanel._reviewBlockReasons = null;
							dialoguePanel._reviewTimeoutBlocked = (byte)(0) != 0;
							((DialoguePanel)(dialoguePanel)).InitDialoguePanel((DialogueText)(p1), (slotID), ((isPlayOpenAnim ? ((byte)1) : ((byte)0))) != 0);
							((DialoguePanel)(dialoguePanel)).InitChoiceBtn((List<int>)(null), (((byte)(0))) != 0, (List<DynamicChoiceOptionData>)(null));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01c0;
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
							IL_01c0:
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

			public EDialogueSubtitleLayer layer;

			public DialoguePanel <>4__this;

			public DialogueText p1;

			public int slotID;

			public bool isPlayOpenAnim;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialoguePanel dialoguePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 9 : 11);
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 6:
							((DialoguePanel)(dialoguePanel)).ResetBottomLayerVisual();
							goto IL_00ae;
						case 9:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b7;
						case 8:
							flag = ((ETTask<bool>)(eTTask2)).GetResult();
							break;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0106;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
							continue;
						case 1:
							num2 = ((layer == (EDialogueSubtitleLayer)(1)) ? 10 : 4);
							continue;
						case 10:
							((DialoguePanel)(dialoguePanel)).RestorePanelRaycast();
							dialoguePanel._pendingCloseFrames = -1;
							if (!dialoguePanel._bottomLayerActive)
							{
								num2 = 6;
								continue;
							}
							goto IL_00ae;
						case 4:
							eTTask2 = ((ETTask<bool>)(((DialoguePanel)(dialoguePanel)).OnOpen((DialogueText)(p1), (slotID), ((isPlayOpenAnim ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00b7;
						case 3:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							((DialoguePanel)(dialoguePanel)).ShowTopSubtitle((DialogueText)(p1));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0106;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0106:
							num2 = 2;
							continue;
							IL_00b7:
							num2 = 8;
							continue;
							IL_00ae:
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
		private struct <OnOpen>d__53 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DialoguePanel <>4__this;

			public DialogueChoiceOpenArgs choiceArgs;

			public DialogueText p1;

			public int slotID;

			public bool isPlayOpenAnim;

			public bool hideSelectedBtn;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialoguePanel dialoguePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 6 : 13);
					DialoguePanel dialoguePanel13 = default;
					DialoguePanel dialoguePanel10 = default;
					object obj7 = default;
					DialogueChoiceOpenArgs dialogueChoiceOpenArgs = default;
					int num4 = default;
					object obj3 = default;
					DialoguePanel dialoguePanel7 = default;
					ETTask eTTask = default;
					DialogueChoiceOpenArgs dialogueChoiceOpenArgs4 = default;
					DialoguePanel dialoguePanel5 = default;
					DialoguePanel dialoguePanel8 = default;
					object obj6 = default;
					int num5 = default;
					object obj5 = default;
					DialoguePanel dialoguePanel11 = default;
					int reviewTimeoutBlocked = default;
					DialogueChoiceOpenArgs dialogueChoiceOpenArgs2 = default;
					DialoguePanel dialoguePanel3 = default;
					DialoguePanel dialoguePanel4 = default;
					object reviewBlockReasons = default;
					while (true)
					{
						DialoguePanel dialoguePanel12;
						object obj8;
						DialoguePanel dialoguePanel6;
						object obj2;
						int num3;
						object obj4;
						DialoguePanel dialoguePanel9;
						int num6;
						DialoguePanel dialoguePanel2;
						object obj;
						switch (num2)
						{
						case 3:
							dialoguePanel12 = dialoguePanel13;
							obj8 = null;
							goto IL_02bf;
						case 14:
						{
							DialoguePanel dialoguePanel14 = dialoguePanel10;
							object obj9 = obj7;
							bool flag2 = hideSelectedBtn;
							DialogueChoiceOpenArgs dialogueChoiceOpenArgs5 = choiceArgs;
							if (dialogueChoiceOpenArgs5 == null)
							{
								dialogueChoiceOpenArgs = dialogueChoiceOpenArgs5;
								num4 = (flag2 ? 1 : 0);
								obj3 = obj9;
								dialoguePanel7 = dialoguePanel14;
								num2 = 15;
							}
							else
							{
								dialogueChoiceOpenArgs = dialogueChoiceOpenArgs5;
								num4 = (flag2 ? 1 : 0);
								obj3 = obj9;
								dialoguePanel7 = dialoguePanel14;
								num2 = 11;
							}
							continue;
						}
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a6;
						case 11:
							dialoguePanel6 = dialoguePanel7;
							obj2 = obj3;
							num3 = num4;
							obj4 = dialogueChoiceOpenArgs.DynamicOptions;
							goto IL_0353;
						default:
						{
							((DialoguePanel)(dialoguePanel)).RestorePanelRaycast();
							((ETTask)(((DialoguePanel)(dialoguePanel)).SetClickSkipAble((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
							dialoguePanel._pendingCloseFrames = -1;
							DialogueChoiceOpenArgs dialogueChoiceOpenArgs6 = choiceArgs;
							if (dialogueChoiceOpenArgs6 == null)
							{
								dialogueChoiceOpenArgs4 = dialogueChoiceOpenArgs6;
								dialoguePanel13 = dialoguePanel;
								num2 = 3;
							}
							else
							{
								dialogueChoiceOpenArgs4 = dialogueChoiceOpenArgs6;
								dialoguePanel13 = dialoguePanel;
								num2 = 12;
							}
							continue;
						}
						case 9:
							dialoguePanel9 = dialoguePanel5;
							num6 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_02eb;
						case 2:
							((DialoguePanel)(dialoguePanel8)).InitChoiceBtn((List<int>)(obj6), (((byte)num5)) != 0, (List<DynamicChoiceOptionData>)(obj5));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00a6;
						case 15:
							dialoguePanel6 = dialoguePanel7;
							obj2 = obj3;
							num3 = num4;
							obj4 = null;
							goto IL_0353;
						case 12:
							dialoguePanel12 = dialoguePanel13;
							obj8 = dialogueChoiceOpenArgs4.ReviewBlockReasons;
							goto IL_02bf;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
						{
							dialoguePanel11._reviewTimeoutBlocked = (byte)reviewTimeoutBlocked != 0;
							((DialoguePanel)(dialoguePanel)).InitDialoguePanel((DialogueText)(p1), (slotID), ((isPlayOpenAnim ? ((byte)1) : ((byte)0))) != 0);
							DialogueChoiceOpenArgs dialogueChoiceOpenArgs3 = choiceArgs;
							if (dialogueChoiceOpenArgs3 == null)
							{
								dialogueChoiceOpenArgs2 = dialogueChoiceOpenArgs3;
								dialoguePanel3 = dialoguePanel;
								num2 = 1;
							}
							else
							{
								dialogueChoiceOpenArgs2 = dialogueChoiceOpenArgs3;
								dialoguePanel3 = dialoguePanel;
								num2 = 4;
							}
							continue;
						}
						case 4:
							dialoguePanel2 = dialoguePanel3;
							obj = dialogueChoiceOpenArgs2.SelectIds;
							goto IL_031b;
						case 0:
							dialoguePanel9 = dialoguePanel5;
							num6 = (choiceArgs.ReviewTimeoutBlocked ? 1 : 0);
							goto IL_02eb;
						case 8:
							dialoguePanel4._reviewBlockReasons = (Dictionary<int, EReviewChoiceBlockReason>)reviewBlockReasons;
							if (choiceArgs != null)
							{
								dialoguePanel5 = dialoguePanel;
								num2 = 0;
							}
							else
							{
								dialoguePanel5 = dialoguePanel;
								num2 = 9;
							}
							continue;
						case 1:
							dialoguePanel2 = dialoguePanel3;
							obj = null;
							goto IL_031b;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0353:
							obj5 = obj4;
							num5 = num3;
							obj6 = obj2;
							dialoguePanel8 = dialoguePanel6;
							num2 = 2;
							continue;
							IL_031b:
							obj7 = obj;
							dialoguePanel10 = dialoguePanel2;
							num2 = 14;
							continue;
							IL_00a6:
							num2 = 7;
							continue;
							IL_02eb:
							reviewTimeoutBlocked = num6;
							dialoguePanel11 = dialoguePanel9;
							num2 = 10;
							continue;
							IL_02bf:
							reviewBlockReasons = obj8;
							dialoguePanel4 = dialoguePanel12;
							num2 = 8;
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
		private struct <OnOpenTween>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DialoguePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialoguePanel dialoguePanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0090;
					}
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						default:
							if (!dialoguePanel.alyreadPlayOpenAnim)
							{
								goto IL_0054;
							}
							goto end_IL_0034;
						case 0:
							dialoguePanel.alyreadPlayOpenAnim = (byte)(1) != 0;
							dialoguePanel._isPlayingOpenAnim = (byte)(1) != 0;
							break;
						}
						goto IL_0090;
						IL_0054:
						num2 = 0;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_0090:
					try
					{
						num2 = ((num != 0) ? 3 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask)(((DialoguePanel)(dialoguePanel)).<>n__0())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_010e;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_010e;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_010e:
								num2 = 1;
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
							default:
								if (num < 0)
								{
									goto IL_01c0;
								}
								break;
							case 0:
								dialoguePanel._isPlayingOpenAnim = (byte)(0) != 0;
								((CanvasGroup)(dialoguePanel._optionsCanvasGroup)).alpha = (1908845755);
								break;
							}
							break;
							IL_01c0:
							num2 = 0;
						}
					}
					end_IL_002b:;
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
		private struct <OnSCFinalize>d__79 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DialoguePanel <>4__this;

			public int index;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialoguePanel dialoguePanel = <>4__this;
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
							goto IL_00ac;
						default:
							eTTask = ((ETTask)(((ScDialogue)(((DialoguePanelBase)(dialoguePanel)).u_UIScDialogue)).OnCloseSCDialoguePanel())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ac;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_DialogueSelectComplete
								{
									Cfg = dialoguePanel.dialogueTextCfg,
									SelectIdx = index
								}));
								break;
							}
							IL_00ac:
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
		private struct <PlayTopHideAnimAsync>d__69 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DialoguePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialoguePanel dialoguePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013c;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((DialoguePanelBase)(dialoguePanel)).u_ComMessageTopUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_013c;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (!dialoguePanel._topLayerActive)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							{
								((DialoguePanel)(dialoguePanel)).SetTopSubtitleVisible((((byte)(0))) != 0);
								break;
							}
							IL_013c:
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
		private struct <SetClickSkipAble>d__82 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool fromSelf;

			public DialoguePanel <>4__this;

			public bool value;

			public bool withAnim;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialoguePanel dialoguePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 7);
					ETTask eTTask = default;
					bool flag = default;
					int num4 = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 11:
							num3 = 0;
							break;
						case 17:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009d;
						case 8:
							((GameObject)(((UnityEngine.Component)(((DialoguePanelBase)(dialoguePanel)).u_ComClickSkipButton)).gameObject)).SetActive(((dialoguePanel._curClipSkipAble ? ((byte)1) : ((byte)0))) != 0);
							if (withAnim)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0037;
						case 14:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							flag = (byte)num4 != 0;
							if (flag != dialoguePanel._curClipSkipAble)
							{
								num2 = 10;
								continue;
							}
							goto end_IL_0037;
						case 1:
							eTTask = ((ETTask)(((Animator)(((DialoguePanelBase)(dialoguePanel)).u_ComClickSkipAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_0119;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto IL_02af;
						case 12:
							if (fromSelf)
							{
								num2 = 2;
								continue;
							}
							goto IL_016f;
						case 10:
							dialoguePanel._curClipSkipAble = flag;
							((Behaviour)(((DialoguePanelBase)(dialoguePanel)).u_ComClickSkipButton)).enabled = ((dialoguePanel._curClipSkipAble ? ((byte)1) : ((byte)0))) != 0;
							num2 = ((!dialoguePanel._curClipSkipAble) ? 13 : 8);
							continue;
						case 16:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 15:
							eTTask = ((ETTask)(((Animator)(((DialoguePanelBase)(dialoguePanel)).u_ComClickSkipAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_009d;
						case 9:
							if (!value)
							{
								num2 = 11;
								continue;
							}
							num3 = (DialogueClickableWrapper.GDialogueClickable ? 1 : 0);
							break;
						case 13:
							if (withAnim)
							{
								num2 = 15;
								continue;
							}
							goto IL_02af;
						case 2:
							dialoguePanel._uiWannaClickSkipAble = value;
							goto IL_016f;
						default:
							num2 = ((num == (1)) ? 17 : 12);
							continue;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0119;
						case 6:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((GameObject)(((UnityEngine.Component)(((DialoguePanelBase)(dialoguePanel)).u_ComClickSkipButton)).gameObject)).SetActive(((dialoguePanel._curClipSkipAble ? ((byte)1) : ((byte)0))) != 0);
								goto end_IL_0037;
							}
							IL_02af:
							num2 = 0;
							continue;
							IL_0119:
							num2 = 16;
							continue;
							IL_009d:
							num2 = 3;
							continue;
							IL_016f:
							num2 = 9;
							continue;
						}
						num4 = num3;
						num2 = 5;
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
		private struct <ShowSCDialogue>d__76 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DialoguePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialoguePanel dialoguePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((ScDialogue)(((DialoguePanelBase)(dialoguePanel)).u_UIScDialogue)).InitSC((DialogueText)(dialoguePanel.dialogueTextCfg));
							eTTask = ((ETTask)(((ScDialogue)(((DialoguePanelBase)(dialoguePanel)).u_UIScDialogue)).OnOpenSCDialoguePanel())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_013e;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							dialoguePanel.mIsDowncounting = (byte)(1) != 0;
							break;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013e;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								((ETTask)(((DialoguePanel)(dialoguePanel)).SetClickSkipAble((((byte)(0))) != 0, (((byte)(1))) != 0, (((byte)(1))) != 0))).Coroutine();
								((DialoguePanel)(dialoguePanel)).ShowOptions();
								if (dialoguePanel.mDownCountFull > 1913848805)
								{
									num2 = 4;
									continue;
								}
								break;
							}
							IL_013e:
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

		private List<ChoseButton> cachedButtons = new List<ChoseButton>();

		private float textSpeed = 1555229842;

		private DialogueText dialogueTextCfg;

		private bool _bottomLayerActive;

		private DialogueText _topDialogueTextCfg;

		private bool _topLayerActive;

		private TextMeshProUGUI _topMessageTMP;

		private CanvasGroup _topMessageCanvasGroup;

		private bool _topBindingResolved;

		private Dictionary<int, EReviewChoiceBlockReason> _reviewBlockReasons;

		private bool _reviewTimeoutBlocked;

		private const int ReviewTimeoutBlockedTipsId = 300877;

		private string dialogueContent;

		private const int DELAY_CLOSE_FRAME_COUNT = 2;

		private int _pendingCloseFrames = -1;

		private bool mIsDowncounting;

		private float mDownCount;

		private float mDownCountFull;

		private bool alyreadPlayOpenAnim;

		private bool _isPlayingOpenAnim;

		private CanvasGroup _optionsCanvasGroup;

		private string _nameText = "";

		private int _nameTextLen;

		private bool _uiWannaClickSkipAble = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private bool _curClipSkipAble = (byte)(1) != 0;

		private StringBuilder currentText = new StringBuilder();

		private const string TEAM_POS_ANY = "ANY";

		private const string TEAM_POS_1 = "SP_1";

		private const string TEAM_POS_2 = "SP_2";

		private const string TEAM_POS_3 = "SP_3";

		private const string TEAM_POS_4 = "SP_4";

		private const string TEAM_POS_SELF = "SELF";

		private const string COMPARE_LAGER = "LARGER";

		private const string COMPARE_EQUAL = "EQUAL";

		private const string COMPARE_LESS = "LESS";

		private const string UNPAIR_TIPS = "<color=#FF0000>这句话的sayaction和clickable没有对齐！！！！！</color>";

		private TagTrack.Subtitles _tagSubtitles;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(DialoguePanelResPath.ChoseButton);
		}

		protected override void Initialize()
		{
			_optionsCanvasGroup = ((UnityEngine.Component)(((DialoguePanelBase)(this)).u_ComOptionsRectTransform)).GetComponent<CanvasGroup>();
			((DialoguePanel)(this)).RestorePanelRaycast();
			((TypeWriter)(((DialoguePanelBase)(this)).u_ComMessageTypeWriter)).SetTypeWriterStartCallback((System.Action)(new System.Action(OnTypeWriterStart)));
			((TypeWriter)(((DialoguePanelBase)(this)).u_ComMessageTypeWriter)).SetTypeWriterEndCallback((System.Action)(new System.Action(OnTypeWriterEnd)));
			((UnityEngine.Events.UnityEvent)(((Button)(((DialoguePanelBase)(this)).u_ComClickButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClick)));
			((UnityEngine.Events.UnityEvent)(((Button)(((DialoguePanelBase)(this)).u_ComClickSkipButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickSkip)));
			((DialoguePanel)(this)).HideTopSubtitleImmediate();
			((DialoguePanel)(this)).RegisterEvent();
		}

		protected override void OnDestroy()
		{
						goto __obf_state_986_default;
			__obf_state_986_0:
				((TagTrack.Subtitles)(_tagSubtitles)).Refresh = (System.Action)(null);
				goto IL_003d;
			__obf_state_986_default:
				if (_tagSubtitles != null)
				{
					goto __obf_state_986_0;
				}
				goto IL_003d;
			__obf_state_986_1:
				{
					((DialoguePanel)(this)).UnRegisterEvent();
					return;
				}
			IL_003d:
				goto __obf_state_986_1;


		}

		private void RegisterEvent()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventDispatcherComponent = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent == null)
					{
						return;
					}
					break;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_DialogueSkip>)(new Action<Evt_DialogueSkip>(OnGetSkipEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CloseDialoguePanel>)(new Action<Evt_CloseDialoguePanel>(OnDelayCloseDialoguePanel)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent<Evt_DialogueClickable>((System.Action)(new System.Action(OnGlobalDialogueClickableChange)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_DialogueClickableUnpair>)(new Action<Evt_DialogueClickableUnpair>(OnDialogueClickableUnpair)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_UI_ShowPanel>)(new Action<Evt_UI_ShowPanel>(OnShowEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_UI_HidePanel>)(new Action<Evt_UI_HidePanel>(OnHideEvent)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_DialogueTimeoutBlocked>)(new Action<Evt_DialogueTimeoutBlocked>(OnReviewTimeoutBlocked)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void UnRegisterEvent()
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventDispatcherComponent = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent == null)
					{
						return;
					}
					break;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_DialogueSkip>)(new Action<Evt_DialogueSkip>(OnGetSkipEvent)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CloseDialoguePanel>)(new Action<Evt_CloseDialoguePanel>(OnDelayCloseDialoguePanel)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent<Evt_DialogueClickable>((System.Action)(new System.Action(OnGlobalDialogueClickableChange)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_DialogueClickableUnpair>)(new Action<Evt_DialogueClickableUnpair>(OnDialogueClickableUnpair)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_UI_ShowPanel>)(new Action<Evt_UI_ShowPanel>(OnShowEvent)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_UI_HidePanel>)(new Action<Evt_UI_HidePanel>(OnHideEvent)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_DialogueTimeoutBlocked>)(new Action<Evt_DialogueTimeoutBlocked>(OnReviewTimeoutBlocked)));
					return;
				}
				num = 0;
			}
		}

		private void OnReviewTimeoutBlocked(Evt_DialogueTimeoutBlocked evt)
		{
			((DialoguePanel)(this)).ShowReviewTimeoutBlockedTips();
		}

		private void ShowReviewTimeoutBlockedTips()
		{
			mIsDowncounting = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			mDownCount = 1913848805;
			string text = Lang.GetText((300877), (((byte)(0))) != 0);
			int num = ExprUtility.Multiply((-1691519837), (0));
			int num2 = 0;
			TraceRt.ViewEnter((50877682));
			UIHelper.ShowTips((string)(text), (TipsMode)(num), (num2));
			TraceRt.ViewExit();
		}

		private void OnShowEvent(Evt_UI_ShowPanel obj)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (obj.PanelName != "DialoguePanel")
					{
						return;
					}
					break;
				case 0:
					((BasePanel)(this)).SetVisiblie((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void OnHideEvent(Evt_UI_HidePanel obj)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (obj.PanelName != "DialoguePanel")
					{
						return;
					}
					break;
				case 0:
					((BasePanel)(this)).SetVisiblie((((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void OnDialogueClickableUnpair(Evt_DialogueClickableUnpair obj)
		{
			Log.Info((string)("[CAnimDebugPanel]OnDialogueClickableUnpair"));
			((GameObject)(((UnityEngine.Component)(((DialoguePanelBase)(this)).u_ComTipsTextRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((TMP_Text)(((DialoguePanelBase)(this)).u_ComTipsTextTextMeshProUGUI)).SetText((string)("<color=#FF0000>这句话的sayaction和clickable没有对齐！！！！！</color>"), (((byte)(1))) != 0);
		}

		public void OnUpdate()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					((DialoguePanel)(this)).ShowReviewTimeoutBlockedTips();
					return;
				case 1:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((Evt_DialogueTimeout)(new Evt_DialogueTimeout()));
					goto IL_0049;
				case 4:
					((ChoseButton)(cachedButtons[num2])).RefreshFillValue((mDownCount / mDownCountFull));
					num2 += 1;
					goto IL_0041;
				case 10:
					num = ((num2 >= cachedButtons.Count) ? 11 : 4);
					break;
				case 2:
					_pendingCloseFrames = -1;
					((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
					return;
				default:
					if (mIsDowncounting)
					{
						num = 7;
						break;
					}
					goto IL_0049;
				case 0:
					if (_pendingCloseFrames >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						break;
					}
					return;
				case 5:
					mIsDowncounting = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					mDownCount = 1913848805;
					num = ((!_reviewTimeoutBlocked) ? 1 : 9);
					break;
				case 7:
					mDownCount -= Time.deltaTime;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0041;
				case 11:
					if (mDownCount <= 1913848805)
					{
						num = 5;
						break;
					}
					goto IL_0049;
				case 6:
					num = ((_pendingCloseFrames != 0) ? 3 : 2);
					break;
				case 3:
					{
						_pendingCloseFrames -= 1;
						return;
					}
					IL_0049:
					num = 0;
					break;
					IL_0041:
					num = 10;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__48))]
		public unsafe ETTask<bool> OnOpen(TagTrack.Subtitles subtitles)
		{
			<OnOpen>d__48 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.subtitles = subtitles;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshTagSubtitles()
		{
			int num = 9;
			TagTrack.Subtitles tagSubtitles = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((TagTrack.Subtitles)(tagSubtitles)).Bottom == null)
					{
						num = 0;
						break;
					}
					goto IL_0091;
				case 4:
					num = ((((TagTrack.Subtitles)(tagSubtitles)).Bottom == null) ? 10 : 3);
					break;
				case 0:
					((DialoguePanel)(this)).ReleaseTagSubtitles();
					_pendingCloseFrames = 2;
					return;
				case 8:
					((DialoguePanel)(this)).ShowTopSubtitle((DialogueText)(((TagTrack.Subtitles)(tagSubtitles)).Top));
					goto IL_0103;
				case 6:
					_bottomLayerActive = ((TagTrack.Subtitles)(tagSubtitles)).Bottom != null;
					return;
				case 7:
					if (((TagTrack.Subtitles)(tagSubtitles)).Top != _topDialogueTextCfg)
					{
						num = 1;
						break;
					}
					goto IL_0103;
				case 11:
					((DialoguePanel)(this)).HideTopSubtitleImmediate();
					goto IL_0103;
				case 10:
					((DialoguePanel)(this)).ResetBottomLayerVisual();
					goto IL_00bf;
				case 2:
					if (((TagTrack.Subtitles)(tagSubtitles)).Bottom != dialogueTextCfg)
					{
						num = 4;
						break;
					}
					return;
				case 3:
					((DialoguePanel)(this)).InitDialoguePanel((DialogueText)(((TagTrack.Subtitles)(tagSubtitles)).Bottom), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0);
					goto IL_00bf;
				default:
					tagSubtitles = _tagSubtitles;
					if (((TagTrack.Subtitles)(tagSubtitles)).Top == null)
					{
						num = 5;
						break;
					}
					goto IL_0091;
				case 1:
					{
						num = ((((TagTrack.Subtitles)(tagSubtitles)).Top == null) ? 11 : 8);
						break;
					}
					IL_0103:
					num = 2;
					break;
					IL_00bf:
					num = 6;
					break;
					IL_0091:
					num = 7;
					break;
				}
			}
		}

		private void ReleaseTagSubtitles()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_tagSubtitles == null)
					{
						return;
					}
					break;
				case 0:
					((TagTrack.Subtitles)(_tagSubtitles)).Refresh = (System.Action)(null);
					_tagSubtitles = null;
					((DialoguePanel)(this)).HideTopSubtitleImmediate();
					_bottomLayerActive = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					dialogueTextCfg = null;
					((CanvasGroup)(((DialoguePanelBase)(this)).u_ComMessageCanvasGroup)).alpha = (1913848805);
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__51))]
		public unsafe ETTask<bool> OnOpen(DialogueText p1, int slotID, bool isPlayOpenAnim)
		{
			<OnOpen>d__51 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.slotID = slotID;
			obj.isPlayOpenAnim = isPlayOpenAnim;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__52))]
		public unsafe ETTask<bool> OnOpen(DialogueText p1, int slotID, bool isPlayOpenAnim, EDialogueSubtitleLayer layer)
		{
			<OnOpen>d__52 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.slotID = slotID;
			obj.isPlayOpenAnim = isPlayOpenAnim;
			obj.layer = layer;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__53))]
		public unsafe ETTask<bool> OnOpen(DialogueText p1, int slotID, bool isPlayOpenAnim, DialogueChoiceOpenArgs choiceArgs, bool hideSelectedBtn)
		{
			<OnOpen>d__53 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.slotID = slotID;
			obj.isPlayOpenAnim = isPlayOpenAnim;
			obj.choiceArgs = choiceArgs;
			obj.hideSelectedBtn = hideSelectedBtn;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__54))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__54 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			((DialoguePanel)(this)).ReleaseTagSubtitles();
			_pendingCloseFrames = -1;
			((CanvasGroup)(((DialoguePanelBase)(this)).u_ComDialoguePanelCanvasGroup)).alpha = (1913848805);
			alyreadPlayOpenAnim = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_bottomLayerActive = (byte)(0) != 0;
			((DialoguePanel)(this)).HideTopSubtitleImmediate();
		}

		private void OnTypeWriterStart()
		{
			int num = 0;
			DialoguePanel dialoguePanel3 = default;
			UIType uIType = default;
			DialoguePanel dialoguePanel = default;
			int num2 = default;
			while (true)
			{
				DialoguePanel dialoguePanel2;
				int num3;
				switch (num)
				{
				default:
					if (dialogueTextCfg != null)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					dialoguePanel2 = dialoguePanel3;
					num3 = 0;
					goto IL_009f;
				case 3:
					uIType = ((DialogueText)(dialogueTextCfg)).UI;
					if (uIType != (UIType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						dialoguePanel3 = this;
						num = 1;
					}
					else
					{
						dialoguePanel3 = this;
						num = 2;
					}
					break;
				case 1:
					dialoguePanel2 = dialoguePanel3;
					num3 = (((uint)uIType > (uint)(0)) ? 1 : 0);
					goto IL_009f;
				case 4:
					{
						((ETTask)(((DialoguePanel)(dialoguePanel)).SetClickSkipAble((((num2 == 0) ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
						return;
					}
					IL_009f:
					num2 = num3;
					dialoguePanel = dialoguePanel2;
					num = 4;
					break;
				}
			}
		}

		private void ShowOptions()
		{
						goto __obf_state_987_default;
			__obf_state_987_0:
				((CanvasGroup)(_optionsCanvasGroup)).alpha = (1908845755);
				goto IL_0041;
			__obf_state_987_default:
				if (!_isPlayingOpenAnim)
				{
					goto __obf_state_987_0;
				}
				goto IL_0041;
			__obf_state_987_1:
				{
					((GameObject)(((UnityEngine.Component)(((DialoguePanelBase)(this)).u_ComOptionsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				}
			IL_0041:
				goto __obf_state_987_1;


		}

		private void OnTypeWriterEnd()
		{
						goto __obf_state_988_default;
			__obf_state_988_2:
				((TypeWriter)(((DialoguePanelBase)(this)).u_ComMessageTypeWriter)).Stop();
				((ETTask)(((DialoguePanel)(this)).SetClickSkipAble((((((DialogueText)(dialogueTextCfg)).UI == (UIType)ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0, (((byte)(1))) != 0))).Coroutine();
				((DialoguePanel)(this)).ShowOptions();
				if (mDownCountFull > 1913848805)
				{
					goto __obf_state_988_0;
				}
				return;
			__obf_state_988_default:
				if (dialogueTextCfg == null)
				{
					return;
				}
				goto __obf_state_988_2;
			__obf_state_988_0:
				mIsDowncounting = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				return;


		}

		private void OnClick()
		{
			if (!DialogueClickableWrapper.GDialogueClickable)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (dialogueTextCfg == null)
					{
						return;
					}
					break;
				case 0:
					((DialoguePanel)(this)).Finalize((-1), (CDialogueChoice)(null));
					return;
				}
				num = 0;
			}
		}

		private void OnGetSkipEvent(Evt_DialogueSkip argv)
		{
		}

		private void OnClickSkip()
		{
			if (!DialogueClickableWrapper.GDialogueClickable)
			{
				return;
			}
			int num = 1;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((DialogueText)(dialogueTextCfg)).UI == UIType.UI_DEFAULT)
					{
						num = 5;
						break;
					}
					goto IL_013e;
				case 6:
					num = ((((DialogueText)(dialogueTextCfg)).UI == (UIType)7) ? 8 : 3);
					break;
				case 7:
					mIsDowncounting = (byte)(1) != 0;
					return;
				case 2:
					((TypeWriter)(((DialoguePanelBase)(this)).u_ComMessageTypeWriter)).Stop();
					goto IL_00b5;
				case 9:
					((TMP_Text)(((DialoguePanelBase)(this)).u_ComMessageTextMeshProUGUI)).UpdateVertexData((TMP_VertexDataUpdateFlags)(16));
					((DialoguePanel)(this)).ShowOptions();
					if (mDownCountFull > 1913848805)
					{
						num = 7;
						break;
					}
					return;
				case 8:
					((DialoguePanel)(this)).OnAutoSkipAction();
					return;
				case 5:
					((ETTask)(((DialoguePanel)(this)).SetClickSkipAble((((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0))).Coroutine();
					((TypeWriter)(((DialoguePanelBase)(this)).u_ComMessageTypeWriter)).Stop();
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((DialoguePanel)(this)).Finalize((-1), (CDialogueChoice)(null));
					goto IL_013e;
				default:
					if (dialogueTextCfg == null)
					{
						return;
					}
					num = 6;
					break;
				case 4:
					((ETTask)(((DialoguePanel)(this)).SetClickSkipAble((((((DialogueText)(dialogueTextCfg)).UI == (UIType)(0)) ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_013e;
				case 3:
					{
						flag = (byte)(0) != 0;
						num = (((TypeWriter)(((DialoguePanelBase)(this)).u_ComMessageTypeWriter)).IsPlaying() ? 4 : 0);
						break;
					}
					IL_00b5:
					num = 9;
					break;
					IL_013e:
					if (!flag)
					{
						num = 2;
						break;
					}
					goto IL_00b5;
				}
			}
		}

		private unsafe void OnAutoSkipAction()
		{
			int num = 8;
			<>c__DisplayClass62_1 obj = default;
			StoryComponent storyComponent2 = default;
			bool flag = default;
			SendPhoneMsgNode sendPhoneMsgNode = default;
			object obj2 = default;
			<>c__DisplayClass62_0 obj3 = default;
			SendPhoneRenameNode sendPhoneRenameNode = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 1:
				{
					obj = new <>c__DisplayClass62_1();
					StoryComponent storyComponent = storyComponent2;
					TraceRt.ViewEnter((83559993));
					StoryPhoneComponent storyPhoneComponent = ((Entity)(storyComponent)).GetOrAddComponent<StoryPhoneComponent>();
					TraceRt.ViewExit();
					StoryPhoneComponent storyPhoneComponent2 = storyPhoneComponent;
					obj.currentNode = ((StoryPhoneComponent)(storyPhoneComponent2)).CurrentPhoneNode;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					sendPhoneMsgNode = obj.currentNode as SendPhoneMsgNode;
					if (sendPhoneMsgNode != null)
					{
						num = 5;
						break;
					}
					goto IL_0202;
				}
				case 2:
				{
					object obj4 = obj2;
					Action<CommonPopupCallbackData> action3 = obj.<OnAutoSkipAction>b__0;
					int num5 = 3;
					int num6 = 1;
					int num7 = 1;
					TraceRt.ViewEnter((0x33A91130 ^ 541075303));
					UIHelper.ShowCommonPopup((string)(obj4), (Action<CommonPopupCallbackData>)(action3), (MessageBoxStyle)(num5), (string)("提示"), (string)("确 认"), (string)("取 消"), (((byte)num6)) != 0, (CommonPopupState)(num7), (List<CommonItemData>)(null), (Action<int, Action<string>>)(null), (string)(""), (null), (string)(""), (Action<bool>)(null));
					TraceRt.ViewExit();
					return;
				}
				case 4:
					obj3.skipReminderAgain = new IntPrefs("SkipActionReminderAgain", null, ExprUtility.Multiply((-1691519837), (0)));
					num = ((((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj3.skipReminderAgain)))->Value == 0) ? 11 : 6);
					break;
				case 7:
					text = "当前信息为重要剧情信息，跳过之后会影响剧情理解，是否跳过？（跳过之后如有选择分支，则会为您选择默认选项）";
					goto IL_0368;
				default:
					obj3 = new <>c__DisplayClass62_0();
					Log.LogInfo((string)("[DialoguePanel-AUTO] OnAutoSkipAction 被调用"));
					storyComponent2 = ((Entity)(((Entity)(YIUIComponent.Instance)).ClientScene())).GetComponent<StoryComponent>();
					if (storyComponent2 != null)
					{
						num = 1;
						break;
					}
					goto IL_02e7;
				case 5:
					if (sendPhoneMsgNode.skipAsDefault)
					{
						num = 12;
						break;
					}
					goto IL_0202;
				case 12:
					flag = (byte)(1) != 0;
					goto IL_01b5;
				case 10:
					flag = (byte)(1) != 0;
					goto IL_01b5;
				case 11:
				{
					obj3.isReminderAgain = (byte)(0) != 0;
					string text2 = Lang.GetText((511426538 ^ 0x1E76044B), (((byte)(0))) != 0);
					Action<CommonPopupCallbackData> action = obj3.<OnAutoSkipAction>b__1;
					int num2 = 11;
					int num3 = 1;
					int num4 = 1;
					Action<bool> action2 = obj3.<OnAutoSkipAction>b__2;
					TraceRt.ViewEnter((304803053));
					UIHelper.ShowCommonPopup((string)(text2), (Action<CommonPopupCallbackData>)(action), (MessageBoxStyle)(num2), (string)("提示"), (string)("确 认"), (string)("取 消"), (((byte)num3)) != 0, (CommonPopupState)(num4), (List<CommonItemData>)(null), (Action<int, Action<string>>)(null), (string)(""), (null), (string)("下次不再提示"), (Action<bool>)(action2));
					TraceRt.ViewExit();
					return;
				}
				case 0:
					text = Lang.GetText((900008), (((byte)(0))) != 0);
					if (text == null)
					{
						obj2 = text;
						num = 7;
						break;
					}
					goto IL_0368;
				case 9:
					if (sendPhoneRenameNode.skipAsDefault)
					{
						num = 10;
						break;
					}
					goto IL_01b5;
				case 3:
					sendPhoneRenameNode = obj.currentNode as SendPhoneRenameNode;
					if (sendPhoneRenameNode != null)
					{
						num = 9;
						break;
					}
					goto IL_01b5;
				case 6:
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
						return;
					}
					IL_0368:
					obj2 = text;
					num = 2;
					break;
					IL_01b5:
					if (flag)
					{
						num = 0;
						break;
					}
					goto IL_02e7;
					IL_0202:
					num = 3;
					break;
					IL_02e7:
					num = 4;
					break;
				}
			}
		}

		private void OnGlobalDialogueClickableChange()
		{
			int num = 3;
			DialoguePanel dialoguePanel3 = default;
			DialoguePanel dialoguePanel = default;
			int num2 = default;
			while (true)
			{
				DialoguePanel dialoguePanel2;
				int num3;
				switch (num)
				{
				case 1:
					dialoguePanel2 = dialoguePanel3;
					num3 = 0;
					goto IL_0059;
				case 2:
					dialoguePanel2 = dialoguePanel3;
					num3 = (DialogueClickableWrapper.GDialogueClickable ? 1 : 0);
					goto IL_0059;
				case 0:
					{
						((ETTask)(((DialoguePanel)(dialoguePanel)).SetClickSkipAble((((byte)num2)) != 0, (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
						return;
					}
					IL_0059:
					num2 = num3;
					dialoguePanel = dialoguePanel2;
					num = 0;
					continue;
				}
				if (_uiWannaClickSkipAble)
				{
					dialoguePanel3 = this;
					num = 2;
				}
				else
				{
					dialoguePanel3 = this;
					num = 1;
				}
			}
		}

		private void OnDelayCloseDialoguePanel(Evt_CloseDialoguePanel evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
					Log.Info((string)("[Story][DialoguePanel] OnDelayCloseDialoguePanel, delay close"));
					_pendingCloseFrames = 2;
					return;
				case 15:
					if (evt.SubtitleLayer.HasValue)
					{
						return;
					}
					goto IL_0101;
				case 11:
					_bottomLayerActive = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					Log.Info((string)("[Story][DialoguePanel] OnDelayCloseDialoguePanel, close all, delay close"));
					_pendingCloseFrames = 2;
					return;
				case 20:
					if (_topLayerActive)
					{
						num = 17;
						break;
					}
					goto IL_0248;
				case 16:
					((DialoguePanel)(this)).ReleaseTagSubtitles();
					num = (evt.SubtitleLayer.HasValue ? 10 : 20);
					break;
				case 3:
					if (!_topLayerActive)
					{
						num = 19;
						break;
					}
					return;
				case 6:
					if (((DialogueText)(dialogueTextCfg)).GroupID != evt.DialogueID)
					{
						return;
					}
					goto IL_01e7;
				case 14:
					((DialoguePanel)(this)).HideTopSubtitle();
					goto IL_0161;
				case 2:
					if (((DialogueText)(_topDialogueTextCfg)).GroupID != evt.DialogueID)
					{
						return;
					}
					goto IL_0135;
				case 10:
					num = ((evt.SubtitleLayer == (EDialogueSubtitleLayer?)(1)) ? 9 : 8);
					break;
				case 8:
					if (!_bottomLayerActive)
					{
						return;
					}
					num = 12;
					break;
				case 5:
					((DialoguePanel)(this)).ResetBottomLayerVisual();
					return;
				case 17:
					((DialoguePanel)(this)).HideTopSubtitle();
					goto IL_0248;
				case 9:
					if (!_topLayerActive)
					{
						return;
					}
					num = 13;
					break;
				case 19:
					if (!_bottomLayerActive)
					{
						num = 4;
						break;
					}
					return;
				default:
					if (_tagSubtitles != null)
					{
						num = 15;
						break;
					}
					goto IL_0101;
				case 7:
					if (evt.DialogueID != 0)
					{
						num = 2;
						break;
					}
					goto IL_0135;
				case 0:
					_bottomLayerActive = (byte)(0) != 0;
					if (_topLayerActive)
					{
						num = 5;
						break;
					}
					goto IL_0161;
				case 12:
					if (dialogueTextCfg == null)
					{
						return;
					}
					num = 18;
					break;
				case 18:
					if (evt.DialogueID != 0)
					{
						num = 6;
						break;
					}
					goto IL_01e7;
				case 13:
					{
						if (_topDialogueTextCfg != null)
						{
							num = 7;
							break;
						}
						return;
					}
					IL_0161:
					num = 3;
					break;
					IL_01e7:
					num = 0;
					break;
					IL_0101:
					num = 16;
					break;
					IL_0248:
					num = 11;
					break;
					IL_0135:
					num = 14;
					break;
				}
			}
		}

		private bool EnsureTopBinding()
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.Error((string)("[字幕分层] u_ComMessageTopTypeWriter 所在节点缺少 TextMeshProUGUI"));
					return (byte)(0) != 0;
				case 5:
					((TypeWriter)(((DialoguePanelBase)(this)).u_ComMessageTopTypeWriter)).Init();
					_topMessageCanvasGroup = ((UnityEngine.Component)(_topMessageTMP)).GetComponent<CanvasGroup>();
					if ((UnityEngine.Object)(_topMessageCanvasGroup) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00b1;
				default:
					num = (_topBindingResolved ? 0 : 2);
					break;
				case 2:
					_topBindingResolved = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					num = ((UnityEngine.Object)(((DialoguePanelBase)(this)).u_ComMessageTopTypeWriter) == (UnityEngine.Object)(null) ? 6 : 4);
					break;
				case 1:
					_topMessageCanvasGroup = ((GameObject)(((UnityEngine.Component)(_topMessageTMP)).gameObject)).AddComponent<CanvasGroup>();
					goto IL_00b1;
				case 0:
					return (UnityEngine.Object)(_topMessageTMP) != (UnityEngine.Object)(null);
				case 6:
					Log.Error((string)("[字幕分层] u_ComMessageTopTypeWriter 未绑定，上方字幕无法显示"));
					return (byte)(0) != 0;
				case 4:
					_topMessageTMP = ((UnityEngine.Component)(((DialoguePanelBase)(this)).u_ComMessageTopTypeWriter)).GetComponent<TextMeshProUGUI>();
					num = ((UnityEngine.Object)(_topMessageTMP) == (UnityEngine.Object)(null) ? 3 : 5);
					break;
				case 8:
					{
						return (byte)(1) != 0;
					}
					IL_00b1:
					num = 8;
					break;
				}
			}
		}

		private void ShowTopSubtitle(DialogueText cfg)
		{
			if (cfg == null)
			{
				return;
			}
			string text = default;
			StoryComponent storyComponent = default;
			object obj = default;
						goto __obf_state_989_default;
			__obf_state_989_default:
				if (!((DialoguePanel)(this)).EnsureTopBinding())
				{
					return;
				}
				goto __obf_state_989_5;
			__obf_state_989_5:
				_topDialogueTextCfg = cfg;
				_topLayerActive = (byte)(1) != 0;
				text = EscapeCharUtil.ToEscape((string)(((DialogueText)(cfg)).Dialogue));
				storyComponent = ((Entity)(((Entity)(YIUIComponent.Instance)).ClientScene())).GetComponent<StoryComponent>();
				obj = storyComponent?.StoryStringReplacer;
				goto __obf_state_989_6;
			__obf_state_989_0:
				text = ((StringReplacer)(storyComponent.StoryStringReplacer)).ReplacePlaceholders((string)(text));
				goto IL_01f5;
			__obf_state_989_1:
				if ((UnityEngine.Object)(((DialoguePanelBase)(this)).u_ComMessageTopUIAnimationAdapter) != (UnityEngine.Object)(null))
				{
					goto __obf_state_989_2;
				}
				return;
			__obf_state_989_2:
				((ETTask)(((UIAnimationAdapter)(((DialoguePanelBase)(this)).u_ComMessageTopUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
				return;
			__obf_state_989_4:
				((TypeWriter)(((DialoguePanelBase)(this)).u_ComMessageTopTypeWriter)).Stop();
				((DialoguePanelBase)(this)).u_ComMessageTopTypeWriter.showOnStartLength = 0;
				((TMP_Text)(_topMessageTMP)).maxVisibleCharacters = (1275490744 ^ 0x4C07F727);
				((TMP_Text)(_topMessageTMP)).text = (string)(text);
				((TMP_Text)(_topMessageTMP)).ForceMeshUpdate((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((DialoguePanel)(this)).SetTopSubtitleVisible((((byte)(1))) != 0);
				if (_tagSubtitles == null)
				{
					goto __obf_state_989_1;
				}
				return;
			__obf_state_989_6:
				{
					if (obj != null)
					{
						goto __obf_state_989_0;
					}
					goto IL_01f5;
				}
			IL_01f5:
				goto __obf_state_989_4;


		}

		private void HideTopSubtitle()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 4:
					((DialoguePanel)(this)).HideTopSubtitleImmediate();
					return;
				case 2:
					((ETTask)(((DialoguePanel)(this)).PlayTopHideAnimAsync())).Coroutine();
					return;
				case 3:
					_topLayerActive = (byte)(0) != 0;
					_topDialogueTextCfg = null;
					num = ((!(UnityEngine.Object)(((DialoguePanelBase)(this)).u_ComMessageTopUIAnimationAdapter) != (UnityEngine.Object)(null)) ? 1 : 2);
					break;
				default:
					num = ((!_topLayerActive) ? 4 : 3);
					break;
				case 1:
					((DialoguePanel)(this)).SetTopSubtitleVisible((((byte)(0))) != 0);
					return;
				}
			}
		}

		private void HideTopSubtitleImmediate()
		{
			_topLayerActive = (byte)(0) != 0;
			_topDialogueTextCfg = null;
			((DialoguePanel)(this)).SetTopSubtitleVisible((((byte)(0))) != 0);
		}

		[AsyncStateMachine(typeof(<PlayTopHideAnimAsync>d__69))]
		private unsafe ETTask PlayTopHideAnimAsync()
		{
			<PlayTopHideAnimAsync>d__69 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetTopSubtitleVisible(bool visible)
		{
			int num = 4;
			CanvasGroup canvasGroup2 = default;
			CanvasGroup canvasGroup3 = default;
			float num3 = default;
			while (true)
			{
				CanvasGroup canvasGroup;
				float num2;
				switch (num)
				{
				default:
					if (!((DialoguePanel)(this)).EnsureTopBinding())
					{
						return;
					}
					num = 6;
					break;
				case 3:
				{
					CanvasGroup topMessageCanvasGroup = _topMessageCanvasGroup;
					if (!visible)
					{
						canvasGroup2 = topMessageCanvasGroup;
						num = 2;
					}
					else
					{
						canvasGroup2 = topMessageCanvasGroup;
						num = 1;
					}
					break;
				}
				case 1:
					canvasGroup = canvasGroup2;
					num2 = 1908845755;
					goto IL_00b6;
				case 6:
					if ((UnityEngine.Object)(_topMessageCanvasGroup) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0039;
				case 0:
					((CanvasGroup)(canvasGroup3)).alpha = (num3);
					goto IL_0039;
				case 2:
					canvasGroup = canvasGroup2;
					num2 = 1913848805;
					goto IL_00b6;
				case 5:
					{
						((GameObject)(((UnityEngine.Component)(_topMessageTMP)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0039:
					num = 5;
					break;
					IL_00b6:
					num3 = num2;
					canvasGroup3 = canvasGroup;
					num = 0;
					break;
				}
			}
		}

		private void ResetBottomLayerVisual()
		{
			dialogueTextCfg = null;
			_reviewBlockReasons = null;
			_reviewTimeoutBlocked = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((GameObject)(((UnityEngine.Component)(((DialoguePanelBase)(this)).u_ComTipsTextRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((TypeWriter)(((DialoguePanelBase)(this)).u_ComMessageTypeWriter)).Stop();
			((CanvasGroup)(((DialoguePanelBase)(this)).u_ComMessageCanvasGroup)).alpha = (1913848805);
			((GameObject)(((UnityEngine.Component)(((DialoguePanelBase)(this)).u_ComOptionsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((DialoguePanelBase)(this)).u_ComClickButton)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((UnityEngine.Component)(((DialoguePanelBase)(this)).u_ComImageImage)).gameObject)).SetActive((((byte)(0))) != 0);
			((UIBase)(((DialoguePanelBase)(this)).u_UIScDialogue)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((ETTask)(((DialoguePanel)(this)).SetClickSkipAble((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0, (((byte)(0))) != 0))).Coroutine();
			mIsDowncounting = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			mDownCount = 1913848805;
			mDownCountFull = 1913848805;
		}

		public void InitDialoguePanel(DialogueText p1, int slotID, bool isPlayOpenAnim)
		{
			int num = 2;
			StoryComponent storyComponent = default;
			bool flag = default;
			bool flag2 = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			CCharacter cCharacter = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					text = ((StringReplacer)(storyComponent.StoryStringReplacer)).ReplacePlaceholders((string)(text));
					goto IL_0431;
				default:
					dialogueTextCfg = p1;
					_bottomLayerActive = (byte)(1) != 0;
					flag = ((DialogueText)(dialogueTextCfg)).UI == (UIType)13;
					flag2 = ((DialogueText)(dialogueTextCfg)).UI == (UIType)7;
					_nameText = "";
					_nameTextLen = 0;
					storyComponent = ((Entity)(((Entity)(YIUIComponent.Instance)).ClientScene())).GetComponent<StoryComponent>();
					if (!flag && !flag2)
					{
						num = 4;
						break;
					}
					goto IL_005b;
				case 5:
					((CanvasGroup)(((DialoguePanelBase)(this)).u_ComMessageCanvasGroup)).alpha = (1908845755);
					((ETTask)(((DialoguePanel)(this)).ShowSCDialogue((DialogueText)(dialogueTextCfg)))).Coroutine();
					((ETTask)(((DialoguePanel)(this)).SetClickSkipAble((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					goto IL_0228;
				case 9:
					_nameText = ZString.Concat((string)("<color=#fff777>"), (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name), (string)("：</color>"));
					_nameTextLen = ((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name.Length + ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01d7;
				case 3:
					((ETTask)(((TypeWriter)(((DialoguePanelBase)(this)).u_ComMessageTypeWriter)).Play())).Coroutine();
					goto IL_0228;
				case 10:
					((TypeWriter)(((DialoguePanelBase)(this)).u_ComMessageTypeWriter)).Stop();
					((CanvasGroup)(((DialoguePanelBase)(this)).u_ComMessageCanvasGroup)).alpha = (1908845755);
					((GameObject)(((UnityEngine.Component)(((DialoguePanelBase)(this)).u_ComClickButton)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((DialoguePanelBase)(this)).u_ComImageImage)).gameObject)).SetActive((((byte)(0))) != 0);
					((ETTask)(((DialoguePanel)(this)).SetClickSkipAble((((byte)(0))) != 0, (((byte)(1))) != 0, (((byte)(0))) != 0))).Coroutine();
					goto IL_0228;
				case 12:
				{
					int num2 = ((StoryComponent)(storyComponent)).GetCharacterID((slotID - ExprUtility.Xor((-2097817526), (-2097817525))));
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num2));
					if (cCharacter != null)
					{
						num = 1;
						break;
					}
					goto IL_01d7;
				}
				case 1:
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)((CCharacter)(cCharacter)).IpId));
					if (cIPCharacter != null)
					{
						num = 9;
						break;
					}
					goto IL_01d7;
				case 4:
					if (string.IsNullOrEmpty(((DialogueText)(dialogueTextCfg)).SpeakerName))
					{
						num = 12;
						break;
					}
					goto IL_005b;
				case 8:
					_nameText = EscapeCharUtil.ToEscape((string)(ZString.Concat((string)("<color=#fff777>"), (string)(((DialogueText)(dialogueTextCfg)).SpeakerName), (string)("：</color>"))));
					_nameTextLen = ExprUtility.Add((EscapeCharUtil.ToEscape((string)(((DialogueText)(dialogueTextCfg)).SpeakerName)).Length), (1));
					goto IL_01d7;
				case 11:
					text = ((DialogueText)(dialogueTextCfg)).Dialogue;
					text = EscapeCharUtil.ToEscape((string)(text));
					if (flag2)
					{
						num = 6;
						break;
					}
					goto IL_0431;
				case 7:
				{
					TextMeshProUGUI textMeshProUGUI = ((DialoguePanelBase)(this)).u_ComMessageTextMeshProUGUI;
					((CanvasGroup)(((DialoguePanelBase)(this)).u_ComMessageCanvasGroup)).alpha = (1913848805);
					((TMP_Text)(textMeshProUGUI)).maxVisibleCharacters = (ExprUtility.Xor((1275490744), (1275590439)));
					((TMP_Text)(textMeshProUGUI)).text = (string)(ZString.Concat((string)(_nameText), (string)(text)));
					((TMP_Text)(textMeshProUGUI)).ForceMeshUpdate((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((DialoguePanelBase)(this)).u_ComMessageTypeWriter.showOnStartLength = _nameTextLen;
					((UIBase)(((DialoguePanelBase)(this)).u_UIScDialogue)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((DialoguePanelBase)(this)).u_ComBackgroundRectTransform)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					if (flag2)
					{
						num = 10;
					}
					else
					{
						num = ((!flag) ? 3 : 5);
					}
					break;
				}
				case 0:
					{
						((GameObject)(((UnityEngine.Component)(((DialoguePanelBase)(this)).u_ComOptionsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_0228:
					num = 0;
					break;
					IL_01d7:
					num = 11;
					break;
					IL_005b:
					if (!flag2)
					{
						num = 8;
						break;
					}
					goto IL_01d7;
					IL_0431:
					num = 7;
					break;
				}
			}
		}

		public void InitChoiceBtn(List<int> SelectIds = null, bool hideSelectedBtn = false, List<DynamicChoiceOptionData> dynamicOptions = null)
		{
			int num;
			if (dynamicOptions != null)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_0668;
			IL_0668:
			num = 8;
			goto IL_000c;
			IL_000c:
			ChoseButton choseButton2 = default;
			int num2 = default;
			float num18 = default;
			Action<int, CDialogueChoice> action6 = default;
			CDialogueChoice cDialogueChoice6 = default;
			int num16 = default;
			ChoseButton choseButton7 = default;
			float num11 = default;
			Action<int, CDialogueChoice> action3 = default;
			CDialogueChoice cDialogueChoice3 = default;
			int num9 = default;
			ChoseButton choseButton4 = default;
			int count = default;
			ChoseButton choseButton = default;
			int num3 = default;
			CDialogueChoice cDialogueChoice = default;
			Action<int, CDialogueChoice> action = default;
			float num4 = default;
			object obj = default;
			bool flag = default;
			EReviewChoiceBlockReason value = default;
			int count2 = default;
			int num12 = default;
			ChoseButton choseButton5 = default;
			int num14 = default;
			CDialogueChoice cDialogueChoice4 = default;
			Action<int, CDialogueChoice> action4 = default;
			float num13 = default;
			object obj3 = default;
			int num5 = default;
			while (true)
			{
				ChoseButton choseButton6;
				int num15;
				CDialogueChoice cDialogueChoice5;
				Action<int, CDialogueChoice> action5;
				float num17;
				object obj4;
				ChoseButton choseButton3;
				int num8;
				CDialogueChoice cDialogueChoice2;
				Action<int, CDialogueChoice> action2;
				float num10;
				object obj2;
				switch (num)
				{
				case 11:
				{
					ChoseButton choseButton9 = choseButton2;
					int num21 = num2;
					CDialogueChoice cDialogueChoice8 = ((DialogueText)(dialogueTextCfg)).Choices[num2];
					Action<int, CDialogueChoice> action8 = Finalize;
					float num22 = ((DialogueText)(dialogueTextCfg)).Time;
					if (((DialogueText)(dialogueTextCfg)).ChoicesConditions.Count <= num2)
					{
						num18 = num22;
						action6 = action8;
						cDialogueChoice6 = cDialogueChoice8;
						num16 = num21;
						choseButton7 = choseButton9;
						num = 0;
					}
					else
					{
						num18 = num22;
						action6 = action8;
						cDialogueChoice6 = cDialogueChoice8;
						num16 = num21;
						choseButton7 = choseButton9;
						num = 7;
					}
					continue;
				}
				case 19:
				{
					ChoseButton choseButton8 = choseButton2;
					int num19 = num2;
					CDialogueChoice cDialogueChoice7 = ((DialogueText)(dialogueTextCfg)).Choices[num2];
					Action<int, CDialogueChoice> action7 = Finalize;
					float num20 = ((DialogueText)(dialogueTextCfg)).Time;
					if (((DialogueText)(dialogueTextCfg)).ChoicesConditions.Count <= num2)
					{
						num11 = num20;
						action3 = action7;
						cDialogueChoice3 = cDialogueChoice7;
						num9 = num19;
						choseButton4 = choseButton8;
						num = 16;
					}
					else
					{
						num11 = num20;
						action3 = action7;
						cDialogueChoice3 = cDialogueChoice7;
						num9 = num19;
						choseButton4 = choseButton8;
						num = 2;
					}
					continue;
				}
				case 4:
					num = ((((DialogueText)(dialogueTextCfg)).Time <= 0) ? 30 : 29);
					continue;
				case 21:
					if (((DialogueText)(dialogueTextCfg)).ChoicesConditions.Count != count)
					{
						num = 22;
						continue;
					}
					goto IL_03dc;
				case 13:
					if (SelectIds.Count > 0)
					{
						num = 17;
						continue;
					}
					goto IL_021e;
				case 7:
					choseButton6 = choseButton7;
					num15 = num16;
					cDialogueChoice5 = cDialogueChoice6;
					action5 = action6;
					num17 = num18;
					obj4 = ((DialogueText)(dialogueTextCfg)).ChoicesConditions[num2];
					goto IL_07af;
				case 16:
					choseButton3 = choseButton4;
					num8 = num9;
					cDialogueChoice2 = cDialogueChoice3;
					action2 = action3;
					num10 = num11;
					obj2 = null;
					goto IL_076b;
				case 5:
					((ETTask)(((ChoseButton)(choseButton)).Update((num3), (CDialogueChoice)(cDialogueChoice), (Action<int, CDialogueChoice>)(action), (num4), (CDialogueChoiceCondition)(obj), ((flag ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0, (EReviewChoiceBlockReason)((int)value)))).Coroutine();
					goto IL_03c4;
				case 8:
				{
					count = ((DialogueText)(dialogueTextCfg)).Choices.Count;
					count2 = cachedButtons.Count;
					bool flag2 = ((count > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0) == 0;
					((GameObject)(((UnityEngine.Component)(((DialoguePanelBase)(this)).u_ComClickButton)).gameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((DialoguePanelBase)(this)).u_ComImageImage)).gameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
					num12 = Mathf.Max((count), (count2));
					if (((DialogueText)(dialogueTextCfg)).ChoicesConditions.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 21;
						continue;
					}
					goto IL_03dc;
				}
				case 27:
				{
					ChoseButton item = YIUIFactory.Create<ChoseButton>();
					cachedButtons.Add(item);
					goto IL_05f2;
				}
				case 29:
					mDownCount = ((DialogueText)(dialogueTextCfg)).Time;
					mDownCountFull = ((DialogueText)(dialogueTextCfg)).Time;
					return;
				case 25:
					if (num2 >= count2)
					{
						num = 27;
						continue;
					}
					goto IL_05f2;
				case 14:
					((ETTask)(((ChoseButton)(choseButton5)).Update((num14), (CDialogueChoice)(cDialogueChoice4), (Action<int, CDialogueChoice>)(action4), (num13), (CDialogueChoiceCondition)(obj3), ((flag ? ((byte)1) : ((byte)0))) != 0, ((SelectIds.Contains(num2) ? ((byte)1) : ((byte)0))) != 0, (EReviewChoiceBlockReason)((int)value)))).Coroutine();
					goto IL_03c4;
				case 20:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ed;
				case 3:
					flag = ((DialoguePanel)(this)).GetChoiceCanClick((CDialogueChoiceCondition)(((DialogueText)(dialogueTextCfg)).ChoicesConditions[num2]));
					if (!flag)
					{
						num = 23;
						continue;
					}
					goto IL_04fd;
				case 23:
					if (!((CDialogueChoiceCondition)(((DialogueText)(dialogueTextCfg)).ChoicesConditions[num2])).ChoiceShow)
					{
						goto IL_03c4;
					}
					goto IL_04fd;
				case 24:
					if (SelectIds.Count > 0)
					{
						num = 19;
						continue;
					}
					goto IL_0479;
				case 10:
					_reviewBlockReasons.TryGetValue(num2, out value);
					goto IL_053b;
				case 0:
					choseButton6 = choseButton7;
					num15 = num16;
					cDialogueChoice5 = cDialogueChoice6;
					action5 = action6;
					num17 = num18;
					obj4 = null;
					goto IL_07af;
				case 18:
					if (num5 >= count)
					{
						num = 26;
						continue;
					}
					if (hideSelectedBtn && SelectIds != null)
					{
						num = 13;
						continue;
					}
					goto IL_021e;
				case 6:
					num = ((num2 >= num12) ? 4 : 18);
					continue;
				case 2:
					choseButton3 = choseButton4;
					num8 = num9;
					cDialogueChoice2 = cDialogueChoice3;
					action2 = action3;
					num10 = num11;
					obj2 = ((DialogueText)(dialogueTextCfg)).ChoicesConditions[num2];
					goto IL_076b;
				case 15:
				{
					List<ChoseButton> list2 = cachedButtons;
					int num7 = num5;
					num5 = ExprUtility.Add((num7), (1));
					choseButton2 = list2[num7];
					((GameObject)(choseButton2.OwnerGameObject)).SetActive((((byte)(1))) != 0);
					((Transform)(choseButton2.OwnerRectTransform)).SetParent((Transform)(((DialoguePanelBase)(this)).u_ComOptionsRectTransform), (((byte)(0))) != 0);
					value = (EReviewChoiceBlockReason)(0);
					if (_reviewBlockReasons != null)
					{
						num = 10;
						continue;
					}
					goto IL_053b;
				}
				case 12:
					((DialoguePanel)(this)).InitDynamicChoiceBtn((List<DynamicChoiceOptionData>)(dynamicOptions));
					return;
				case 17:
					if (!SelectIds.Contains(num2))
					{
						goto IL_021e;
					}
					goto IL_03c4;
				case 26:
				{
					List<ChoseButton> list = cachedButtons;
					int num6 = num5;
					num5 = ExprUtility.Add((num6), (1));
					((GameObject)(list[num6].OwnerGameObject)).SetActive((((byte)(0))) != 0);
					goto IL_03c4;
				}
				case 22:
					Log.LogWarning((string)("choice condition > 0 and count not equal with Choices count. dialogId {0} Choices count {1} condition count{2}"), (string)(((DialogueText)(dialogueTextCfg)).GroupID.ToString()), (count), (((DialogueText)(dialogueTextCfg)).ChoicesConditions.Count));
					goto IL_03dc;
				case 28:
					num5 = 0;
					num2 = 0;
					goto IL_00ed;
				case 1:
					flag = (byte)(1) != 0;
					if (((DialogueText)(dialogueTextCfg)).ChoicesConditions.Count > num2)
					{
						num = 3;
						continue;
					}
					goto IL_04fd;
				case 30:
					{
						mDownCountFull = 1913848805;
						return;
					}
					IL_03c4:
					num = 20;
					continue;
					IL_076b:
					obj3 = obj2;
					num13 = num10;
					action4 = action2;
					cDialogueChoice4 = cDialogueChoice2;
					num14 = num8;
					choseButton5 = choseButton3;
					num = 14;
					continue;
					IL_07af:
					obj = obj4;
					num4 = num17;
					action = action5;
					cDialogueChoice = cDialogueChoice5;
					num3 = num15;
					choseButton = choseButton6;
					num = 5;
					continue;
					IL_053b:
					if (SelectIds != null)
					{
						num = 24;
						continue;
					}
					goto IL_0479;
					IL_021e:
					num = 1;
					continue;
					IL_0479:
					num = 11;
					continue;
					IL_04fd:
					num = 25;
					continue;
					IL_00ed:
					num = 6;
					continue;
					IL_03dc:
					num = 28;
					continue;
					IL_05f2:
					num = 15;
					continue;
				}
				if (dynamicOptions.Count <= ExprUtility.Multiply((-1691519837), (0)))
				{
					break;
				}
				num = 12;
			}
			goto IL_0668;
		}

		private void InitDynamicChoiceBtn(List<DynamicChoiceOptionData> dynamicOptions)
		{
			int num = 3;
			int num2 = default;
			int count2 = default;
			int count = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 >= count2)
					{
						num = 4;
						continue;
					}
					break;
				default:
					count = dynamicOptions.Count;
					count2 = cachedButtons.Count;
					((GameObject)(((UnityEngine.Component)(((DialoguePanelBase)(this)).u_ComClickButton)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((DialoguePanelBase)(this)).u_ComImageImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num3 = Mathf.Max((count), (count2));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0103;
				case 5:
				{
					List<ChoseButton> list2 = cachedButtons;
					int num6 = num4;
					num4 = num6 + (1);
					ChoseButton choseButton = list2[num6];
					((GameObject)(choseButton.OwnerGameObject)).SetActive((((byte)(1))) != 0);
					((Transform)(choseButton.OwnerRectTransform)).SetParent((Transform)(((DialoguePanelBase)(this)).u_ComOptionsRectTransform), (((byte)(0))) != 0);
					DynamicChoiceOptionData dynamicChoiceOptionData = dynamicOptions[num2];
					((ETTask)(((ChoseButton)(choseButton)).UpdateDynamic((DynamicChoiceOptionData)(dynamicChoiceOptionData), (Action<int, CDialogueChoice>)(new Action<int, CDialogueChoice>(Finalize))))).Coroutine();
					goto IL_00f7;
				}
				case 4:
				{
					ChoseButton item = YIUIFactory.Create<ChoseButton>();
					cachedButtons.Add(item);
					break;
				}
				case 6:
				{
					List<ChoseButton> list = cachedButtons;
					int num5 = num4;
					num4 = num5 + (1);
					((GameObject)(list[num5].OwnerGameObject)).SetActive((((byte)(0))) != 0);
					goto IL_00f7;
				}
				case 7:
					if (num4 < count2)
					{
						num = 6;
						continue;
					}
					goto IL_00f7;
				case 0:
					num = ((num4 >= count) ? 7 : 1);
					continue;
				case 2:
					if (num2 < num3)
					{
						num = 0;
						continue;
					}
					return;
				case 8:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0103;
					}
					IL_00f7:
					num = 8;
					continue;
					IL_0103:
					num = 2;
					continue;
				}
				num = 5;
			}
		}

		[IteratorStateMachine(typeof(<DisplayText>d__75))]
		private IEnumerator<float> DisplayText(string fullText)
		{
			return new <DisplayText>d__75(0)
			{
				<>4__this = this,
				fullText = fullText
			};
		}

		[AsyncStateMachine(typeof(<ShowSCDialogue>d__76))]
		private unsafe ETTask ShowSCDialogue(DialogueText cfg)
		{
			<ShowSCDialogue>d__76 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RestorePanelRaycast()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CanvasGroup)(((DialoguePanelBase)(this)).u_ComDialoguePanelCanvasGroup)).blocksRaycasts = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					return;
				}
				((DialoguePanel)(this)).ReleaseTagSubtitles();
				if ((UnityEngine.Object)(((DialoguePanelBase)(this)).u_ComDialoguePanelCanvasGroup) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void Finalize(int index, CDialogueChoice cfg)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
					DialogueUtil.AddConversationRecord((((DialogueText)(dialogueTextCfg)).GroupID), (ConversationType)(1), (index));
					goto IL_002d;
				case 3:
					((ETTask)(((DialoguePanel)(this)).OnSCFinalize((index), (CDialogueChoice)(cfg)))).Coroutine();
					return;
				case 2:
					if (((DialogueText)(dialogueTextCfg)).UI == (UIType)7)
					{
						return;
					}
					num = 5;
					continue;
				case 6:
					if (index >= 0)
					{
						num = 4;
						continue;
					}
					goto IL_002d;
				case 5:
					((CanvasGroup)(((DialoguePanelBase)(this)).u_ComDialoguePanelCanvasGroup)).blocksRaycasts = (((byte)(0))) != 0;
					num = ((((DialogueText)(dialogueTextCfg)).UI == (UIType)13) ? 3 : 6);
					continue;
				case 0:
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_DialogueSelectComplete
						{
							Cfg = dialogueTextCfg,
							SelectIdx = index
						}));
						return;
					}
					IL_002d:
					num = 0;
					continue;
				}
				Log.Info((string)($"Finalize:{index}"));
				if (dialogueTextCfg == null)
				{
					return;
				}
				num = 2;
			}
		}

		[AsyncStateMachine(typeof(<OnSCFinalize>d__79))]
		private unsafe ETTask OnSCFinalize(int index, CDialogueChoice cfg)
		{
			<OnSCFinalize>d__79 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.index = index;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool GetChoiceCanClick(CDialogueChoiceCondition cfg)
		{
			int num;
			if (cfg != null)
			{
				num = 53;
				goto IL_000c;
			}
			goto IL_0706;
			IL_0706:
			num = 34;
			goto IL_000c;
			IL_000c:
			CDialogueChoiceConditionGlobal cDialogueChoiceConditionGlobal = default;
			int num2 = default;
			global::cfg.ip_character.IPCharacterEnum iPCharacterEnum3 = default;
			CDialogueChoiceConditionStatus cDialogueChoiceConditionStatus = default;
			int num7 = default;
			IStoryDataProvider storyDataProvider = default;
			global::cfg.ip_character.IPCharacterEnum iPCharacterEnum7 = default;
			global::cfg.ip_character.IPCharacterEnum iPCharacterEnum6 = default;
			CDialogueChoiceConditionInTeam cDialogueChoiceConditionInTeam = default;
			int num11 = default;
			CDialogueChoiceConditionRelationChar cDialogueChoiceConditionRelationChar = default;
			int num3 = default;
			global::cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
			global::cfg.ip_character.IPCharacterEnum iPCharacterEnum2 = default;
			StoryComponent storyComponent = default;
			Scene scene = default;
			string text2 = default;
			CDialogueChoiceConditionRelationTeam cDialogueChoiceConditionRelationTeam = default;
			int num8 = default;
			int num9 = default;
			int num4 = default;
			int num12 = default;
			global::cfg.ip_character.IPCharacterEnum iPCharacterEnum5 = default;
			global::cfg.ip_character.IPCharacterEnum iPCharacterEnum4 = default;
			List<int> list = default;
			string text = default;
			global::cfg.Cultivation.EFormInTeam eFormInTeam = default;
			int num5 = default;
			int num10 = default;
			global::cfg.Cultivation.EFormInTeam eFormInTeam2 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 45:
					cDialogueChoiceConditionGlobal = cfg as CDialogueChoiceConditionGlobal;
					num = ((cDialogueChoiceConditionGlobal != null) ? 14 : 12);
					continue;
				case 32:
					Log.LogWarning((string)("characterAPos <= 0. dialogId {0} condition pos {1}"), (string)(((DialogueText)(dialogueTextCfg)).GroupID.ToString()), (num2));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 34:
					return (byte)(1) != 0;
				case 40:
					iPCharacterEnum3 = (global::cfg.ip_character.IPCharacterEnum)((CDialogueChoiceConditionStatus)(cDialogueChoiceConditionStatus)).CharacterId;
					goto IL_05ba;
				case 12:
					cDialogueChoiceConditionStatus = cfg as CDialogueChoiceConditionStatus;
					num = ((cDialogueChoiceConditionStatus != null) ? 7 : 56);
					continue;
				case 63:
					num7 = ((IStoryDataProvider)(storyDataProvider)).GetRelationToCharacter((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum7), (cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum6));
					goto IL_01a5;
				case 4:
					cDialogueChoiceConditionInTeam = cfg as CDialogueChoiceConditionInTeam;
					num = ((cDialogueChoiceConditionInTeam == null) ? 11 : 36);
					continue;
				case 16:
					iPCharacterEnum6 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((ExprUtility.Subtract((num11), (1))));
					num7 = ((IStoryDataProvider)(storyDataProvider)).GetRelationToPlayer((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum7));
					if (iPCharacterEnum6 != global::cfg.ip_character.IPCharacterEnum.None)
					{
						num = 63;
						continue;
					}
					goto IL_01a5;
				case 19:
				{
					int num6 = ((CDialogueChoiceConditionRelationChar)(cDialogueChoiceConditionRelationChar)).CharacterId2;
					num3 = ((IStoryDataProvider)(storyDataProvider)).GetRelationToPlayer((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					iPCharacterEnum2 = (global::cfg.ip_character.IPCharacterEnum)num6;
					if (((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum2)))
					{
						num = 66;
						continue;
					}
					goto IL_0869;
				}
				case 50:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					storyComponent = ((Entity)(scene)).GetComponent<StoryComponent>();
					num = ((storyComponent == null) ? 65 : 45);
					continue;
				case 58:
					text2 = ((CDialogueChoiceConditionRelationTeam)(cDialogueChoiceConditionRelationTeam)).Symbol;
					num8 = ((CDialogueChoiceConditionRelationTeam)(cDialogueChoiceConditionRelationTeam)).TargetNum;
					if (text2 == "LARGER")
					{
						num = 47;
						continue;
					}
					goto IL_09c7;
				case 5:
					return (byte)(0) != 0;
				case 9:
					if (text2 == "EQUAL")
					{
						num = 41;
						continue;
					}
					goto IL_0489;
				case 23:
					Log.LogWarning((string)("characterAId == 0. dialogId {0} "), (string)(((DialogueText)(dialogueTextCfg)).GroupID.ToString()));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 27:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider != null) ? 54 : 39);
					continue;
				case 28:
					if (text2 == "LESS")
					{
						num = 48;
						continue;
					}
					goto IL_0899;
				case 26:
					if (num9 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 68;
						continue;
					}
					goto IL_05f2;
				case 43:
					return (byte)(0) != 0;
				case 51:
					if (num9 > 0)
					{
						num = 61;
						continue;
					}
					goto IL_0736;
				case 55:
					return (byte)(0) != 0;
				case 21:
					if (num9 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 69;
						continue;
					}
					goto IL_0838;
				case 59:
					if (num3 >= num4)
					{
						num = 35;
						continue;
					}
					goto IL_08e6;
				case 64:
					return (byte)(0) != 0;
				case 37:
					iPCharacterEnum = (global::cfg.ip_character.IPCharacterEnum)num12;
					num = ((!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum))) ? 5 : 19);
					continue;
				case 54:
					scene = ((Entity)(YIUIComponent.Instance)).ClientScene();
					num = ((scene != null) ? 6 : 64);
					continue;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 47:
					if (num7 <= num8)
					{
						num = 62;
						continue;
					}
					goto IL_09c7;
				case 61:
					if (iPCharacterEnum5 != iPCharacterEnum4)
					{
						num = 50;
						continue;
					}
					goto IL_0736;
				case 67:
					return (byte)(0) != 0;
				case 0:
					num12 = ((CDialogueChoiceConditionRelationChar)(cDialogueChoiceConditionRelationChar)).CharacterId1;
					num = ((num12 != 0) ? 37 : 23);
					continue;
				case 56:
					cDialogueChoiceConditionRelationTeam = cfg as CDialogueChoiceConditionRelationTeam;
					num = ((cDialogueChoiceConditionRelationTeam == null) ? 8 : 31);
					continue;
				case 17:
					return (byte)(0) != 0;
				case 30:
					return (byte)(0) != 0;
				case 49:
					return list.Contains(((CDialogueChoiceConditionStatus)(cDialogueChoiceConditionStatus)).StatuId);
				case 31:
					num2 = ((CDialogueChoiceConditionRelationTeam)(cDialogueChoiceConditionRelationTeam)).CharacterPos1;
					num11 = ((CDialogueChoiceConditionRelationTeam)(cDialogueChoiceConditionRelationTeam)).CharacterPos2;
					num = ((num2 == num11) ? 55 : 38);
					continue;
				case 68:
					Log.LogWarning((string)("choice condition error. dialogId {0}"), (string)(((DialogueText)(dialogueTextCfg)).GroupID.ToString()));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 62:
					return (byte)(0) != 0;
				case 25:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 18:
					if (num3 <= num4)
					{
						num = 10;
						continue;
					}
					goto IL_08b1;
				case 1:
					list = ((IStoryDataProvider)(storyDataProvider)).GetCharacterStatusByIP((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum3));
					num = ((list == null) ? 43 : 49);
					continue;
				case 22:
					if (text == "LESS")
					{
						num = 59;
						continue;
					}
					goto IL_08e6;
				case 15:
					if (eFormInTeam == (global::cfg.Cultivation.EFormInTeam)2)
					{
						goto IL_0130;
					}
					goto IL_0838;
				case 57:
					iPCharacterEnum7 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((num2 - (1)));
					num = ((iPCharacterEnum7 == global::cfg.ip_character.IPCharacterEnum.None) ? 2 : 16);
					continue;
				case 36:
					num5 = ((CDialogueChoiceConditionInTeam)(cDialogueChoiceConditionInTeam)).CharacterPos;
					num9 = ((CDialogueChoiceConditionInTeam)(cDialogueChoiceConditionInTeam)).CharacterId;
					if (num5 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 26;
						continue;
					}
					goto IL_05f2;
				case 7:
					num10 = ((CDialogueChoiceConditionStatus)(cDialogueChoiceConditionStatus)).CharacterPos;
					num = ((num10 <= 0) ? 40 : 24);
					continue;
				case 65:
					return (byte)(0) != 0;
				case 35:
					return (byte)(0) != 0;
				case 60:
					return (byte)(1) != 0;
				case 52:
					if (eFormInTeam2 == (global::cfg.Cultivation.EFormInTeam)2)
					{
						goto IL_038e;
					}
					goto IL_09f3;
				case 29:
					text = ((CDialogueChoiceConditionRelationChar)(cDialogueChoiceConditionRelationChar)).Symbol;
					num4 = ((CDialogueChoiceConditionRelationChar)(cDialogueChoiceConditionRelationChar)).TargetNum;
					if (text == "LARGER")
					{
						num = 18;
						continue;
					}
					goto IL_08b1;
				case 42:
				{
					iPCharacterEnum4 = (global::cfg.ip_character.IPCharacterEnum)num9;
					bool flag2 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum4));
					eFormInTeam2 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterTeamStateByIP((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum4));
					iPCharacterEnum5 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((ExprUtility.Subtract((num5), (ExprUtility.Xor((-2097817526), (-2097817525))))));
					flag = (uint)iPCharacterEnum5 > (uint)(0);
					eFormInTeam = ((IStoryDataProvider)(storyDataProvider)).GetCharacterTeamStateByPosition((ExprUtility.Subtract((num5), (1))));
					if (flag2)
					{
						num = 52;
						continue;
					}
					goto IL_038e;
				}
				case 13:
					if (num3 != num4)
					{
						num = 30;
						continue;
					}
					goto IL_0339;
				case 24:
					iPCharacterEnum3 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((num10 - (1)));
					goto IL_05ba;
				case 14:
					return ((StoryComponent)(storyComponent)).GetCurGlobalStoryVal((string)(((CDialogueChoiceConditionGlobal)(cDialogueChoiceConditionGlobal)).BlackBroadVar)) == ((CDialogueChoiceConditionGlobal)(cDialogueChoiceConditionGlobal)).BlackBroadValue;
				case 20:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					cDialogueChoiceConditionRelationChar = cfg as CDialogueChoiceConditionRelationChar;
					num = ((cDialogueChoiceConditionRelationChar == null) ? 4 : 0);
					continue;
				case 2:
					return (byte)(0) != 0;
				case 44:
					if (text == "EQUAL")
					{
						num = 13;
						continue;
					}
					goto IL_0339;
				case 66:
					num3 = ((IStoryDataProvider)(storyDataProvider)).GetRelationToCharacter((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum), (cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum2));
					goto IL_0869;
				case 33:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					if (eFormInTeam != (global::cfg.Cultivation.EFormInTeam)2)
					{
						num = 51;
						continue;
					}
					goto IL_0736;
				case 41:
					if (num7 != num8)
					{
						num = 17;
						continue;
					}
					goto IL_0489;
				case 48:
					if (num7 >= num8)
					{
						num = 67;
						continue;
					}
					goto IL_0899;
				case 46:
					if (num5 <= 0)
					{
						num = 33;
						continue;
					}
					goto IL_09f3;
				case 39:
					return (byte)(0) != 0;
				case 69:
					return (byte)(0) != 0;
				case 38:
					num = ((num2 > 0) ? 57 : 32);
					continue;
				case 11:
					{
						return (byte)(0) != 0;
					}
					IL_08e6:
					num = 60;
					continue;
					IL_0838:
					if (flag)
					{
						num = 3;
						continue;
					}
					goto IL_0736;
					IL_0869:
					num = 29;
					continue;
					IL_0339:
					num = 22;
					continue;
					IL_0736:
					num = 25;
					continue;
					IL_038e:
					num = 46;
					continue;
					IL_09f3:
					if (flag)
					{
						num = 15;
						continue;
					}
					goto IL_0130;
					IL_05f2:
					num = 42;
					continue;
					IL_0130:
					num = 21;
					continue;
					IL_0899:
					num = 20;
					continue;
					IL_05ba:
					num = 1;
					continue;
					IL_08b1:
					num = 44;
					continue;
					IL_0489:
					num = 28;
					continue;
					IL_01a5:
					num = 58;
					continue;
					IL_09c7:
					num = 9;
					continue;
				}
				if (!(cfg is CDialogueChoiceConditionNone))
				{
					num = 27;
					continue;
				}
				break;
			}
			goto IL_0706;
		}

		public static string GetChoiceConditionTips(CDialogueChoiceCondition cfg)
		{
			if (cfg == null)
			{
				return string.Empty;
			}
			int num = 18;
			CDialogueChoiceConditionInTeam cDialogueChoiceConditionInTeam = default;
			string text = default;
			int num7 = default;
			int num9 = default;
			int num8 = default;
			CDialogueChoiceConditionRelationTeam cDialogueChoiceConditionRelationTeam = default;
			int num6 = default;
			Scene scene = default;
			int num2 = default;
			CDialogueChoiceConditionRelationChar cDialogueChoiceConditionRelationChar = default;
			int num3 = default;
			int num4 = default;
			CDialogueChoiceConditionStatus cDialogueChoiceConditionStatus = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					cDialogueChoiceConditionInTeam = cfg as CDialogueChoiceConditionInTeam;
					if (cDialogueChoiceConditionInTeam != null)
					{
						num = 15;
						continue;
					}
					break;
				case 10:
					return EscapeCharUtil.ToEscape((string)(ZString.Format((string)(text), (string)("{" + ZString.Format((string)("spname:{0}"), (num7)) + "}"), (string)("{" + ZString.Format((string)("spname:{0}"), (num9))), (num8)) + "}"));
				case 8:
					cDialogueChoiceConditionRelationTeam = cfg as CDialogueChoiceConditionRelationTeam;
					num = ((cDialogueChoiceConditionRelationTeam != null) ? 14 : 9);
					continue;
				case 2:
					return EscapeCharUtil.ToEscape((string)(ZString.Format((string)(text), (string)("{selfname}"), (string)("{" + ZString.Format((string)("state:{0}"), (num6)) + "}"))));
				case 13:
					if (((Entity)(scene)).GetComponent<StoryComponent>() == null)
					{
						return text;
					}
					num = 3;
					continue;
				case 12:
					num2 = ((CDialogueChoiceConditionRelationChar)(cDialogueChoiceConditionRelationChar)).CharacterId1;
					num3 = ((CDialogueChoiceConditionRelationChar)(cDialogueChoiceConditionRelationChar)).CharacterId2;
					num4 = ((CDialogueChoiceConditionRelationChar)(cDialogueChoiceConditionRelationChar)).TargetNum;
					num = ((num3 != 0) ? 4 : 11);
					continue;
				case 4:
					return EscapeCharUtil.ToEscape((string)(ZString.Format((string)(text), (string)("{" + ZString.Format((string)("character:{0}"), (num2)) + "}"), (string)("{" + ZString.Format((string)("character:{0}"), (num3)) + "}"), (num4))));
				case 14:
					num7 = ((CDialogueChoiceConditionRelationTeam)(cDialogueChoiceConditionRelationTeam)).CharacterPos1;
					num9 = ((CDialogueChoiceConditionRelationTeam)(cDialogueChoiceConditionRelationTeam)).CharacterPos2;
					num8 = ((CDialogueChoiceConditionRelationTeam)(cDialogueChoiceConditionRelationTeam)).TargetNum;
					num = ((num9 == 0) ? 19 : 10);
					continue;
				case 5:
					return EscapeCharUtil.ToEscape((string)(ZString.Format((string)(text), (string)("{" + ZString.Format((string)("character:{0}"), (((CDialogueChoiceConditionStatus)(cDialogueChoiceConditionStatus)).CharacterId)) + "}"), (string)("{" + ZString.Format((string)("state:{0}"), (num6)) + "}"))));
				case 0:
					scene = ((Entity)(YIUIComponent.Instance)).ClientScene();
					if (scene != null)
					{
						num = 13;
						continue;
					}
					return text;
				case 1:
					if (StoryComponentSystem.GetStoryDataProvider() == null)
					{
						return text;
					}
					num = 16;
					continue;
				default:
					text = Lang.GetText((((CDialogueChoiceCondition)(cfg)).ChoiceChonditionTips), (((byte)(0))) != 0);
					if (YIUIComponent.Instance == null)
					{
						return text;
					}
					num = 0;
					continue;
				case 6:
					num5 = ((CDialogueChoiceConditionStatus)(cDialogueChoiceConditionStatus)).CharacterPos;
					num6 = ((CDialogueChoiceConditionStatus)(cDialogueChoiceConditionStatus)).StatuId;
					num = ((num5 != 0) ? 17 : 2);
					continue;
				case 19:
					return EscapeCharUtil.ToEscape((string)(ZString.Format((string)(text), (string)("{" + ZString.Format((string)("spname:{0}"), (num7)) + "}"), (string)("{selfname}"), (num8))));
				case 17:
					num = ((num5 == -1) ? 5 : 7);
					continue;
				case 11:
					return EscapeCharUtil.ToEscape((string)(ZString.Format((string)(text), (string)("{" + ZString.Format((string)("character:{0}"), (num2)) + "}"), (string)("{selfname}"), (num4))));
				case 16:
					cDialogueChoiceConditionStatus = cfg as CDialogueChoiceConditionStatus;
					num = ((cDialogueChoiceConditionStatus == null) ? 8 : 6);
					continue;
				case 3:
					if (cfg is CDialogueChoiceConditionNone)
					{
						return text;
					}
					num = 1;
					continue;
				case 15:
					((CDialogueChoiceConditionInTeam)(cDialogueChoiceConditionInTeam)).CharacterPos;
					((CDialogueChoiceConditionInTeam)(cDialogueChoiceConditionInTeam)).CharacterId;
					break;
				case 7:
					return EscapeCharUtil.ToEscape((string)(ZString.Format((string)(text), (string)("{" + ZString.Format((string)("spname:{0}"), (num5)) + "}"), (string)("{" + ZString.Format((string)("state:{0}"), (num6)) + "}"))));
				case 9:
					cDialogueChoiceConditionRelationChar = cfg as CDialogueChoiceConditionRelationChar;
					num = ((cDialogueChoiceConditionRelationChar != null) ? 12 : 20);
					continue;
				}
				break;
			}
			return text;
		}

		[AsyncStateMachine(typeof(<SetClickSkipAble>d__82))]
		private unsafe ETTask SetClickSkipAble(bool value, bool fromSelf = true, bool withAnim = true)
		{
			<SetClickSkipAble>d__82 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.value = value;
			obj.fromSelf = fromSelf;
			obj.withAnim = withAnim;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void SetVisiblie(bool isVisible)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (DialogueUtil.IsShowUI != isVisible)
					{
						return;
					}
					break;
				case 1:
					((BasePanel)(this)).SetVisiblie(((isVisible ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}
	}
}
