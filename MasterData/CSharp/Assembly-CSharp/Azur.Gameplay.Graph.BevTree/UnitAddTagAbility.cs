using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldAbility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("为unit添加TagAbility", 0)]
[Description("添加tagAbility，往unit上加tag")]
public class UnitAddTagAbility : GameplayTagOneBaseAction
{
	[Name("TagAbility的资源", 0)]
	[TagAbilityCanvas("")]
	public BBParameter<string> tagAbilityPath;

	[Name("添加类型", 0)]
	public AddTagAbility.EAddTagAbilityType addType;

	protected override string info => $"为unit添加TagAbility<b><color=#FF6C6C>[{tagAbilityPath}]</color></b>";

	protected override bool OnPlay()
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
			TagAbilityComponent.ModuleToUnitTagAbilityChange args = new TagAbilityComponent.ModuleToUnitTagAbilityChange
			{
				abilityPath = tagAbilityPath.value,
				module = TagAbilityComponent.ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Graph,
				moduleRid = rid
			};
			component.ModuleAddTagAbility(args);
			if (addType == AddTagAbility.EAddTagAbilityType.Once)
			{
				component.ModuleRemoveTagAbility(args);
			}
			return true;
		}
		return false;
	}
}
