using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldAbility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("移除TagAbility", 0)]
[Description("移除tagAbility，往entity上移除tag")]
public class RemoveTagAbility : GameplayTagOneBaseAction
{
	[Name("TagAbility的资源", 0)]
	[TagAbilityCanvas("")]
	public BBParameter<string> tagAbilityPath;

	[Name("GameplayTag", 0)]
	public GameplayTag gameplayTag;

	protected override string info => $"删除TagAbility<b><color=#FF6C6C>[{tagAbilityPath}]</color></b>";

	protected override bool OnPlay()
	{
		if (tagAbilityPath == null || string.IsNullOrEmpty(tagAbilityPath.value))
		{
			return false;
		}
		if (unitId != 0)
		{
			return OnUnitPlay();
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
		moduleToEntityTagAbilityChange.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Graph;
		moduleToEntityTagAbilityChange.moduleRid = rid;
		worldEntity.Transmit(ETransmitType.ModuleToEntityRemoveTagAbility, moduleToEntityTagAbilityChange);
		moduleToEntityTagAbilityChange.OnReset();
		PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
		return true;
	}

	protected bool OnUnitPlay()
	{
		if (tagAbilityPath == null || string.IsNullOrEmpty(tagAbilityPath.value))
		{
			return false;
		}
		WorldUnit worldUnit = null;
		worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		if (worldUnit != null)
		{
			TagAbilityComponent component = worldUnit.GetComponent<TagAbilityComponent>();
			if (component == null)
			{
				return false;
			}
			component.ModuleRemoveTagAbility(new TagAbilityComponent.ModuleToUnitTagAbilityChange
			{
				abilityPath = tagAbilityPath.value,
				module = TagAbilityComponent.ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Graph,
				moduleRid = rid
			});
			return true;
		}
		return false;
	}
}
