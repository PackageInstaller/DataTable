using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.EEP;

namespace Azur.Gameplay.CommonAction;

public class EEPAddGameplayTagAction : EEPEntityGroupAction
{
	protected override void OnExecute()
	{
		base.OnExecute();
		EEPAddGameplayTagActionData configEEPData = GetConfigEEPData<EEPAddGameplayTagActionData>();
		if (configEEPData == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (!GetBlackBoardValue<IEEPEntityHandler>("EEP_EntityHandler", out var value) || value == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		bool flag = InitActionEntities(configEEPData, list);
		AzurCollectionPool<List<int>, int>.Release(list);
		if (!flag)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		value.AddGameplayTag(m_EntityIdList, configEEPData.gameplayTag);
		SetStatus(ECommonActionStatus.Success);
	}
}
