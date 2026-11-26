using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class PopperPartyGetBombState : BaseState
{
	private int m_EffectId;

	private bool m_EnterFlag;

	private long m_BombCanTransferTime;

	private uint m_PlayerUID;

	private int m_EntityId;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
	}

	public override void OnUpdate()
	{
		if (m_EnterFlag && TimeUtility.NowMillisecond >= (double)m_BombCanTransferTime)
		{
			m_EnterFlag = false;
			m_entity.GetEntity<HeroEntity>().state.ForceChangeState(EFsmStateType.Idle);
		}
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
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.OverHurt, value: false);
		m_entity.GetEntity<AliveEntity>().data.animator.CrossFade("Idle", 0.25f);
		m_entity.GetEntity<AliveEntity>().state.lockState = false;
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = false;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanPopperPartySkill(canSkill: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: true);
	}

	protected override void EnterDefaultPose()
	{
		m_PlayerUID = AzurWorld.popperPartyMgr.GetPlayerUUID(m_entity);
		m_EntityId = (m_entity.GetEntity<HeroEntity>()?.data?.entityId).GetValueOrDefault();
		m_EnterFlag = true;
		m_BombCanTransferTime = AzurWorld.popperPartyMgr.GetBombCanTransferTime();
		_ = m_BombCanTransferTime;
		_ = TimeUtility.NowMillisecond;
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.OverHurt, value: true);
		m_entity.GetEntity<AliveEntity>().data.animator.CrossFade("Stun", 0.1f);
		m_entity.GetEntity<AliveEntity>().state.lockState = true;
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = true;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanPopperPartySkill(canSkill: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
	}

	public override void OnReset()
	{
		base.OnReset();
	}
}
