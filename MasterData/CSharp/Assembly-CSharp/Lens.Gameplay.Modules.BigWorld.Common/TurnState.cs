using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class TurnState : BaseState
{
	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		float moveDirection = entity.state.globalData.moveDirection;
		entity.data.animator.SetFloat(AnimParamHash.MoveDirection, moveDirection);
		entity.data.animator.CrossFadeInFixedTime("story_turn", 0.1f);
	}

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
	}

	public override void OnUpdate()
	{
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.state.SetFloat(entity.state.globalData.MoveDirection, 0f);
	}

	public override void OnReset()
	{
		base.OnReset();
	}
}
