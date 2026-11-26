using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.EEP;

namespace Azur.Gameplay.CommonAction;

public class EEPCutEntitySceneTypeAction : EEPEntityGroupAction
{
	protected override void OnExecute()
	{
		base.OnExecute();
		EEPCutEntitySceneTypeActionData configEEPData = GetConfigEEPData<EEPCutEntitySceneTypeActionData>();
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
		value.CutSceneType(m_EntityIdList, configEEPData.entityScene);
		SetStatus(ECommonActionStatus.Success);
	}
}
