using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class SwitchVirtualStateAction : WorldInteractActionBase
{
	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		WorldInteractData data = Data;
		if (reason != WorldInteractActionInvoker.InteractReason.BtnClick)
		{
			return;
		}
		WorldUnitVirtualStateComponent virtualStateComponent = GetVirtualStateComponent();
		if (virtualStateComponent != null)
		{
			string text = data.overrideParam;
			if (string.IsNullOrEmpty(text))
			{
				text = "1";
			}
			string text2 = "On";
			if (virtualStateComponent.GetVirtualState(text) == "On")
			{
				text2 = "Off";
			}
			if (!(text2 == "Off") || !IsOffStateBlocked())
			{
				virtualStateComponent.SetVirtualState(text2, forcePlay: true, text);
			}
		}
	}

	private WorldUnitVirtualStateComponent GetVirtualStateComponent()
	{
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null)
		{
			return null;
		}
		int worldMapId = worldEntity.worldData.worldMapId;
		return AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId)?.GetComponent<WorldUnitVirtualStateComponent>();
	}

	private bool IsOffStateBlocked()
	{
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null)
		{
			return false;
		}
		int worldMapId = worldEntity.worldData.worldMapId;
		WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId);
		if (worldMapUnit == null)
		{
			return false;
		}
		return worldMapUnit.GetComponent<WorldUnitSwitchGroupSwitchComponent>()?.IsOnlyCanSwitchOn ?? false;
	}
}
