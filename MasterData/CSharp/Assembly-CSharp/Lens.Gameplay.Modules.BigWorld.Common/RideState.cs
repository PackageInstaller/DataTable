using System;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class RideState : BaseState
{
	private bool m_useUnityRootMotion;

	private int m_animatorOverrideTypeId;

	private float[] clothTypeWeight = new float[Enum.GetValues(typeof(EMagicClothType)).Length];

	public override void OnUpdate()
	{
	}

	public override void OnFixedUpdate()
	{
	}

	public override void LateFixedUpdate()
	{
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		HeroEntity entity = m_entity.GetEntity<HeroEntity>();
		entity.data.controlProperty.SetCanSkill(canSkill: true);
		entity.state.lockState = false;
		entity.useUnityRootMotion = m_useUnityRootMotion;
		entity.data.animator.SetOverrideTypeId(m_animatorOverrideTypeId);
		for (int i = 0; i < clothTypeWeight.Length; i++)
		{
			clothTypeWeight[i] = 1f;
		}
		ChangeMagicCloth(1f, 0, clothTypeWeight);
		RideStateLookAtIK(value: false);
	}

	public override void OnReset()
	{
		if (m_entity.GetEntity<AliveEntity>().data.OnMount)
		{
			for (int i = 0; i < clothTypeWeight.Length; i++)
			{
				clothTypeWeight[i] = 1f;
			}
			ChangeMagicCloth(1f, 0, clothTypeWeight);
			RideStateLookAtIK(value: false);
		}
		base.OnReset();
	}

	protected override void EnterDefaultPose()
	{
		HeroEntity entity = m_entity.GetEntity<HeroEntity>();
		MountEntity mountEntity = entity.data.mountPetEntity?.GetEntity<MountEntity>();
		if (mountEntity == null)
		{
			return;
		}
		MountControlConfig mountControlConfig = mountEntity.data.mountControlConfig;
		int overrideTypeId = ((mountEntity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air) ? mountControlConfig.flyRiderOverrideIndex : mountControlConfig.landRiderOverrideIndex);
		entity.data.animator.SetOverrideTypeId(overrideTypeId);
		if (entity.data.isMainControl)
		{
			entity.characterMovement.ClearMovementSlideIteration();
			Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement.MovingPlatform movingPlatform = entity.characterMovement.movingPlatform;
			mountEntity.characterMovement.SetPlatform(movingPlatform.platform, movingPlatform.platformType);
		}
		else if (mountEntity.data.rideForce)
		{
			mountEntity.ForceEnterRide();
		}
		entity.state.lockState = true;
		entity.data.SetOnMount(onMount: true);
		entity.Transmit(ETransmitType.SkillStop, null);
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		SetVelocity(Vector3.zero, immediatelyMove: true, blackBoard.deltaTime);
		m_useUnityRootMotion = entity.useUnityRootMotion;
		entity.useUnityRootMotion = false;
		m_animatorOverrideTypeId = entity.data.animator.blackBoard.overrideTypeId;
		entity.characterMovement.rootTransform.localPosition = Vector3.zero;
		for (int i = 0; i < clothTypeWeight.Length; i++)
		{
			if (i == 0)
			{
				clothTypeWeight[i] = 0f;
			}
			else
			{
				clothTypeWeight[i] = 1f;
			}
		}
		ChangeMagicCloth(1f, 0, clothTypeWeight);
		RideStateLookAtIK(value: true);
		blackBoard.gravityvelocity = Vector3.zero;
	}

	private void ChangeMagicCloth(float weight, int blendTime, float[] clothTypeWeight)
	{
		ChangeMagicClothArgs changeMagicClothArgs = ClassManager.Get<ChangeMagicClothArgs>();
		changeMagicClothArgs.weight = weight;
		changeMagicClothArgs.blendTime = blendTime;
		changeMagicClothArgs.clothTypeWeights = clothTypeWeight;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.ChangeMagicClothBlendWeight, changeMagicClothArgs);
		changeMagicClothArgs.Free();
	}

	private void RideStateLookAtIK(bool value)
	{
		GenericBoolTransmitArgs genericBoolTransmitArgs = ClassManager.Get<GenericBoolTransmitArgs>();
		genericBoolTransmitArgs.value = value;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.HeroLookAtIKInfoChange, genericBoolTransmitArgs);
		genericBoolTransmitArgs.Free();
		HeroSetEyeBlinkTransmitArgs heroSetEyeBlinkTransmitArgs = ClassManager.Get<HeroSetEyeBlinkTransmitArgs>();
		heroSetEyeBlinkTransmitArgs.enable = value;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SetEyeBlink, heroSetEyeBlinkTransmitArgs);
		heroSetEyeBlinkTransmitArgs.Free();
	}

	protected override void HandlePlayerInput_localControlled()
	{
		m_entity.GetEntity<AliveEntity>().data.inputVector = Vector2.zero;
	}

	protected override void HandlePlayerInput_RemoteControlled()
	{
		m_entity.GetEntity<AliveEntity>().data.inputVector = Vector2.zero;
	}
}
