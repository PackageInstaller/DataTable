using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldAbility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("强制移除UnitTagAbility", 0)]
[Description("强制移除UnitTagAbility")]
public class UnitForceRemoveTagAbility : GameplayTagOneBaseAction
{
	[Name("TagAbility的资源", 0)]
	[TagAbilityCanvas("")]
	public BBParameter<string> tagAbilityPath;

	protected override string info => $"强制移除UnitTagAbility<b><color=#FF6C6C>[{tagAbilityPath}]</color></b>";

	protected override bool OnPlay()
	{
		if (tagAbilityPath == null || string.IsNullOrEmpty(tagAbilityPath.value))
		{
			return false;
		}
		WorldUnit worldUnit = null;
		worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		if (worldUnit == null)
		{
			return false;
		}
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
}
