namespace VGame.YIUI.MonoUI.Phone
{
	public class ChatOptionItem_Mono : VGameMonoUIBase
	{
		public enum EOptionStates
		{
			Normal,
			Selected,
			NeverChosen,
			CanNotChoose
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnimationAsync>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChatOptionItem_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatOptionItem_Mono chatOptionItem_Mono = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 5);
					ETTask eTTask = default;
					object obj = default;
					while (true)
					{
						string text2;
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							if (!((ChatOptionItem_Mono)(chatOptionItem_Mono)).IsReviewBlocked)
							{
								num2 = 1;
								continue;
							}
							text2 = "UI_ChatOptionItem_CanNotChoose_Hide";
							goto IL_01d7;
						case 1:
							text2 = ((!chatOptionItem_Mono._isSelected) ? "UI_ChatOptionItem_Normal_Hide" : "UI_ChatOptionItem_Selected_ClickHide");
							goto IL_01d7;
						default:
							if (!(UnityEngine.Object)(chatOptionItem_Mono.u_ComChatOptionItemUIAnimationAdapter) == (UnityEngine.Object)(null))
							{
								num2 = 3;
								continue;
							}
							break;
						case 2:
						{
							string text = (string)obj;
							eTTask = ((ETTask)(((UIAnimationAdapter)(chatOptionItem_Mono.u_ComChatOptionItemUIAnimationAdapter)).Play((string)(text), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00d6;
						}
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d6;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d6:
							num2 = 0;
							continue;
							IL_01d7:
							obj = text2;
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

		public const string ResPath = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatOptionItem_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "ChatOptionItem";

		public UIAnimationAdapter u_ComChatOptionItemUIAnimationAdapter;

		public UIStateBinder u_ComOptionStates;

		public TextMeshProUGUI u_ComTxtOptionTextMeshProUGUI;

		public Toggle u_ComBtnSelectToggle;

		public VerticalLayoutGroup OpVerticalLayoutGroup;

		public RectTransform OpRect;

		private EReviewChoiceBlockReason _reviewBlockReason;

		private bool _isSelected;

		private const string AnimNormalShow = "UI_ChatOptionItem_Normal_Show";

		private const string AnimCanNotChooseShow = "UI_ChatOptionItem_CanNotChoose_Show";

		private const string AnimSelectedClickShow = "UI_ChatOptionItem_Selected_ClickShow";

		private const string AnimNormalHide = "UI_ChatOptionItem_Normal_Hide";

		private const string AnimCanNotChooseHide = "UI_ChatOptionItem_CanNotChoose_Hide";

		private const string AnimSelectedClickHide = "UI_ChatOptionItem_Selected_ClickHide";

		private const string OptionEllipsis = "......";

		public bool IsReviewBlocked => (uint)_reviewBlockReason > (uint)(0);

		public string FullText { get; private set; } = string.Empty;

		public override void GetDependentRes(List<string> lstRes)
		{
		}

		public virtual void ApplyStateOptionStates(EOptionStates stateEnum)
		{
			((UIStateBinder)(u_ComOptionStates)).ApplyState(((int)stateEnum));
		}

		public void SetData(ChatOptionItemData data, int idx)
		{
			int num = 1;
			ChatOptionItem_Mono chatOptionItem_Mono2 = default;
			EReviewChoiceBlockReason reviewBlockReason = default;
			ChatOptionItem_Mono chatOptionItem_Mono = default;
			object obj = default;
			while (true)
			{
				ChatOptionItem_Mono chatOptionItem_Mono3;
				string text;
				switch (num)
				{
				case 2:
					((ChatOptionItem_Mono)(this)).ApplyStateOptionStates((ChatOptionItem_Mono.EOptionStates)(2));
					((ChatOptionItem_Mono)(this)).SetOptionText((string)(Lang.GetText((300737), (((byte)(0))) != 0)));
					goto IL_0138;
				default:
					if (data.chatItemData == null)
					{
						return;
					}
					num = 5;
					break;
				case 9:
					chatOptionItem_Mono3 = chatOptionItem_Mono2;
					text = "UI_ChatOptionItem_CanNotChoose_Show";
					goto IL_0230;
				case 11:
					reviewBlockReason = _reviewBlockReason;
					num = ((reviewBlockReason != (EReviewChoiceBlockReason)ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 2);
					break;
				case 4:
					chatOptionItem_Mono3 = chatOptionItem_Mono2;
					text = "UI_ChatOptionItem_Normal_Show";
					goto IL_0230;
				case 8:
					((ChatOptionItem_Mono)(this)).ApplyStateOptionStates((ChatOptionItem_Mono.EOptionStates)(3));
					((ChatOptionItem_Mono)(this)).SetOptionText((string)(Lang.GetText((300738), (((byte)(0))) != 0)));
					goto IL_0138;
				case 5:
					_reviewBlockReason = (EReviewChoiceBlockReason)data.ReviewBlockReason;
					_isSelected = (byte)(0) != 0;
					if ((UnityEngine.Object)(u_ComTxtOptionTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0183;
				case 6:
					((ChatOptionItem_Mono)(this)).ApplyStateOptionStates((ChatOptionItem_Mono.EOptionStates)(0));
					((ChatOptionItem_Mono)(this)).SetOptionText((string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(data.chatItemData.PhoneMsg)))));
					goto IL_0138;
				case 7:
					((TMP_Text)(u_ComTxtOptionTextMeshProUGUI)).enableWordWrapping = (((byte)(0))) != 0;
					goto IL_0183;
				case 0:
					num = ((reviewBlockReason == (EReviewChoiceBlockReason)2) ? 8 : 6);
					break;
				case 10:
					if (!((ChatOptionItem_Mono)(this)).IsReviewBlocked)
					{
						chatOptionItem_Mono2 = this;
						num = 4;
					}
					else
					{
						chatOptionItem_Mono2 = this;
						num = 9;
					}
					break;
				case 3:
					{
						((ChatOptionItem_Mono)(chatOptionItem_Mono)).PlayAnimation((string)(obj));
						return;
					}
					IL_0138:
					num = 10;
					break;
					IL_0230:
					obj = text;
					chatOptionItem_Mono = chatOptionItem_Mono3;
					num = 3;
					break;
					IL_0183:
					num = 11;
					break;
				}
			}
		}

		private void SetOptionText(string text)
		{
			int num = 1;
			ChatOptionItem_Mono chatOptionItem_Mono2 = default;
			object obj = default;
			while (true)
			{
				ChatOptionItem_Mono chatOptionItem_Mono;
				string text2;
				switch (num)
				{
				case 3:
					((ChatOptionItem_Mono)(chatOptionItem_Mono2)).FullText = (string)(obj);
					if ((UnityEngine.Object)(u_ComTxtOptionTextMeshProUGUI) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 0:
					chatOptionItem_Mono = chatOptionItem_Mono2;
					text2 = string.Empty;
					goto IL_006b;
				default:
					chatOptionItem_Mono = this;
					text2 = text;
					if (text2 == null)
					{
						obj = text2;
						chatOptionItem_Mono2 = chatOptionItem_Mono;
						num = 0;
						break;
					}
					goto IL_006b;
				case 2:
					{
						((TMP_Text)(u_ComTxtOptionTextMeshProUGUI)).text = (string)(((ChatOptionItem_Mono)(this)).TruncateToSingleLine((string)(((ChatOptionItem_Mono)(this)).FullText)));
						return;
					}
					IL_006b:
					obj = text2;
					chatOptionItem_Mono2 = chatOptionItem_Mono;
					num = 3;
					break;
				}
			}
		}

		private unsafe string TruncateToSingleLine(string text)
		{
			int num = 12;
			int num2 = default;
			int num4 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			float num6 = default;
			int num3 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = num4;
					goto IL_02e3;
				case 7:
					if (!(((TMP_Text)(textMeshProUGUI)).GetPreferredValues((string)(text), (1913848805), (1913848805)).x <= num6))
					{
						num = 0;
						break;
					}
					return text;
				case 14:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0197;
				case 3:
					num = ((num2 >= num3) ? 6 : 11);
					break;
				case 11:
					num4 = ExprUtility.ShiftRight((num2 + num3 + (1)), (1));
					num = ((!(((TMP_Text)(textMeshProUGUI)).GetPreferredValues((string)(text.Substring(0, num4)), (1913848805), (1913848805)).x <= num5)) ? 10 : 1);
					break;
				case 10:
					num3 = num4 - (1);
					goto IL_02e3;
				case 4:
					return text.Substring(ExprUtility.Multiply((-1691519837), (0)), num2) + "......";
				case 2:
					num2 = 0;
					num3 = text.Length;
					goto IL_02e3;
				case 13:
				{
					textMeshProUGUI = u_ComTxtOptionTextMeshProUGUI;
					Rect rect = ((RectTransform)(OpRect)).rect;
					num6 = ((Rect*)((nint)(&rect)))->width - (float)((RectOffset)(((LayoutGroup)(OpVerticalLayoutGroup)).padding)).left - (float)((RectOffset)(((LayoutGroup)(OpVerticalLayoutGroup)).padding)).right - ((TMP_Text)(textMeshProUGUI)).margin.x - ((TMP_Text)(textMeshProUGUI)).margin.z;
					if (num6 <= 1913848805)
					{
						return text;
					}
					num = 7;
					break;
				}
				case 8:
					if (num2 > 0)
					{
						num = 4;
						break;
					}
					return "......";
				case 0:
					num5 = num6 - ((TMP_Text)(textMeshProUGUI)).GetPreferredValues((string)("......"), (1913848805), (1913848805)).x;
					if (!(num5 <= 1913848805))
					{
						num = 2;
						break;
					}
					return "......";
				case 5:
					if (num2 < text.Length)
					{
						num = 9;
						break;
					}
					goto IL_0197;
				default:
					if (string.IsNullOrEmpty(text))
					{
						return string.Empty;
					}
					num = 13;
					break;
				case 9:
					if (char.IsHighSurrogate(text[num2 - (1)]))
					{
						num = 14;
						break;
					}
					goto IL_0197;
				case 6:
					{
						if (num2 > 0)
						{
							num = 5;
							break;
						}
						goto IL_0197;
					}
					IL_0197:
					num = 8;
					break;
					IL_02e3:
					num = 3;
					break;
				}
			}
		}

		public void ShowReviewBlockedTip()
		{
			int num = 1;
			EReviewChoiceBlockReason reviewBlockReason = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((reviewBlockReason == (EReviewChoiceBlockReason)2) ? 0 : 5);
					break;
				case 5:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_002d;
				case 6:
					num2 = num3;
					if (num2 == 0)
					{
						return;
					}
					num = 4;
					break;
				case 2:
					num3 = ExprUtility.Multiply((1854906279), (1286359227));
					goto IL_002d;
				case 0:
					num3 = 300798;
					goto IL_002d;
				default:
					reviewBlockReason = _reviewBlockReason;
					num = ((reviewBlockReason != (EReviewChoiceBlockReason)ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 2);
					break;
				case 4:
					{
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<TipsPanel, string, TipsMode>((string)(Lang.GetText((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (TipsMode)(1), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
						return;
					}
					IL_002d:
					num = 6;
					break;
				}
			}
		}

		public void RefreshSelectState(bool selected)
		{
			int num = 5;
			ChatOptionItem_Mono chatOptionItem_Mono2 = default;
			ChatOptionItem_Mono chatOptionItem_Mono3 = default;
			int num3 = default;
			while (true)
			{
				ChatOptionItem_Mono chatOptionItem_Mono;
				int num2;
				switch (num)
				{
				case 3:
					chatOptionItem_Mono = chatOptionItem_Mono2;
					num2 = 1;
					goto IL_00b2;
				case 2:
					_isSelected = selected;
					if (!selected)
					{
						chatOptionItem_Mono2 = this;
						num = 0;
					}
					else
					{
						chatOptionItem_Mono2 = this;
						num = 3;
					}
					break;
				case 1:
					((ChatOptionItem_Mono)(chatOptionItem_Mono3)).ApplyStateOptionStates((ChatOptionItem_Mono.EOptionStates)(num3));
					if (selected)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					((ChatOptionItem_Mono)(this)).PlayAnimation((string)("UI_ChatOptionItem_Selected_ClickShow"));
					return;
				case 0:
					chatOptionItem_Mono = chatOptionItem_Mono2;
					num2 = 0;
					goto IL_00b2;
				default:
					{
						if (!((ChatOptionItem_Mono)(this)).IsReviewBlocked)
						{
							num = 2;
							break;
						}
						return;
					}
					IL_00b2:
					num3 = num2;
					chatOptionItem_Mono3 = chatOptionItem_Mono;
					num = 1;
					break;
				}
			}
		}

		public void Off()
		{
			((Toggle)(u_ComBtnSelectToggle)).isOn = (((byte)(0))) != 0;
		}

		[AsyncStateMachine(typeof(<PlayHideAnimationAsync>d__33))]
		public unsafe ETTask PlayHideAnimationAsync()
		{
			<PlayHideAnimationAsync>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayAnimation(string clipName)
		{
						goto __obf_state_1159_default;
			__obf_state_1159_default:
				if (!(UnityEngine.Object)(u_ComChatOptionItemUIAnimationAdapter) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1159_2;
				}
				return;
			__obf_state_1159_2:
				if (string.IsNullOrEmpty(clipName))
				{
					return;
				}
				goto __obf_state_1159_0;
			__obf_state_1159_0:
				((ETTask)(((UIAnimationAdapter)(u_ComChatOptionItemUIAnimationAdapter)).Play((string)(clipName), (((byte)(0))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
				return;


		}

		protected override void Initialize()
		{
		}
	}
}
