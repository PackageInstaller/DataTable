using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Story;

public class KiboArenaReplaceEntityFinder : StoryReplaceAliveEntityFinder
{
	public enum KiboArenaRoll
	{
		MyCharacter,
		EnemyCharacter,
		MyFirstKibo,
		EnemyFirstKibo
	}

	public KiboArenaRoll roll;

	public override EntityHandle GetReplaceTargetEntity()
	{
		if (!Macro.IsKiboRingSimulator && KiboDuelAPI.kiboDuelType != ClientKiboDuelType.KiboRing_PVP && KiboDuelAPI.kiboDuelType != ClientKiboDuelType.KiboRing_PVE)
		{
			return null;
		}
		EntityHandle entityHandle = null;
		ulong value = 0uL;
		switch (roll)
		{
		case KiboArenaRoll.MyCharacter:
			entityHandle = AzurWorld.KiboDuelArenaMgr.GetMyPlayerControllingEntity();
			break;
		case KiboArenaRoll.EnemyCharacter:
			entityHandle = AzurWorld.KiboDuelArenaMgr.GetEnemyPlayerControllingEntity();
			break;
		case KiboArenaRoll.MyFirstKibo:
			StoreManager.GetStore<KiboArenaStore>().firstPickInfo.TryGetValue((int)AzurWorld.playerMgr.myPlayerId, out value);
			if (value != 0L)
			{
				entityHandle = AzurWorld.KiboDuelArenaMgr.GetKiboBySourcePetGuid(value);
			}
			break;
		case KiboArenaRoll.EnemyFirstKibo:
		{
			Dictionary<int, ulong> firstPickInfo = StoreManager.GetStore<KiboArenaStore>().firstPickInfo;
			int enemyId = StoreManager.GetStore<KiboArenaStore>().enemyId;
			firstPickInfo.TryGetValue(enemyId, out value);
			if (value != 0L)
			{
				entityHandle = AzurWorld.KiboDuelArenaMgr.GetKiboBySourcePetGuid(value);
			}
			break;
		}
		}
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return null;
		}
		return EntityManager.GetEntity(entityHandle.entity.data.entityId);
	}
}
