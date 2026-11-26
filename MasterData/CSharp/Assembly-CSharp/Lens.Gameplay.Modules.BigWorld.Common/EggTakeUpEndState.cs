using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.World;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class EggTakeUpEndState : BaseState
{
	private float m_liftEndLagTime;

	private float m_liftEndAnimTime;

	private int m_ignoreSwitchHeroHandle = -1;

	private EntityHandle m_playerEntity;

	private bool m_forbidApplied;

	private ulong m_hero10099UniqueId;

	private ulong m_hero10098UniqueId;

	private ulong m_hero10097UniqueId;

	private bool isLock;

	protected override void EnterDefaultPose()
	{
		if (AzurWorld.playerMgr?.myPlayerUnitAdapter != null)
		{
			m_playerEntity = EntityManager.MainPlayer;
			m_forbidApplied = true;
			EggTakeupProcessor.Forbid(EForbidReasonType.EggTakeUpState);
			m_liftEndLagTime = (float)BattleConfigManager.Data.liftEndLagTimeFrameCount * TimeManager.fixedDeltaTime;
			m_liftEndAnimTime = m_entity.GetEntity<AliveEntity>().data.animator.GetStateLength("Lift_End").GetValueOrDefault();
			m_ignoreSwitchHeroHandle = m_playerEntity.GetEntity<PlayerEntity>().data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreSwitchHero);
			m_hero10099UniqueId = AddElement(m_entity, 10099).uniqueId;
			m_hero10098UniqueId = AddElement(m_entity, 10098).uniqueId;
			m_hero10097UniqueId = AddElement(m_entity, 10097).uniqueId;
			LockInput();
		}
	}

	public IElement AddElement(EntityHandle entity, int elementId)
	{
		ConfigObject element = SkillConfigManager.GetElement(elementId);
		CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
		{
			skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
			source_id = 0L,
			opTime = (ulong)TimeUtility.NowMillisecond
		};
		IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
		element2.SetExecutor(entity, entity, entity);
		element2.Parse(element, SkillSourceStruct.s_default, verifyInfo);
		entity.entity.Execute(element2);
		return element2;
	}

	public void RemoveElement(EntityHandle entity, ulong uniqueId)
	{
		using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
		filterElementTransmitArgs.uniqueId = uniqueId;
		entity.entity.Transmit(ETransmitType.FreeElement, filterElementTransmitArgs);
	}

	public override void OnUpdate()
	{
		if (!m_forbidApplied || AzurWorld.playerMgr?.myPlayerUnitAdapter == null)
		{
			return;
		}
		if (time >= m_liftEndAnimTime)
		{
			m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("Idle", 0.25f);
			m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.Idle);
		}
		else
		{
			if (!(time >= m_liftEndLagTime))
			{
				return;
			}
			UnLockInput();
			if (m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.magnitude > 0f)
			{
				if (m_entity.GetEntity<AliveEntity>().data.onWalk)
				{
					m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("Walk", 0.25f);
				}
				else
				{
					m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("Run", 0.25f);
				}
				m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.Run);
			}
		}
	}

	public override bool CanLeave(long toStateId)
	{
		if (time >= m_liftEndAnimTime)
		{
			return true;
		}
		if (time >= m_liftEndLagTime)
		{
			return true;
		}
		return false;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		m_entity.GetEntity<AliveEntity>().handler.eggTakeUpEndHandler?.Invoke();
		UnLockInput();
		if (m_ignoreSwitchHeroHandle != -1)
		{
			m_playerEntity?.GetEntity<PlayerEntity>()?.data?.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreSwitchHero, m_ignoreSwitchHeroHandle);
			m_ignoreSwitchHeroHandle = -1;
		}
		if (m_hero10099UniqueId != 0L)
		{
			RemoveElement(m_entity, m_hero10099UniqueId);
			m_hero10099UniqueId = 0uL;
		}
		if (m_hero10098UniqueId != 0L)
		{
			RemoveElement(m_entity, m_hero10098UniqueId);
			m_hero10098UniqueId = 0uL;
		}
		if (m_hero10097UniqueId != 0L)
		{
			RemoveElement(m_entity, m_hero10097UniqueId);
			m_hero10097UniqueId = 0uL;
		}
		if (m_entity.GetEntity<AliveEntity>().state.GetState<IFsmState>(toStateId).config.stateName != "Idle")
		{
			HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
			heroSetIKWeightTransmitArgs.weight = 0f;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
			heroSetIKWeightTransmitArgs.Free();
		}
		if (m_forbidApplied)
		{
			m_forbidApplied = false;
			EggTakeupProcessor.EndForbid(EForbidReasonType.EggTakeUpState);
		}
	}

	private void LockInput()
	{
		if (!isLock)
		{
			isLock = true;
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: false);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: false);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: false);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: false);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Evade, canUse: false);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.UltraSkill, canUse: false);
			InputManager.ForbidPreInput(forbid: false);
		}
	}

	public void UnLockInput()
	{
		if (isLock)
		{
			isLock = false;
			ControlProperty controlProperty = (m_entity?.GetEntity<AliveEntity>())?.data?.controlProperty;
			if (controlProperty != null)
			{
				controlProperty.SetCanMove(canMove: true);
				controlProperty.SetCanAttack(canAttack: true);
				controlProperty.SetCanRotate(canRotate: true);
				controlProperty.SetCanSkill(canSkill: true);
				controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: true);
				controlProperty.SetFreezeSkillSlot(ESkillSlotType.Evade, canUse: true);
				controlProperty.SetFreezeSkillSlot(ESkillSlotType.UltraSkill, canUse: true);
			}
			if (EntityManager.MainPlayer == null || m_playerEntity == EntityManager.MainPlayer)
			{
				InputManager.ForbidPreInput(forbid: true);
			}
		}
	}

	public override void OnReset()
	{
		if (!isLock && !m_forbidApplied)
		{
			_ = m_ignoreSwitchHeroHandle;
			_ = -1;
		}
		UnLockInput();
		if (m_forbidApplied)
		{
			m_forbidApplied = false;
			EggTakeupProcessor.EndForbid(EForbidReasonType.EggTakeUpState);
		}
		if (m_ignoreSwitchHeroHandle != -1)
		{
			m_playerEntity?.GetEntity<PlayerEntity>()?.data?.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreSwitchHero, m_ignoreSwitchHeroHandle);
			m_ignoreSwitchHeroHandle = -1;
		}
		if (m_hero10099UniqueId != 0L)
		{
			RemoveElement(m_entity, m_hero10099UniqueId);
			m_hero10099UniqueId = 0uL;
		}
		if (m_hero10098UniqueId != 0L)
		{
			RemoveElement(m_entity, m_hero10098UniqueId);
			m_hero10098UniqueId = 0uL;
		}
		if (m_hero10097UniqueId != 0L)
		{
			RemoveElement(m_entity, m_hero10097UniqueId);
			m_hero10097UniqueId = 0uL;
		}
		m_playerEntity = null;
		m_liftEndAnimTime = 0f;
		m_liftEndLagTime = 0f;
		base.OnReset();
	}
}
