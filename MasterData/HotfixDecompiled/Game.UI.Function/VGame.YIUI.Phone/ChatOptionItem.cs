namespace VGame.YIUI.Phone
{
	public sealed class ChatOptionItem : ChatOptionItemBase, IUIElement<ChatOptionItemData>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnimationAsync>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChatOptionItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatOptionItem chatOptionItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 4);
					ETTask eTTask = default;
					object obj = default;
					while (true)
					{
						string text2;
						switch (num2)
						{
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							text2 = ((!chatOptionItem._isSelected) ? "UI_ChatOptionItem_Normal_Hide" : "UI_ChatOptionItem_Selected_ClickHide");
							goto IL_01ed;
						case 6:
							if (!((ChatOptionItem)(chatOptionItem)).IsReviewBlocked)
							{
								num2 = 2;
								continue;
							}
							text2 = "UI_ChatOptionItem_CanNotChoose_Hide";
							goto IL_01ed;
						case 5:
						{
							string text = (string)obj;
							eTTask = ((ETTask)(((UIAnimationAdapter)(((ChatOptionItemBase)(chatOptionItem)).u_ComChatOptionItemUIAnimationAdapter)).Play((string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00fe;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fe;
						default:
							if ((UnityEngine.Object)(((ChatOptionItemBase)(chatOptionItem)).u_ComChatOptionItemUIAnimationAdapter) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 6;
							continue;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00fe:
							num2 = 0;
							continue;
							IL_01ed:
							obj = text2;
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

		private EReviewChoiceBlockReason _reviewBlockReason;

		private bool _isSelected;

		private const string AnimNormalShow = "UI_ChatOptionItem_Normal_Show";

		private const string AnimCanNotChooseShow = "UI_ChatOptionItem_CanNotChoose_Show";

		private const string AnimSelectedClickShow = "UI_ChatOptionItem_Selected_ClickShow";

		private const string AnimNormalHide = "UI_ChatOptionItem_Normal_Hide";

		private const string AnimCanNotChooseHide = "UI_ChatOptionItem_CanNotChoose_Hide";

		private const string AnimSelectedClickHide = "UI_ChatOptionItem_Selected_ClickHide";

		public bool IsReviewBlocked => (uint)_reviewBlockReason > (uint)(0);

		public void SetData(ChatOptionItemData data, int idx)
		{
			int num = 7;
			ChatOptionItem chatOptionItem2 = default;
			EReviewChoiceBlockReason reviewBlockReason = default;
			ChatOptionItem chatOptionItem = default;
			object obj = default;
			while (true)
			{
				ChatOptionItem chatOptionItem3;
				string text;
				switch (num)
				{
				case 0:
					chatOptionItem3 = chatOptionItem2;
					text = "UI_ChatOptionItem_Normal_Show";
					goto IL_01f8;
				case 8:
					chatOptionItem3 = chatOptionItem2;
					text = "UI_ChatOptionItem_CanNotChoose_Show";
					goto IL_01f8;
				case 9:
					((ChatOptionItemBase)(this)).ApplyStateOptionStates((ChatOptionItemBase.EOptionStates)(0));
					((TMP_Text)(((ChatOptionItemBase)(this)).u_ComTxtOptionTextMeshProUGUI)).text = (string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(data.chatItemData.PhoneMsg))));
					goto IL_00b6;
				case 2:
					num = ((reviewBlockReason == (EReviewChoiceBlockReason)2) ? 6 : 9);
					break;
				case 6:
					((ChatOptionItemBase)(this)).ApplyStateOptionStates((ChatOptionItemBase.EOptionStates)(3));
					((TMP_Text)(((ChatOptionItemBase)(this)).u_ComTxtOptionTextMeshProUGUI)).text = (string)(Lang.GetText((300738), (((byte)(0))) != 0));
					goto IL_00b6;
				case 4:
					_reviewBlockReason = (EReviewChoiceBlockReason)data.ReviewBlockReason;
					_isSelected = (byte)(0) != 0;
					reviewBlockReason = _reviewBlockReason;
					num = ((reviewBlockReason == (EReviewChoiceBlockReason)(1)) ? 1 : 2);
					break;
				case 1:
					((ChatOptionItemBase)(this)).ApplyStateOptionStates((ChatOptionItemBase.EOptionStates)(2));
					((TMP_Text)(((ChatOptionItemBase)(this)).u_ComTxtOptionTextMeshProUGUI)).text = (string)(Lang.GetText((300737), (((byte)(0))) != 0));
					goto IL_00b6;
				default:
					if (data.chatItemData == null)
					{
						return;
					}
					num = 4;
					break;
				case 5:
					if (!((ChatOptionItem)(this)).IsReviewBlocked)
					{
						chatOptionItem2 = this;
						num = 0;
					}
					else
					{
						chatOptionItem2 = this;
						num = 8;
					}
					break;
				case 3:
					{
						((ChatOptionItem)(chatOptionItem)).PlayAnimation((string)(obj));
						return;
					}
					IL_01f8:
					obj = text;
					chatOptionItem = chatOptionItem3;
					num = 3;
					break;
					IL_00b6:
					num = 5;
					break;
				}
			}
		}

		public void ShowReviewBlockedTip()
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			EReviewChoiceBlockReason reviewBlockReason = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = num3;
					if (num2 == 0)
					{
						return;
					}
					num = 6;
					break;
				case 3:
					num3 = 300797;
					goto IL_0079;
				default:
					reviewBlockReason = _reviewBlockReason;
					num = ((reviewBlockReason == (EReviewChoiceBlockReason)(1)) ? 3 : 4);
					break;
				case 2:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0079;
				case 5:
					num3 = 300798;
					goto IL_0079;
				case 4:
					num = ((reviewBlockReason != (EReviewChoiceBlockReason)2) ? 2 : 5);
					break;
				case 6:
					{
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<TipsPanel, string, TipsMode>((string)(Lang.GetText((num2), (((byte)(0))) != 0)), (TipsMode)(ExprUtility.Xor((-2097817526), (-2097817525))), (EWindowOpenOption)(0)))).Coroutine();
						return;
					}
					IL_0079:
					num = 1;
					break;
				}
			}
		}

		public void RefreshSelectState(bool selected)
		{
			int num = 3;
			ChatOptionItem chatOptionItem2 = default;
			ChatOptionItem chatOptionItem3 = default;
			int num3 = default;
			while (true)
			{
				ChatOptionItem chatOptionItem;
				int num2;
				switch (num)
				{
				case 5:
					chatOptionItem = chatOptionItem2;
					num2 = 1;
					goto IL_00b8;
				case 1:
					_isSelected = selected;
					if (!selected)
					{
						chatOptionItem2 = this;
						num = 2;
					}
					else
					{
						chatOptionItem2 = this;
						num = 5;
					}
					break;
				case 4:
					((ChatOptionItem)(this)).PlayAnimation((string)("UI_ChatOptionItem_Selected_ClickShow"));
					return;
				case 0:
					((ChatOptionItemBase)(chatOptionItem3)).ApplyStateOptionStates((ChatOptionItemBase.EOptionStates)(num3));
					if (selected)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					chatOptionItem = chatOptionItem2;
					num2 = 0;
					goto IL_00b8;
				default:
					{
						if (!((ChatOptionItem)(this)).IsReviewBlocked)
						{
							num = 1;
							break;
						}
						return;
					}
					IL_00b8:
					num3 = num2;
					chatOptionItem3 = chatOptionItem;
					num = 0;
					break;
				}
			}
		}

		public void Off()
		{
			((Toggle)(((ChatOptionItemBase)(this)).u_ComBtnSelectToggle)).isOn = (((byte)(0))) != 0;
		}

		[AsyncStateMachine(typeof(<PlayHideAnimationAsync>d__14))]
		public unsafe ETTask PlayHideAnimationAsync()
		{
			<PlayHideAnimationAsync>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayAnimation(string clipName)
		{
						goto __obf_state_402_default;
			__obf_state_402_2:
				if (!string.IsNullOrEmpty(clipName))
				{
					goto __obf_state_402_1;
				}
				return;
			__obf_state_402_default:
				if (!(UnityEngine.Object)(((ChatOptionItemBase)(this)).u_ComChatOptionItemUIAnimationAdapter) == (UnityEngine.Object)(null))
				{
					goto __obf_state_402_2;
				}
				return;
			__obf_state_402_1:
				((ETTask)(((UIAnimationAdapter)(((ChatOptionItemBase)(this)).u_ComChatOptionItemUIAnimationAdapter)).Play((string)(clipName), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
				return;


		}

		protected override void Initialize()
		{
		}

		private void OnClickSelect()
		{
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
		}
	}
}
