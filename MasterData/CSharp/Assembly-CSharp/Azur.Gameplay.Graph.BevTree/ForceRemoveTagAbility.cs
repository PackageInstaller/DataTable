using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.WorldAbility;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("强制移除TagAbility", 0)]
[Description("强制移除TagAbility")]
public class ForceRemoveTagAbility : GameplayTagOneBaseAction
{
	[Name("TagAbility的资源", 0)]
	[TagAbilityCanvas("")]
	public BBParameter<string> tagAbilityPath;

	protected override string info => $"强制移除TagAbility<b><color=#FF6C6C>[{tagAbilityPath}]</color></b>";

	protected override bool OnPlay()
	{
		if (tagAbilityPath == null || string.IsNullOrEmpty(tagAbilityPath.value))
		{
			return false;
		}
		if (entity == null)
		{
			return false;
		}
		if (!(entity.entity is WorldEntity worldEntity))
		{
			return false;
		}
		ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
		moduleToEntityTagAbilityChange.abilityPath = tagAbilityPath.value;
		moduleToEntityTagAbilityChange.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.All;
		moduleToEntityTagAbilityChange.moduleRid = rid;
		worldEntity.Transmit(ETransmitType.ModuleToEntityRemoveTagAbility, moduleToEntityTagAbilityChange);
		moduleToEntityTagAbilityChange.OnReset();
		PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
		return true;
	}
}
