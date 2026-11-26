using Azur.Gameplay.Dungeon;
using Azur.Gameplay.WorldPlayable.CommonMountItem;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class MountItemAction : WorldInteractActionBase
{
	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		WorldInteractData data = Data;
		if (reason != WorldInteractActionInvoker.InteractReason.BtnClick)
		{
			return;
		}
		WorldEntity worldEntity = Host?.GetWorldEntity();
		if (worldEntity == null || !worldEntity.IsValid())
		{
			return;
		}
		GameObject gameObject = worldEntity.data.transform?.gameObject;
		if (gameObject == null)
		{
			return;
		}
		int spawnerId = worldEntity.worldData.spawnerId;
		int worldGuid = worldEntity.GetWorldGuid();
		IDungeonPlayingManager dungeonPlayingManager = AzurWorld.DungeonMgr?.GetDungeonPlayingManager();
		if (dungeonPlayingManager != null)
		{
			CommonMountItemManager orCreateComponent = dungeonPlayingManager.GetOrCreateComponent<CommonMountItemManager>();
			if (orCreateComponent != null && orCreateComponent.Mount(gameObject, spawnerId, null, worldGuid) > 0)
			{
				AzurWorld.InteractMgr.RemoveWorldInteract(data.sId);
			}
		}
	}
}
