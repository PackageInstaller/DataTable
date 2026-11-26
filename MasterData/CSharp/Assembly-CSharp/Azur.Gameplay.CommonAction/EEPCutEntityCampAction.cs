using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.EEP;

namespace Azur.Gameplay.CommonAction;

public class EEPCutEntityCampAction : EEPEntityGroupAction
{
	protected override void OnExecute()
	{
		base.OnExecute();
		EEPCutEntityCampActionData configEEPData = GetConfigEEPData<EEPCutEntityCampActionData>();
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
		value.CutCampType(m_EntityIdList, configEEPData.campType);
		SetStatus(ECommonActionStatus.Success);
	}
}
