using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Name("巡逻组结束巡逻", 0)]
[Description("巡逻组结束巡逻")]
public class PatrolGroupEndPatrol : PatrolOneBaseAction
{
	protected override bool OnPlay()
	{
		if (entity.entity is MonsterEntity monsterEntity && monsterEntity != null && monsterEntity.data.BelongGroup != null)
		{
			GroupMoveManager.StopGroupMove(monsterEntity.data.BelongGroup.GroupID);
			return true;
		}
		return false;
	}
}
