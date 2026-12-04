using CSnap.Client.Extension.V2;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class BulletEntityActor : TPSBaseEntityActorClient, IBulletActor, IEntityActor, IAudioHandler
{
	private BulletModelDataComponent _bulletModelDataComp;

	private BulletDataComponent _bulletDataComp;

	private VFXBase _vfxBase;

	public AkGameObj akGameObj;

	private bool IsInitEffect;

	protected override void OnInit(World world, Entity ownerEntity)
	{
		base.OnInit(world, ownerEntity);
		_bulletModelDataComp = OwnerEntity.GetComponent<BulletModelDataComponent>();
		_bulletDataComp = OwnerEntity.GetComponent<BulletDataComponent>();
		InitTransform();
		if (!_bulletDataComp.bIsFirstCreate)
		{
			InitBulletEffect();
		}
		SetupBoundingSphere();
	}

	public override void MonoUpdate(float deltaTime)
	{
		base.MonoUpdate(deltaTime);
		UpdateTransform();
		if (!IsInitEffect)
		{
			if (!_bulletDataComp.bIsFirstCreate)
			{
				InitBulletEffect();
			}
			return;
		}
		EntityIdentity entityIdentity = OwnerEntity.ID;
		if (entityIdentity.Usage == EEntityUsage.ClientOnly)
		{
			UpdateClientBulletEffect();
		}
		else if (entityIdentity.Usage == EEntityUsage.Replicated)
		{
			UpdateServerBulletEffect();
		}
	}

	private void InitTransform()
	{
		transform.position = OwnerEntity.GetComponent<BulletTransformLerpComponent>().CurrentPosition.ToVector3();
		if (_bulletModelDataComp.Model.EffectForwardType == 0)
		{
			Vector3 vector = _bulletDataComp.ForwardVector.ToVector3();
			transform.LookAt(transform.position + vector * 10f);
		}
		else
		{
			Vector3 vector2 = _bulletDataComp.SpawnForwardVector.ToVector3();
			transform.LookAt(transform.position + vector2 * 10f);
		}
	}

	private void UpdateTransform()
	{
		float3 currentPosition = OwnerEntity.GetComponent<BulletTransformLerpComponent>().CurrentPosition;
		if (!math.isnan(currentPosition.x) && !math.isnan(currentPosition.y) && !math.isnan(currentPosition.z))
		{
			transform.position = OwnerEntity.GetComponent<BulletTransformLerpComponent>().CurrentPosition.ToVector3();
			if (_bulletModelDataComp.Model.EffectForwardType == 0)
			{
				Vector3 vector = _bulletDataComp.ForwardVector.ToVector3();
				transform.LookAt(transform.position + vector * 10f);
			}
		}
	}

	private void UpdateServerBulletEffect()
	{
	}

	private void UpdateClientBulletEffect()
	{
		BulletDataComponent component = OwnerEntity.GetComponent<BulletDataComponent>();
		BulletModelDataComponent component2 = OwnerEntity.GetComponent<BulletModelDataComponent>();
		if (component != null && component2 != null && _vfxBase != null && component.DynParam.ScaleX != 0f && component.DynParam.ScaleY != 0f && component.DynParam.ScaleZ != 0f)
		{
			_vfxBase.transform.localScale = new Vector3(component2.Model.Width.x / component.DynParam.ScaleX * _bulletModelDataComp.Model.BulletEffectScale.x, component2.Model.Width.y / component.DynParam.ScaleY * _bulletModelDataComp.Model.BulletEffectScale.y, component2.Model.Width.z / component.DynParam.ScaleZ * _bulletModelDataComp.Model.BulletEffectScale.z);
		}
	}

	private void InitBulletEffect()
	{
		IsInitEffect = true;
		EEffectTeamType eEffectTeamType = EEffectTeamType.Default;
		if (_bulletModelDataComp.Model.UseEffectTeamColor)
		{
			uint ownerTeamId = (uint)OwnerEntity.GetComponent<BulletDataComponent>().OwnerTeamId;
			eEffectTeamType = (TeamUtils.IsLocalTeamMate(World, ownerTeamId) ? EEffectTeamType.Friend : EEffectTeamType.Enemy);
		}
		Vector3 position = transform.position;
		if (_bulletModelDataComp.Model.BulletEffectIndex != 0)
		{
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.VFXTypeId = 4u;
			oneObject.VFXIndexId = _bulletModelDataComp.Model.BulletEffectIndex;
			oneObject.Position = position.ToFloat3();
			oneObject.Rotation = quaternion.identity;
			oneObject.ReceiverEntityId = OwnerEntity.ID;
			oneObject.Scale = _bulletModelDataComp.Model.BulletEffectScale;
			oneObject.SpawnerEntityId = OwnerEntity.ID;
			oneObject.Parent = transform;
			oneObject.EffectTeamType = eEffectTeamType;
			oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
			{
				Source = EVFXSpawnSource.Bullet,
				HintID = _bulletDataComp.BulletId
			};
			oneObject.CompletedAction += AfterSpawnBulletEffect;
			VFXUtils.SpawnAsyncVFX(World, oneObject);
		}
		SpawnMuzzleFlashEffect(eEffectTeamType);
		if (_bulletModelDataComp.Model.BulletTrailEffectIndex != 0)
		{
			VFXBaseSpawnParam oneObject2 = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject2.VFXTypeId = 0u;
			oneObject2.VFXIndexId = _bulletModelDataComp.Model.BulletTrailEffectIndex;
			oneObject2.Position = position.ToFloat3();
			oneObject2.Rotation = quaternion.identity;
			oneObject2.ReceiverEntityId = OwnerEntity.ID;
			oneObject2.Scale = new float3(1f, 1f, 1f);
			oneObject2.SpawnerEntityId = OwnerEntity.ID;
			oneObject2.Parent = transform;
			oneObject2.DebugInfo = new VFXBaseSpawnDebugInfo
			{
				Source = EVFXSpawnSource.Bullet,
				HintID = _bulletDataComp.BulletId
			};
			VFXUtils.SpawnAsyncVFX(World, oneObject2);
		}
		AddSoundEffectFadein();
	}

	private void AfterSpawnBulletEffect(IVFX vfxObj)
	{
		if (ActorEnabled && vfxObj is VFXBase vFXBase)
		{
			_vfxBase = vFXBase;
			vFXBase.transform.localRotation = Quaternion.identity;
			VFXBulletEndPosUpdateExtension vFXExtension = vFXBase.GetVFXExtension<VFXBulletEndPosUpdateExtension>();
			if (vFXExtension != null)
			{
				vFXExtension.SetUpdate(state: false);
			}
		}
	}

	private void SpawnMuzzleFlashEffect(EEffectTeamType teamType)
	{
		if (_bulletModelDataComp.Model.MuzzleFlashEffectIndex == 0)
		{
			return;
		}
		Entity entity = World.GetEntity(_bulletDataComp.OwnerEntityId);
		if (!PawnUtil.ShouldPlayEffect(World, entity))
		{
			return;
		}
		Entity entity2 = null;
		if (entity != null)
		{
			entity2 = PawnUtil.GetCurrentWeaponEntity(entity, World, log: false);
		}
		bool muzzleFlashUseBulletPosition = _bulletModelDataComp.Model.MuzzleFlashUseBulletPosition;
		VFXBaseSpawnParam obj = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
		obj.VFXTypeId = 2u;
		obj.VFXIndexId = _bulletModelDataComp.Model.MuzzleFlashEffectIndex;
		bool flag = false;
		if (muzzleFlashUseBulletPosition)
		{
			Vector3 position = base.transform.position;
			obj.Position = position.ToFloat3();
			quaternion rotation = quaternion.LookRotation(_bulletDataComp.ForwardVector, float3.up);
			obj.Rotation = rotation;
			flag = true;
		}
		else if (entity != null && entity2 != null)
		{
			Transform transform = null;
			IWeaponActor entityActor = World.GetEntityActor<IWeaponActor>(entity2);
			if (entityActor != null)
			{
				LRWeaponType isLeftWeaponFire = WeaponUtil.GetIsLeftWeaponFire(World, OwnerEntity);
				transform = entityActor.GetMuzzleFlashSocketTransform(isLeftWeaponFire);
				if (transform != null)
				{
					if (_bulletModelDataComp.Model.MuzzleFlashUseFollow)
					{
						obj.Parent = transform;
					}
					obj.Position = transform.position.ToFloat3();
					quaternion rotation2 = quaternion.LookRotation(_bulletDataComp.ForwardVector, float3.up);
					obj.Rotation = rotation2;
					flag = true;
				}
			}
		}
		obj.Scale = new float3(1f, 1f, 1f);
		obj.ReceiverEntityId = (obj.SpawnerEntityId = OwnerEntity.ID);
		obj.EffectTeamType = teamType;
		obj.DebugInfo = new VFXBaseSpawnDebugInfo
		{
			Source = EVFXSpawnSource.Bullet,
			HintID = _bulletDataComp.BulletId
		};
		if (flag)
		{
			VFXUtils.SpawnAsyncVFX(World, obj);
		}
		else
		{
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
	}

	public void PlayDecalEffect(ImpactInfo impactInfo)
	{
		if (!ImpactDecalUtil.CanSpawnDecalEffect(World, impactInfo.HitLocation))
		{
			return;
		}
		EBulletEffectType bulletEffectType = GetBulletEffectType();
		bool flag = (uint)impactInfo.HitEntityId != 0;
		if (((bulletEffectType == EBulletEffectType.EntityBullet) & flag) || ((bulletEffectType == EBulletEffectType.LaserBullet) & flag))
		{
			return;
		}
		VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
		oneObject.VFXTypeId = 1u;
		oneObject.VFXIndexId = _bulletModelDataComp.Model.DecalEffectIndex;
		if (oneObject.VFXIndexId != 0)
		{
			Entity entity = World.GetEntity(impactInfo.HitEntityId);
			if (entity != null)
			{
				oneObject.ReceiverEntityId = entity.ID;
			}
			oneObject.SpawnerEntityId = OwnerEntity.ID;
			oneObject.Position = impactInfo.HitLocation;
			float3 hitNormal = impactInfo.HitNormal;
			Quaternion q = Quaternion.FromToRotation(Vector3.up, hitNormal.ToVector3());
			oneObject.Rotation = q.ToQuaternion();
			oneObject.Scale = RandomUtil.worldRandomFloat(0.8f, 1.01f);
			oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
			{
				Source = EVFXSpawnSource.Bullet,
				HintID = _bulletDataComp.BulletId
			};
			VFXUtils.SpawnAsyncVFX(World, oneObject);
		}
	}

	public EBulletEffectType GetBulletEffectType()
	{
		int bulletId = OwnerEntity.GetComponent<BulletDataComponent>().BulletId;
		return (EBulletEffectType)World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbBullet.Get(bulletId).BulletEffectType;
	}

	private void JumpEffectTo(Vector3 end)
	{
		transform.position = end;
		if (_bulletModelDataComp.Model.EffectForwardType == 0)
		{
			Vector3 vector = _bulletDataComp.ForwardVector.ToVector3();
			transform.LookAt(transform.position + vector * 10f);
		}
	}

	public void PlayHitEffect(ImpactInfo impactInfo)
	{
		if (!ImpactDecalUtil.CanSpawnHitEffect(World, impactInfo.HitLocation))
		{
			return;
		}
		if (_vfxBase != null)
		{
			VFXWarheadExtension vFXExtension = _vfxBase.GetVFXExtension<VFXWarheadExtension>();
			if (vFXExtension != null)
			{
				JumpEffectTo(impactInfo.HitLocation.ToVector3());
				vFXExtension.OnHit();
			}
		}
		EBulletEffectType bulletEffectType = GetBulletEffectType();
		bool flag = (uint)impactInfo.HitEntityId != 0;
		if ((bulletEffectType == EBulletEffectType.EntityBullet) & flag)
		{
			return;
		}
		VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
		oneObject.VFXTypeId = 3u;
		oneObject.VFXIndexId = _bulletModelDataComp.Model.HitEffectIndex;
		if (oneObject.VFXIndexId != 0)
		{
			Entity entity = World.GetEntity(impactInfo.HitEntityId);
			if (entity != null)
			{
				oneObject.ReceiverEntityId = entity.ID;
			}
			oneObject.SpawnerEntityId = OwnerEntity.ID;
			if (impactInfo.Distance == 0f && impactInfo.HitLocation.Equals(float3.zero))
			{
				oneObject.Position = _bulletDataComp.Position + impactInfo.HitNormal * ConstantVariables.DecalPosiOffset;
			}
			else
			{
				oneObject.Position = impactInfo.HitLocation + impactInfo.HitNormal * ConstantVariables.DecalPosiOffset;
			}
			float3 hitNormal = impactInfo.HitNormal;
			if ((double)math.abs(impactInfo.HitNormal.x) < 0.001 && (double)math.abs(impactInfo.HitNormal.z) < 0.001 && impactInfo.HitNormal.y != 0f)
			{
				hitNormal.x = 0.0001f;
			}
			oneObject.Rotation = quaternion.LookRotationSafe(hitNormal, float3.up);
			oneObject.Scale = new float3(1f, 1f, 1f);
			oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
			{
				Source = EVFXSpawnSource.Bullet,
				HintID = _bulletDataComp.BulletId
			};
			VFXUtils.SpawnAsyncVFX(World, oneObject);
			AudioUtil.PostBulletHitEvent(World, impactInfo);
		}
	}

	public void PlayHitAndDecalEffectOptional(ImpactInfo impactInfo)
	{
		PlayHitEffect(impactInfo);
		PlayDecalEffect(impactInfo);
		AddSoundEffectHit(impactInfo);
	}

	public void OnLogicEntityDestroy(float3 position)
	{
		AddSoundEffectFadeout();
		if (_vfxBase != null)
		{
			if (_vfxBase.PoolRootParent != null)
			{
				_vfxBase.transform.SetParent(_vfxBase.PoolRootParent);
			}
			VFXBulletEndPosUpdateExtension vFXExtension = _vfxBase.GetVFXExtension<VFXBulletEndPosUpdateExtension>();
			if (vFXExtension != null)
			{
				vFXExtension.SetEndUpdatePosition(transform.position, position.ToVector3(), World.CurrentFrameCommandFrameInterval);
			}
		}
	}

	public void AddSoundEffectFadein()
	{
		if (!string.IsNullOrEmpty(_bulletModelDataComp.Model.SoundEffectFadein))
		{
			AudioUtil.PostEvent(World, OwnerEntity.ID, _bulletModelDataComp.Model.SoundEffectFadein);
		}
	}

	public void AddSoundEffectFadeout()
	{
		if (!string.IsNullOrEmpty(_bulletModelDataComp.Model.SoundEffectFadeout))
		{
			AudioUtil.PostEvent(World, _bulletModelDataComp.Model.SoundEffectFadeout, _bulletDataComp.Position);
		}
	}

	public void AddSoundEffectHit(ImpactInfo impactInfo)
	{
		if (!string.IsNullOrEmpty(_bulletModelDataComp.Model.SoundEffectHit))
		{
			AudioUtil.PostEvent(World, _bulletModelDataComp.Model.SoundEffectHit, impactInfo.HitLocation);
		}
	}

	public GameObject GetAkGameObj()
	{
		return akGameObj.gameObject;
	}

	protected override void OnShutdown()
	{
		_vfxBase = null;
		IsInitEffect = false;
		World?.GetService<IAudioService>(EServiceType.AudioService)?.StopAllSoundOnEmitter(World, OwnerEntity);
		base.OnShutdown();
	}
}
