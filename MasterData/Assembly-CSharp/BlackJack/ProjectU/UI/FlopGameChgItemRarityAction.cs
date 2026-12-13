using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FlopGameChgItemRarityAction : FlopGameCommonAction
{
	protected override void OnStart()
	{
		TearlessGateChangeItemRarityEventResultInfo classParam = GetClassParam<TearlessGateChangeItemRarityEventResultInfo>("TearlessGateResultInfo");
		if (classParam == null || classParam.ToItemList.Count == 0)
		{
			End();
			return;
		}
		Singleton<EventManager>.Instance._0024WNb(EventID.FlopGame_ShowRewardTips, "Zero", Vector3.zero, classParam.ToItemList);
		End();
	}
}
