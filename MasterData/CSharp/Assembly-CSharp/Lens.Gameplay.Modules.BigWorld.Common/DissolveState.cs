using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class DissolveState : BaseState
{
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
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity != null)
		{
			entity.state.lockState = false;
			entity.data.animator.lockState = false;
			entity.data.controlProperty.SetCanSkill(canSkill: true);
			entity.data.controlProperty.SetCanMove(canMove: true);
			entity.data.controlProperty.SetCanAttack(canAttack: true);
			entity.data.controlProperty.SetCanRotate(canRotate: true);
			entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: true);
		}
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		entity.state.lockState = true;
		entity.data.animator.lockState = true;
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		entity.data.controlProperty.SetCanMove(canMove: false);
		entity.data.controlProperty.SetCanAttack(canAttack: false);
		entity.data.controlProperty.SetCanRotate(canRotate: false);
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
		using DissolveArgs dissolveArgs = ClassManager.Get<DissolveArgs>();
		dissolveArgs.dissolveTime = 1f;
		dissolveArgs.delaySolveTime = 0f;
		dissolveArgs.isShow = false;
		dissolveArgs.endCallback = OnDissolveAnimEnd;
		entity.Transmit(ETransmitType.DyingDissolve, dissolveArgs);
		entity.Transmit(ETransmitType.HideAllHud, null);
	}

	private void OnDissolveAnimEnd()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity != null && entity.state.GetCurrentStateType() == EFsmStateType.Dissolve && entity is MonsterEntity monsterEntity)
		{
			monsterEntity?.data?.BelongGroup?.OnEnemyDissolveEnd();
		}
	}
}
