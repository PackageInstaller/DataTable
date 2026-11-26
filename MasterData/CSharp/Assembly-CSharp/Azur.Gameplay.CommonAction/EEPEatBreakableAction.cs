using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.CommonAction;

public class EEPEatBreakableAction : EEPEntityDoubleGroupAction
{
	protected override void OnExecute()
	{
		base.OnExecute();
		EEPEatBreakableActionData configEEPData = GetConfigEEPData<EEPEatBreakableActionData>();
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
		List<int> list2 = AzurCollectionPool<List<int>, int>.Get();
		bool flag2 = InitActionSndEntities(configEEPData, list2);
		AzurCollectionPool<List<int>, int>.Release(list2);
		if (!flag2)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		bool flag3 = false;
		for (int i = 0; i < m_EntityIdList.Count; i++)
		{
			WorldEntity worldEntity = EntityManager.GetAliveEntity(m_EntityIdList.get_Item(i))?.GetEntity<WorldEntity>();
			if (worldEntity == null)
			{
				flag3 = true;
				continue;
			}
			WorldEntity worldEntity2 = EntityManager.GetAliveEntity(m_SndEntityIdList.get_Item(i % m_SndEntityIdList.Count))?.GetEntity<WorldEntity>();
			if (worldEntity2 == null || !worldEntity2.isAlive || worldEntity2.worldData.worldType != EWorldObjectType.BreakableItem)
			{
				flag3 = true;
			}
			else if (!(AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity2.worldData.worldUnitId) is BreakableItem breakableItem) || !breakableItem.IsAlive())
			{
				flag3 = true;
			}
			else
			{
				breakableItem?.SetDamageRecord(worldEntity.transform.position, breakableItem.GetEatHpCost(), 0, 0, WorldObjInteractType.InteractAttacked);
			}
		}
		if (flag3)
		{
			SetStatus(ECommonActionStatus.Fail);
		}
		else
		{
			SetStatus(ECommonActionStatus.Success);
		}
	}
}
