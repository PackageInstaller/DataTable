namespace VGame.YIUI.CultivationDaySettlement
{
	public sealed class DaySettlementSkillItem : DaySettlementSkillItemBase
	{
		private const int SkillUnlockTitleTextID = 300260;

		private const int AttributeGainTitleTextID = 300261;

		private CNumericSkill _conf;

		private int _willpower;

		protected override void Initialize()
		{
			((GameObject)(((UnityEngine.Component)(((DaySettlementSkillItemBase)(this)).u_ComClickUIButton)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		private void OnClick(Item_SkillCard_2 item)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_conf == null || item == null)
					{
						return;
					}
					break;
				case 0:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_DaySettlementSkillClick
					{
						Data = new DaySettlementPopViewData
						{
							skillData = _conf,
							willpower = _willpower,
							rt = item.OwnerRectTransform
						}
					}));
					return;
				}
				num = 0;
			}
		}

		public unsafe void UpdateData(CNumericSkill conf, int willpower)
		{
			int num = 5;
			int num6 = default;
			string text = default;
			int num14 = default;
			int num2 = default;
			int num11 = default;
			int num7 = default;
			int num16 = default;
			int num18 = default;
			UIStateBinder uIStateBinder2 = default;
			Color color = default;
			int num8 = default;
			while (true)
			{
				int num10;
				int num9;
				int num3;
				int num12;
				int num13;
				int num4;
				switch (num)
				{
				default:
					_conf = conf;
					_willpower = willpower;
					if (conf == null)
					{
						return;
					}
					num = 6;
					break;
				case 3:
				{
					num10 = num6;
					NumGroup numGroup = ((CNumericSkill)(conf)).Num[0];
					cfg.Board.CChessNumericConf cChessNumericConf = ((NumGroup)(numGroup)).Type_Ref;
					text = string.Concat(str2: BattleAPI.GetNumericValueStr((cfg.numeric.ENumericId)((int)((cfg.Board.CChessNumericConf)(cChessNumericConf)).NumericId), (cfg.numeric.ENumericPart)((int)((cfg.Board.CChessNumericConf)(cChessNumericConf)).NumericPart), (((NumGroup)(numGroup)).Value)), str0: ((cfg.Board.CChessNumericConf)(cChessNumericConf)).Name, str1: "+");
					goto IL_0452;
				}
				case 13:
					num14 = num2;
					if (num14 < 0)
					{
						num = 21;
						break;
					}
					num9 = num14;
					goto IL_040c;
				case 8:
					num10 = num11;
					if (num10 != 0)
					{
						num6 = num10;
						num = 3;
						break;
					}
					goto IL_0452;
				case 20:
				{
					int num5 = num6;
					if (num5 == 0)
					{
						num7 = num5;
						num = 17;
					}
					else
					{
						num7 = num5;
						num = 12;
					}
					break;
				}
				case 9:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03fe;
				case 17:
					num12 = num7;
					num13 = 300260;
					goto IL_047c;
				case 21:
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_040c;
				case 19:
				{
					int num15 = num16;
					int num17 = num18;
					((TMP_Text)(((DaySettlementSkillItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((num17), (((CNumericSkill)(conf)).UnlockValue)));
					((TMP_Text)(((DaySettlementSkillItemBase)(this)).u_ComTxt_NameTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(1), (string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (num15 == 0)
					{
						num = 2;
						break;
					}
					goto IL_01f5;
				}
				case 4:
					num3 = ExprUtility.Subtract(((int)((CNumericSkill)(_conf)).IconType), (1));
					goto IL_03fe;
				case 15:
					num4 = ((((NumGroup)(((CNumericSkill)(conf)).Num[0])).Value) > ((FP)(0)) ? 1 : 0);
					goto IL_0436;
				case 1:
					((UIStateBinder)(uIStateBinder2)).ApplyState((num14));
					goto case 18;
				case 2:
					UnityEngine.ColorUtility.TryParseHtmlString((string)(((CRarityColor)(((TbRarityColor)(((Tables)(CfgManager.tables)).TbRarityColor)).Get((cfg.Board.ERarityType)(num14)))).TextColor), out color);
					((Graphic)(((DaySettlementSkillItemBase)(this)).u_ComTxt_NameTextMeshProUGUI)).color = (color);
					goto IL_01f5;
				case 16:
				{
					num14 = num8;
					UIStateBinder uIStateBinder = ((DaySettlementSkillItemBase)(this)).u_ComRank;
					if ((object)uIStateBinder == null)
					{
						uIStateBinder2 = uIStateBinder;
						num = 18;
					}
					else
					{
						uIStateBinder2 = uIStateBinder;
						num = 1;
					}
					break;
				}
				case 18:
					num = 0;
					break;
				case 12:
					num12 = num7;
					num13 = ExprUtility.Add((-930243122), (930543383));
					goto IL_047c;
				case 10:
					if (((CNumericSkill)(conf)).NumericStarInterval == 0)
					{
						num = 11;
						break;
					}
					goto IL_0105;
				case 11:
					if (((CNumericSkill)(conf)).Num.Count == ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 15;
						break;
					}
					goto IL_0105;
				case 6:
					num = ((_conf == null) ? 9 : 4);
					break;
				case 14:
					num4 = 0;
					goto IL_0436;
				case 0:
					text = ((CNumericSkill)(conf)).TypedName;
					if (((CNumericSkill)(conf)).PSkillID == 0)
					{
						num = 10;
						break;
					}
					goto IL_0105;
				case 7:
					{
						((Item_SkillCard_2)(((DaySettlementSkillItemBase)(this)).u_UIItem_SkillCard_2)).SetData((CNumericSkill)(conf), (willpower), (((byte)(0))) != 0, ((((uint)((CNumericSkill)(conf)).IconType > (uint)ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((Item_SkillCard_2)(((DaySettlementSkillItemBase)(this)).u_UIItem_SkillCard_2)).OnClickAddListener((Action<Item_SkillCard_2>)(new Action<Item_SkillCard_2>(OnClick)));
						return;
					}
					IL_03fe:
					num2 = num3;
					num = 13;
					break;
					IL_040c:
					num8 = num9;
					num = 16;
					break;
					IL_0105:
					num = 14;
					break;
					IL_0436:
					num11 = num4;
					num = 8;
					break;
					IL_0452:
					num6 = num10;
					num = 20;
					break;
					IL_01f5:
					num = 7;
					break;
					IL_047c:
					num18 = num13;
					num16 = num12;
					num = 19;
					break;
				}
			}
		}
	}
}
