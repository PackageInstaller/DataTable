using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public static class MultipleCampaignChestVisual
{
	private const string PARTICLE_CLOSE_CHILD_NAME = "particle/close";

	private const string PARTICLE_OPEN_CHILD_NAME = "particle/open";

	private const string OPEN_ANIM_STATE_NAME = "open";

	public static AliveEntity FindCurrentMultiDungeonChestEntity()
	{
		int dungeonID = AzurWorld.MultipleDungeonMgr.GetDungeonID();
		if (dungeonID <= 0)
		{
			return null;
		}
		int idToType = TDStaminaChestDropTable.GetIdToType(4, dungeonID);
		if (idToType <= 0)
		{
			return null;
		}
		StaminaChestData staminaChestData = AzurWorld.StaminaChestMgr.GetStaminaChestData((uint)idToType);
		if (staminaChestData == null || staminaChestData.worldGuid <= 0)
		{
			return null;
		}
		if (EntityManager.GetAliveEntityToWorldMapId(staminaChestData.worldGuid)?.entity is AliveEntity result)
		{
			return result;
		}
		return AzurWorld.WorldMapMgr.TryGetEntity(staminaChestData.worldGuid)?.entity as AliveEntity;
	}

	public static bool ApplyOpenAnimation(AliveEntity entity = null)
	{
		if (entity == null)
		{
			entity = FindCurrentMultiDungeonChestEntity();
		}
		if (entity == null)
		{
			return false;
		}
		MediaPackUtility.MediaPackPlay("pre_world_active_chest_silver", entity.BindHandle, 1f, EEffectBindType.Local);
		Animator componentInChildren = entity.data.transform.gameObject.GetComponentInChildren<Animator>();
		if (componentInChildren != null)
		{
			componentInChildren.Play("open");
		}
		SetChildActive(entity, "particle/close", isActive: false);
		SetChildActive(entity, "particle/open", isActive: true);
		return true;
	}

	public static bool ApplyClosedStatic(AliveEntity entity = null)
	{
		if (entity == null)
		{
			entity = FindCurrentMultiDungeonChestEntity();
		}
		if (entity == null)
		{
			return false;
		}
		SetChildActive(entity, "particle/close", isActive: true);
		SetChildActive(entity, "particle/open", isActive: false);
		return true;
	}

	public static bool ApplyOpenStatic(AliveEntity entity = null)
	{
		if (entity == null)
		{
			entity = FindCurrentMultiDungeonChestEntity();
		}
		if (entity == null)
		{
			return false;
		}
		Animator componentInChildren = entity.data.transform.gameObject.GetComponentInChildren<Animator>();
		if (componentInChildren != null)
		{
			componentInChildren.Play("open", 0, 1f);
			componentInChildren.Update(0f);
		}
		SetChildActive(entity, "particle/close", isActive: false);
		SetChildActive(entity, "particle/open", isActive: true);
		return true;
	}

	private static void SetChildActive(AliveEntity aliveEntity, string childName, bool isActive)
	{
		if (string.IsNullOrEmpty(childName) || aliveEntity == null)
		{
			return;
		}
		IModel model = aliveEntity.model;
		if (model != null)
		{
			Transform transform = model.Get(childName);
			if (!(transform == null))
			{
				transform.gameObject.SetActive(isActive);
			}
		}
	}
}
