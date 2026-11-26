using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("Entity落地", 0)]
[Description("Entity落地")]
public class SpecifiedEntityLandOnAction : EntityUpdateBaseAction
{
	public BBParameter<EntityWrap> checkEntity;

	protected override EStartStatus OnStart()
	{
		if (checkEntity == null)
		{
			return EStartStatus.Failure;
		}
		Entity entity = checkEntity.value.entity.entity;
		if (entity == null)
		{
			return EStartStatus.Failure;
		}
		if (!(entity is AliveEntity aliveEntity))
		{
			return EStartStatus.Failure;
		}
		aliveEntity.StartLandOn(ControlProperty.EMoveType.Ground);
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		if (checkEntity == null)
		{
			return false;
		}
		Entity entity = checkEntity.value.entity.entity;
		if (entity == null)
		{
			return false;
		}
		if (!(entity is AliveEntity aliveEntity))
		{
			return false;
		}
		if (aliveEntity.CheckLandOnComplete())
		{
			OnEndPlay();
		}
		return true;
	}
}
