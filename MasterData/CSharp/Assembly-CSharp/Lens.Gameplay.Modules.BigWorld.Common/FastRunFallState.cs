using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class FastRunFallState : BaseState
{
	public override void OnUpdate()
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

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.FastRunFall, value: true);
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.FallHigh, value: false);
	}

	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.FastRunFall, value: false);
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.FallHigh, value: false);
	}
}
