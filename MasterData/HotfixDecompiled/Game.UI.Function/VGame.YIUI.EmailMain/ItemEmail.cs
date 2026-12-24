namespace VGame.YIUI.EmailMain
{
	public sealed class ItemEmail : ItemEmailBase
	{
		private MailData _mailData;

		private bool _isSelected;

		private Action<ItemEmail> _onClickCallback;

		private const int BG_STATE_UNREAD = 2;

		private const int BG_STATE_READ = 1;

		private const int BG_STATE_SELECTED = 0;

		private const int ICON_STATE_UNREAD = 1;

		private const int ICON_STATE_READ = 0;

		protected override void Initialize()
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

		protected override void OnEventSelectAction()
		{
		}

		public MailData GetMailData()
		{
			return _mailData;
		}

		public void SetClickCallback(Action<ItemEmail> callback)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnityEventBase)(((Button)(((ItemEmailBase)(this)).u_ComEmail_NodeUIButton)).onClick)).RemoveAllListeners();
					((UnityEngine.Events.UnityEvent)(((Button)(((ItemEmailBase)(this)).u_ComEmail_NodeUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEmailItemClick)));
					return;
				}
				_onClickCallback = callback;
				if ((UnityEngine.Object)(((ItemEmailBase)(this)).u_ComEmail_NodeUIButton) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnEmailItemClick()
		{
			int num = 2;
			Action<ItemEmail> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(this);
					return;
				}
				Action<ItemEmail> onClickCallback = _onClickCallback;
				if (onClickCallback == null)
				{
					action = onClickCallback;
					num = 0;
				}
				else
				{
					action = onClickCallback;
					num = 1;
				}
			}
		}

		public void UpdateMailData(MailData mail, bool select)
		{
			if (mail != null)
			{
				switch (0)
				{
				}
				_mailData = mail;
				_isSelected = select;
				((ItemEmail)(this)).SetupMailItemUI((MailData)(mail), ((select ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		private void SetupMailItemUI(MailData mail, bool select)
		{
			int num = 7;
			IconCollect iconCollect4 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			IconCollect iconCollect2 = default;
			IconCollect_1 iconCollect_ = default;
			IconCollect_1 iconCollect_3 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 9:
				{
					IconCollect iconCollect3 = ((ItemEmailBase)(this)).u_UIIconCollect;
					if (iconCollect3 == null)
					{
						iconCollect4 = iconCollect3;
						num = 12;
					}
					else
					{
						iconCollect4 = iconCollect3;
						num = 13;
					}
					break;
				}
				default:
					if ((UnityEngine.Object)(((ItemEmailBase)(this)).u_ComTitleTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_024a;
				case 12:
				case 21:
					num = 16;
					break;
				case 1:
					((TMP_Text)(((ItemEmailBase)(this)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)(((ItemEmail)(this)).ConvertTimestampToDisplayFormat((((MailData)(mail)).SendTime)));
					goto IL_00ac;
				case 2:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
					goto IL_024a;
				case 13:
					((UIBase)(iconCollect4)).SetActive((((byte)(1))) != 0);
					goto case 12;
				case 18:
				{
					IconCollect iconCollect = ((ItemEmailBase)(this)).u_UIIconCollect;
					if (iconCollect == null)
					{
						iconCollect2 = iconCollect;
						num = 21;
					}
					else
					{
						iconCollect2 = iconCollect;
						num = 14;
					}
					break;
				}
				case 19:
				{
					IconCollect_1 iconCollect_4 = ((ItemEmailBase)(this)).u_UIIconCollect_1;
					if (iconCollect_4 == null)
					{
						iconCollect_ = iconCollect_4;
						num = 20;
					}
					else
					{
						iconCollect_ = iconCollect_4;
						num = 15;
					}
					break;
				}
				case 3:
					textMeshProUGUI2 = textMeshProUGUI;
					text = Lang.GetText((300039), (((byte)(0))) != 0);
					goto IL_030a;
				case 17:
					((UIBase)(iconCollect_3)).SetActive((((byte)(0))) != 0);
					goto case 11;
				case 5:
					if ((UnityEngine.Object)(((ItemEmailBase)(this)).u_ComTxt_TimeTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00ac;
				case 4:
					textMeshProUGUI2 = ((ItemEmailBase)(this)).u_ComTitleTextMeshProUGUI;
					text = ((MailData)(mail)).Title;
					if (text == null)
					{
						obj = text;
						textMeshProUGUI = textMeshProUGUI2;
						num = 3;
						break;
					}
					goto IL_030a;
				case 11:
					num = 9;
					break;
				case 14:
					((UIBase)(iconCollect2)).SetActive((((byte)(0))) != 0);
					goto case 12;
				case 8:
					((ItemEmail)(this)).UpdateBgState((MailData)(mail), ((select ? ((byte)1) : ((byte)0))) != 0);
					((ItemEmail)(this)).UpdateIconState((MailData)(mail));
					num = ((((MailData)(mail)).IsCollected == (1)) ? 19 : 0);
					break;
				case 0:
				{
					IconCollect_1 iconCollect_2 = ((ItemEmailBase)(this)).u_UIIconCollect_1;
					if (iconCollect_2 == null)
					{
						iconCollect_3 = iconCollect_2;
						num = 11;
					}
					else
					{
						iconCollect_3 = iconCollect_2;
						num = 17;
					}
					break;
				}
				case 20:
					num = 18;
					break;
				case 10:
					if ((UnityEngine.Object)(((ItemEmailBase)(this)).u_ComTxt_1TextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_01d7;
				case 15:
					((UIBase)(iconCollect_)).SetActive((((byte)(1))) != 0);
					goto case 20;
				case 6:
					((TMP_Text)(((ItemEmailBase)(this)).u_ComTxt_1TextMeshProUGUI)).text = (string)(((MailData)(mail)).Src);
					goto IL_01d7;
				case 16:
					{
						((ItemEmail)(this)).UpdateExpiredIcon((MailData)(mail));
						return;
					}
					IL_01d7:
					num = 5;
					break;
					IL_024a:
					num = 10;
					break;
					IL_00ac:
					num = 8;
					break;
					IL_030a:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 2;
					break;
				}
			}
		}

		private void UpdateBgState(MailData mail, bool select)
		{
			int num = 3;
			int num2;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = 2;
					break;
				case 0:
					num = ((((MailData)(mail)).ReadStatus != 0) ? 1 : 4);
					continue;
				case 2:
					num2 = 0;
					break;
				default:
					if ((UnityEngine.Object)(((ItemEmailBase)(this)).u_ComBgstateswitching) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = ((!select) ? 0 : 2);
					continue;
				case 1:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				break;
			}
			try
			{
				switch (0)
				{
				}
				((UIStateBinder)(((ItemEmailBase)(this)).u_ComBgstateswitching)).ApplyState((num2));
			}
			catch (NullReferenceException)
			{
				switch (0)
				{
				}
				Log.Warning((string)("[ItemEmail] u_ComBgstateswitching 配置异常，请检查预制体中的 Image 引用"));
			}
		}

		private void UpdateIconState(MailData mail)
		{
			int num = 3;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((ItemEmailBase)(this)).u_ComIconstyleswitching) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 4:
					num4 = 0;
					goto IL_0086;
				case 1:
					num = ((((MailData)(mail)).ReadStatus == 0) ? 0 : 4);
					break;
				case 0:
					num4 = 1;
					goto IL_0086;
				case 2:
					{
						int num2 = num3;
						try
						{
							switch (0)
							{
							}
							((UIStateBinder)(((ItemEmailBase)(this)).u_ComIconstyleswitching)).ApplyState((num2));
							return;
						}
						catch (NullReferenceException)
						{
							switch (0)
							{
							}
							Log.Warning((string)("[ItemEmail] u_ComIconstyleswitching 配置异常，请检查预制体中的引用"));
							return;
						}
					}
					IL_0086:
					num3 = num4;
					num = 2;
					break;
				}
			}
		}

		private void UpdateExpiredIcon(MailData mail)
		{
			bool flag = default;
						goto __obf_state_639_default;
			__obf_state_639_0:
				flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				if (((MailData)(mail)).SendTime > 0)
				{
					goto __obf_state_639_3;
				}
				goto IL_0056;
			__obf_state_639_3:
				{
					DateTime dateTime = TimeZoneInfo.ConvertTime(new DateTime(1970, 1, 1, 0, 0, 0, (DateTimeKind)ExprUtility.Xor((-2097817526), (-2097817525))), TimeZoneInfo.Local).AddSeconds(((MailData)(mail)).SendTime).AddDays(1457212432);
					flag = DateTime.Now >= dateTime;
					goto IL_0056;
				}
			__obf_state_639_default:
				if ((UnityEngine.Object)(((ItemEmailBase)(this)).u_ComIcon_TimeRectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_639_0;
			__obf_state_639_1:
				{
					((GameObject)(((UnityEngine.Component)(((ItemEmailBase)(this)).u_ComIcon_TimeRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_0056:
				goto __obf_state_639_1;


		}

		private string ConvertTimestampToDisplayFormat(long timestamp)
		{
			int num = 3;
			DateTime dateTime = default;
			DateTime date = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (timestamp > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					return "";
				case 0:
					if (!(dateTime.Date == date.AddDays(2059825081)))
					{
						num = 4;
						break;
					}
					return "昨天";
				case 2:
					return "今天 " + dateTime.ToString("HH:mm");
				case 1:
					dateTime = TimeZoneInfo.ConvertTime(new DateTime(1970, ExprUtility.Xor((-2097817526), (-2097817525)), 1, ExprUtility.Multiply((-1691519837), (0)), 0, ExprUtility.Multiply((-1691519837), (0)), (DateTimeKind)(1)), TimeZoneInfo.Local).AddSeconds(timestamp);
					date = DateTime.Now.Date;
					num = ((dateTime.Date == date) ? 2 : 0);
					break;
				case 4:
					return dateTime.ToString("MM-dd");
				}
			}
		}
	}
}
