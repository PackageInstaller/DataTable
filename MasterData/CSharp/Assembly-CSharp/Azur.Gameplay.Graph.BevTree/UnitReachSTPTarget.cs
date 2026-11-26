using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Category("WorldUnit")]
[Name("WorldUnit 设置到达STP目标点位", 0)]
[Description("设置到达STP目标点位")]
public class UnitReachSTPTarget : CommonOneBaseAction
{
	[Name("是否到达STP点位", 0)]
	public bool isReach;

	protected override bool OnPlay()
	{
		if (!(AzurWorld.worldUnitMgr.GetWorldUnit(unitId) is WorldNpc worldNpc))
		{
			return false;
		}
		worldNpc.SetReachSTPPos(isReach);
		return true;
	}
}
