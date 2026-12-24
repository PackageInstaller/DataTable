namespace VGame.YIUI.PVPBattleRecordDetails
{
	public sealed class Group_SkillStatistics_Content : Group_SkillStatistics_ContentBase
	{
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

		public void SetData(bool isOur, bool isWin, List<SkillStatisticsCellData> list, string timeDes, bool playShow = true)
		{
			int num = 9;
			object obj = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			Group_SkillStatistics_Content group_SkillStatistics_Content4 = default;
			int num4 = default;
			Group_SkillStatistics_Content group_SkillStatistics_Content3 = default;
			Group_SkillStatistics_Content group_SkillStatistics_Content5 = default;
			Group_SkillStatistics_Content group_SkillStatistics_Content = default;
			int num2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI;
				string text;
				Group_SkillStatistics_Content group_SkillStatistics_Content6;
				int num5;
				Group_SkillStatistics_Content group_SkillStatistics_Content2;
				int num3;
				switch (num)
				{
				case 0:
					textMeshProUGUI = ((Group_SkillStatistics_ContentBase)(this)).u_ComTxt_TimeTextMeshProUGUI;
					text = timeDes;
					if (text == null)
					{
						obj = text;
						textMeshProUGUI2 = textMeshProUGUI;
						num = 10;
						break;
					}
					goto IL_012a;
				case 3:
					((Group_SkillStatistics_ContentBase)(group_SkillStatistics_Content4)).ApplyStateSide((Group_SkillStatistics_ContentBase.ESide)(num4));
					if (!isWin)
					{
						group_SkillStatistics_Content3 = this;
						num = 6;
					}
					else
					{
						group_SkillStatistics_Content3 = this;
						num = 7;
					}
					break;
				case 4:
					group_SkillStatistics_Content6 = group_SkillStatistics_Content5;
					num5 = 1;
					goto IL_014f;
				case 8:
					group_SkillStatistics_Content6 = group_SkillStatistics_Content5;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_014f;
				case 2:
					if (!isOur)
					{
						group_SkillStatistics_Content5 = this;
						num = 4;
					}
					else
					{
						group_SkillStatistics_Content5 = this;
						num = 8;
					}
					break;
				default:
					if ((UnityEngine.Object)(((Group_SkillStatistics_ContentBase)(this)).u_ComTxt_TimeTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00c8;
				case 5:
					((TMP_Text)(textMeshProUGUI2)).text = (string)(obj);
					goto IL_00c8;
				case 10:
					textMeshProUGUI = textMeshProUGUI2;
					text = string.Empty;
					goto IL_012a;
				case 6:
					group_SkillStatistics_Content2 = group_SkillStatistics_Content3;
					num3 = 1;
					goto IL_0178;
				case 7:
					group_SkillStatistics_Content2 = group_SkillStatistics_Content3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0178;
				case 1:
					{
						((Group_SkillStatistics_ContentBase)(group_SkillStatistics_Content)).ApplyStateResult((Group_SkillStatistics_ContentBase.EResult)(num2));
						((Group_SkillStatistics_Content)(this)).BindAndShow((List<SkillStatisticsCellData>)(list), ((playShow ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0178:
					num2 = num3;
					group_SkillStatistics_Content = group_SkillStatistics_Content2;
					num = 1;
					break;
					IL_00c8:
					num = 2;
					break;
					IL_012a:
					obj = text;
					textMeshProUGUI2 = textMeshProUGUI;
					num = 5;
					break;
					IL_014f:
					num4 = num5;
					group_SkillStatistics_Content4 = group_SkillStatistics_Content6;
					num = 3;
					break;
				}
			}
		}

		private void BindAndShow(List<SkillStatisticsCellData> list, bool playShow)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((UIBase)(this)).PlayByAnimEventShow())).Coroutine();
					goto IL_001e;
				case 0:
					((Group_SkillStatistics_Content)(this)).SampleShowEnd();
					goto IL_001e;
				case 2:
					{
						Group_SkillStatistics_Content.BindCell((YIUIPrefabSlot)(((Group_SkillStatistics_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_3YIUIPrefabSlot), (Item_SkillStatisticsList_Cell)(((Group_SkillStatistics_ContentBase)(this)).u_UIItem_SkillStatisticsList_Cell_3), (List<SkillStatisticsCellData>)(list), (0), ((((playShow ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						Group_SkillStatistics_Content.BindCell((YIUIPrefabSlot)(((Group_SkillStatistics_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_2YIUIPrefabSlot), (Item_SkillStatisticsList_Cell)(((Group_SkillStatistics_ContentBase)(this)).u_UIItem_SkillStatisticsList_Cell_2), (List<SkillStatisticsCellData>)(list), (ExprUtility.Xor((-2097817526), (-2097817525))), ((((playShow ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						Group_SkillStatistics_Content.BindCell((YIUIPrefabSlot)(((Group_SkillStatistics_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_1YIUIPrefabSlot), (Item_SkillStatisticsList_Cell)(((Group_SkillStatistics_ContentBase)(this)).u_UIItem_SkillStatisticsList_Cell_1), (List<SkillStatisticsCellData>)(list), (2), ((((playShow ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_001e:
					num = 2;
					continue;
				}
				if ((UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = ((!playShow) ? 0 : 1);
			}
		}

		private void SampleShowEnd()
		{
			int num = 2;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((UIAnimationAdapter)(uIAnimationAdapter)).SampleAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (1908845755));
					return;
				}
				UIAnimationAdapter uIAnimationAdapter2 = ((Group_SkillStatistics_ContentBase)(this)).u_ComUIAnimationAdapter;
				if ((object)uIAnimationAdapter2 == null)
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 1;
				}
				else
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 0;
				}
			}
		}

		private static void BindCell(YIUIPrefabSlot slot, Item_SkillStatisticsList_Cell cell, List<SkillStatisticsCellData> list, int index, bool playCellShow)
		{
			int num = ((list != null) ? 6 : 3);
			object obj = default;
			bool flag = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					((ETTask)(((UIBase)(cell)).PlayByAnimEventShow())).Coroutine();
					goto IL_0101;
				case 7:
					if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00a0;
				case 1:
					((GameObject)(cell.OwnerGameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00a0;
				case 3:
					num3 = 0;
					goto IL_0121;
				case 4:
					((GameObject)(((UnityEngine.Component)(slot)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00a5;
				default:
					num3 = ((index < list.Count) ? 1 : 0);
					goto IL_0121;
				case 0:
					flag = (byte)num2 != 0;
					if ((UnityEngine.Object)(slot) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00a5;
				case 5:
					{
						((Item_SkillStatisticsList_Cell)(cell)).SetData((SkillStatisticsCellData)(list[index]));
						return;
					}
					IL_00a5:
					obj = cell?.OwnerGameObject;
					num = 7;
					break;
					IL_00a0:
					if (!flag)
					{
						return;
					}
					if (playCellShow)
					{
						num = 2;
						break;
					}
					goto IL_0101;
					IL_0101:
					num = 5;
					break;
					IL_0121:
					num2 = num3;
					num = 0;
					break;
				}
			}
		}
	}
}
