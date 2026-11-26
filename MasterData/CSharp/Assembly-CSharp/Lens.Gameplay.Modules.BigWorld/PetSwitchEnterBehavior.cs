using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetSwitchEnterBehavior : FluentBehavior
{
	private bool isForeSwitch;

	public EntityHandle currentTarget;

	public MyVector3 enterPosition;

	public Vector3 enterPosOffest;

	public MyVector3 enterDirection;

	public bool isNotShowEnterEffect;

	public bool isSwitchHeroEnter = true;

	public bool isSvrSync;

	public bool isVehicleSilent;

	public override void Initialize(EntityHandle aliveEntity)
	{
		base.Initialize(aliveEntity);
		if (!(aliveEntity.entity is PetEntity petEntity))
		{
			return;
		}
		if (isVehicleSilent)
		{
			petEntity.data.SetLockTarget(currentTarget);
			m_entity.entity.Transmit(ETransmitType.ResetVelocity, null);
			PetEntity.CalculateEnterPosAndMoveType(petEntity, enterPosition, enterPosOffest);
			petEntity.SetRotation(MyQuaternion.LookRotation(enterDirection));
			petEntity.ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
			petEntity.ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
			petEntity.SetDisappear(dontSync: true);
			SetIsManualStopBT setIsManualStopBT = ClassManager.Get<SetIsManualStopBT>();
			setIsManualStopBT.isStop = true;
			m_actions.Enqueue((EntityAction)setIsManualStopBT);
			return;
		}
		int num;
		if (petEntity.data.petState != 1)
		{
			num = ((petEntity.data.petState == 3) ? 1 : 0);
			if (num == 0)
			{
				petEntity.data.SetLockTarget(currentTarget);
				petEntity.Transmit(ETransmitType.PetStartEnter, null);
				m_entity.entity.Transmit(ETransmitType.ResetVelocity, null);
				PlayDissolveAction playDissolveAction = ClassManager.Get<PlayDissolveAction>();
				playDissolveAction.isShow = true;
				playDissolveAction.dissolveTime = 0.2f;
				m_actions.Enqueue((EntityAction)playDissolveAction);
			}
		}
		else
		{
			num = 1;
		}
		SetIsManualStopBT setIsManualStopBT2 = ClassManager.Get<SetIsManualStopBT>();
		setIsManualStopBT2.isStop = false;
		m_actions.Enqueue((EntityAction)setIsManualStopBT2);
		if (num == 0)
		{
			PetEnterWithEffectAction petEnterWithEffectAction = ClassManager.Get<PetEnterWithEffectAction>();
			petEnterWithEffectAction.enterPosition = enterPosition;
			petEnterWithEffectAction.enterPosOffest = enterPosOffest;
			petEnterWithEffectAction.rotation = MyQuaternion.LookRotation(enterDirection);
			petEnterWithEffectAction.enterEffectPlayTime = BattleConfigManager.Data.petFlashEffectDuration;
			petEnterWithEffectAction.isNotShowEnterEffect = isNotShowEnterEffect;
			petEnterWithEffectAction.isSvrSync = isSvrSync;
			m_actions.Enqueue((EntityAction)petEnterWithEffectAction);
		}
	}

	public override void OnStart()
	{
		if (isSwitchHeroEnter)
		{
			m_entity.GetEntity<AliveEntity>().data.SetFluentBehaviorType(EFluentBehaviorType.SwitchEnter);
		}
		else
		{
			m_entity.GetEntity<AliveEntity>().data.SetFluentBehaviorType(EFluentBehaviorType.HideShowEnter);
		}
		base.OnStart();
		MovementUtility.StopMove(m_entity);
		if (m_entity.entity.data is PetData { config: { petStayType: 1 } } petData)
		{
			petData.SetIsStay(isStay: true);
		}
	}

	public override void OnFinish()
	{
		base.OnFinish();
		if (m_entity.entity.data is PetData petData)
		{
			if (!IsInCaressFlow())
			{
				petData.SetIsManualStopBT(isVehicleSilent);
			}
			petData.remoteSwitch = false;
		}
		m_entity.entity.Transmit(ETransmitType.PetEnterFinish, null);
		m_entity.GetEntity<AliveEntity>().data.SetFluentBehaviorType(EFluentBehaviorType.None);
	}

	public override void OnReset()
	{
		base.OnReset();
		if (m_entity.entity.data is PetData petData && !IsInCaressFlow())
		{
			petData.SetIsManualStopBT(isVehicleSilent);
		}
		isSwitchHeroEnter = true;
		isVehicleSilent = false;
	}

	private bool IsInCaressFlow()
	{
		AliveEntity aliveEntity = m_entity?.GetEntity<AliveEntity>();
		if (aliveEntity?.state == null)
		{
			return false;
		}
		EFsmStateType currentStateType = aliveEntity.state.GetCurrentStateType();
		if (currentStateType != EFsmStateType.Caress)
		{
			return currentStateType == EFsmStateType.MoveToPoint;
		}
		return true;
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
	}
}
