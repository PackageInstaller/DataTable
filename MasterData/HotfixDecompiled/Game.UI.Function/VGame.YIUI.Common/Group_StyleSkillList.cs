namespace VGame.YIUI.Common
{
	public sealed class Group_StyleSkillList : Group_StyleSkillListBase
	{
		private const int RowItemCount = 5;

		private readonly List<List<CNumericSkill>> _rowDataList = new List<List<CNumericSkill>>();

		private YIUILoopScroll<List<CNumericSkill>, Group_StyleSkillList_Cell> _loopScroll;

		private int _curWillPower;

		private int _addWillPower;

		private bool _isRoundedCorner;

		private Action<int> _onClickSkill;

		private int _selectedSkillId = -1;

		private const string ColorTag = "意志{0}<color=#04d156>(+{1})</color>";

		protected override void Initialize()
		{
			_loopScroll = new YIUILoopScroll<List<CNumericSkill>, Group_StyleSkillList_Cell>(((Group_StyleSkillListBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, RowRenderer, ((Group_StyleSkillListBase)(this)).Group_StyleSkillList_CellList);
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
			_rowDataList.Clear();
		}

		public void SetData(int vTypeID, int styleID, int curWillPower, Action<int> onClickSkill = null, int addWillPower = 0, bool showStyleColor = true, bool isRoundedCorner = false)
		{
			int num = 5;
			int num4 = default;
			int num6 = default;
			Group_StyleSkillList group_StyleSkillList3 = default;
			int num9 = default;
			TeamPresetComponent teamPresetComponent = default;
			List<CNumericSkill> list = default;
			int num7 = default;
			List<CNumericSkill> value = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj = default;
			int num3 = default;
			int count = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			YIUILoopScroll<List<CNumericSkill>, Group_StyleSkillList_Cell> yIUILoopScroll = default;
			int num5 = default;
			YIUILoopScroll<List<CNumericSkill>, Group_StyleSkillList_Cell> yIUILoopScroll2 = default;
			int num12 = default;
			int num13 = default;
			Vector2_Int key = default;
			Group_StyleSkillList group_StyleSkillList2 = default;
			while (true)
			{
				int num10;
				int num11;
				TextMeshProUGUI textMeshProUGUI4;
				string text;
				Group_StyleSkillList group_StyleSkillList;
				int num8;
				switch (num)
				{
				case 15:
					num = ((num4 < num6) ? 12 : 14);
					continue;
				case 11:
					((Group_StyleSkillListBase)(group_StyleSkillList3)).ApplyStateIsBattle((Group_StyleSkillListBase.EIsBattle)(num9));
					((Group_StyleSkillList)(this)).SetStyle((vTypeID), (styleID), ((showStyleColor ? ((byte)1) : ((byte)0))) != 0);
					teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
					if (teamPresetComponent != null)
					{
						num = 3;
						continue;
					}
					goto IL_04da;
				case 2:
					list = new List<CNumericSkill>(5);
					num6 = Math.Min(num7 + 5, value.Count);
					num4 = num7;
					goto IL_0386;
				case 9:
					return;
				case 14:
					_rowDataList.Add(list);
					num7 += 5;
					goto IL_046a;
				case 16:
					return;
				case 1:
					((TMP_Text)(textMeshProUGUI3)).SetText((string)(obj), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Group_StyleSkillListBase)(this)).u_ComTxt_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Group_StyleSkillListBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_0494;
				case 24:
				{
					((TMP_Text)(((Group_StyleSkillListBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}/{1}"), (num3), (count))), (((byte)(1))) != 0);
					TextMeshProUGUI textMeshProUGUI = ((Group_StyleSkillListBase)(this)).u_ComTxt_ValueTextMeshProUGUI;
					if (_addWillPower <= ExprUtility.Multiply((-1691519837), (0)))
					{
						textMeshProUGUI2 = textMeshProUGUI;
						num = 22;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI;
						num = 18;
					}
					continue;
				}
				case 13:
				{
					YIUILoopScroll<List<CNumericSkill>, Group_StyleSkillList_Cell> loopScroll = _loopScroll;
					if (loopScroll == null)
					{
						yIUILoopScroll = loopScroll;
						num = 16;
					}
					else
					{
						yIUILoopScroll = loopScroll;
						num = 26;
					}
					continue;
				}
				case 17:
					num = ((curWillPower == 2147483647) ? 0 : 24);
					continue;
				case 10:
					num10 = num5;
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_057c;
				case 0:
					((GameObject)(((UnityEngine.Component)(((Group_StyleSkillListBase)(this)).u_ComTxt_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Group_StyleSkillListBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0494;
				case 4:
				{
					((GameObject)(((UnityEngine.Component)(((Group_StyleSkillListBase)(this)).u_ComTxt_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Group_StyleSkillListBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					YIUILoopScroll<List<CNumericSkill>, Group_StyleSkillList_Cell> loopScroll2 = _loopScroll;
					if (loopScroll2 == null)
					{
						yIUILoopScroll2 = loopScroll2;
						num = 9;
					}
					else
					{
						yIUILoopScroll2 = loopScroll2;
						num = 21;
					}
					continue;
				}
				case 8:
					num3 = num12 + num13;
					list.Add(value[num4]);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0386;
				case 18:
					textMeshProUGUI4 = textMeshProUGUI2;
					text = ZString.Format((string)("意志{0}<color=#04d156>(+{1})</color>"), (_curWillPower), (_addWillPower));
					goto IL_05a8;
				case 22:
					textMeshProUGUI4 = textMeshProUGUI2;
					text = ZString.Format((string)("意志{0}"), (_curWillPower));
					goto IL_05a8;
				case 25:
					num = ((num7 < value.Count) ? 2 : 17);
					continue;
				case 6:
					count = value.Count;
					num3 = 0;
					num7 = 0;
					goto IL_046a;
				case 3:
					if (((TeamPresetComponent)(teamPresetComponent)).numericSkillList.TryGetValue(key, out value) && value != null)
					{
						num = 23;
						continue;
					}
					goto IL_04da;
				case 19:
					num10 = num5;
					num11 = 1;
					goto IL_057c;
				case 21:
					((YIUILoopScroll<List<CNumericSkill>, Group_StyleSkillList_Cell>)(yIUILoopScroll2)).SetDataRefresh((IList<List<CNumericSkill>>)(_rowDataList));
					return;
				case 20:
					group_StyleSkillList = group_StyleSkillList2;
					num8 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0534;
				case 7:
					group_StyleSkillList = group_StyleSkillList2;
					num8 = 0;
					goto IL_0534;
				case 23:
					if (value.Count != 0)
					{
						num = 6;
						continue;
					}
					goto IL_04da;
				case 12:
				{
					int num2 = num3;
					if (((CNumericSkill)(value[num4])).UnlockValue > curWillPower)
					{
						num5 = num2;
						num = 10;
					}
					else
					{
						num5 = num2;
						num = 19;
					}
					continue;
				}
				case 26:
					{
						((YIUILoopScroll<List<CNumericSkill>, Group_StyleSkillList_Cell>)(yIUILoopScroll)).SetDataRefresh((IList<List<CNumericSkill>>)(_rowDataList));
						return;
					}
					IL_046a:
					num = 25;
					continue;
					IL_0534:
					num9 = num8;
					group_StyleSkillList3 = group_StyleSkillList;
					num = 11;
					continue;
					IL_0386:
					num = 15;
					continue;
					IL_04da:
					num = 4;
					continue;
					IL_05a8:
					obj = text;
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 1;
					continue;
					IL_0494:
					num = 13;
					continue;
					IL_057c:
					num13 = num11;
					num12 = num10;
					num = 8;
					continue;
				}
				_curWillPower = curWillPower;
				_addWillPower = addWillPower;
				_onClickSkill = onClickSkill;
				_isRoundedCorner = isRoundedCorner;
				_rowDataList.Clear();
				key = new Vector2_Int(vTypeID, styleID);
				if (!isRoundedCorner)
				{
					group_StyleSkillList2 = this;
					num = 7;
				}
				else
				{
					group_StyleSkillList2 = this;
					num = 20;
				}
			}
		}

		public void SetSelectedSkill(int skillId)
		{
			int num = 1;
			int num2 = default;
			Group_StyleSkillList_Cell group_StyleSkillList_Cell = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					_selectedSkillId = skillId;
					num2 = ((YIUILoopScroll<List<CNumericSkill>, Group_StyleSkillList_Cell>)(_loopScroll)).ItemStart;
					goto IL_00ae;
				case 0:
					num = 3;
					break;
				case 2:
					((Group_StyleSkillList_Cell)(group_StyleSkillList_Cell)).SetSelectedSkill((skillId));
					goto case 0;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00ae;
				case 6:
					if (num2 < ((YIUILoopScroll<List<CNumericSkill>, Group_StyleSkillList_Cell>)(_loopScroll)).ItemEnd)
					{
						num = 4;
						break;
					}
					return;
				case 4:
				{
					Group_StyleSkillList_Cell group_StyleSkillList_Cell2 = ((YIUILoopScroll<List<CNumericSkill>, Group_StyleSkillList_Cell>)(_loopScroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
					if (group_StyleSkillList_Cell2 == null)
					{
						group_StyleSkillList_Cell = group_StyleSkillList_Cell2;
						num = 0;
					}
					else
					{
						group_StyleSkillList_Cell = group_StyleSkillList_Cell2;
						num = 2;
					}
					break;
				}
				default:
					{
						if (_selectedSkillId == skillId)
						{
							return;
						}
						num = 5;
						break;
					}
					IL_00ae:
					num = 6;
					break;
				}
			}
		}

		private void SetStyle(int vTypeID, int styleID, bool noColor)
		{
			int num = 0;
			Ecolors ecolors2 = default;
			EStyleTag? eStyleTag = default;
			EStyleTag? eStyleTag3 = default;
			CCharacterStyle cCharacterStyle = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			TextMeshProUGUI textMeshProUGUI5 = default;
			object obj4 = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			object obj3 = default;
			while (true)
			{
				EStyleTag? eStyleTag2;
				TextMeshProUGUI textMeshProUGUI;
				object obj;
				TextMeshProUGUI textMeshProUGUI3;
				object obj2;
				switch (num)
				{
				case 5:
					ecolors2 = (Ecolors)(0);
					goto IL_006b;
				case 1:
					eStyleTag = eStyleTag3;
					if (eStyleTag.HasValue)
					{
						num = 13;
						break;
					}
					goto IL_00b0;
				default:
				{
					cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((vTypeID), (styleID));
					TextMeshProUGUI textMeshProUGUI6 = ((Group_StyleSkillListBase)(this)).u_ComTxt_NameTextMeshProUGUI;
					if (cCharacterStyle == null)
					{
						textMeshProUGUI2 = textMeshProUGUI6;
						num = 4;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI6;
						num = 3;
					}
					break;
				}
				case 11:
					if (styleID > 0)
					{
						num = ((cCharacterStyle == null) ? 10 : 6);
						break;
					}
					goto IL_0059;
				case 2:
					((TMP_Text)(textMeshProUGUI5)).SetText((string)(obj4), (((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Group_StyleSkillListBase)(this)).u_ComTxt_NameTextMeshProUGUI)).gameObject)).SetActive(((((noColor ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Group_StyleSkillListBase)(this)).u_ComBg_PointRectTransform)).gameObject)).SetActive(((((noColor ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					if (!noColor)
					{
						num = 11;
						break;
					}
					goto IL_0059;
				case 6:
					eStyleTag2 = ((CCharacterStyle)(cCharacterStyle)).Tag;
					goto IL_0299;
				case 3:
					textMeshProUGUI = textMeshProUGUI2;
					obj = ((CCharacterStyle)(cCharacterStyle)).Name;
					goto IL_0269;
				case 15:
					eStyleTag2 = null;
					goto IL_0299;
				case 14:
					textMeshProUGUI3 = textMeshProUGUI5;
					obj2 = string.Empty;
					goto IL_0289;
				case 12:
					ecolors2 = (Ecolors)(1);
					goto IL_006b;
				case 8:
					ecolors2 = (Ecolors)2;
					goto IL_006b;
				case 10:
					eStyleTag2 = null;
					goto IL_0299;
				case 9:
					textMeshProUGUI3 = textMeshProUGUI4;
					obj2 = obj3;
					if (obj2 == null)
					{
						obj4 = obj2;
						textMeshProUGUI5 = textMeshProUGUI3;
						num = 14;
						break;
					}
					goto IL_0289;
				case 4:
					textMeshProUGUI = textMeshProUGUI2;
					obj = null;
					goto IL_0269;
				case 13:
					switch (eStyleTag.GetValueOrDefault())
					{
					case EStyleTag.Tank:
						num = 5;
						goto end_IL_0009;
					case EStyleTag.Healer:
						num = 8;
						goto end_IL_0009;
					case EStyleTag.DPS:
						num = 12;
						goto end_IL_0009;
					}
					goto IL_00b0;
				case 7:
					{
						Ecolors ecolors = ecolors2;
						((Group_StyleSkillListBase)(this)).ApplyStatecolors((Group_StyleSkillListBase.Ecolors)((int)ecolors));
						((GameObject)(((UnityEngine.Component)(((Group_StyleSkillListBase)(this)).u_ComTxt_Num_1RectTransform)).gameObject)).SetActive((((ecolors == (Ecolors)3) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0289:
					obj4 = obj2;
					textMeshProUGUI5 = textMeshProUGUI3;
					num = 2;
					break;
					IL_0269:
					obj3 = obj;
					textMeshProUGUI4 = textMeshProUGUI;
					num = 9;
					break;
					IL_0299:
					eStyleTag3 = eStyleTag2;
					num = 1;
					break;
					IL_00b0:
					ecolors2 = (Ecolors)3;
					goto IL_006b;
					IL_006b:
					num = 7;
					break;
					IL_0059:
					num = 15;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		private void RowRenderer(int index, List<CNumericSkill> data, Group_StyleSkillList_Cell item, bool select)
		{
			int num;
			if (item != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			if (item != null)
			{
				num = 0;
				goto IL_0008;
			}
			return;
			IL_0008:
			switch (num)
			{
			case 0:
				((Group_StyleSkillList_Cell)(item)).SetSelectedSkill((_selectedSkillId));
				return;
			}
			((Group_StyleSkillList_Cell)(item)).SetData((List<CNumericSkill>)(data), (_curWillPower), (Action<int>)(_onClickSkill), (((index < ExprUtility.Subtract((_rowDataList.Count), (ExprUtility.Xor((-2097817526), (-2097817525))))) ? ((byte)1) : ((byte)0))) != 0, (_addWillPower), ((_isRoundedCorner ? ((byte)1) : ((byte)0))) != 0);
			goto IL_0038;
		}
	}
}
