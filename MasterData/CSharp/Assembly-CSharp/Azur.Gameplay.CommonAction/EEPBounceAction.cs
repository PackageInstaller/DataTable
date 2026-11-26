using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.CommonAction;

public class EEPBounceAction : EEPEntityGroupAction
{
	protected override void OnExecute()
	{
		base.OnExecute();
		EEPEntityGroupActionData configEEPData = GetConfigEEPData<EEPEntityGroupActionData>();
		if (configEEPData == null)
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
		foreach (int entityId in m_EntityIdList)
		{
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
			if (aliveEntity == null)
			{
				SetStatus(ECommonActionStatus.Fail);
				AzurCollectionPool<List<int>, int>.Release(list);
				return;
			}
			WorldEntity entity = aliveEntity.GetEntity<WorldEntity>();
			AzurWorld.worldUnitMgr.GetWorldUnit(entity.worldData.worldUnitId).GetComponent<BounceComponent>()?.PlayTimeline();
		}
		SetStatus(ECommonActionStatus.Success);
	}
}
