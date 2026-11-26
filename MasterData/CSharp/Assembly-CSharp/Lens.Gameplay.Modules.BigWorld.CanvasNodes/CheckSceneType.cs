using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Scene")]
[Name("检查当前是否在战斗中", 0)]
[Description("检查当前是在战斗中")]
public class CheckSceneType : ConditionTask
{
	protected override bool OnCheck()
	{
		return BattleRelationUtil.IsInBattle(entity);
	}
}
