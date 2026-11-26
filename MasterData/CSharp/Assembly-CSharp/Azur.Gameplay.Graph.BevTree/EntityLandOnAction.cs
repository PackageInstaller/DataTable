using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Name("落地", 0)]
[Description("自身落地")]
public class EntityLandOnAction : EntityUpdateBaseAction
{
	protected override EStartStatus OnStart()
	{
		entity.GetEntity<AliveEntity>().StartLandOn(ControlProperty.EMoveType.Ground);
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		if (entity.GetEntity<AliveEntity>().CheckLandOnComplete())
		{
			OnEndPlay();
		}
		return true;
	}
}
