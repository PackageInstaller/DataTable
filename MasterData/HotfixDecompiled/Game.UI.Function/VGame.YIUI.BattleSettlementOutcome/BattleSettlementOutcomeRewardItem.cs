namespace VGame.YIUI.BattleSettlementOutcome
{
	public sealed class BattleSettlementOutcomeRewardItem : BattleSettlementOutcomeRewardItemBase
	{
		public void Update(EBattleSettlementRewardType type, string rewardName, int rewardNum, string suffix, int proportion, int decimalPlaces)
		{
			int num = 0;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					text = ((float)rewardNum / (float)proportion).ToString($"F{decimalPlaces}");
					goto IL_01a2;
				case 7:
					((TMP_Text)(((BattleSettlementOutcomeRewardItemBase)(this)).u_ComText_ValueTextMeshProUGUI)).text = (string)(text);
					goto IL_0171;
				case 4:
					((TMP_Text)(((BattleSettlementOutcomeRewardItemBase)(this)).u_ComText_RewardTextMeshProUGUI)).text = (string)(rewardName);
					num = (string.IsNullOrWhiteSpace(suffix) ? 7 : 8);
					break;
				case 1:
					suffix = "<color=green>" + suffix + "</color>";
					goto IL_0151;
				case 10:
					suffix = "<color=red>" + suffix + "</color>";
					goto IL_0151;
				case 5:
					((TMP_Text)(((BattleSettlementOutcomeRewardItemBase)(this)).u_ComText_ValueTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}{1}"), (string)(text), (string)(suffix)));
					goto IL_0171;
				default:
					text = string.Empty;
					num = ((proportion > ExprUtility.Multiply((-1691519837), (0))) ? 6 : 2);
					break;
				case 2:
					text = rewardNum.ToString();
					goto IL_01a2;
				case 8:
					num = (suffix.Contains("-") ? 10 : 9);
					break;
				case 9:
					if (suffix.Contains("+"))
					{
						num = 1;
						break;
					}
					goto IL_0151;
				case 3:
					{
						((UIStateBinder)(((BattleSettlementOutcomeRewardItemBase)(this)).u_ComRewardType)).ApplyState(((int)type));
						return;
					}
					IL_01a2:
					num = 4;
					break;
					IL_0171:
					num = 3;
					break;
					IL_0151:
					num = 5;
					break;
				}
			}
		}

		public void SetUpDownState(BattleSettlementRewardUpdownState state)
		{
			((GameObject)(((UnityEngine.Component)(((BattleSettlementOutcomeRewardItemBase)(this)).u_ComArrowRectTransform)).gameObject)).SetActive((((state == (BattleSettlementRewardUpdownState)(1)) ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
