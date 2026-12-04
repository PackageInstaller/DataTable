using CSnap.Core;
using CSnap.Math;
using UnityEngine;

namespace CustomGamePlay;

public interface IWeaponActor : IEntityActor, ITransformView
{
	void ActiveWeaponMesh();

	void InActiveWeaponMesh();

	Transform GetSocketTransform(string socketName, LRWeaponType lrWeaponType);

	Transform GetMuzzleFlashSocketTransform(LRWeaponType lrWeaponType);

	float3 GetMuzzleFlashSocketPosition(LRWeaponType lrWeaponType);

	float3 GetMuzzleFlashSocketUpVector(LRWeaponType lrWeaponType);

	float3 GetMuzzleFlashSocketRotation(LRWeaponType lrWeaponType);

	void OnEnterMainState(EWeaponMainStateType newWeaponMainStateType);

	void PlayEffects(EffectTag tag, LRWeaponType lrWeaponType);

	void StopEffects(EffectTag tag, LRWeaponType lrWeaponType);

	void PlayMuzzleFlashEffect(int bulletId, LRWeaponType lrWeaponType);

	void PlayAddtionMuzzleFlashEffect(int bulletId, LRWeaponType lrWeaponType);

	void PlayReloadEffect();

	void PlayMuzzleHotSmokeEffect(LRWeaponType lrWeaponType);

	void StopPersistEffect();
}
