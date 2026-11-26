using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Category("WorldUnit/GameplayTag")]
[Name("WorldUnit删除GameplayTag", 0)]
[Description("给指定WorldUnit删除GameplayTag")]
public class UnitRemoveGameplayTag : GameplayTagOneBaseAction
{
	[Name("目标worldUnit id", 0)]
	public BBParameter<ulong> targetUnitId;

	[Name("GameplayTag", 0)]
	public GameplayTag gameplayTag;

	protected override string info => $"{targetUnitId}对应unit删除GameplayTag<b><color=#FF6C6C>[{gameplayTag}]</color></b>";

	protected override bool OnPlay()
	{
		if (targetUnitId == null)
		{
			return false;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(targetUnitId.value);
		if (worldUnit == null)
		{
			MJLog.LogError("GameplayTag 移除失败,找不到对应的worldUnit, UId: {0}", targetUnitId.value, ELogModule.Graph);
			return false;
		}
		worldUnit.gameplayTagContainer.RemoveTag(gameplayTag);
		return true;
	}
}
