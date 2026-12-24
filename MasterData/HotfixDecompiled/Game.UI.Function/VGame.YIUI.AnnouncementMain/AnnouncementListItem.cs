namespace VGame.YIUI.AnnouncementMain
{
	public sealed class AnnouncementListItem : AnnouncementListItemBase
	{
		private NoticeData _data;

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

		protected override void OnEventNoticeMainListItemClickAction()
		{
		}

		public void UpdateItem(NoticeData data, bool selected)
		{
			int num = 3;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI6 = default;
			object obj4 = default;
			object obj = default;
			TextMeshProUGUI textMeshProUGUI = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI5;
				object obj3;
				TextMeshProUGUI textMeshProUGUI4;
				object obj2;
				switch (num)
				{
				case 2:
					textMeshProUGUI5 = textMeshProUGUI3;
					obj3 = null;
					goto IL_007c;
				case 1:
					textMeshProUGUI4 = textMeshProUGUI6;
					obj2 = obj4;
					if (obj2 == null)
					{
						obj = obj2;
						textMeshProUGUI = textMeshProUGUI4;
						num = 4;
						break;
					}
					goto IL_0095;
				case 5:
					textMeshProUGUI5 = textMeshProUGUI3;
					obj3 = ((NoticeData)(data)).Title;
					goto IL_007c;
				case 4:
					textMeshProUGUI4 = textMeshProUGUI;
					obj2 = string.Empty;
					goto IL_0095;
				default:
				{
					_data = data;
					TextMeshProUGUI textMeshProUGUI2 = ((AnnouncementListItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI;
					if (data == null)
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 2;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 5;
					}
					break;
				}
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						((AnnouncementListItem)(this)).ApplyIconStyle();
						((AnnouncementListItem)(this)).UpdateSelectState(((selected ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0095:
					obj = obj2;
					textMeshProUGUI = textMeshProUGUI4;
					num = 0;
					break;
					IL_007c:
					obj4 = obj3;
					textMeshProUGUI6 = textMeshProUGUI5;
					num = 1;
					break;
				}
			}
		}

		public void UpdateSelectState(bool selected)
		{
			int num = 5;
			UIStateBinder uIStateBinder2 = default;
			UIStateBinder uIStateBinder3 = default;
			int num3 = default;
			while (true)
			{
				UIStateBinder uIStateBinder;
				int num2;
				switch (num)
				{
				case 1:
				{
					UIStateBinder uIStateBinder4 = ((AnnouncementListItemBase)(this)).u_ComSelectstateswitch;
					if (!selected)
					{
						uIStateBinder2 = uIStateBinder4;
						num = 4;
					}
					else
					{
						uIStateBinder2 = uIStateBinder4;
						num = 6;
					}
					break;
				}
				default:
					if ((UnityEngine.Object)(((AnnouncementListItemBase)(this)).u_ComSelectstateswitch) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0090;
				case 6:
					uIStateBinder = uIStateBinder2;
					num2 = 0;
					goto IL_00cb;
				case 0:
					((UIStateBinder)(uIStateBinder3)).ApplyState((num3));
					goto IL_0090;
				case 4:
					uIStateBinder = uIStateBinder2;
					num2 = 1;
					goto IL_00cb;
				case 2:
					((AnnouncementListItem)(this)).MarkNoticeAsRead();
					goto IL_002a;
				case 3:
					{
						((AnnouncementListItem)(this)).UpdateStarState();
						return;
					}
					IL_00cb:
					num3 = num2;
					uIStateBinder3 = uIStateBinder;
					num = 0;
					break;
					IL_002a:
					num = 3;
					break;
					IL_0090:
					if (selected)
					{
						num = 2;
						break;
					}
					goto IL_002a;
				}
			}
		}

		private void ApplyIconStyle()
		{
			int num = 4;
			int num2 = default;
			int result = default;
			object value = default;
			NoticeData noticeData = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					num2 = Mathf.Clamp((result), (ExprUtility.Multiply((-1691519837), (0))), (2));
					goto IL_00a9;
				case 6:
					if (int.TryParse(((NoticeData)(_data)).IconImageName, out result))
					{
						num = 5;
						break;
					}
					goto IL_00a9;
				case 1:
					if (!string.IsNullOrEmpty((string)value))
					{
						num = 6;
						break;
					}
					goto IL_00a9;
				default:
					if ((UnityEngine.Object)(((AnnouncementListItemBase)(this)).u_ComIconstyleswitch) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 2:
					obj = null;
					goto IL_010b;
				case 3:
					obj = ((NoticeData)(noticeData)).IconImageName;
					goto IL_010b;
				case 0:
				{
					num2 = 0;
					NoticeData data = _data;
					if (data == null)
					{
						noticeData = data;
						num = 2;
					}
					else
					{
						noticeData = data;
						num = 3;
					}
					break;
				}
				case 7:
					{
						((UIStateBinder)(((AnnouncementListItemBase)(this)).u_ComIconstyleswitch)).ApplyState((num2));
						return;
					}
					IL_010b:
					value = obj;
					num = 1;
					break;
					IL_00a9:
					num = 7;
					break;
				}
			}
		}

		private void UpdateStarState()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 4:
					num3 = (((AnnouncementNoticeReadStorage.IsNoticeRead((((NoticeData)(_data)).NoticeId)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00a3;
				case 3:
					num3 = 0;
					goto IL_00a3;
				case 0:
					num = ((_data == null) ? 3 : 4);
					continue;
				case 1:
					{
						bool flag = (byte)num2 != 0;
						((GameObject)(((UnityEngine.Component)(((AnnouncementListItemBase)(this)).u_ComImg_StarImage)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00a3:
					num2 = num3;
					num = 1;
					continue;
				}
				if ((UnityEngine.Object)(((AnnouncementListItemBase)(this)).u_ComImg_StarImage) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 0;
			}
		}

		private void MarkNoticeAsRead()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_data == null)
					{
						return;
					}
					break;
				case 1:
					AnnouncementNoticeReadStorage.MarkAsRead((((NoticeData)(_data)).NoticeId));
					return;
				}
				num = 1;
			}
		}
	}
}
