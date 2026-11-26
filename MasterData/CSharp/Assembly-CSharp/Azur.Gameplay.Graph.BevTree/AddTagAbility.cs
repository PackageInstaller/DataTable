using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldAbility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("添加TagAbility", 0)]
[Description("添加tagAbility，往entity上加tag")]
public class AddTagAbility : GameplayTagOneBaseAction
{
	public enum EAddTagAbilityType
	{
		[Name("正常", 0)]
		Normal,
		[Name("添加完立刻删除", 0)]
		Once
	}

	[Name("TagAbility的资源", 0)]
	[TagAbilityCanvas("")]
	public BBParameter<string> tagAbilityPath;

	[Name("添加类型", 0)]
	public EAddTagAbilityType addType;

	protected override string info => $"添加TagAbility<b><color=#FF6C6C>[{tagAbilityPath}]</color></b>";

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
		worldEntity.Transmit(ETransmitType.ModuleToEntityAddTagAbility, moduleToEntityTagAbilityChange);
		if (addType == EAddTagAbilityType.Once)
		{
			worldEntity.Transmit(ETransmitType.ModuleToEntityRemoveTagAbility, moduleToEntityTagAbilityChange);
		}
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
			TagAbilityComponent.ModuleToUnitTagAbilityChange args = new TagAbilityComponent.ModuleToUnitTagAbilityChange
			{
				abilityPath = tagAbilityPath.value,
				module = TagAbilityComponent.ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Graph,
				moduleRid = rid
			};
			component.ModuleAddTagAbility(args);
			if (addType == EAddTagAbilityType.Once)
			{
				component.ModuleRemoveTagAbility(args);
			}
			return true;
		}
		return false;
	}
}
