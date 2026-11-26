using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class CaressState : BaseState
{
	private const string m_NormalMediaPackName = "pre_pet_happy";

	private const string m_NormalPath = "Effect/Common/Expression/pre_pet_happy.prefab";

	private const string m_Special01MediaPackName = "pre_pet_special_fondle_01";

	private const string m_Special01Path = "Effect/Common/pre_pet_special_fondle_01.prefab";

	private const string m_Special02MediaPackName = "pre_pet_special_fondle_02";

	private const string m_Special02Path = "Effect/Common/pre_pet_special_fondle_02.prefab";

	private const string m_SpecialTrailMediaPackName = "pre_pet_special_fondle_trail";

	private const string m_SpecialTrailPath = "Effect/Common/pre_pet_special_fondle_trail.prefab";

	private EntityHandle m_Hero;

	private bool m_Entered;

	private bool m_AddNotify;

	private bool m_CustomEffect;

	private bool m_IsSpecial;

	private int m_moveModeId;

	private EffectPool.EffectHandleRef m_NormalEffectHandleRef;

	private EffectPool.EffectHandleRef m_Special01EffectHandleRef;

	private EffectPool.EffectHandleRef m_Special02EffectHandleRef;

	private EffectPool.EffectHandleRef m_SpecialTrailEffectHandleRef;

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.KiboStartCaress, OnStartCaress);
		m_entity.GetEntity<AliveEntity>().data.animator.stateNotify.Add(OnStateNotify);
	}

	public override void OnReset()
	{
		base.OnReset();
		FreeEffect();
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.KiboStartCaress, OnStartCaress);
		m_entity.GetEntity<AliveEntity>().data.animator.stateNotify.Remove(OnStateNotify);
		m_AddNotify = false;
		m_Entered = false;
		m_IsSpecial = false;
		m_CustomEffect = false;
		m_Hero = null;
	}

	private void OnStartCaress(BaseTriggerParams obj)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (!(obj is StartCaressTriggerParams startCaressTriggerParams) || startCaressTriggerParams.KiboID != entity.data.entityId)
		{
			return;
		}
		m_Hero = EntityManager.GetHero(startCaressTriggerParams.HeroID);
		entity.state.SetBool(entity.state.globalData.Caress, v: true);
		entity.SafeSetPosition(startCaressTriggerParams.TargetPosition);
		m_CustomEffect = GetKiboConfig().petFoundleEffect == 1;
		HeroEntity entity2 = m_Hero.GetEntity<HeroEntity>();
		int kiboConfigId = GetKiboConfigId();
		m_IsSpecial = false;
		for (int i = 0; i < entity2.data.heroConfig.kiboId.Count; i++)
		{
			if (kiboConfigId == entity2.data.heroConfig.kiboId.get_Item(i))
			{
				m_IsSpecial = true;
			}
		}
	}

	public override void OnLateUpdate()
	{
		base.OnLateUpdate();
		PetEntity entity = m_entity.GetEntity<PetEntity>();
		if (entity != null && !entity.data.IsPresent())
		{
			entity.data.animator.CrossFade("Idle");
			if (entity.state.currentState is CaressState)
			{
				entity.state.ChangeState(EFsmStateType.Idle);
			}
		}
		else if (m_Entered && !m_CustomEffect && m_IsSpecial)
		{
			Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = m_entity.GetEntity<AliveEntity>().data.animator.GetCurrentAnimatorStateInfo(0);
			if (m_Special01EffectHandleRef.effectHandle == null && currentAnimatorStateInfo.name == "Fondle_Start" && currentAnimatorStateInfo.normalizedTime * 60.0 >= 4.0)
			{
				EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
				effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.AnimatorTimeline);
				effectTransmitArgs.id = EffectManager.GetEffectId();
				effectTransmitArgs.rotateType = EEffectRotateType.BindPoint;
				effectTransmitArgs.bindType = EEffectBindType.Local;
				effectTransmitArgs.duration = -1;
				effectTransmitArgs.path = "Effect/Common/pre_pet_special_fondle_01.prefab";
				effectTransmitArgs.resourceId = "Effect/Common/pre_pet_special_fondle_01.prefab".GetHashCode();
				effectTransmitArgs.freezeRotX = true;
				effectTransmitArgs.freezeRotY = true;
				effectTransmitArgs.freezeRotZ = true;
				effectTransmitArgs.effectType = EffectType.Normal;
				effectTransmitArgs.startFrame = 0;
				effectTransmitArgs.bindTarget = EEffectBindTarget.Self;
				effectTransmitArgs.mediaPackName = "pre_pet_special_fondle_01";
				effectTransmitArgs.manualUpdate = false;
				effectTransmitArgs.scale = Vector3.one;
				effectTransmitArgs.bindScaleType = EEffectScaleType.World;
				m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
				m_Special01EffectHandleRef = effectTransmitArgs.effectHandleRef;
				effectTransmitArgs.Free();
			}
			if (m_Special02EffectHandleRef.effectHandle == null && currentAnimatorStateInfo.name == "Fondle_End" && currentAnimatorStateInfo.normalizedTime * 60.0 >= 41.0)
			{
				EffectTransmitArgs effectTransmitArgs2 = ClassManager.Get<EffectTransmitArgs>();
				effectTransmitArgs2.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.AnimatorTimeline);
				effectTransmitArgs2.id = EffectManager.GetEffectId();
				effectTransmitArgs2.rotateType = EEffectRotateType.BindPoint;
				effectTransmitArgs2.bindType = EEffectBindType.Local;
				effectTransmitArgs2.bindPoint = "Hips";
				effectTransmitArgs2.duration = -1;
				effectTransmitArgs2.path = "Effect/Common/pre_pet_special_fondle_02.prefab";
				effectTransmitArgs2.resourceId = "Effect/Common/pre_pet_special_fondle_02.prefab".GetHashCode();
				effectTransmitArgs2.freezeRotX = true;
				effectTransmitArgs2.freezeRotY = true;
				effectTransmitArgs2.freezeRotZ = true;
				effectTransmitArgs2.effectType = EffectType.Normal;
				effectTransmitArgs2.startFrame = 0;
				effectTransmitArgs2.bindTarget = EEffectBindTarget.Self;
				effectTransmitArgs2.mediaPackName = "pre_pet_special_fondle_02";
				effectTransmitArgs2.manualUpdate = false;
				effectTransmitArgs2.scale = Vector3.one;
				effectTransmitArgs2.bindScaleType = EEffectScaleType.World;
				m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.CreateEffect, effectTransmitArgs2);
				m_Special02EffectHandleRef = effectTransmitArgs2.effectHandleRef;
				effectTransmitArgs2.Free();
			}
			if (m_SpecialTrailEffectHandleRef.effectHandle == null && currentAnimatorStateInfo.name == "Fondle_End" && currentAnimatorStateInfo.normalizedTime * 60.0 >= 35.0)
			{
				EffectTransmitArgs effectTransmitArgs3 = ClassManager.Get<EffectTransmitArgs>();
				effectTransmitArgs3.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.AnimatorTimeline);
				effectTransmitArgs3.id = EffectManager.GetEffectId();
				effectTransmitArgs3.rotateType = EEffectRotateType.BindPoint;
				effectTransmitArgs3.bindType = EEffectBindType.Local;
				effectTransmitArgs3.duration = -1;
				effectTransmitArgs3.path = "Effect/Common/pre_pet_special_fondle_trail.prefab";
				effectTransmitArgs3.resourceId = "Effect/Common/pre_pet_special_fondle_trail.prefab".GetHashCode();
				effectTransmitArgs3.freezeRotX = true;
				effectTransmitArgs3.freezeRotY = true;
				effectTransmitArgs3.freezeRotZ = true;
				effectTransmitArgs3.effectType = EffectType.Normal;
				effectTransmitArgs3.startFrame = 0;
				effectTransmitArgs3.bindTarget = EEffectBindTarget.Self;
				effectTransmitArgs3.mediaPackName = "pre_pet_special_fondle_trail";
				effectTransmitArgs3.manualUpdate = false;
				effectTransmitArgs3.scale = Vector3.one;
				effectTransmitArgs3.bindScaleType = EEffectScaleType.World;
				m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.CreateEffect, effectTransmitArgs3);
				m_SpecialTrailEffectHandleRef = effectTransmitArgs3.effectHandleRef;
				effectTransmitArgs3.Free();
			}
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
		FreeEffect();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity is PetEntity petEntity)
		{
			petEntity.data.SetIsManualStopBT(isStop: false);
		}
		entity.ai?.StartBehaviour();
		entity.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.AI);
		entity.state.SetBool(entity.state.globalData.Caress, v: false);
		entity.state.UnSetStateMoveRotateMode(EFsmStateType.Caress, m_moveModeId);
		entity.data.animator.SetInteger(AnimParamHash.MoveStateEnum, 0);
		m_AddNotify = false;
		m_Entered = false;
		m_Hero = null;
	}

	protected override void EnterDefaultPose()
	{
		m_Entered = false;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity is PetEntity petEntity)
		{
			petEntity.data.SetIsManualStopBT(isStop: true);
		}
		entity.ai?.StopBehaviour();
		entity.data.animator.SetBool(AnimParamHash.Fondle, value: true);
		entity.data.animator.SetInteger(AnimParamHash.MoveStateEnum, 0);
		m_Hero.GetEntity<HeroEntity>().handler.onStartPlayCaressAnimation?.Invoke();
	}

	private void OnFinishCaress()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.state.SetBool(entity.state.globalData.Caress, v: false);
		entity.data.animator.CrossFade("Fondle_End");
	}

	private void OnStateNotify(int arg1, StateNotifyType arg2, string arg3)
	{
		if (m_entity.entity.state.currentFsmStateType != EFsmStateType.Caress)
		{
			return;
		}
		if (arg1 == 0 && arg2 == StateNotifyType.Enter)
		{
			if (arg3 == "Fondle_Start")
			{
				OnFondleStart_Enter();
			}
			if (arg3 == "Fondle_End" && m_Entered)
			{
				OnFondleEnd_Enter();
			}
		}
		if (arg1 == 0 && arg2 == StateNotifyType.Exit && arg3 == "Fondle_End" && m_Entered)
		{
			OnFondleEnd_Exit();
		}
	}

	private void OnFondleStart_Enter()
	{
		m_Entered = true;
	}

	private void OnFondleEnd_Enter()
	{
		if (!m_CustomEffect && !m_IsSpecial && m_NormalEffectHandleRef.effectHandle == null)
		{
			EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.AnimatorTimeline);
			effectTransmitArgs.id = EffectManager.GetEffectId();
			effectTransmitArgs.rotateType = EEffectRotateType.BindPoint;
			effectTransmitArgs.bindPoint = "Head";
			effectTransmitArgs.bindType = EEffectBindType.Local;
			effectTransmitArgs.duration = -1;
			effectTransmitArgs.path = "Effect/Common/Expression/pre_pet_happy.prefab";
			effectTransmitArgs.resourceId = "Effect/Common/Expression/pre_pet_happy.prefab".GetHashCode();
			effectTransmitArgs.freezeRotX = true;
			effectTransmitArgs.freezeRotY = true;
			effectTransmitArgs.freezeRotZ = true;
			effectTransmitArgs.effectType = EffectType.Normal;
			effectTransmitArgs.startFrame = 0;
			effectTransmitArgs.bindTarget = EEffectBindTarget.Self;
			effectTransmitArgs.mediaPackName = "pre_pet_happy";
			effectTransmitArgs.manualUpdate = false;
			effectTransmitArgs.scale = Vector3.one;
			effectTransmitArgs.bindScaleType = EEffectScaleType.World;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
			m_NormalEffectHandleRef = effectTransmitArgs.effectHandleRef;
			effectTransmitArgs.Free();
		}
		if (m_entity.GetEntity<AliveEntity>().state != null)
		{
			m_moveModeId = m_entity.GetEntity<AliveEntity>().state.SetStateMoveRotateMode(ESettingType.Caress, EFsmStateType.Caress, MoveRotateModeBehaviorData.ECombineType.Cover, EFsmCharacterVelocityType.RootMotion);
		}
	}

	private void OnFondleEnd_Exit()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.state.SetBool(entity.state.globalData.Caress, v: false);
	}

	private void FreeEffect()
	{
		if (m_NormalEffectHandleRef.effectHandle != null)
		{
			EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs.id = m_NormalEffectHandleRef.handleIndex;
			m_entity.GetEntity<AliveEntity>()?.Transmit(ETransmitType.RemoveEffect, effectTransmitArgs);
			effectTransmitArgs.Free();
		}
		m_NormalEffectHandleRef = default;
		if (m_Special01EffectHandleRef.effectHandle != null)
		{
			EffectTransmitArgs effectTransmitArgs2 = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs2.id = m_Special01EffectHandleRef.handleIndex;
			m_entity.GetEntity<AliveEntity>()?.Transmit(ETransmitType.RemoveEffect, effectTransmitArgs2);
			effectTransmitArgs2.Free();
		}
		m_Special01EffectHandleRef = default;
		if (m_Special02EffectHandleRef.effectHandle != null)
		{
			EffectTransmitArgs effectTransmitArgs3 = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs3.id = m_Special02EffectHandleRef.handleIndex;
			m_entity.GetEntity<AliveEntity>()?.Transmit(ETransmitType.RemoveEffect, effectTransmitArgs3);
			effectTransmitArgs3.Free();
		}
		m_Special02EffectHandleRef = default;
		if (m_SpecialTrailEffectHandleRef.effectHandle != null)
		{
			EffectTransmitArgs effectTransmitArgs4 = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs4.id = m_SpecialTrailEffectHandleRef.handleIndex;
			m_entity.GetEntity<AliveEntity>()?.Transmit(ETransmitType.RemoveEffect, effectTransmitArgs4);
			effectTransmitArgs4.Free();
		}
		m_SpecialTrailEffectHandleRef = default;
	}

	private TDPet GetKiboConfig()
	{
		if (m_entity.entity is PhotoEntity)
		{
			return m_entity.GetEntity<PhotoEntity>().photoEntityData.petConfig;
		}
		if (m_entity.entity is PetEntity)
		{
			return m_entity.GetEntity<PetEntity>().data.config;
		}
		if (m_entity.entity is HomePetEntity)
		{
			return m_entity.GetEntity<HomePetEntity>().homePetData.petConfig;
		}
		return default;
	}

	private int GetKiboConfigId()
	{
		if (m_entity.entity is PhotoEntity)
		{
			return m_entity.GetEntity<PhotoEntity>().photoEntityData.petConfig.id;
		}
		if (m_entity.entity is PetEntity)
		{
			return m_entity.GetEntity<PetEntity>().data.configId;
		}
		if (m_entity.entity is HomePetEntity)
		{
			return m_entity.GetEntity<HomePetEntity>().homePetData.petConfig.id;
		}
		return m_entity.GetEntity<AliveEntity>().data.configId;
	}
}
