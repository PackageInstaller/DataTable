namespace VGame.YIUI.GalgameDialogue
{
	[PanelEvent]
	public sealed class GalgameDialoguePanel : GalgameDialoguePanelBase, IYIUIOpen<DialogueText, int, bool>, IYIUIOpen, IYIUIOpen<DialogueText, int, bool, DialogueChoiceOpenArgs, bool>, IYIUIUpdate
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GalgameDialoguePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GalgameDialoguePanel galgameDialoguePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((GalgameDialoguePanelBase)(galgameDialoguePanel)).u_ComDesignLayerUIAnimationAdapter)).Play((string)("UI_GalgameDialoguePanel_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0127;
						default:
							if (!(UnityEngine.Object)(((GalgameDialoguePanelBase)(galgameDialoguePanel)).u_ComDesignLayerUIAnimationAdapter) == (UnityEngine.Object)(null))
							{
								num2 = 3;
								continue;
							}
							break;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0127;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0127:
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
		private struct <OnOpen>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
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
							goto IL_00b4;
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
							goto IL_00b4;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00b4:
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
		private struct <OnOpen>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GalgameDialoguePanel <>4__this;

			public DialogueText p1;

			public int slotID;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GalgameDialoguePanel galgameDialoguePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							galgameDialoguePanel._pendingCloseFrames = -1;
							((GalgameDialoguePanel)(galgameDialoguePanel)).InitDialogue((DialogueText)(p1), (slotID));
							((GalgameDialoguePanel)(galgameDialoguePanel)).RefreshChoices((List<int>)(null), (((byte)(0))) != 0);
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_011b;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011b;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_011b:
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
		private struct <OnOpen>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GalgameDialoguePanel <>4__this;

			public DialogueText p1;

			public int slotID;

			public DialogueChoiceOpenArgs choiceArgs;

			public bool hideSelectedBtn;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GalgameDialoguePanel galgameDialoguePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					GalgameDialoguePanel galgameDialoguePanel3 = default;
					DialogueChoiceOpenArgs dialogueChoiceOpenArgs2 = default;
					ETTask eTTask = default;
					GalgameDialoguePanel galgameDialoguePanel4 = default;
					object obj2 = default;
					while (true)
					{
						GalgameDialoguePanel galgameDialoguePanel2;
						object obj;
						switch (num2)
						{
						case 1:
							galgameDialoguePanel2 = galgameDialoguePanel3;
							obj = dialogueChoiceOpenArgs2.SelectIds;
							goto IL_017b;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d5;
						default:
						{
							galgameDialoguePanel._pendingCloseFrames = -1;
							((GalgameDialoguePanel)(galgameDialoguePanel)).InitDialogue((DialogueText)(p1), (slotID));
							DialogueChoiceOpenArgs dialogueChoiceOpenArgs = choiceArgs;
							if (dialogueChoiceOpenArgs == null)
							{
								dialogueChoiceOpenArgs2 = dialogueChoiceOpenArgs;
								galgameDialoguePanel3 = galgameDialoguePanel;
								num2 = 4;
							}
							else
							{
								dialogueChoiceOpenArgs2 = dialogueChoiceOpenArgs;
								galgameDialoguePanel3 = galgameDialoguePanel;
								num2 = 1;
							}
							continue;
						}
						case 3:
							((GalgameDialoguePanel)(galgameDialoguePanel4)).RefreshChoices((List<int>)(obj2), ((hideSelectedBtn ? ((byte)1) : ((byte)0))) != 0);
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00d5;
						case 4:
							galgameDialoguePanel2 = galgameDialoguePanel3;
							obj = null;
							goto IL_017b;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_017b:
							obj2 = obj;
							galgameDialoguePanel4 = galgameDialoguePanel2;
							num2 = 3;
							continue;
							IL_00d5:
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
		private struct <OnOpenTween>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GalgameDialoguePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GalgameDialoguePanel galgameDialoguePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							galgameDialoguePanel._hasShown = (byte)(1) != 0;
							eTTask = ((ETTask)(((UIAnimationAdapter)(((GalgameDialoguePanelBase)(galgameDialoguePanel)).u_ComDesignLayerUIAnimationAdapter)).Play((string)("UI_GalgameDialoguePanel_Show"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_019a;
						case 0:
							if (galgameDialoguePanel._hasShown)
							{
								break;
							}
							num2 = 2;
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_019a;
						default:
							if ((UnityEngine.Object)(((GalgameDialoguePanelBase)(galgameDialoguePanel)).u_ComDesignLayerUIAnimationAdapter) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 0;
							continue;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								((ETTask)(((UIAnimationAdapter)(((GalgameDialoguePanelBase)(galgameDialoguePanel)).u_ComDesignLayerUIAnimationAdapter)).Play((string)("UI_GalgameDialoguePanel_Loop"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
								break;
							}
							IL_019a:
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

		private const string AnimShow = "UI_GalgameDialoguePanel_Show";

		private const string AnimLoop = "UI_GalgameDialoguePanel_Loop";

		private const string AnimHide = "UI_GalgameDialoguePanel_Hide";

		private const int DELAY_CLOSE_FRAME_COUNT = 2;

		private int _pendingCloseFrames = -1;

		private bool _hasShown;

		private DialogueText _dialogueTextCfg;

		private readonly List<CDialogueChoice> _choiceDatas = new List<CDialogueChoice>();

		private readonly List<int> _choiceIndices = new List<int>();

		private PooledUIElementCollection<Item_GalgameDialogue> _choiceItems;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((GalgameDialoguePanelBase)(this)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClick)));
			((GalgameDialoguePanel)(this)).RegisterEvent();
		}

		protected override void OnDestroy()
		{
			((GalgameDialoguePanel)(this)).UnRegisterEvent();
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
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CloseDialoguePanel>)(new Action<Evt_CloseDialoguePanel>(OnDelayCloseDialoguePanel)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_GlobalValueChange>)(new Action<Evt_GlobalValueChange>(OnGlobalValueChange)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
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
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CloseDialoguePanel>)(new Action<Evt_CloseDialoguePanel>(OnDelayCloseDialoguePanel)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_GlobalValueChange>)(new Action<Evt_GlobalValueChange>(OnGlobalValueChange)));
					return;
				}
				num = 0;
			}
		}

		private unsafe void OnGlobalValueChange(Evt_GlobalValueChange evt)
		{
			GlobalStoryFieldType globalStoryFieldType = default;
						goto __obf_state_620_default;
			__obf_state_620_1:
				if (evt.Key == globalStoryFieldType)
				{
					goto __obf_state_620_2;
				}
				return;
			__obf_state_620_2:
				((GalgameDialoguePanel)(this)).RefreshRelation();
				return;
			__obf_state_620_default:
				if (GalgameDialoguePanel.TryGetRelationFieldType(out globalStoryFieldType))
				{
					goto __obf_state_620_1;
				}
				return;


		}

		public void OnUpdate()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((_pendingCloseFrames != 0) ? 3 : 2);
					continue;
				case 2:
					_pendingCloseFrames = -1;
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					return;
				case 3:
					_pendingCloseFrames -= 1;
					return;
				}
				if (_pendingCloseFrames < 0)
				{
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__16))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__17))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__18))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			_pendingCloseFrames = -1;
			_dialogueTextCfg = null;
			_hasShown = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__20))]
		public unsafe ETTask<bool> OnOpen(DialogueText p1, int slotID, bool isPlayOpenAnim)
		{
			<OnOpen>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.slotID = slotID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__21))]
		public unsafe ETTask<bool> OnOpen(DialogueText p1, int slotID, bool isPlayOpenAnim, DialogueChoiceOpenArgs choiceArgs, bool hideSelectedBtn)
		{
			<OnOpen>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.slotID = slotID;
			obj.choiceArgs = choiceArgs;
			obj.hideSelectedBtn = hideSelectedBtn;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnDelayCloseDialoguePanel(Evt_CloseDialoguePanel evt)
		{
						goto __obf_state_621_default;
			__obf_state_621_4:
				if (evt.UIType != (UIType)16)
				{
					return;
				}
				goto IL_003d;
			__obf_state_621_5:
				if (((DialogueText)(_dialogueTextCfg)).UI == evt.UIType)
				{
					goto __obf_state_621_1;
				}
				return;
			__obf_state_621_1:
				if (((DialogueText)(_dialogueTextCfg)).GroupID != evt.DialogueID)
				{
					return;
				}
				goto IL_004d;
			__obf_state_621_3:
				if (evt.DialogueID != 0)
				{
					goto __obf_state_621_5;
				}
				goto IL_004d;
			__obf_state_621_6:
				if (evt.UIType != (UIType)ExprUtility.Xor((2145438344), (2145438343)))
				{
					goto __obf_state_621_4;
				}
				goto IL_003d;
			__obf_state_621_default:
				if (_dialogueTextCfg == null)
				{
					return;
				}
				goto __obf_state_621_6;
			__obf_state_621_2:
				{
					_pendingCloseFrames = 2;
					return;
				}
			IL_003d:
				goto __obf_state_621_3;
			IL_004d:
				goto __obf_state_621_2;


		}

		private unsafe void InitDialogue(DialogueText cfg, int slotID)
		{
			int num = 8;
			GalgameDialoguePanel galgameDialoguePanel2 = default;
			string text = default;
			object obj = default;
			StoryComponent storyComponent = default;
			GalgameDialoguePanel galgameDialoguePanel3 = default;
			int num3 = default;
			string text2 = default;
			bool flag = default;
			while (true)
			{
				GalgameDialoguePanel galgameDialoguePanel;
				int num2;
				switch (num)
				{
				case 3:
					galgameDialoguePanel = galgameDialoguePanel2;
					num2 = 1;
					goto IL_01ea;
				case 5:
					text = EscapeCharUtil.ToEscape((string)(((DialogueText)(cfg)).Dialogue));
					obj = storyComponent?.StoryStringReplacer;
					num = 10;
					break;
				case 6:
					((GalgameDialoguePanelBase)(galgameDialoguePanel3)).ApplyStateTaffyOrPlayer((GalgameDialoguePanelBase.ETaffyOrPlayer)(num3));
					if ((UnityEngine.Object)(((GalgameDialoguePanelBase)(this)).u_ComTxt_PlayerNameTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0172;
				case 9:
					storyComponent = ((Entity)(((Entity)(YIUIComponent.Instance)).ClientScene())).GetComponent<StoryComponent>();
					text2 = ((GalgameDialoguePanel)(this)).ResolveSpeakerName((DialogueText)(cfg), (slotID), (StoryComponent)(storyComponent), out flag);
					if (!flag)
					{
						galgameDialoguePanel2 = this;
						num = 3;
					}
					else
					{
						galgameDialoguePanel2 = this;
						num = 11;
					}
					break;
				case 7:
					text = ((StringReplacer)(storyComponent.StoryStringReplacer)).ReplacePlaceholders((string)(text));
					goto IL_0129;
				default:
					_dialogueTextCfg = cfg;
					if (cfg == null)
					{
						return;
					}
					num = 9;
					break;
				case 10:
					if (obj != null)
					{
						num = 7;
						break;
					}
					goto IL_0129;
				case 1:
					if ((UnityEngine.Object)(((GalgameDialoguePanelBase)(this)).u_ComTxt_TaffyTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_018f;
				case 4:
					((TMP_Text)(((GalgameDialoguePanelBase)(this)).u_ComTxt_TaffyTextMeshProUGUI)).text = (string)(text2);
					goto IL_018f;
				case 2:
					((TMP_Text)(((GalgameDialoguePanelBase)(this)).u_ComTxt_PlayerNameTextMeshProUGUI)).text = (string)(text2);
					goto IL_0172;
				case 11:
					galgameDialoguePanel = galgameDialoguePanel2;
					num2 = 0;
					goto IL_01ea;
				case 0:
					{
						((TMP_Text)(((GalgameDialoguePanelBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(text);
						((GalgameDialoguePanel)(this)).RefreshRelation();
						return;
					}
					IL_0172:
					if (flag)
					{
						num = 1;
						break;
					}
					goto IL_018f;
					IL_01ea:
					num3 = num2;
					galgameDialoguePanel3 = galgameDialoguePanel;
					num = 6;
					break;
					IL_0129:
					num = 0;
					break;
					IL_018f:
					num = 5;
					break;
				}
			}
		}

		private string ResolveSpeakerName(DialogueText cfg, int slotID, StoryComponent storyComponent, out bool isTaffy)
		{
			string result = default;
						goto __obf_state_622_default;
			__obf_state_622_default:
				isTaffy = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				result = string.Empty;
				if (!string.IsNullOrEmpty(((DialogueText)(cfg)).SpeakerName))
				{
					goto __obf_state_622_0;
				}
				goto IL_001a;
			__obf_state_622_0:
				result = EscapeCharUtil.ToEscape((string)(((DialogueText)(cfg)).SpeakerName));
				goto IL_001a;
			__obf_state_622_1:
				{
					isTaffy = ((DialogueText)(cfg)).Speaker == (global::cfg.ip_character.IPCharacterEnum)5;
					return result;
				}
			IL_001a:
				goto __obf_state_622_1;


		}

		private unsafe void RefreshRelation()
		{
			int num = 6;
			int num3 = default;
			GlobalStoryFieldType globalStoryFieldType = default;
			StoryVariableComponent storyVariableComponent = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (GalgameDialoguePanel.TryGetRelationFieldType(out globalStoryFieldType))
					{
						num = 0;
						break;
					}
					goto IL_005d;
				case 0:
					storyVariableComponent = ((Entity)(((Entity)(YIUIComponent.Instance)).ClientScene())).GetComponent<StoryVariableComponent>();
					if (storyVariableComponent != null)
					{
						num = 4;
						break;
					}
					goto IL_005d;
				case 4:
					num3 = ((StoryVariableComponent)(storyVariableComponent)).GetVariableValue((GlobalStoryFieldType)((int)globalStoryFieldType));
					goto IL_005d;
				case 1:
					num2 = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).GalgameRelationMaxValue;
					num = ((num2 > 0) ? 2 : 5);
					break;
				default:
					if ((UnityEngine.Object)(((GalgameDialoguePanelBase)(this)).u_ComSliderSlider) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 5:
					((UnityEngine.UI.Slider)(((GalgameDialoguePanelBase)(this)).u_ComSliderSlider)).value = (1913848805);
					return;
				case 3:
					{
						((UnityEngine.UI.Slider)(((GalgameDialoguePanelBase)(this)).u_ComSliderSlider)).minValue = (1913848805);
						((UnityEngine.UI.Slider)(((GalgameDialoguePanelBase)(this)).u_ComSliderSlider)).maxValue = (num2);
						((UnityEngine.UI.Slider)(((GalgameDialoguePanelBase)(this)).u_ComSliderSlider)).value = (Mathf.Clamp((num3), (0), (num2)));
						return;
					}
					IL_005d:
					num = 3;
					break;
				}
			}
		}

		private static bool TryGetRelationFieldType(out GlobalStoryFieldType fieldType)
		{
			int num = 3;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					Log.LogError((string)("GalgameDialoguePanel 好感度字段名解析失败，常量 GalgameRelationchangeValue={0} 不是合法的 GlobalStoryFieldType"), (string)(text));
					return (byte)(0) != 0;
				case 0:
					if (Enum.TryParse<GlobalStoryFieldType>(text, out fieldType))
					{
						num = 4;
						break;
					}
					goto IL_004a;
				case 2:
					return (byte)(0) != 0;
				default:
					fieldType = (GlobalStoryFieldType)(0);
					text = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).GalgameRelationchangeValue;
					num = ((!string.IsNullOrEmpty(text)) ? 0 : 2);
					break;
				case 4:
					if (Enum.IsDefined(typeof(GlobalStoryFieldType), fieldType))
					{
						num = 1;
						break;
					}
					goto IL_004a;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_004a:
					num = 5;
					break;
				}
			}
		}

		private void RefreshChoices(List<int> selectIds, bool hideSelectedBtn)
		{
			int num2 = default;
						goto __obf_state_623_default;
			__obf_state_623_4:
				{
					bool flag = _choiceDatas.Count > 0;
					((GameObject)(((UnityEngine.Component)(((GalgameDialoguePanelBase)(this)).u_ComClickUIButton)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					if (!((GalgameDialoguePanel)(this)).EnsureChoiceItems())
					{
						return;
					}
					goto __obf_state_623_6;
				}
			__obf_state_623_3:
				_choiceDatas.Add(((DialogueText)(_dialogueTextCfg)).Choices[num2]);
				_choiceIndices.Add(num2);
				goto IL_0133;
			__obf_state_623_5:
				num2 += 1;
				goto IL_00da;
			__obf_state_623_2:
				if (!selectIds.Contains(num2))
				{
					goto IL_00bf;
				}
				goto IL_0133;
			__obf_state_623_7:
				if (num2 >= ((DialogueText)(_dialogueTextCfg)).Choices.Count)
				{
					goto IL_015e;
				}
				if (hideSelectedBtn && selectIds != null)
				{
					goto __obf_state_623_2;
				}
				goto IL_00bf;
			__obf_state_623_default:
				_choiceDatas.Clear();
				_choiceIndices.Clear();
				if (_dialogueTextCfg != null)
				{
					goto __obf_state_623_8;
				}
				goto IL_015e;
			__obf_state_623_1:
				num2 = 0;
				goto IL_00da;
			__obf_state_623_8:
				if (((DialogueText)(_dialogueTextCfg)).UI == (UIType)16)
				{
					goto __obf_state_623_1;
				}
				goto IL_015e;
			__obf_state_623_6:
				{
					((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<CDialogueChoice>)(_choiceDatas), (PooledUIElementCollection<Item_GalgameDialogue>)(_choiceItems), (Action<CDialogueChoice, Item_GalgameDialogue, int>)(new Action<CDialogueChoice, Item_GalgameDialogue, int>(SetChoiceItem)), (RectTransform)(((GalgameDialoguePanelBase)(this)).u_ComGroupYIUIMatchUIElementSlot.rectTransform), (default)))).Coroutine();
					return;
				}
			IL_00da:
				goto __obf_state_623_7;
			IL_015e:
				goto __obf_state_623_4;
			IL_0133:
				goto __obf_state_623_5;
			IL_00bf:
				goto __obf_state_623_3;


		}

		private bool EnsureChoiceItems()
		{
			int num = 3;
			YIUIAsyncObjectPoolManager yIUIAsyncObjectPoolManager = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 6:
					if (YIUIFramework.Singleton<PanelMgr>.Inst == null)
					{
						obj2 = null;
						goto IL_00b3;
					}
					num = 0;
					break;
				default:
					num = ((_choiceItems == null) ? 6 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					obj2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr;
					goto IL_00b3;
				case 4:
					yIUIAsyncObjectPoolManager = (YIUIAsyncObjectPoolManager)obj;
					num = ((yIUIAsyncObjectPoolManager != null) ? 5 : 1);
					break;
				case 2:
					return (byte)(1) != 0;
				case 5:
					{
						_choiceItems = ((YIUIAsyncObjectPoolManager)(yIUIAsyncObjectPoolManager)).CreateCollection<Item_GalgameDialogue>((UIBase)(this));
						return _choiceItems != null;
					}
					IL_00b3:
					obj = obj2;
					num = 4;
					break;
				}
			}
		}

		private void SetChoiceItem(CDialogueChoice data, Item_GalgameDialogue item, int idx)
		{
			int num = 1;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				default:
					if (idx >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					goto IL_005f;
				case 2:
					if (idx < _choiceIndices.Count)
					{
						num = 0;
						break;
					}
					goto IL_005f;
				case 0:
					num4 = _choiceIndices[idx];
					goto IL_0070;
				case 3:
					{
						int num2 = num3;
						((ETTask)(((Item_GalgameDialogue)(item)).Refresh((num2), (CDialogueChoice)(data), (Action<int, CDialogueChoice>)(new Action<int, CDialogueChoice>(OnChoiceClick))))).Coroutine();
						return;
					}
					IL_005f:
					num4 = idx;
					goto IL_0070;
					IL_0070:
					num3 = num4;
					num = 3;
					break;
				}
			}
		}

		private void OnChoiceClick(int index, CDialogueChoice choice)
		{
			((GalgameDialoguePanel)(this)).Finalize((index));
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
					if (_dialogueTextCfg == null)
					{
						return;
					}
					break;
				case 0:
					((GalgameDialoguePanel)(this)).Finalize((-1));
					return;
				}
				num = 0;
			}
		}

		private void Finalize(int index)
		{
						goto __obf_state_624_default;
			__obf_state_624_default:
				if (_dialogueTextCfg == null)
				{
					return;
				}
				goto __obf_state_624_2;
			__obf_state_624_2:
				if (index >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_624_0;
				}
				goto IL_0082;
			__obf_state_624_0:
				DialogueUtil.AddConversationRecord((((DialogueText)(_dialogueTextCfg)).GroupID), (ConversationType)(1), (index));
				goto IL_0082;
			__obf_state_624_1:
				{
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_DialogueSelectComplete
					{
						Cfg = _dialogueTextCfg,
						SelectIdx = index
					}));
					return;
				}
			IL_0082:
				goto __obf_state_624_1;


		}
	}
}
