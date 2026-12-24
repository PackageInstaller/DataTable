namespace VGame.YIUI.PVPBattleRecordDetails
{
	public sealed class Group_CharacterAttri_Content : Group_CharacterAttri_ContentBase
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

		public void SetData(bool isOur, bool isWin, List<CharacterAttriCellData> list, string timeDes, bool playShow = true)
		{
			int num = 1;
			Group_CharacterAttri_Content group_CharacterAttri_Content5 = default;
			Group_CharacterAttri_Content group_CharacterAttri_Content3 = default;
			Group_CharacterAttri_Content group_CharacterAttri_Content6 = default;
			int num5 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			Group_CharacterAttri_Content group_CharacterAttri_Content = default;
			int num2 = default;
			while (true)
			{
				Group_CharacterAttri_Content group_CharacterAttri_Content4;
				int num4;
				Group_CharacterAttri_Content group_CharacterAttri_Content2;
				int num3;
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 9:
					group_CharacterAttri_Content4 = group_CharacterAttri_Content5;
					num4 = 1;
					goto IL_0163;
				case 6:
					group_CharacterAttri_Content2 = group_CharacterAttri_Content3;
					num3 = 0;
					goto IL_013a;
				default:
					if ((UnityEngine.Object)(((Group_CharacterAttri_ContentBase)(this)).u_ComTxt_TimeTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_00e1;
				case 8:
					((Group_CharacterAttri_ContentBase)(group_CharacterAttri_Content6)).ApplyStateSide((Group_CharacterAttri_ContentBase.ESide)(num5));
					if (!isWin)
					{
						group_CharacterAttri_Content5 = this;
						num = 9;
					}
					else
					{
						group_CharacterAttri_Content5 = this;
						num = 3;
					}
					break;
				case 4:
					if (!isOur)
					{
						group_CharacterAttri_Content3 = this;
						num = 0;
					}
					else
					{
						group_CharacterAttri_Content3 = this;
						num = 6;
					}
					break;
				case 7:
					textMeshProUGUI2 = textMeshProUGUI;
					text = string.Empty;
					goto IL_0115;
				case 3:
					group_CharacterAttri_Content4 = group_CharacterAttri_Content5;
					num4 = 0;
					goto IL_0163;
				case 10:
					textMeshProUGUI2 = ((Group_CharacterAttri_ContentBase)(this)).u_ComTxt_TimeTextMeshProUGUI;
					text = timeDes;
					if (text == null)
					{
						obj = text;
						textMeshProUGUI = textMeshProUGUI2;
						num = 7;
						break;
					}
					goto IL_0115;
				case 2:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
					goto IL_00e1;
				case 0:
					group_CharacterAttri_Content2 = group_CharacterAttri_Content3;
					num3 = 1;
					goto IL_013a;
				case 5:
					{
						((Group_CharacterAttri_ContentBase)(group_CharacterAttri_Content)).ApplyStateResult((Group_CharacterAttri_ContentBase.EResult)(num2));
						((Group_CharacterAttri_Content)(this)).BindAndShow((List<CharacterAttriCellData>)(list), ((playShow ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0163:
					num2 = num4;
					group_CharacterAttri_Content = group_CharacterAttri_Content4;
					num = 5;
					break;
					IL_0115:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 2;
					break;
					IL_00e1:
					num = 4;
					break;
					IL_013a:
					num5 = num3;
					group_CharacterAttri_Content6 = group_CharacterAttri_Content2;
					num = 8;
					break;
				}
			}
		}

		private void BindAndShow(List<CharacterAttriCellData> list, bool playShow)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Group_CharacterAttri_Content)(this)).SampleShowEnd();
					goto IL_0030;
				case 2:
					((ETTask)(((UIBase)(this)).PlayByAnimEventShow())).Coroutine();
					goto IL_0030;
				case 1:
					{
						Group_CharacterAttri_Content.BindCell((YIUIPrefabSlot)(((Group_CharacterAttri_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_3YIUIPrefabSlot), (Item_CharacterAttriList_Cell)(((Group_CharacterAttri_ContentBase)(this)).u_UIItem_CharacterAttriList_Cell_3), (List<CharacterAttriCellData>)(list), (0), ((((playShow ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						Group_CharacterAttri_Content.BindCell((YIUIPrefabSlot)(((Group_CharacterAttri_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_2YIUIPrefabSlot), (Item_CharacterAttriList_Cell)(((Group_CharacterAttri_ContentBase)(this)).u_UIItem_CharacterAttriList_Cell_2), (List<CharacterAttriCellData>)(list), (ExprUtility.Xor((-2097817526), (-2097817525))), ((((playShow ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						Group_CharacterAttri_Content.BindCell((YIUIPrefabSlot)(((Group_CharacterAttri_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_1YIUIPrefabSlot), (Item_CharacterAttriList_Cell)(((Group_CharacterAttri_ContentBase)(this)).u_UIItem_CharacterAttriList_Cell_1), (List<CharacterAttriCellData>)(list), (2), ((((playShow ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0030:
					num = 1;
					continue;
				}
				if ((UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = ((!playShow) ? 3 : 2);
			}
		}

		private void SampleShowEnd()
		{
			int num = 1;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((UIAnimationAdapter)(uIAnimationAdapter)).SampleAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (1908845755));
					return;
				}
				UIAnimationAdapter uIAnimationAdapter2 = ((Group_CharacterAttri_ContentBase)(this)).u_ComUIAnimationAdapter;
				if ((object)uIAnimationAdapter2 == null)
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 2;
				}
				else
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 0;
				}
			}
		}

		private static void BindCell(YIUIPrefabSlot slot, Item_CharacterAttriList_Cell cell, List<CharacterAttriCellData> list, int index, bool playCellShow)
		{
			int num = ((list == null) ? 2 : 5);
			bool flag = default;
			int num3 = default;
			object obj = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 7:
					((ETTask)(((UIBase)(cell)).PlayByAnimEventShow())).Coroutine();
					goto IL_004d;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0121;
				case 6:
					((GameObject)(cell.OwnerGameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00de;
				case 1:
					flag = (byte)num3 != 0;
					if ((UnityEngine.Object)(slot) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00c9;
				default:
					num2 = ((index < list.Count) ? 1 : 0);
					goto IL_0121;
				case 4:
					((GameObject)(((UnityEngine.Component)(slot)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00c9;
				case 3:
					if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00de;
				case 0:
					{
						((Item_CharacterAttriList_Cell)(cell)).SetData((CharacterAttriCellData)(list[index]));
						return;
					}
					IL_00de:
					if (!flag)
					{
						return;
					}
					if (playCellShow)
					{
						num = 7;
						break;
					}
					goto IL_004d;
					IL_00c9:
					obj = cell?.OwnerGameObject;
					num = 3;
					break;
					IL_0121:
					num3 = num2;
					num = 1;
					break;
					IL_004d:
					num = 0;
					break;
				}
			}
		}
	}
}
