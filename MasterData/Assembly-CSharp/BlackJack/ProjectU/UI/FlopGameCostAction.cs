using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FlopGameCostAction : FlopGameCommonAction
{
	protected override void OnStart()
	{
		TearlessGateGridInfo classParam = GetClassParam<TearlessGateGridInfo>("TearlessGateGridInfo");
		TearlessGateEventResultInfo classParam2 = GetClassParam<TearlessGateEventResultInfo>("TearlessGateResultInfo");
		if (classParam2 == null)
		{
			End();
			return;
		}
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(classParam2.EventId);
		if (configDataTearlessGateEventInfo == null)
		{
			End();
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTearlessGateEventInfo.Param1);
		List<BagItem> list = new List<BagItem>();
		new BagItem(configDataItemInfo.ItemType, configDataTearlessGateEventInfo.Param1, -configDataTearlessGateEventInfo.Param2);
		if (classParam != null && GameTask.GetCurGridCtrl().GetItemCtrlByGrid(classParam.Pos) != null)
		{
			GameTask.UpdateCurrency();
			FlopGameGridItemUIController flopGameGridItemUIController = GameTask.GetCurGridCtrl().GetItemCtrlByGrid(classParam.Pos) as FlopGameGridItemUIController;
			if (flopGameGridItemUIController != null)
			{
				Singleton<EventManager>.Instance._0024WNb(EventID.FlopGame_ShowRewardTips, classParam.Pos._0024yEb().ToString(), flopGameGridItemUIController.transform.position, list);
				End();
			}
			else
			{
				End();
			}
		}
		else
		{
			End();
			Singleton<EventManager>.Instance._0024WNb(EventID.FlopGame_ShowRewardTips, "Zero", Vector3.zero, list);
		}
	}
}
