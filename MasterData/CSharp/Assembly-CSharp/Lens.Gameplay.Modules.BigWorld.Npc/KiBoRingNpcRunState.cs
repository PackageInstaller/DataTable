using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld.Npc;

public class KiBoRingNpcRunState : BaseState
{
	private int m_npcMoveInteger;

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().SetAnimatorInteger(AnimParamHash.MoveStateEnum, 3);
	}

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}
}
