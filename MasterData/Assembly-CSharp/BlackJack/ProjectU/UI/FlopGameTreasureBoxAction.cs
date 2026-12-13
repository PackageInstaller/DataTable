using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FlopGameTreasureBoxAction : FlopGameAction
{
	protected override void OnStart()
	{
		TearlessGateGridInfo classParam = GetClassParam<TearlessGateGridInfo>("TearlessGateGridInfo");
		TearlessGateResultInfo classParam2 = GetClassParam<TearlessGateResultInfo>("TearlessGateResultInfo");
		bool structParam = GetStructParam<bool>("IsLast");
		Debug.LogWarning("FlopGameTreasureBoxAction start ~~~~~~~~~~~ ");
		List<BagItem> list = new List<BagItem>();
		if (classParam2 != null)
		{
			if (classParam2 is TearlessGateDropEventResultInfo tearlessGateDropEventResultInfo)
			{
				list.AddRange(tearlessGateDropEventResultInfo.DropItems);
			}
			FlopGameUITask flopGameUITask = UIUtility.FindUITaskWithType<FlopGameUITask>();
			if (classParam != null && flopGameUITask.GetCurGridCtrl().GetItemCtrlByGrid(classParam.Pos) != null)
			{
				FlopGameGridItemUIController flopGameGridItemUIController = flopGameUITask.GetCurGridCtrl().GetItemCtrlByGrid(classParam.Pos) as FlopGameGridItemUIController;
				if (flopGameGridItemUIController != null)
				{
					Singleton<EventManager>.Instance._0024tNb(EventID.FlopGame_ShowRewardTips, classParam.Pos._0024WEb().ToString(), flopGameGridItemUIController.transform.position, list);
					if (structParam)
					{
						flopGameGridItemUIController.ShowEventDisAppear(null);
					}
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
				Singleton<EventManager>.Instance._0024tNb(EventID.FlopGame_ShowRewardTips, "Zero", Vector3.zero, list);
			}
			if (FlopGameUtils.HasGateFishCoin(list))
			{
				flopGameUITask.MainCtrl.UpdateCurrencyCtrl(_1: true);
			}
		}
		else
		{
			End();
		}
	}
}
