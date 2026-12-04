using CSnap.Core;

namespace CustomGamePlay;

public interface IBasePawnActor : ITPSBaseActor, IEntityActor, IBeAttackAble, IBeAttackAbleColliderDetailHandler, IAnimatorProxy, ITransformView, IKinematicCharacterControllerProxy, ICharacterControllerProxy
{
	void EquipWeaponActorMesh(World world, IEntityActor weaponActor);

	void UnEquipWeaponActorMesh(World world, IEntityActor weaponActor);

	long AttachEffectTo(VFXBaseSpawnParam info);

	void PlayMaterialEffect(EMaterialEffectType effectType, string param = "");

	long PlayHitEffect(VFXBaseSpawnParam info);
}
