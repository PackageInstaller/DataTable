using System;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class TPSBasePawnEntityActor : TPSBaseEntityActorClient, IBasePawnActor, ITPSBaseActor, IEntityActor, IBeAttackAble, IBeAttackAbleColliderDetailHandler, IAnimatorProxy, ITransformView, IKinematicCharacterControllerProxy, ICharacterControllerProxy
{
	public virtual void ForceUnGround(float time = 0.1f)
	{
		throw new NotImplementedException();
	}

	public virtual void SetGroundSolvingActivation(bool active)
	{
		throw new NotImplementedException();
	}

	public virtual Collider GetGroundCollider()
	{
		throw new NotImplementedException();
	}

	public virtual bool GetIsGrounded()
	{
		throw new NotImplementedException();
	}

	public virtual float3 GetActualVelocity()
	{
		throw new NotImplementedException();
	}

	public virtual float3 GetBaseVelocity()
	{
		throw new NotImplementedException();
	}

	public virtual float3 GetActualAdditiveVelocity()
	{
		return default;
	}

	public virtual void SetMovementSolveActive(bool enable)
	{
		throw new NotImplementedException();
	}

	public virtual void TryProbeGround()
	{
		throw new NotImplementedException();
	}

	public virtual void SetCapsuleCollisionsActivation(bool enable)
	{
		throw new NotImplementedException();
	}

	public virtual object GetKinematicCharacterMotorState()
	{
		return null;
	}

	public virtual void ApplyState(object state, bool bypassInterpolation = true)
	{
	}

	public void PauseKccMode()
	{
		throw new NotImplementedException();
	}

	public void ActiveKccMode()
	{
		throw new NotImplementedException();
	}

	public virtual void GetKccBounds(out float3 center, out float3 size)
	{
		center = float3.zero;
		size = float3.zero;
	}

	public virtual void EquipWeaponActorMesh(World world, IEntityActor weaponActor)
	{
	}

	public virtual void UnEquipWeaponActorMesh(World world, IEntityActor weaponActor)
	{
	}

	public virtual long AttachEffectTo(VFXBaseSpawnParam attachVFXInfo)
	{
		return 0L;
	}

	public virtual void PlayMaterialEffect(EMaterialEffectType effectType, string param = "")
	{
	}

	public virtual void SetCharacterKccEnable(bool isEnable, uint delayFrame = 0u)
	{
	}

	public virtual void ForceSetKccPosition(float3 _pos)
	{
	}

	public virtual long PlayHitEffect(VFXBaseSpawnParam info)
	{
		throw new NotImplementedException();
	}
}
