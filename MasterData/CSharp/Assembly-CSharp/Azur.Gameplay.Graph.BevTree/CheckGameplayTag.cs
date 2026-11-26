using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Category("Entity/GameplayTag")]
[Name("检查GameplayTag", 0)]
[Description("检查Entity是否有指定GameplayTag")]
public class CheckGameplayTag : BaseConditionTask
{
	[Name("目标entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("GameplayTag", 0)]
	public GameplayTag gameplayTag;

	protected override string info => $"{targetEntity}拥有GameplayTag<b><color=#12c4a6>[{gameplayTag}]</color></b>";

	protected override bool OnCondition()
	{
		ulong num = unitId;
		if (targetEntity != null && targetEntity.value.unitId != 0)
		{
			num = targetEntity.value.unitId;
		}
		if (num != 0)
		{
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(num);
			if (worldUnit != null && worldUnit.gameplayTagContainer != null)
			{
				return worldUnit.gameplayTagContainer.HasTag(gameplayTag);
			}
		}
		Entity entity = base.entity.entity;
		EntityHandle entityHandle = targetEntity.value.entity;
		if (entityHandle != null)
		{
			entity = entityHandle.entity;
		}
		if (entity == null)
		{
			return false;
		}
		BaseData data = entity.data;
		if (data == null)
		{
			return false;
		}
		return data.gameplayTagContainer?.HasTag(gameplayTag) ?? false;
	}
}
