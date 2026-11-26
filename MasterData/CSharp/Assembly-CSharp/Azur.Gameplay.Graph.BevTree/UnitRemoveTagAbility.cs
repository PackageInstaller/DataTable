using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldAbility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("移除TagAbility", 0)]
[Description("移除tagAbility，从unit上移除tag")]
public class UnitRemoveTagAbility : GameplayTagOneBaseAction
{
	[Name("TagAbility的资源", 0)]
	[TagAbilityCanvas("")]
	public BBParameter<string> tagAbilityPath;

	[Name("是否强制移除", 0)]
	public bool isForce;

	[Name("GameplayTag", 0)]
	public GameplayTag gameplayTag;

	protected override string info => $"unit删除TagAbility<b><color=#FF6C6C>[{tagAbilityPath}]</color></b>";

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
