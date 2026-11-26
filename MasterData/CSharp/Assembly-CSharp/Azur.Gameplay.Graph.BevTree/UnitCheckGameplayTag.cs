using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Category("WorldUnit/GameplayTag")]
[Name("WorldUnit检查GameplayTag", 0)]
[Description("检查WorldUnit是否有指定GameplayTag")]
public class UnitCheckGameplayTag : BaseConditionTask
{
	[Name("目标unitId", 0)]
	public BBParameter<ulong> targetUnitId;

	[Name("GameplayTag", 0)]
	public GameplayTag gameplayTag;

	protected override string info => $"{targetUnitId}拥有GameplayTag<b><color=#12c4a6>[{gameplayTag}]</color></b>";

	protected override bool OnCondition()
	{
		if (targetUnitId == null)
		{
			return false;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(targetUnitId.value);
		if (worldUnit == null)
		{
			MJLog.LogError("GameplayTag 检查失败,找不到对应的worldUnit, UId: {0}", targetUnitId.value, ELogModule.Graph);
			return false;
		}
		return worldUnit.gameplayTagContainer.HasTag(gameplayTag);
	}
}
