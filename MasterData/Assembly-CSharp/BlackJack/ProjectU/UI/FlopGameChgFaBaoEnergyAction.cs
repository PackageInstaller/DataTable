using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI.RewardToastUI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FlopGameChgFaBaoEnergyAction : FlopGameCommonAction
{
	protected override void OnStart()
	{
		GameTask.MainCtrl.LeftBagCtrl.UpdateFaBaoAni();
		TearlessGateGridInfo classParam = GetClassParam<TearlessGateGridInfo>("TearlessGateGridInfo");
		TearlessGateEventResultInfo classParam2 = GetClassParam<TearlessGateEventResultInfo>("TearlessGateResultInfo");
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(classParam2.EventId);
		if (configDataTearlessGateEventInfo == null || configDataTearlessGateEventInfo.EventType != TearlessGateEventType.TearlessGateEventType_ChangeFabaoEnergy)
		{
			End();
			return;
		}
		Debug.LogWarning("FlopGameChgFaBaoEnergyAction " + configDataTearlessGateEventInfo.Param1);
		int param = configDataTearlessGateEventInfo.Param1;
		FlopGameUITask flopGameUITask = UIUtility.FindUITaskWithType<FlopGameUITask>();
		if (flopGameUITask != null && classParam != null && flopGameUITask.GetCurGridCtrl().GetItemCtrlByGrid(classParam.Pos) != null)
		{
			FlopGameGridItemUIBaseController itemCtrlByGrid = flopGameUITask.GetCurGridCtrl().GetItemCtrlByGrid(classParam.Pos);
			Singleton<EventManager>.Instance._0024xNb(EventID.FlopGame_ShowFatigueTips, classParam.Pos._0024yEb().ToString(), itemCtrlByGrid.transform.position, M_FatigueType.FaBaoEnergy, param);
			End();
		}
		else
		{
			Singleton<EventManager>.Instance._0024xNb(EventID.FlopGame_ShowFatigueTips, "Zero", Vector3.zero, M_FatigueType.FaBaoEnergy, param);
			End();
		}
	}
}
