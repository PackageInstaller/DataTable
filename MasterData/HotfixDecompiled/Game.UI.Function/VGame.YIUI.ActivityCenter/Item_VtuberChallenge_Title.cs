namespace VGame.YIUI.ActivityCenter
{
	public sealed class Item_VtuberChallenge_Title : Item_VtuberChallenge_TitleBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			public List<(string title, string content)> contentList;

			internal void <OnEventHelpAction>b__0(object popupContent)
			{
				int num = 0;
				ScrollRulesGroup scrollRulesGroup = default;
				while (true)
				{
					switch (num)
					{
					default:
						scrollRulesGroup = popupContent as ScrollRulesGroup;
						if (scrollRulesGroup == null)
						{
							return;
						}
						break;
					case 1:
						((ScrollRulesGroup)(scrollRulesGroup)).SetData((List<(string title, string content)>)(contentList));
						return;
					}
					num = 1;
				}
			}
		}

		private long m_EndTimeSec;

		private System.Action m_OnEnded;

		private EndTimeCountdown m_Countdown;

		private string m_Title;

		private static string EndedText => Lang.GetText((ExprUtility.Add((-1770427481), (1771927485))), (((byte)(0))) != 0);

		protected override void Initialize()
		{
			m_Countdown = new EndTimeCountdown(() => m_EndTimeSec, (long remainSec) =>
			{
				((TMP_Text)(((Item_VtuberChallenge_TitleBase)(this)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)(EndTimeCountdown.GetEndText((remainSec)));
			}, OnCountdownEnded);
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
			int num = 0;
			EndTimeCountdown endTimeCountdown = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((EndTimeCountdown)(endTimeCountdown)).Stop();
					return;
				}
				EndTimeCountdown countdown = m_Countdown;
				if (countdown == null)
				{
					endTimeCountdown = countdown;
					num = 1;
				}
				else
				{
					endTimeCountdown = countdown;
					num = 2;
				}
			}
		}

		protected override void OnEventHelpAction()
		{
			int num = 1;
			<>c__DisplayClass11_0 obj = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass11_0();
					text = Lang.GetText((1500054), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (text == null)
					{
						text = string.Empty;
					}
					break;
				case 0:
				{
					obj.contentList = new List<(string, string)>();
					obj.contentList.Add((string.Empty, text));
					PopupData popupData = new PopupData
					{
						Title = ActivityName.GetRuleTitle((string)(m_Title)),
						CloseOnClickBackground = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
						Style = (MessageBoxStyle)ExprUtility.Add((2018297415), (-2018297411)),
						PopupState = (CommonPopupState)2,
						ContentPrefabPath = "VGameUI/Common/Prefabs/Item/ScrollRulesGroup.prefab",
						UIType = typeof(ScrollRulesGroup),
						SetupUIAction = obj.<OnEventHelpAction>b__0
					};
					TraceRt.ViewEnter((67484904));
					UIHelper.ShowPopup((PopupData)(popupData));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 0;
			}
		}

		public void SetTitle(string title)
		{
			m_Title = title;
			((TMP_Text)(((Item_VtuberChallenge_TitleBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(title);
		}

		public void SetData(long endTimeSec, System.Action onEnded = null)
		{
			int num = 2;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TMP_Text)(((Item_VtuberChallenge_TitleBase)(this)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)(string.Empty);
					return;
				case 4:
					num2 = ExprUtility.Subtract((ExprUtility.Multiply((endTimeSec), (1000))), (TimeHelper.ServerNow()));
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 3);
					break;
				case 0:
					((TMP_Text)(((Item_VtuberChallenge_TitleBase)(this)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)(Item_VtuberChallenge_Title.EndedText);
					return;
				default:
					((EndTimeCountdown)(m_Countdown)).Stop();
					m_EndTimeSec = endTimeSec;
					m_OnEnded = onEnded;
					num = ((endTimeSec > 0) ? 4 : 1);
					break;
				case 3:
					((EndTimeCountdown)(m_Countdown)).Start((num2));
					return;
				}
			}
		}

		private void OnCountdownEnded()
		{
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action();
					return;
				}
				((TMP_Text)(((Item_VtuberChallenge_TitleBase)(this)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)(Item_VtuberChallenge_Title.EndedText);
				System.Action onEnded = m_OnEnded;
				m_OnEnded = null;
				if (onEnded == null)
				{
					action = onEnded;
					num = 0;
				}
				else
				{
					action = onEnded;
					num = 1;
				}
			}
		}
	}
}
