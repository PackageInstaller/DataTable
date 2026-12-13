using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI.RewardToastUI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FlopGameFatigueCostAction : FlopGameAction
{
	protected override void OnStart()
	{
		TearlessGateGridInfo classParam = GetClassParam<TearlessGateGridInfo>("TearlessGateGridInfo");
		TearlessGateEventResultInfo classParam2 = GetClassParam<TearlessGateEventResultInfo>("TearlessGateResultInfo");
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(classParam2.EventId);
		if (configDataTearlessGateEventInfo == null || configDataTearlessGateEventInfo.EventType != TearlessGateEventType.TearlessGateEventType_ChangeFatigue)
		{
			End();
			return;
		}
		Debug.LogWarning("FlopGameFatigueCostAction " + configDataTearlessGateEventInfo.Param1);
		int param = configDataTearlessGateEventInfo.Param1;
		FlopGameUITask flopGameUITask = UIUtility.FindUITaskWithType<FlopGameUITask>();
		if (flopGameUITask != null && classParam != null && flopGameUITask.GetCurGridCtrl().GetItemCtrlByGrid(classParam.Pos) != null)
		{
			FlopGameGridItemUIBaseController itemCtrlByGrid = flopGameUITask.GetCurGridCtrl().GetItemCtrlByGrid(classParam.Pos);
			flopGameUITask.OnFatigueShow(param, End);
			Singleton<EventManager>.Instance._0024TNb(EventID.FlopGame_ShowFatigueTips, classParam.Pos._0024WEb().ToString(), itemCtrlByGrid.transform.position, M_FatigueType.Fatigue, param);
			End();
		}
		else
		{
			Singleton<EventManager>.Instance._0024TNb(EventID.FlopGame_ShowFatigueTips, "Zero", Vector3.zero, M_FatigueType.Fatigue, param);
			End();
		}
	}
}
