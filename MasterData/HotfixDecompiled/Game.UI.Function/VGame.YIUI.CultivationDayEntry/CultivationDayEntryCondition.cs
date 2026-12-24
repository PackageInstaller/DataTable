namespace VGame.YIUI.CultivationDayEntry
{
	public sealed class CultivationDayEntryCondition : CultivationDayEntryConditionBase
	{
		public void Update(string detail, bool isAchieved, bool isMatchDay, bool isLeastAchieved)
		{
			((CultivationDayEntryCondition)(this)).UpdateDetail((string)(detail));
			((CultivationDayEntryCondition)(this)).UpdateAchieveState(((isAchieved ? ((byte)1) : ((byte)0))) != 0, ((isMatchDay ? ((byte)1) : ((byte)0))) != 0, ((isLeastAchieved ? ((byte)1) : ((byte)0))) != 0);
		}

		private void UpdateDetail(string detail)
		{
			((TMP_Text)(((CultivationDayEntryConditionBase)(this)).u_ComText_ConditionTextMeshProUGUI)).text = (string)(detail);
		}

		private void UpdateAchieveState(bool isAchieved, bool isMatchDay, bool isLeastAchieved)
		{
			int num = ((!isAchieved) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((isMatchDay ? 1 : 0) == 0) | isLeastAchieved) ? 2 : 3);
					break;
				default:
					((CultivationDayEntryConditionBase)(this)).ApplyStateComplianceStatus((CultivationDayEntryConditionBase.EComplianceStatus)(ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				case 2:
					((CultivationDayEntryConditionBase)(this)).ApplyStateComplianceStatus((CultivationDayEntryConditionBase.EComplianceStatus)(0));
					return;
				case 3:
					((CultivationDayEntryConditionBase)(this)).ApplyStateComplianceStatus((CultivationDayEntryConditionBase.EComplianceStatus)(2));
					return;
				}
			}
		}
	}
}
