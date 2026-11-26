namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class SimpleMovePipeline : MovePostPipeline
{
	private DoMoveState m_state;

	public override void PostPipeLine(DoMoveState state, float deltaTime)
	{
		base.PostPipeLine(state, deltaTime);
		m_state = state;
		m_state.CurrentSpeed = m_state.TargetSpeed;
		m_state.CurrentDirection = m_state.TargetDirection;
		m_state.CurrentRotation = m_state.TargetRotation;
		m_state.CurrentVelocity = m_state.TargetVelocity;
	}
}
