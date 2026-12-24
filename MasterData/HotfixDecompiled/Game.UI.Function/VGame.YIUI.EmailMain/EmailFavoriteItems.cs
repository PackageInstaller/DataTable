namespace VGame.YIUI.EmailMain
{
	public sealed class EmailFavoriteItems : EmailFavoriteItemsBase
	{
		private MailData _mailData;

		private bool _isSelected;

		private Action<EmailFavoriteItems> _onClickCallback;

		private const int SELECT_STATE_SELECTED = 0;

		private const int SELECT_STATE_READ = 1;

		private const int SELECT_STATE_UNREAD = 2;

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

		public void SetClickCallback(Action<EmailFavoriteItems> callback)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnityEventBase)(((Button)(((EmailFavoriteItemsBase)(this)).u_ComEmail_NodeUIButton)).onClick)).RemoveAllListeners();
					((UnityEngine.Events.UnityEvent)(((Button)(((EmailFavoriteItemsBase)(this)).u_ComEmail_NodeUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEmailItemClick)));
					return;
				}
				_onClickCallback = callback;
				if ((UnityEngine.Object)(((EmailFavoriteItemsBase)(this)).u_ComEmail_NodeUIButton) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnEmailItemClick()
		{
			int num = 0;
			Action<EmailFavoriteItems> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action(this);
					return;
				}
				Action<EmailFavoriteItems> onClickCallback = _onClickCallback;
				if (onClickCallback == null)
				{
					action = onClickCallback;
					num = 2;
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
				((EmailFavoriteItems)(this)).SetupMailItemUI((MailData)(mail), ((select ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		private void SetupMailItemUI(MailData mail, bool select)
		{
			int num = 6;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 0:
					textMeshProUGUI2 = textMeshProUGUI;
					text = "无标题";
					goto IL_016e;
				case 5:
					if ((UnityEngine.Object)(((EmailFavoriteItemsBase)(this)).u_ComTxt_TimeTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0135;
				case 1:
					textMeshProUGUI2 = ((EmailFavoriteItemsBase)(this)).u_ComTxt_SelectTextMeshProUGUI;
					text = ((MailData)(mail)).Title;
					if (text == null)
					{
						obj = text;
						textMeshProUGUI = textMeshProUGUI2;
						num = 0;
						break;
					}
					goto IL_016e;
				case 8:
					if ((UnityEngine.Object)(((EmailFavoriteItemsBase)(this)).u_ComTxt_1TextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0062;
				default:
					if ((UnityEngine.Object)(((EmailFavoriteItemsBase)(this)).u_ComTxt_SelectTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_014b;
				case 4:
					((TMP_Text)(((EmailFavoriteItemsBase)(this)).u_ComTxt_1TextMeshProUGUI)).text = (string)(((MailData)(mail)).Src);
					goto IL_0062;
				case 3:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
					goto IL_014b;
				case 7:
					((TMP_Text)(((EmailFavoriteItemsBase)(this)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)(((EmailFavoriteItems)(this)).ConvertTimestampToDisplayFormat((((MailData)(mail)).SendTime)));
					goto IL_0135;
				case 2:
					{
						((EmailFavoriteItems)(this)).UpdateSelectState((MailData)(mail), ((select ? ((byte)1) : ((byte)0))) != 0);
						((EmailFavoriteItems)(this)).UpdateIconState((MailData)(mail));
						((EmailFavoriteItems)(this)).UpdateExpiredIcon((MailData)(mail));
						return;
					}
					IL_016e:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 3;
					break;
					IL_014b:
					num = 8;
					break;
					IL_0135:
					num = 2;
					break;
					IL_0062:
					num = 5;
					break;
				}
			}
		}

		private void UpdateSelectState(MailData mail, bool select)
		{
			int num = 1;
			int num2;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = 1;
					break;
				case 0:
					num2 = 2;
					break;
				case 4:
					num = ((((MailData)(mail)).ReadStatus == 0) ? 0 : 3);
					continue;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				default:
					if ((UnityEngine.Object)(((EmailFavoriteItemsBase)(this)).u_ComSelectstateswitching) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = (select ? 2 : 4);
					continue;
				}
				break;
			}
			try
			{
				switch (0)
				{
				}
				((UIStateBinder)(((EmailFavoriteItemsBase)(this)).u_ComSelectstateswitching)).ApplyState((num2));
			}
			catch (NullReferenceException)
			{
				switch (0)
				{
				}
				Log.Warning((string)("[EmailFavoriteItems] u_ComSelectstateswitching 配置异常，请检查预制体中的引用"));
			}
		}

		private void UpdateIconState(MailData mail)
		{
			int num = 1;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 3:
					num = ((((MailData)(mail)).ReadStatus != 0) ? 4 : 2);
					break;
				case 2:
					num4 = 1;
					goto IL_008f;
				case 4:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008f;
				default:
					if ((UnityEngine.Object)(((EmailFavoriteItemsBase)(this)).u_ComIcontypeswitching) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 0:
					{
						int num2 = num3;
						try
						{
							switch (0)
							{
							}
							((UIStateBinder)(((EmailFavoriteItemsBase)(this)).u_ComIcontypeswitching)).ApplyState((num2));
							return;
						}
						catch (NullReferenceException)
						{
							switch (0)
							{
							}
							Log.Warning((string)("[EmailFavoriteItems] u_ComIcontypeswitching 配置异常，请检查预制体中的引用"));
							return;
						}
					}
					IL_008f:
					num3 = num4;
					num = 0;
					break;
				}
			}
		}

		private void UpdateExpiredIcon(MailData mail)
		{
			bool flag = default;
						goto __obf_state_634_default;
			__obf_state_634_default:
				if (!(UnityEngine.Object)(((EmailFavoriteItemsBase)(this)).u_ComIcon_TimeRectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_634_1;
				}
				return;
			__obf_state_634_1:
				flag = (byte)(0) != 0;
				if (((MailData)(mail)).SendTime > 0)
				{
					goto __obf_state_634_2;
				}
				goto IL_0020;
			__obf_state_634_2:
				{
					DateTime dateTime = TimeZoneInfo.ConvertTime(new DateTime(1970, 1, 1, 0, ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((-1691519837), (0)), (DateTimeKind)(1)), TimeZoneInfo.Local).AddSeconds(((MailData)(mail)).SendTime).AddDays(1457212432);
					flag = DateTime.Now >= dateTime;
					goto IL_0020;
				}
			__obf_state_634_3:
				{
					((GameObject)(((UnityEngine.Component)(((EmailFavoriteItemsBase)(this)).u_ComIcon_TimeRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_0020:
				goto __obf_state_634_3;


		}

		private string ConvertTimestampToDisplayFormat(long timestamp)
		{
			int num = 1;
			DateTime dateTime = default;
			DateTime date = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (timestamp > 0)
					{
						num = 0;
						break;
					}
					return "";
				case 0:
					dateTime = TimeZoneInfo.ConvertTime(new DateTime(1970, 1, ExprUtility.Xor((-2097817526), (-2097817525)), 0, ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((-1691519837), (0)), (DateTimeKind)(1)), TimeZoneInfo.Local).AddSeconds(timestamp);
					date = DateTime.Now.Date;
					num = ((dateTime.Date == date) ? 2 : 4);
					break;
				case 4:
					if (dateTime.Date == date.AddDays(2059825081))
					{
						return "昨天";
					}
					num = 3;
					break;
				case 2:
					return "今天 " + dateTime.ToString("HH:mm");
				case 3:
					return dateTime.ToString("MM-dd");
				}
			}
		}
	}
}
