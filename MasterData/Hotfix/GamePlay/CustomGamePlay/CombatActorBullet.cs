using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class CombatActorBullet : CombatActor
{
	private IBulletActor _bulletActor;

	public IBulletActor BulletActor
	{
		get
		{
			if (_bulletActor == null)
			{
				_bulletActor = AttachedWorld?.GetEntityActor<IBulletActor>(AttachedEntity);
			}
			return _bulletActor;
		}
	}

	public CombatActorBullet(World world, Entity attachedEntity)
		: base(world, attachedEntity)
	{
	}

	public override void OnExecute()
	{
	}

	public override float3 GetLogicPos()
	{
		Entity attachedEntity = AttachedEntity;
		return ((attachedEntity != null) ? attachedEntity.GetComponent<BulletDataComponent>() : null)?.Position ?? float3.zero;
	}

	public override quaternion GetLogicRotation()
	{
		Entity attachedEntity = AttachedEntity;
		BulletDataComponent bulletDataComponent = ((attachedEntity != null) ? attachedEntity.GetComponent<BulletDataComponent>() : null);
		if (bulletDataComponent == null)
		{
			return quaternion.identity;
		}
		return quaternion.LookRotation(bulletDataComponent.ForwardVector, float3.up);
	}

	public override float3 GetLogicForwardVector()
	{
		Entity attachedEntity = AttachedEntity;
		return ((attachedEntity != null) ? attachedEntity.GetComponent<BulletDataComponent>() : null)?.ForwardVector ?? float3.zero;
	}
}
