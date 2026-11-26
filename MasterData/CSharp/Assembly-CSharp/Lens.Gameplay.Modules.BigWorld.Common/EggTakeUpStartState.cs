using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.World;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Protocal.Cs;
using RootMotion.FinalIK;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class EggTakeUpStartState : BaseState
{
	private int m_eggEntityId;

	private EntityHandle m_eggEntity;

	private float m_bindEggTime;

	private float m_showUITime;

	private float m_liftStartAnimTime;

	private Transform m_rightHandWeapon;

	private bool m_isBind;

	private bool m_isTakeUp;

	private bool m_isDestroyEgg;

	private int m_ignoreSwitchHeroHandle = -1;

	private EntityHandle m_playerEntity;

	private bool m_forbidApplied;

	private ulong m_hero10099UniqueId;

	private ulong m_hero10098UniqueId;

	private ulong m_hero10097UniqueId;

	private GrounderIK m_grounderIK;

	private bool m_inputLocked;

	protected override void EnterDefaultPose()
	{
		if (AzurWorld.playerMgr?.myPlayerUnitAdapter != null)
		{
			m_playerEntity = EntityManager.MainPlayer;
			m_forbidApplied = true;
			EggTakeupProcessor.Forbid(EForbidReasonType.EggTakeUpState);
			SetVelocity(Vector3.zero);
			m_eggEntityId = blackBoard.eggTakeUpStateArgs.eggEntityId;
			m_eggEntity = EntityManager.GetEntity(m_eggEntityId);
			Vector3 position = m_entity.GetEntity<AliveEntity>().transform.position;
			Vector3 position2 = m_eggEntity.entity.transform.position;
			m_grounderIK = m_entity.GetEntity<AliveEntity>().model.Get<GrounderIK>();
			Vector3 vector = Vector3.zero;
			if (m_grounderIK != null && m_grounderIK.solver != null && m_grounderIK.solver.pelvis != null)
			{
				vector = m_grounderIK.solver.pelvis.IKOffset;
			}
			float num = Vector3.Angle((position2 - (position + vector)).normalized, Vector3.up);
			m_entity.GetEntity<AliveEntity>().SetAnimatorFloat(AnimParamHash.LiftAngle, Mathf.Clamp(90f - num, -30f, 30f));
			m_entity.GetEntity<AliveEntity>().PlayAnimation("Lift_Start");
			m_bindEggTime = (float)BattleConfigManager.Data.bindEggFrameCount * TimeManager.fixedDeltaTime;
			m_showUITime = (float)BattleConfigManager.Data.showEggTakeUpUIFrameCount * TimeManager.fixedDeltaTime;
			m_liftStartAnimTime = m_entity.GetEntity<AliveEntity>().data.animator.GetStateLength("Lift_Start").GetValueOrDefault();
			m_rightHandWeapon = m_entity.GetEntity<AliveEntity>().model.Get("RightHandWeapon");
			m_isBind = false;
			m_isTakeUp = false;
			m_isDestroyEgg = false;
			m_inputLocked = true;
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: false);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: false);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: false);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: false);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Evade, canUse: false);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.UltraSkill, canUse: false);
			InputManager.ForbidPreInput(forbid: false);
			m_ignoreSwitchHeroHandle = m_playerEntity.GetEntity<PlayerEntity>().data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreSwitchHero);
			m_hero10099UniqueId = AddElement(m_entity, 10099).uniqueId;
			m_hero10098UniqueId = AddElement(m_entity, 10098).uniqueId;
			m_hero10097UniqueId = AddElement(m_entity, 10097).uniqueId;
			HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
			heroSetIKWeightTransmitArgs.weight = 1f;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
			heroSetIKWeightTransmitArgs.Free();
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
		if (!m_inputLocked || AzurWorld.playerMgr?.myPlayerUnitAdapter == null)
		{
			return;
		}
		base.OnUpdate();
		if (time < m_bindEggTime)
		{
			Vector3 position = m_entity.GetEntity<AliveEntity>().transform.position;
			Vector3 position2 = m_eggEntity.entity.transform.position;
			m_grounderIK = m_entity.GetEntity<AliveEntity>().model.Get<GrounderIK>();
			Vector3 vector = Vector3.zero;
			if (m_grounderIK != null && m_grounderIK.solver != null && m_grounderIK.solver.pelvis != null)
			{
				vector = m_grounderIK.solver.pelvis.IKOffset;
			}
			Vector3 normalized = (position2 - (position + vector)).normalized;
			float num = Vector3.Angle(normalized, Vector3.up);
			m_entity.GetEntity<AliveEntity>().SetAnimatorFloat(AnimParamHash.LiftAngle, Mathf.Clamp(90f - num, -30f, 30f));
			m_entity.GetEntity<AliveEntity>().SetRotation(Quaternion.LookRotation(normalized.toXZ()));
		}
		else if (!m_isBind)
		{
			Vector3 position3 = m_entity.GetEntity<AliveEntity>().transform.position;
			Vector3 position4 = m_eggEntity.entity.transform.position;
			m_grounderIK = m_entity.GetEntity<AliveEntity>().model.Get<GrounderIK>();
			Vector3 vector2 = Vector3.zero;
			if (m_grounderIK != null && m_grounderIK.solver != null && m_grounderIK.solver.pelvis != null)
			{
				vector2 = m_grounderIK.solver.pelvis.IKOffset;
			}
			Vector3 normalized2 = (position4 - (position3 + vector2)).normalized;
			float num2 = Vector3.Angle(normalized2, Vector3.up);
			m_entity.GetEntity<AliveEntity>().SetAnimatorFloat(AnimParamHash.LiftAngle, Mathf.Clamp(90f - num2, -30f, 30f));
			m_entity.GetEntity<AliveEntity>().SetRotation(Quaternion.LookRotation(normalized2.toXZ()));
			m_isBind = true;
			if (m_eggEntity.IsValid())
			{
				m_eggEntity.entity.transform.position = m_rightHandWeapon.position;
			}
		}
		else if (time < m_showUITime)
		{
			if (m_eggEntity.IsValid())
			{
				m_eggEntity.entity.transform.position = m_rightHandWeapon.position;
			}
		}
		else if (time < m_showUITime + 1f)
		{
			if (m_eggEntity.IsValid())
			{
				m_eggEntity.entity.transform.position = m_rightHandWeapon.position;
			}
			if (!m_isTakeUp)
			{
				m_isTakeUp = true;
				m_entity.GetEntity<AliveEntity>().handler.eggTakeUpHandler.Invoke();
			}
		}
		else if (!m_isDestroyEgg)
		{
			m_isDestroyEgg = true;
			m_entity.GetEntity<AliveEntity>().handler.eggDestroyHandler.Invoke();
		}
		if (m_isDestroyEgg && (m_liftStartAnimTime == 0f || time > m_liftStartAnimTime))
		{
			m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.EggTakeUpEnd);
		}
	}

	public override bool CanLeave(long toStateId)
	{
		if (m_liftStartAnimTime == 0f)
		{
			return true;
		}
		if (time > m_liftStartAnimTime)
		{
			return true;
		}
		return false;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		if (!m_isDestroyEgg)
		{
			m_isDestroyEgg = true;
			m_entity.GetEntity<AliveEntity>().handler.eggDestroyHandler.Invoke();
		}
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
		if (m_forbidApplied)
		{
			m_forbidApplied = false;
			EggTakeupProcessor.EndForbid(EForbidReasonType.EggTakeUpState);
		}
	}

	public void UnLockInput()
	{
		if (m_inputLocked)
		{
			m_inputLocked = false;
			ControlProperty controlProperty = (m_entity?.GetEntity<AliveEntity>())?.data?.controlProperty;
			if (controlProperty != null)
			{
				controlProperty.SetCanMove(canMove: true);
				controlProperty.SetCanRotate(canRotate: true);
				controlProperty.SetCanAttack(canAttack: true);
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
		if (!m_inputLocked && !m_forbidApplied)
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
		m_grounderIK = null;
		m_rightHandWeapon = null;
		m_eggEntity = null;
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
		base.OnReset();
	}
}
