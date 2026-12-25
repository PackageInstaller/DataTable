using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FlopGameBattleResultAction : FlopGameAction
{
	protected override void OnStart()
	{
		TearlessGateBattleEventResultInfo classParam = GetClassParam<TearlessGateBattleEventResultInfo>("TearlessGateResultInfo");
		bool structParam = GetStructParam<bool>("IsLast");
		List<BagItem> list = new List<BagItem>();
		if (classParam != null)
		{
			list.AddRange(classParam.RewardItems);
			FlopGameUITask flopGameUITask = UIUtility.FindUITaskWithType<FlopGameUITask>();
			if (flopGameUITask.GetCurGridCtrl().GetItemCtrlByGrid(classParam.Pos) != null)
			{
				FlopGameGridItemUIController flopGameGridItemUIController = flopGameUITask.GetCurGridCtrl().GetItemCtrlByGrid(classParam.Pos) as FlopGameGridItemUIController;
				if (flopGameGridItemUIController != null)
				{
					Singleton<EventManager>.Instance._0024COb(EventID.FlopGame_ShowRewardTips, classParam.Pos._0024eFb().ToString(), flopGameGridItemUIController.transform.position, list);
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
				Singleton<EventManager>.Instance._0024COb(EventID.FlopGame_ShowRewardTips, "Zero", Vector3.zero, list);
			}
			if (FlopGameUtils.HasGateFishCoin(list))
			{
				flopGameUITask.MainCtrl.UpdateCurrencyCtrl(p1: true);
			}
		}
		else
		{
			End();
		}
	}
}
