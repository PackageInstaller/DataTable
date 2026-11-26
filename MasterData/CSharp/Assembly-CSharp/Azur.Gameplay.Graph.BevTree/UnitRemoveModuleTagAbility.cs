using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldAbility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Category("WorldUnit")]
[Name("移除worldUnit对应模块的TagAbility", 0)]
[Description("移除tagAbility，往worldUnit上移除tag")]
public class UnitRemoveModuleTagAbility : GameplayTagOneBaseAction
{
	[Name("TagAbility的资源", 0)]
	[TagAbilityCanvas("")]
	public BBParameter<string> tagAbilityPath;

	[Name("模块", 0)]
	public BBParameter<TagAbilityComponent.ModuleToUnitTagAbilityChange.ETagAbilityChangeModule> module;

	protected override string info => $"删除{module}模块的TagAbility<b><color=#FF6C6C>[{tagAbilityPath}]</color></b>";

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
		return worldUnit.GetComponent<TagAbilityComponent>()?.ModuleRemoveTagAbility(new TagAbilityComponent.ModuleToUnitTagAbilityChange
		{
			abilityPath = tagAbilityPath.value,
			module = module.value
		}) ?? false;
	}
}
