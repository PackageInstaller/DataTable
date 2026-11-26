namespace Lens.Gameplay.Modules.BigWorld.Common;

public class BaseAirState : BaseState
{
	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
		m_entity.GetEntity<AliveEntity>().SetCurrentMoveType(ControlProperty.EMoveType.Air);
	}

	protected override void EnterDefaultPose()
	{
		blackBoard.limitInputPlanar = false;
		m_entity.GetEntity<AliveEntity>().characterMovement.constrainToGround = false;
		m_entity.GetEntity<AliveEntity>().characterMovement.PauseGroundConstraint();
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.useGravity)
		{
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanUseGravity(canUseGravity: false);
		}
	}

	protected override void HandlePlayerInput_localControlled()
	{
		base.HandlePlayerInput_localControlled();
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.movementDirectionType == EMovementDirectionType.Rocker)
		{
			blackBoard.movementDirection += blackBoard.flyVerticalDir * m_entity.GetEntity<AliveEntity>().transform.up;
			blackBoard.canEnterWater = blackBoard.flyVerticalDir == -1;
		}
		else if (m_entity.GetEntity<AliveEntity>().data.controlProperty.movementDirectionType == EMovementDirectionType.NavAgent)
		{
			blackBoard.canEnterWater = true;
		}
		else
		{
			_ = m_entity.GetEntity<AliveEntity>().data.controlProperty.movementDirectionType;
			_ = 3;
		}
		m_entity.GetEntity<AliveEntity>().data.inputVector = blackBoard.movementDirection.ToVector2XZ();
		m_entity.GetEntity<AliveEntity>().data.characterControlProperty.SetMovementDirection(blackBoard.movementDirection);
		m_entity.GetEntity<AliveEntity>().data.moveProperty.SetMoveDirection(blackBoard.movementDirection);
	}

	protected override void HandlePlayerInput_RemoteControlled()
	{
		base.HandlePlayerInput_RemoteControlled();
		m_entity.GetEntity<AliveEntity>().data.inputVector = blackBoard.movementDirection.ToVector2XZ();
		m_entity.GetEntity<AliveEntity>().data.characterControlProperty.SetMovementDirection(blackBoard.movementDirection);
		m_entity.GetEntity<AliveEntity>().data.moveProperty.SetMoveDirection(blackBoard.movementDirection);
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		blackBoard.limitInputPlanar = true;
	}
}
