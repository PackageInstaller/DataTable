namespace VGame.YIUI.Common
{
	public sealed class Item_AbandoningCultivation : Item_AbandoningCultivationBase
	{
		private const int GiveupCultivationContent = 300127;

		private const int GiveupCultivationTips = 300128;

		private const int CultivationStoryGiveUpContent = 300150;

		private const int CultivationStoryGiveUpTips = 300151;

		public void SetData(bool isAbandonConfirm)
		{
			switch ((!isAbandonConfirm) ? 0 : 1)
			{
			default:
				((Item_AbandoningCultivation)(this)).ShowAbandonConfirm();
				break;
			case 0:
				((Item_AbandoningCultivation)(this)).ShowScheduleProgress();
				break;
			}
		}

		private void ShowScheduleProgress()
		{
			int num = 4;
			int num2 = default;
			string text = default;
			IReadOnlyList<CultivationCharacterBriefData> readOnlyList = default;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((UIBase)(((Item_AbandoningCultivationBase)(this)).CultivationAvatarIconList[num2])).SetActive((((byte)(0))) != 0);
					goto IL_0061;
				case 3:
					((TMP_Text)(((Item_AbandoningCultivationBase)(this)).u_ComTxt_RatingTextMeshProUGUI)).text = (string)(ZString.Format((string)("当前评分：{0}"), (string)(text)));
					readOnlyList = ((CultivationComponent)(cultivationComponent)).GetCharacters();
					num2 = 0;
					goto IL_0276;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0276;
				case 0:
					((UIBase)(((Item_AbandoningCultivationBase)(this)).CultivationAvatarIconList[num2])).SetActive((((byte)(1))) != 0);
					((CultivationAvatarIcon)(((Item_AbandoningCultivationBase)(this)).CultivationAvatarIconList[num2])).Update((CultivationCharacterBriefData)(readOnlyList[num2]));
					goto IL_0061;
				case 6:
					num = ((num2 >= readOnlyList.Count) ? 5 : 0);
					continue;
				case 2:
					{
						if (num2 < ((Item_AbandoningCultivationBase)(this)).CultivationAvatarIconList.Count)
						{
							num = 6;
							continue;
						}
						return;
					}
					IL_0276:
					num = 2;
					continue;
					IL_0061:
					num = 1;
					continue;
				}
				((GameObject)(((UnityEngine.Component)(((Item_AbandoningCultivationBase)(this)).u_ComAbandoningRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(((Item_AbandoningCultivationBase)(this)).u_ComScheduleProgressRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
				int num3 = CultivationUtil.GetPlayableScheduleCount((((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)), (((CultivationComponent)(cultivationComponent)).GetScriptDifficulty()), (((CultivationComponent)(cultivationComponent)).GetScheduleCount()));
				((TMP_Text)(((Item_AbandoningCultivationBase)(this)).u_ComTxtProgressTextMeshProUGUI)).text = (string)(ZString.Format((string)("日程进度：当前第{0}/{1}天"), (((CultivationComponent)(cultivationComponent)).GetScheduleIndex()), (num3)));
				text = YIUIL10N.GetText((((CultivationComponent)(cultivationComponent)).GetRating().NameTextID));
				if (text == "")
				{
					text = "B";
				}
				num = 3;
			}
		}

		private void ShowAbandonConfirm()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((GameObject)(((UnityEngine.Component)(((Item_AbandoningCultivationBase)(this)).u_ComAbandoningRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_AbandoningCultivationBase)(this)).u_ComScheduleProgressRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num = ((!CultivationUtil.IsCycleScriptType((cfg.Cultivation.EScriptType)((int)((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScriptType()))) ? 2 : 1);
					break;
				case 1:
					((TMP_Text)(((Item_AbandoningCultivationBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(Lang.GetText((0x310D6278 ^ 822736423), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					((TMP_Text)(((Item_AbandoningCultivationBase)(this)).u_ComTxtTextMeshProUGUI)).text = (string)(Lang.GetText((ExprUtility.Xor((-657080061), (-657369757))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					return;
				case 2:
					((TMP_Text)(((Item_AbandoningCultivationBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(Lang.GetText((ExprUtility.Multiply((-537014647), (1425965894))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					((TMP_Text)(((Item_AbandoningCultivationBase)(this)).u_ComTxtTextMeshProUGUI)).text = (string)(Lang.GetText((300151), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					return;
				}
			}
		}
	}
}
