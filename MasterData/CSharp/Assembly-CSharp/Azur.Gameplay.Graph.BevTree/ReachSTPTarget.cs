using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Name("NpcEntity 设置到达STP目标点位", 0)]
[Description("NpcEntity设置到达STP目标点位")]
public class ReachSTPTarget : CommonOneBaseAction
{
	[Name("是否到达STP点位", 0)]
	public bool isReach;

	protected override bool OnPlay()
	{
		NpcEntity npcEntity = entity?.GetEntity<NpcEntity>();
		if (npcEntity == null)
		{
			return false;
		}
		npcEntity.data.SetReachedSTPPos(isReach);
		return true;
	}
}
