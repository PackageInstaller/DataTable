using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.World.WorldInteract;

public class RandomChestAction : WorldInteractActionBase
{
	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) > 1u)
		{
			return;
		}
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null)
		{
			return;
		}
		if (AzurWorld.WorldMapMgr.GetWorldMapUnit(worldEntity.worldData.worldMapId) == null)
		{
			WorldAdapter.ShowFlyMsg("ui_data_update", isWordsKey: true);
			return;
		}
		int spawnerId = AzurWorld.service.map.GetDynamicData(worldEntity.worldData.worldMapId).spawnerId;
		if (!(TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId) == null))
		{
			PageRandomChestRewardParams pageRandomChestRewardParams = new PageRandomChestRewardParams();
			pageRandomChestRewardParams.spawnerId = spawnerId;
			pageRandomChestRewardParams.worldMapId = worldEntity.worldData.worldMapId;
			pageRandomChestRewardParams.worldEntityHandle = worldEntity.BindHandle;
			UIManager.Open(UIPageName.PageRandomChestReward, pageRandomChestRewardParams);
		}
	}
}
