using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Story;

public class MultiReplaceEntityFinder : StoryReplaceAliveEntityFinder
{
	public enum MultiRoll
	{
		MVP,
		Second,
		Third
	}

	public MultiRoll roll;

	public override EntityHandle GetReplaceTargetEntity()
	{
		MultiTeamStore store = StoreManager.GetStore<MultiTeamStore>();
		if (store == null)
		{
			return null;
		}
		List<MultTeamNumData> dataList = null;
		store.GetAllTeamData(ref dataList);
		if (dataList == null)
		{
			return null;
		}
		ulong mvp = store.GetMvp();
		EntityHandle entityHandle = null;
		int num = 0;
		switch (roll)
		{
		case MultiRoll.MVP:
			num = (int)mvp;
			break;
		case MultiRoll.Second:
			if (dataList.Count > 1)
			{
				num = ((dataList.get_Item(0).PlayerId == (int)mvp) ? dataList.get_Item(1).PlayerId : dataList.get_Item(0).PlayerId);
			}
			break;
		case MultiRoll.Third:
			if (dataList.Count > 2)
			{
				num = ((dataList.get_Item(2).PlayerId == (int)mvp) ? dataList.get_Item(1).PlayerId : dataList.get_Item(2).PlayerId);
			}
			break;
		}
		if (num != 0)
		{
			MultTeamNumData data = null;
			if (store.TryGetTeamDatByPlayerId(num, out data))
			{
				if (data == null)
				{
					return null;
				}
				entityHandle = EntityManager.GetAliveEntityByUUID(PlayerHelper.GetInternalData(data.Heroes.get_Item(0).HeroId).heroGuid);
			}
			else
			{
				entityHandle = AzurWorld.playerMgr?.myPlayerData?.playerEntity;
			}
		}
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return null;
		}
		return EntityManager.GetEntity(entityHandle.entity.data.entityId);
	}
}
