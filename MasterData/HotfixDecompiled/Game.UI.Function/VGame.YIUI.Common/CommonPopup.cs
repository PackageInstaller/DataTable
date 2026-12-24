namespace VGame.YIUI.Common
{
	public sealed class CommonPopup : CommonPopupBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnimation>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CommonPopup <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonPopup commonPopup = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((CommonPopupBase)(commonPopup)).u_ComUIAnimationAdapter)).Play((string)("UI_CommonPopup_Hide"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0100;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0100;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0100:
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
		private struct <PlayShowAnimation>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CommonPopup <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonPopup commonPopup = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 6);
					CommonPopupState popupState = default;
					string text = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (popupState == (CommonPopupState)2)
							{
								num2 = 5;
								continue;
							}
							text = "UI_CommonPopup_MiddlePopup_Show";
							goto IL_0086;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0063;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							text = "UI_CommonPopup_SmallPopup_Show";
							goto IL_0086;
						case 5:
							text = "UI_CommonPopup_BigPopup_Show";
							goto IL_0086;
						case 3:
						{
							string text2 = text;
							eTTask = ((ETTask)(((UIAnimationAdapter)(((CommonPopupBase)(commonPopup)).u_ComUIAnimationAdapter)).Play((string)(text2), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0063;
						}
						default:
							popupState = commonPopup.popupState;
							num2 = ((popupState != CommonPopupState.SmallPopup) ? 4 : 7);
							continue;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0063:
							num2 = 2;
							continue;
							IL_0086:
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

		private System.Action OnConfirmAction;

		private System.Action OnCancelAction;

		private System.Action OnCloseAction;

		private CommonPopupState popupState;

		public Btn_Common_Popup u_UIBtn_Cancel => ((CommonPopupBase)(this)).u_UIBtn_Common_Popup_1;

		public Btn_Common_Popup u_UIBtn_Confirm => ((CommonPopupBase)(this)).u_UIBtn_Common_Popup_2;

		protected override void Initialize()
		{
			((Btn_Common_Popup)(((CommonPopup)(this)).u_UIBtn_Cancel)).SetBtnAction((UnityAction)(new UnityAction(OnCancelHandler)));
			((Btn_Common_Popup)(((CommonPopup)(this)).u_UIBtn_Confirm)).SetBtnAction((UnityAction)(new UnityAction(OnConfirmHandler)));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		private void OnCancelHandler()
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					action();
					return;
				}
				System.Action onCancelAction = OnCancelAction;
				if (onCancelAction == null)
				{
					action = onCancelAction;
					num = 1;
				}
				else
				{
					action = onCancelAction;
					num = 2;
				}
			}
		}

		private void OnConfirmHandler()
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action();
					return;
				}
				System.Action onConfirmAction = OnConfirmAction;
				if (onConfirmAction == null)
				{
					action = onConfirmAction;
					num = 2;
				}
				else
				{
					action = onConfirmAction;
					num = 1;
				}
			}
		}

		public void SetCancelBtnState(BtnPopupStyle state)
		{
			((Btn_Common_Popup)(((CommonPopup)(this)).u_UIBtn_Cancel)).SetBtnType(((int)state));
		}

		public void SetCancelTxt(string contentTxt)
		{
			((Btn_Common_Popup)(((CommonPopup)(this)).u_UIBtn_Cancel)).SetBtnText((string)(contentTxt));
		}

		public void SetConfirmBtnState(BtnPopupStyle state)
		{
			((Btn_Common_Popup)(((CommonPopup)(this)).u_UIBtn_Confirm)).SetBtnType(((int)state));
		}

		public void SetConfirmTxt(string contentTxt)
		{
			((Btn_Common_Popup)(((CommonPopup)(this)).u_UIBtn_Confirm)).SetBtnText((string)(contentTxt));
		}

		public void SetConfirmName(string contentTxt)
		{
			((Btn_Common_Popup)(((CommonPopup)(this)).u_UIBtn_Confirm)).SetBtnName((string)(contentTxt));
		}

		public void SetCancelName(string contentTxt)
		{
			((Btn_Common_Popup)(((CommonPopup)(this)).u_UIBtn_Cancel)).SetBtnName((string)(contentTxt));
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			((Btn_Common_Popup)(((CommonPopup)(this)).u_UIBtn_Confirm)).RemoveAllBtnActions();
			((Btn_Common_Popup)(((CommonPopup)(this)).u_UIBtn_Cancel)).RemoveAllBtnActions();
		}

		protected override void OnEventCloseAction()
		{
			int num = 3;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					action();
					return;
				case 4:
					return;
				case 0:
				{
					System.Action onCloseAction = OnCloseAction;
					if (onCloseAction == null)
					{
						action = onCloseAction;
						num = 4;
					}
					else
					{
						action = onCloseAction;
						num = 2;
					}
					break;
				}
				default:
					num = ((OnCloseAction == null) ? 1 : 0);
					break;
				case 1:
					((CommonPopup)(this)).OnCancelHandler();
					return;
				}
			}
		}

		public void SetData(PopupDataBase p1)
		{
			popupState = p1.PopupState;
			((UIStateBinder)(((CommonPopupBase)(this)).u_ComPopupHeight)).ApplyState(((int)p1.PopupState));
			bool flag = ((uint)p1.Style & (uint)(1)) == (uint)(1);
			bool flag2 = ExprUtility.And(((int)p1.Style), (2)) == 2;
			((GameObject)(((UnityEngine.Component)(((CommonPopupBase)(this)).u_ComGameObjectYIUIPrefabSlot)).gameObject)).Active(((flag2 ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CommonPopupBase)(this)).u_ComGameObject_1YIUIPrefabSlot)).gameObject)).Active(((flag ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((CommonPopup)(this)).u_UIBtn_Cancel.OwnerGameObject)).Active(((flag2 ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((CommonPopup)(this)).u_UIBtn_Confirm.OwnerGameObject)).Active(((flag ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CommonPopupBase)(this)).u_ComBtn_CloseUIButton)).gameObject)).Active((((ExprUtility.And(((int)p1.Style), (4)) == 4) ? ((byte)1) : ((byte)0))) != 0);
			((Btn_Common_Popup)(((CommonPopup)(this)).u_UIBtn_Cancel)).SetBtnName((string)(p1.CancelLabel));
			((Btn_Common_Popup)(((CommonPopup)(this)).u_UIBtn_Confirm)).SetBtnName((string)(p1.OkLabel));
			((Btn_Common_Popup)(((CommonPopup)(this)).u_UIBtn_Confirm)).SetBtnAudio((p1.ConfirmBtnAudioId));
			((Btn_Common_Popup)(((CommonPopup)(this)).u_UIBtn_Confirm)).SetBtnText((string)(p1.OkLabelRight));
			((TMP_Text)(((CommonPopupBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(p1.Title);
		}

		[AsyncStateMachine(typeof(<PlayShowAnimation>d__23))]
		public unsafe ETTask PlayShowAnimation()
		{
			<PlayShowAnimation>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetCancelBtnInteractable(bool interactable)
		{
			((Btn_Common_Popup)(((CommonPopup)(this)).u_UIBtn_Cancel)).SetBtnInteractable(((interactable ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetConfirmBtnInteractable(bool interactable)
		{
			((Btn_Common_Popup)(((CommonPopup)(this)).u_UIBtn_Confirm)).SetBtnInteractable(((interactable ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__26))]
		public unsafe ETTask PlayHideAnimation()
		{
			<PlayHideAnimation>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetOnConfirmAction(System.Action action)
		{
			OnConfirmAction = action;
		}

		public void SetOnCancelAction(System.Action action)
		{
			OnCancelAction = action;
		}

		public void SetOnCloseAction(System.Action action)
		{
			OnCloseAction = action;
		}

		public void SetBackgroundClose(System.Action onClick)
		{
			int num = 1;
			UIButton uIButton = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UnityEngine.Events.UnityEvent)(((Button)(uIButton)).onClick)).AddListener((UnityAction)(new UnityAction(onClick.Invoke)));
					return;
				}
				uIButton = ((CommonPopupBase)(this)).u_ComBtn_BackgroundCloseUIButton;
				((UnityEventBase)(((Button)(uIButton)).onClick)).RemoveAllListeners();
				((GameObject)(((UnityEngine.Component)(uIButton)).gameObject)).SetActive((((onClick != null) ? ((byte)1) : ((byte)0))) != 0);
				if (onClick != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
