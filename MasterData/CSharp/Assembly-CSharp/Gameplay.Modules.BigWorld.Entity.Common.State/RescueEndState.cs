using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Common;

namespace Gameplay.Modules.BigWorld.Entity.Common.State;

public class RescueEndState : BaseState
{
	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: false);
	}

	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: true);
		base.Leave(toStateId);
	}

	public override void OnUpdate()
	{
		if (m_entity.GetEntity<AliveEntity>().data.playerNetworkState != EPlayerNetworkState.LocalControlled)
		{
			return;
		}
		if (InputManager.GetKeyCache(EInputKeyType.EMainJump))
		{
			m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.Idle);
			m_entity.GetEntity<AliveEntity>().data.animator.CrossFade("Idle", 0.15f);
			return;
		}
		EntityHandle player = m_entity.GetEntity<AliveEntity>().GetPlayer();
		if (player.IsValid() && player.GetEntity<PlayerEntity>().data.playerMoveAxis != MyVector2.zero)
		{
			m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.Idle);
			m_entity.GetEntity<AliveEntity>().data.animator.CrossFade("Idle", 0.15f);
		}
	}
}
