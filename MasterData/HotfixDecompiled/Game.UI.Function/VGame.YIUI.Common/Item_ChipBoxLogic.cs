namespace VGame.YIUI.Common
{
	public sealed class Item_ChipBoxLogic : Item_ChipBoxLogicBase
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
		}

		public void SetData(CNumericSkill conf, int curLogic, bool onlyShow, bool preview = false, bool colorTitleByRarity = false)
		{
			int num = 0;
			Item_SkillCard_2 item_SkillCard_ = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Item_ChipBoxLogic)(this)).SetTitleAndDesc((string)(string.Empty), (string)(string.Empty));
					((Item_ChipBoxLogic)(this)).SetCheckText((string)(string.Empty));
					((Item_ChipBoxLogic)(this)).SetSelectState((((byte)(0))) != 0);
					((Item_ChipBoxLogic)(this)).SetState((((byte)(0))) != 0, ((onlyShow ? ((byte)1) : ((byte)0))) != 0, ((preview ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
					return;
				case 3:
					return;
				case 4:
				{
					((Item_ChipBoxLogic)(this)).SetTitleAndDesc((string)(((CNumericSkill)(conf)).TypedName), (string)(Item_ChipBoxLogic.NormalizeDesc((string)(NumericSkillDescription.GetText((((CNumericSkill)(conf)).Id), (NumericSkillDescriptionKind)(0), (((byte)(0))) != 0)))));
					((Item_ChipBoxLogic)(this)).SetCheckText((string)($"意志{((CNumericSkill)(conf)).UnlockValue}"));
					((Item_ChipBoxLogic)(this)).SetState((((curLogic < ((CNumericSkill)(conf)).UnlockValue) ? ((byte)1) : ((byte)0))) != 0, ((onlyShow ? ((byte)1) : ((byte)0))) != 0, ((preview ? ((byte)1) : ((byte)0))) != 0, ((colorTitleByRarity ? ((byte)1) : ((byte)0))) != 0);
					((Item_ChipBoxLogic)(this)).SetSelectState((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					Item_SkillCard_2 item_SkillCard_2 = ((Item_ChipBoxLogicBase)(this)).u_UIItem_SkillCard_2;
					if (item_SkillCard_2 == null)
					{
						item_SkillCard_ = item_SkillCard_2;
						num = 3;
					}
					else
					{
						item_SkillCard_ = item_SkillCard_2;
						num = 1;
					}
					break;
				}
				default:
					_conf = conf;
					num = ((conf != null) ? 4 : 2);
					break;
				case 1:
					((Item_SkillCard_2)(item_SkillCard_)).SetData((CNumericSkill)(conf), (curLogic), (((byte)(0))) != 0, ((((uint)((CNumericSkill)(conf)).IconType > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
					return;
				}
			}
		}

		public void SetData(CNumericSkill conf, int curLogic, bool onlyShow, Action<CNumericSkill> onShowSkillDetail, bool preview = false, bool colorTitleByRarity = false)
		{
			((Item_ChipBoxLogic)(this)).SetData((CNumericSkill)(conf), (curLogic), ((onlyShow ? ((byte)1) : ((byte)0))) != 0, ((preview ? ((byte)1) : ((byte)0))) != 0, ((colorTitleByRarity ? ((byte)1) : ((byte)0))) != 0);
			((Item_ChipBoxLogicBase)(this)).u_ComPressBtnUIButton.btnAudioId = 30061;
			((Item_ChipBoxLogic)(this)).OnClickAddListener((Action<Item_ChipBoxLogic>)((Action<Item_ChipBoxLogic>)((Item_ChipBoxLogic _) =>
			{
				int num = 1;
				Action<CNumericSkill> action = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						Action<CNumericSkill> action2 = onShowSkillDetail;
						if (action2 == null)
						{
							action = action2;
							num = 2;
						}
						else
						{
							action = action2;
							num = 0;
						}
						break;
					}
					case 2:
						return;
					case 0:
						action(_conf);
						return;
					}
				}
			})));
		}

		public void SetSelectState(bool selected)
		{
			((GameObject)(((UnityEngine.Component)(((Item_ChipBoxLogicBase)(this)).u_ComSelectedRectTransform)).gameObject)).Active(((selected ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetPressButtonActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((Item_ChipBoxLogicBase)(this)).u_ComPressBtnUIButton)).gameObject)).Active(((active ? ((byte)1) : ((byte)0))) != 0);
		}

		public void OnClickAddListener(Action<Item_ChipBoxLogic> action)
		{
			((UnityEventBase)(((Button)(((Item_ChipBoxLogicBase)(this)).u_ComPressBtnUIButton)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_ChipBoxLogicBase)(this)).u_ComPressBtnUIButton)).onClick)).AddListener((UnityAction)((UnityAction)(() =>
			{
				int num = 0;
				Action<Item_ChipBoxLogic> action2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return;
					default:
					{
						Action<Item_ChipBoxLogic> action3 = action;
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

		private unsafe void SetState(bool isLock, bool onlyShow, bool preview = false, bool colorTitleByRarity = false)
		{
			int num = 1;
			UIStateBinder uIStateBinder8 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			UIStateBinder uIStateBinder7 = default;
			int num3 = default;
			int num4 = default;
			UIStateBinder uIStateBinder5 = default;
			int num6 = default;
			Color color = default;
			int num7 = default;
			UIStateBinder uIStateBinder2 = default;
			UIStateBinder uIStateBinder4 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				int num5;
				UIStateBinder uIStateBinder;
				int num2;
				TextMeshProUGUI textMeshProUGUI4;
				string text;
				int num8;
				switch (num)
				{
				case 20:
					num5 = 0;
					goto IL_02eb;
				case 13:
					uIStateBinder = uIStateBinder8;
					num2 = 3;
					goto IL_02cf;
				case 2:
					textMeshProUGUI4 = textMeshProUGUI3;
					text = Lang.GetText((ExprUtility.Add((1742886107), (-1742585475))), (((byte)(0))) != 0);
					goto IL_032c;
				case 4:
					num8 = (int)(((CNumericSkill)(_conf)).IconType - (1));
					goto IL_02de;
				case 7:
					((UIStateBinder)(uIStateBinder7)).ApplyState((num3));
					goto case 15;
				case 0:
					num3 = num4;
					if (num3 >= 0)
					{
						num5 = num3;
						goto IL_02eb;
					}
					num = 20;
					break;
				case 12:
					((UIStateBinder)(uIStateBinder5)).ApplyState((num6));
					goto case 16;
				case 10:
					UnityEngine.ColorUtility.TryParseHtmlString((string)(((CRarityColor)(((TbRarityColor)(((Tables)(CfgManager.tables)).TbRarityColor)).Get((cfg.Board.ERarityType)(num3)))).TextColor), out color);
					((Graphic)(((Item_ChipBoxLogicBase)(this)).u_ComTitleTextMeshProUGUI)).color = (color);
					goto IL_01c1;
				case 16:
					num = 6;
					break;
				case 15:
					if (colorTitleByRarity)
					{
						num = 10;
						break;
					}
					goto IL_01c1;
				case 8:
				{
					num3 = num7;
					UIStateBinder uIStateBinder10 = ((Item_ChipBoxLogicBase)(this)).u_ComRank;
					if ((object)uIStateBinder10 == null)
					{
						uIStateBinder7 = uIStateBinder10;
						num = 15;
					}
					else
					{
						uIStateBinder7 = uIStateBinder10;
						num = 7;
					}
					break;
				}
				case 17:
					num8 = 0;
					goto IL_02de;
				case 14:
					textMeshProUGUI4 = textMeshProUGUI3;
					text = Lang.GetText((300633), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_032c;
				case 3:
				{
					UIStateBinder uIStateBinder9 = uIStateBinder2;
					if (!isLock)
					{
						uIStateBinder8 = uIStateBinder9;
						num = 13;
					}
					else
					{
						uIStateBinder8 = uIStateBinder9;
						num = 11;
					}
					break;
				}
				case 9:
				{
					TextMeshProUGUI textMeshProUGUI2 = ((Item_ChipBoxLogicBase)(this)).u_ComTxt_ActivateTextMeshProUGUI;
					if (!preview)
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 14;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 2;
					}
					break;
				}
				case 6:
					num = ((_conf == null) ? 17 : 4);
					break;
				case 11:
					uIStateBinder = uIStateBinder8;
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_02cf;
				case 18:
				{
					UIStateBinder uIStateBinder6 = uIStateBinder4;
					if (!onlyShow)
					{
						uIStateBinder2 = uIStateBinder6;
						num = 3;
					}
					else
					{
						uIStateBinder2 = uIStateBinder6;
						num = 19;
					}
					break;
				}
				default:
				{
					UIStateBinder uIStateBinder3 = ((Item_ChipBoxLogicBase)(this)).u_ComState;
					if ((object)uIStateBinder3 == null)
					{
						uIStateBinder4 = uIStateBinder3;
						num = 16;
					}
					else
					{
						uIStateBinder4 = uIStateBinder3;
						num = 18;
					}
					break;
				}
				case 19:
					uIStateBinder = uIStateBinder2;
					num2 = 5;
					goto IL_02cf;
				case 5:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_02cf:
					num6 = num2;
					uIStateBinder5 = uIStateBinder;
					num = 12;
					break;
					IL_02eb:
					num7 = num5;
					num = 8;
					break;
					IL_01c1:
					num = 9;
					break;
					IL_02de:
					num4 = num8;
					num = 0;
					break;
					IL_032c:
					obj = text;
					textMeshProUGUI = textMeshProUGUI4;
					num = 5;
					break;
				}
			}
		}

		private void SetTitleAndDesc(string title, string desc)
		{
			((TMP_Text)(((Item_ChipBoxLogicBase)(this)).u_ComTitleTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(1), (string)(title), (((byte)(1))) != 0);
			((TMP_Text)(((Item_ChipBoxLogicBase)(this)).u_ComTxt_DetailTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(1), (string)(desc), (((byte)(1))) != 0);
		}

		private void SetCheckText(string content)
		{
			((TMP_Text)(((Item_ChipBoxLogicBase)(this)).u_ComTxt_checkTextMeshProUGUI)).text = (string)(content);
		}

		private static string NormalizeDesc(string desc)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return desc.Replace((char)13, (char)(10));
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
