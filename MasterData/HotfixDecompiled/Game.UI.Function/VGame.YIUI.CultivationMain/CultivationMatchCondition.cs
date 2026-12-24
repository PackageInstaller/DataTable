namespace VGame.YIUI.CultivationMain
{
	public sealed class CultivationMatchCondition : CultivationMatchConditionBase
	{
		public void Update(string detail, bool isAchieved)
		{
			((CultivationMatchCondition)(this)).UpdateDetail((string)(detail));
			((CultivationMatchCondition)(this)).UpdateAchieveState(((isAchieved ? ((byte)1) : ((byte)0))) != 0);
		}

		private void UpdateDetail(string detail)
		{
			((TMP_Text)(((CultivationMatchConditionBase)(this)).u_ComText_ConditionTextMeshProUGUI)).text = (string)(detail);
		}

		public void UpdateAchieveState(bool isAchieved)
		{
			((CultivationMatchCondition)(this)).UpdateAchieveState(((isAchieved ? ((byte)1) : ((byte)0))) != 0, (CultivationConstants.ColorHeaderConditionAchieved), (CultivationConstants.ColorHeaderConditionNotAchieved));
		}

		public void UpdateAchieveState(bool isAchieved, Color achievedColor, Color notAchievedColor)
		{
			switch (isAchieved ? 0 : 1)
			{
			default:
				((Graphic)(((CultivationMatchConditionBase)(this)).u_ComText_ConditionTextMeshProUGUI)).color = (achievedColor);
				((GameObject)(((UnityEngine.Component)(((CultivationMatchConditionBase)(this)).u_ComImg_CompleteMarkRectTransform)).gameObject)).Active((((byte)(1))) != 0);
				break;
			case 1:
				((Graphic)(((CultivationMatchConditionBase)(this)).u_ComText_ConditionTextMeshProUGUI)).color = (notAchievedColor);
				((GameObject)(((UnityEngine.Component)(((CultivationMatchConditionBase)(this)).u_ComImg_CompleteMarkRectTransform)).gameObject)).Active((((byte)(0))) != 0);
				break;
			}
		}
	}
}
