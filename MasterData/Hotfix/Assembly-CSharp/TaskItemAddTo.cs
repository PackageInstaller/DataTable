using System;
using System.Collections.Generic;
using Framework.Helper;
using UnityEngine;

public class TaskItemAddTo : MonoBehaviour
{
	[Header("任务时间")]
	public UILabel uiLabel_dayTime;

	private bool _isDay = true;

	private void RefreshRestTime()
	{
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		List<int> countDown = Misc.GetCountDown(isDay: true);
		if (_isDay)
		{
			uiLabel_dayTime.text = countDown.get_Item(0) - 1 + Localization.Get("CS_AutoExportText144") + (60 + countDown.get_Item(1)) + Localization.Get("CS_AutoExportText146");
			if (countDown.get_Item(1) == 0)
			{
				uiLabel_dayTime.text = countDown.get_Item(0) + Localization.Get("CS_AutoExportText144") + "00分";
			}
		}
		else
		{
			int num = (int)(7 - serverTime_dt.DayOfWeek);
			if (num == 7)
			{
				num = 0;
			}
			uiLabel_dayTime.text = num + Localization.Get("CS_AutoExportText142") + Math.Max(0, countDown.get_Item(0) - 1) + Localization.Get("CS_AutoExportText144");
		}
		Invoke("RefreshRestTime", serverTime_dt.Second);
	}

	public void ShowAnim(bool isDay)
	{
		CancelInvoke("RefreshRestTime");
		_isDay = isDay;
		RefreshRestTime();
	}
}
