using System;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Gameplay;

public abstract class TPSBasePawnEntityActor : TPSBaseEntityActor, IBasePawnActor, ITPSBaseActor, IEntityActor, IBeAttackAble, IBeAttackAbleColliderDetailHandler, IAnimatorProxy, ITransformView, IKinematicCharacterControllerProxy, ICharacterControllerProxy
{
	public virtual void ForceUnGround(float time = 0.1f)
	{
	}

	public virtual void SetGroundSolvingActivation(bool active)
	{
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
		throw new NotImplementedException();
	}

	public virtual void EquipWeaponActorMesh(World world, IEntityActor weaponActor)
	{
		throw new NotImplementedException();
	}

	public virtual void UnEquipWeaponActorMesh(World world, IEntityActor weaponActor)
	{
		throw new NotImplementedException();
	}

	public virtual long AttachEffectTo(VFXBaseSpawnParam info)
	{
		return 0L;
	}

	public virtual void PlayMaterialEffect(EMaterialEffectType effectType, string param = "")
	{
		throw new NotImplementedException();
	}

	public virtual void SetCharacterKccEnable(bool isEnable, uint delayFrame = 0u)
	{
	}

	public void ForceSetKccPosition(float3 _pos)
	{
	}

	public virtual long PlayHitEffect(VFXBaseSpawnParam info)
	{
		throw new NotImplementedException();
	}
}
