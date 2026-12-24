namespace VGame.YIUI.IntelReport
{
	public sealed class Item_Schedule : Item_ScheduleBase, IRecycleUI
	{
		public void UpdateData(CultivationScriptSchedulePreviewData data)
		{
			int num = 1;
			cfg.Cultivation.CCultivationSchedule valueOrDefault = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.Error((string)(ZString.Format((string)("{0}日程不合法"), (((CultivationScriptSchedulePreviewData)(data)).ScheduleID))));
					return;
				default:
					valueOrDefault = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).DataMap.GetValueOrDefault(((CultivationScriptSchedulePreviewData)(data)).ScheduleID);
					num = ((valueOrDefault == null) ? 0 : 2);
					break;
				case 2:
					((GameObject)(((UnityEngine.Component)(((Item_ScheduleBase)(this)).u_ComTxt_VSRectTransform)).gameObject)).SetActive((((((cfg.Cultivation.CCultivationSchedule)(valueOrDefault)).Type == (cfg.Cultivation.EScheduleType)2) ? ((byte)1) : ((byte)0))) != 0);
					((TMP_Text)(((Item_ScheduleBase)(this)).u_ComTxt_DateTextMeshProUGUI)).text = (string)(((Item_Schedule)(this)).FormatMonthDay((((cfg.Cultivation.CCultivationSchedule)(valueOrDefault)).CalendarDate)));
					((TMP_Text)(((Item_ScheduleBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((((cfg.Cultivation.CCultivationSchedule)(valueOrDefault)).Name)));
					return;
				}
			}
		}

		public void Recycle()
		{
		}

		private string FormatMonthDay(int input)
		{
			int num = ExprUtility.Rem((input), (10000));
			int num2 = ExprUtility.Divide((num), (100));
			int num3 = num % (100);
			return ZString.Format((string)("{0}月{1}日"), (num2), (num3));
		}
	}
}
