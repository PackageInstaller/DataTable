using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("添加GameplayTag", 0)]
[Description("给指定entity添加GameplayTag")]
public class AddGameplayTag : GameplayTagOneBaseAction
{
	[Name("目标entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("GameplayTag", 0)]
	public GameplayTag gameplayTag;

	protected override string info => $"{targetEntity}添加GameplayTag<b><color=#FF6C6C>[{gameplayTag}]</color></b>";

	protected override bool OnPlay()
	{
		ulong num = unitId;
		if (targetEntity.value.unitId != 0)
		{
			num = targetEntity.value.unitId;
		}
		if (num != 0)
		{
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(num);
			if (worldUnit == null)
			{
				MJLog.LogError("GameplayTag 添加失败,找不到对应的worldUnit, UId: {0}", num, ELogModule.Graph);
				return false;
			}
			worldUnit.gameplayTagContainer.AddTag(gameplayTag);
			return true;
		}
		Entity entity = base.entity.entity;
		if (targetEntity.value.entity != null)
		{
			entity = targetEntity.value.entity.entity;
		}
		if (entity != null && entity.data != null && entity.data.gameplayTagContainer != null)
		{
			entity.data.gameplayTagContainer.AddTag(gameplayTag);
		}
		return true;
	}
}
