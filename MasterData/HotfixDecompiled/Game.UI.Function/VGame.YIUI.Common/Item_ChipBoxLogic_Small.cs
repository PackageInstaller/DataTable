namespace VGame.YIUI.Common
{
	public sealed class Item_ChipBoxLogic_Small : Item_ChipBoxLogic_SmallBase
	{
		private CNumericSkill _conf;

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
			_conf = null;
			((UnityEventBase)(((Button)(((Item_ChipBoxLogic_SmallBase)(this)).u_ComPressBtnUIButton)).onClick)).RemoveAllListeners();
		}

		public void SetData(CNumericSkill conf, int curLogic, bool onlyShow, bool preview = false, bool isRoundedCorner = false)
		{
			int num = 4;
			Item_LogicSkill_2 item_LogicSkill_ = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return;
				default:
					_conf = conf;
					num = ((conf != null) ? 2 : 1);
					break;
				case 1:
					((TMP_Text)(((Item_ChipBoxLogic_SmallBase)(this)).u_ComTitleTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(1), (string)(string.Empty), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((Item_ChipBoxLogic_SmallBase)(this)).u_ComTxt_DetailTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(1), (string)(string.Empty), (((byte)(1))) != 0);
					((TMP_Text)(((Item_ChipBoxLogic_SmallBase)(this)).u_ComTxt_checkTextMeshProUGUI)).text = (string)(string.Empty);
					((Item_ChipBoxLogic_Small)(this)).SetSelectState((((byte)(0))) != 0);
					((Item_ChipBoxLogic_Small)(this)).SetState((((byte)(0))) != 0, ((onlyShow ? ((byte)1) : ((byte)0))) != 0, ((preview ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 2:
				{
					((TMP_Text)(((Item_ChipBoxLogic_SmallBase)(this)).u_ComTitleTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(1), (string)(((CNumericSkill)(conf)).Name), (((byte)(1))) != 0);
					((TMP_Text)(((Item_ChipBoxLogic_SmallBase)(this)).u_ComTxt_DetailTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(1), (string)(Item_ChipBoxLogic_Small.NormalizeDesc((string)(NumericSkillDescription.GetText((((CNumericSkill)(conf)).Id), (NumericSkillDescriptionKind)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0)))), (((byte)(1))) != 0);
					((TMP_Text)(((Item_ChipBoxLogic_SmallBase)(this)).u_ComTxt_checkTextMeshProUGUI)).text = (string)($"意志{((CNumericSkill)(conf)).UnlockValue}");
					((Item_ChipBoxLogic_Small)(this)).SetState((((curLogic < ((CNumericSkill)(conf)).UnlockValue) ? ((byte)1) : ((byte)0))) != 0, ((onlyShow ? ((byte)1) : ((byte)0))) != 0, ((preview ? ((byte)1) : ((byte)0))) != 0);
					((Item_ChipBoxLogic_Small)(this)).SetSelectState((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					Item_LogicSkill_2 item_LogicSkill_2 = ((Item_ChipBoxLogic_SmallBase)(this)).u_UIItem_LogicSkill_2;
					if (item_LogicSkill_2 == null)
					{
						item_LogicSkill_ = item_LogicSkill_2;
						num = 3;
					}
					else
					{
						item_LogicSkill_ = item_LogicSkill_2;
						num = 0;
					}
					break;
				}
				case 0:
					((Item_LogicSkill_2)(item_LogicSkill_)).SetSkillInfo((CNumericSkill)(conf), (curLogic), (((byte)(0))) != 0, (((byte)(0))) != 0, ((isRoundedCorner ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			}
		}

		public void SetData(CNumericSkill conf, int curLogic, bool onlyShow, Action<CNumericSkill> onShowSkillDetail, bool preview = false, bool isRoundedCorner = false)
		{
			((Item_ChipBoxLogic_Small)(this)).SetData((CNumericSkill)(conf), (curLogic), ((onlyShow ? ((byte)1) : ((byte)0))) != 0, ((preview ? ((byte)1) : ((byte)0))) != 0, ((isRoundedCorner ? ((byte)1) : ((byte)0))) != 0);
			((Item_ChipBoxLogic_Small)(this)).OnClickAddListener((Action<Item_ChipBoxLogic_Small>)((Action<Item_ChipBoxLogic_Small>)((Item_ChipBoxLogic_Small _) =>
			{
				int num = 2;
				Action<CNumericSkill> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return;
					default:
					{
						Action<CNumericSkill> action2 = onShowSkillDetail;
						if (action2 == null)
						{
							action = action2;
							num = 1;
						}
						else
						{
							action = action2;
							num = 0;
						}
						break;
					}
					case 0:
						action(_conf);
						return;
					}
				}
			})));
		}

		public void SetSelectState(bool selected)
		{
			((GameObject)(((UnityEngine.Component)(((Item_ChipBoxLogic_SmallBase)(this)).u_ComSelectedRectTransform)).gameObject)).Active(((selected ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetPressButtonActive(bool active)
		{
			int num = 0;
			Item_LogicSkill_2 item_LogicSkill_ = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((Item_LogicSkill_2)(item_LogicSkill_)).SetClickAreaActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				((GameObject)(((UnityEngine.Component)(((Item_ChipBoxLogic_SmallBase)(this)).u_ComPressBtnUIButton)).gameObject)).Active(((active ? ((byte)1) : ((byte)0))) != 0);
				Item_LogicSkill_2 item_LogicSkill_2 = ((Item_ChipBoxLogic_SmallBase)(this)).u_UIItem_LogicSkill_2;
				if (item_LogicSkill_2 == null)
				{
					item_LogicSkill_ = item_LogicSkill_2;
					num = 2;
				}
				else
				{
					item_LogicSkill_ = item_LogicSkill_2;
					num = 1;
				}
			}
		}

		public void OnClickAddListener(Action<Item_ChipBoxLogic_Small> action)
		{
			((UnityEventBase)(((Button)(((Item_ChipBoxLogic_SmallBase)(this)).u_ComPressBtnUIButton)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_ChipBoxLogic_SmallBase)(this)).u_ComPressBtnUIButton)).onClick)).AddListener((UnityAction)((UnityAction)(() =>
			{
				int num = 0;
				Action<Item_ChipBoxLogic_Small> action2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return;
					default:
					{
						Action<Item_ChipBoxLogic_Small> action3 = action;
						if (action3 == null)
						{
							action2 = action3;
							num = 1;
						}
						else
						{
							action2 = action3;
							num = 2;
						}
						break;
					}
					case 2:
						action2(this);
						return;
					}
				}
			})));
		}

		private void SetState(bool isLock, bool onlyShow, bool preview = false)
		{
			int num = 6;
			TextMeshProUGUI textMeshProUGUI3 = default;
			UIStateBinder uIStateBinder7 = default;
			int num3 = default;
			UIStateBinder uIStateBinder6 = default;
			UIStateBinder uIStateBinder2 = default;
			UIStateBinder uIStateBinder3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				UIStateBinder uIStateBinder4;
				int num2;
				switch (num)
				{
				case 9:
				{
					TextMeshProUGUI textMeshProUGUI4 = ((Item_ChipBoxLogic_SmallBase)(this)).u_ComTxt_ActivateTextMeshProUGUI;
					if (!preview)
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 10;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 11;
					}
					break;
				}
				case 1:
					((UIStateBinder)(uIStateBinder7)).ApplyState((num3));
					goto case 5;
				case 5:
					num = 9;
					break;
				case 11:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = Lang.GetText((ExprUtility.Add((1742886107), (-1742585475))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0198;
				case 10:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = Lang.GetText((ExprUtility.Multiply((246036579), (-2089603821))), (((byte)(0))) != 0);
					goto IL_0198;
				case 4:
					uIStateBinder4 = uIStateBinder6;
					num2 = 1;
					goto IL_016f;
				default:
				{
					UIStateBinder uIStateBinder8 = ((Item_ChipBoxLogic_SmallBase)(this)).u_ComState;
					if ((object)uIStateBinder8 == null)
					{
						uIStateBinder2 = uIStateBinder8;
						num = 5;
					}
					else
					{
						uIStateBinder2 = uIStateBinder8;
						num = 7;
					}
					break;
				}
				case 2:
					uIStateBinder4 = uIStateBinder6;
					num2 = 0;
					goto IL_016f;
				case 0:
				{
					UIStateBinder uIStateBinder5 = uIStateBinder3;
					if (!isLock)
					{
						uIStateBinder6 = uIStateBinder5;
						num = 2;
					}
					else
					{
						uIStateBinder6 = uIStateBinder5;
						num = 4;
					}
					break;
				}
				case 3:
					uIStateBinder4 = uIStateBinder3;
					num2 = 2;
					goto IL_016f;
				case 7:
				{
					UIStateBinder uIStateBinder = uIStateBinder2;
					if (!onlyShow)
					{
						uIStateBinder3 = uIStateBinder;
						num = 0;
					}
					else
					{
						uIStateBinder3 = uIStateBinder;
						num = 3;
					}
					break;
				}
				case 8:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_0198:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 8;
					break;
					IL_016f:
					num3 = num2;
					uIStateBinder7 = uIStateBinder4;
					num = 1;
					break;
				}
			}
		}

		private static string NormalizeDesc(string desc)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return desc.Replace((char)13, (char)ExprUtility.Add((-201418147), (201418157)));
				}
				if (!string.IsNullOrEmpty(desc))
				{
					num = 1;
					continue;
				}
				return string.Empty;
			}
		}
	}
}
