using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class SuYaDungeonChestAction : WorldInteractActionBase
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
		if ((uint)(reason - 1) <= 1u)
		{
			WorldEntity worldEntity = Host.GetWorldEntity();
			if (worldEntity != null)
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				uint value = AzurWorld.StaminaChestMgr.FindBoxIdByBoxEntityId(worldEntity.data.entityId);
				luaOptions.table.Set("staminaChestId", value);
				UIManager.Open("pageStaminaReward", luaOptions);
			}
		}
	}
}
