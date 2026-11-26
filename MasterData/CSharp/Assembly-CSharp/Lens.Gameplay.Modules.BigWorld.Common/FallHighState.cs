using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class FallHighState : BaseState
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
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.animator.SetBool(AnimParamHash.Fall, value: false);
		entity.data.animator.SetBool(AnimParamHash.FastRunFall, value: false);
		entity.data.animator.SetBool(AnimParamHash.FallHigh, value: true);
		if (entity.data.isMainControl)
		{
			EntityManager.GetAliveEntity(entity.data.playerId).GetEntity<PlayerEntity>().data.SetObstacleCrossingCount(0);
		}
	}

	public override void Leave(long toStateId)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.animator.SetBool(AnimParamHash.Fall, value: false);
		entity.data.animator.SetBool(AnimParamHash.FastRunFall, value: false);
		entity.data.animator.SetBool(AnimParamHash.FallHigh, value: false);
	}
}
