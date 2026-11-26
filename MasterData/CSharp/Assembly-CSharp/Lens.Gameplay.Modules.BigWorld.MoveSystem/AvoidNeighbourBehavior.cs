namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class AvoidNeighbourBehavior : SteeringBehavior
{
	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		Priority = 5;
	}

	public override void Decorate(DoMoveState state)
	{
	}
}
