namespace VGame.YIUI.CultivationNightHealing
{
	public class NightScheduleStrategyBattle : NightScheduleStrategyBase
	{
		public NightScheduleStrategyBattle(Item_NightScheduleTopOption owner, INightScheduleDetailData data, Action<INightScheduleDetailData, RectTransform> clickNightTopOptionCallback)
			: base(owner, data, clickNightTopOptionCallback)
		{
		}

		public override void UpdateEntryState()
		{
			int num = 2;
			TextMeshProUGUI textMeshProUGUI3 = default;
			NightScheduleBattleData nightScheduleBattleData = default;
			TextMeshProUGUI textMeshProUGUI = default;
			int num2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				int num3;
				switch (num)
				{
				case 3:
					textMeshProUGUI2 = textMeshProUGUI3;
					num3 = nightScheduleBattleData.ShowTitleID;
					goto IL_00c5;
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					num3 = 0;
					goto IL_00c5;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(Lang.GetText((num2), (((byte)(0))) != 0));
						return;
					}
					IL_00c5:
					num2 = num3;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					continue;
				}
				((NightScheduleStrategyBase)(this)).UpdateEntryState();
				nightScheduleBattleData = ((CultivationScheduleComponent)(((NightScheduleStrategyBase)(this)).ScheduleComponent)).GetCurrentNightArrange() as NightScheduleBattleData;
				((GameObject)(((UnityEngine.Component)(((Item_NightScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Owner)).u_ComDifficultyRectTransform)).gameObject)).SetActive((((nightScheduleBattleData != null) ? ((byte)1) : ((byte)0))) != 0);
				TextMeshProUGUI textMeshProUGUI4 = ((Item_NightScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Owner)).u_ComTxt_Diffcult;
				if (nightScheduleBattleData == null)
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 1;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 3;
				}
			}
		}
	}
}
