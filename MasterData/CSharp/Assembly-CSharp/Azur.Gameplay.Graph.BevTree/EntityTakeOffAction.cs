using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Name("起飞", 0)]
[Description("自身起飞")]
public class EntityTakeOffAction : EntityUpdateBaseAction
{
	protected override EStartStatus OnStart()
	{
		entity.GetEntity<AliveEntity>().StartTakeOff();
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		if (entity.GetEntity<AliveEntity>().CheckTakeOffComplete())
		{
			OnEndPlay();
		}
		return true;
	}
}
