using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Description("设置空气墙的检测距离")]
[Name("空气墙检测距离", 0)]
public class AirWallSetCheckDistance : EntityOneBaseAction
{
	public BBParameter<float> checkDistance;

	protected override bool OnPlay()
	{
		if (entity == null)
		{
			return false;
		}
		if (checkDistance == null)
		{
			return false;
		}
		return true;
	}
}
