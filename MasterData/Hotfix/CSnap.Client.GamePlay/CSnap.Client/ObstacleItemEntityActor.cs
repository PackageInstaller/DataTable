#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ObstacleItemEntityActor : TPSBaseEntityActorClient, IAudioHandler, IBeHitTriggerAble, IColliderDetail
{
	public Transform colliderRoot;

	public BoxCollider colliderA;

	public BoxCollider colliderB;

	public SphereCollider colliderSphereA;

	public SphereCollider colliderSphereB;

	public MeshCollider colliderMeshA;

	public MeshCollider colliderMeshB;

	private ObstacleItemNetDataComponent ObstacleItemDataComp;

	private ObstacleItemTransformLerpComponent lerpComp;

	private long ObstacleItemEffectIndex;

	private int currentHealthStage;

	private bool IsDelaying;

	private float DelayTime;

	public AkGameObj akGameObj;

	private ObstacleItem tbConfig;

	private EEffectTeamType teamType;

	private float3 effectOffset = float3.zero;

	private Collider[] _collidersA;

	private Collider[] _collidersB;

	public CombatActor CombatActor => OwnerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor;

	private uint GetEffectOwnerEntityId()
	{
		if (ObstacleItemDataComp != null)
		{
			if (ObstacleItemDataComp.OwnerEntityId != 0)
			{
				return ObstacleItemDataComp.OwnerEntityId;
			}
			if (ObstacleItemDataComp.CasterEntityId != 0)
			{
				return ObstacleItemDataComp.CasterEntityId;
			}
		}
		if (OwnerEntity == null)
		{
			return 0u;
		}
		return OwnerEntity.ID;
	}

	private uint GetEffectTeamId()
	{
		if (ObstacleItemDataComp != null)
		{
			if (ObstacleItemDataComp.TeamId != 0)
			{
				return ObstacleItemDataComp.TeamId;
			}
			if (ObstacleItemDataComp.OwnerEntityId != 0)
			{
				return TeamUtils.GetTeamGroupId(World, ObstacleItemDataComp.OwnerEntityId);
			}
			if (ObstacleItemDataComp.CasterEntityId != 0)
			{
				return TeamUtils.GetTeamGroupId(World, ObstacleItemDataComp.CasterEntityId);
			}
		}
		if (OwnerEntity == null)
		{
			return 0u;
		}
		return TeamUtils.GetTeamGroupId(World, OwnerEntity);
	}

	protected override void OnInit(World world, Entity ownerEntity)
	{
		base.OnInit(world, OwnerEntity);
		OwnerEntity = ownerEntity;
		ObstacleItemDataComp = OwnerEntity.GetComponent<ObstacleItemNetDataComponent>();
		lerpComp = OwnerEntity.GetComponent<ObstacleItemTransformLerpComponent>();
		if (World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbObstacleItem.DataMap.TryGetValue(ObstacleItemDataComp.ObstacleItemId, out tbConfig))
		{
			ObstacleItemNetDataComponent component = OwnerEntity.GetComponent<ObstacleItemNetDataComponent>();
			if (tbConfig.Size.Count >= 3)
			{
				Vector3 logicColliderSize = new Vector3((float)tbConfig.Size.get_Item(0) / 1000f, (float)tbConfig.Size.get_Item(1) / 1000f, (float)tbConfig.Size.get_Item(2) / 1000f);
				SetLogicColliderSize(logicColliderSize);
			}
			effectOffset = new float3(BDUtils.GetByIndex(tbConfig.EffectOffset, 0, 0), BDUtils.GetByIndex(tbConfig.EffectOffset, 1, 0), BDUtils.GetByIndex(tbConfig.EffectOffset, 2, 0)) * 0.001f;
			SetLogicPos(component.Position.ToVector3(), component.Rotation.ToQuaternion());
			InitLogicCollider(tbConfig.ColliderType, tbConfig.OcclusionType);
			PlayObstacleItemSpawnEffect();
			if (tbConfig.EffectDelay > 0)
			{
				DelayTime = (float)tbConfig.EffectDelay / 1000f;
				IsDelaying = true;
			}
			else
			{
				InitObstacleItemMono();
			}
			AddSoundEffectFadein();
			PlayCameraEffect();
			world.GetSingletonComponent<LocalObstacleItemPreDataComponent>()?.RegistRoleObstacleMap(ObstacleItemDataComp.CasterEntityId, OwnerEntity.ID);
			BindPropertyListener(World, OwnerEntity);
			Signals.Get<OnSpawnObstacleItem>().Dispatch(ownerEntity.ID);
		}
	}

	protected override void OnShutdown()
	{
		PlayObstacleItemRemoveEffect();
		Signals.Get<OnDeSpawnObstacleItem>().Dispatch(OwnerEntity.ID);
		World.GetSingletonComponent<LocalObstacleItemPreDataComponent>()?.RegistRoleObstacleMap(ObstacleItemDataComp.CasterEntityId, OwnerEntity.ID);
		base.OnShutdown();
		UnBindPropertyListener(World, OwnerEntity);
		IsDelaying = false;
		DelayTime = 0f;
		if (ObstacleItemEffectIndex > 0)
		{
			VFXUtils.DeSpawnVFX(World, ObstacleItemEffectIndex);
		}
		ObstacleItemEffectIndex = 0L;
		ObstacleItemDataComp = null;
		lerpComp = null;
		tbConfig = null;
		teamType = EEffectTeamType.Friend;
		currentHealthStage = 0;
		effectOffset = float3.zero;
	}

	private void BindPropertyListener(World world, Entity ownerEntity)
	{
		ownerEntity.GetComponent<PropertyComponent>()?.RegisterOnValueChangeEvent(EPropertyEnum.Health, OnHealthChange);
	}

	private void UnBindPropertyListener(World world, Entity ownerEntity)
	{
		ownerEntity.GetComponent<PropertyComponent>()?.UnRegisterOnValueChangeEvent(EPropertyEnum.Health, OnHealthChange);
	}

	public override void MonoUpdate(float deltaTime)
	{
		base.MonoUpdate(deltaTime);
		UpdateServerObstacleItemEffect();
		UpdateDelayTime(deltaTime);
	}

	private void UpdateDelayTime(float deltaTime)
	{
		if (IsDelaying)
		{
			DelayTime -= deltaTime;
			if (DelayTime <= 0f)
			{
				IsDelaying = false;
				InitObstacleItemMono();
			}
		}
	}

	private void SetLogicColliderSize(Vector3 size)
	{
		colliderRoot.localScale = size;
	}

	private void SetLogicPos(Vector3 pos, Quaternion rot)
	{
		transform.position = pos;
		transform.rotation = rot;
	}

	private void InitObstacleItemMono()
	{
		ObstacleItemNetDataComponent component = OwnerEntity.GetComponent<ObstacleItemNetDataComponent>();
		transform.position = component.Position.ToVector3();
		transform.rotation = component.Rotation.ToQuaternion();
		teamType = EEffectTeamType.Default;
		uint effectTeamId = GetEffectTeamId();
		if (effectTeamId != 0 && TeamUtils.IsLocalTeamMate(World, effectTeamId))
		{
			teamType = EEffectTeamType.Friend;
		}
		else if (effectTeamId != 0)
		{
			teamType = EEffectTeamType.Enemy;
		}
		currentHealthStage = -1;
		OnHealthChange(new PropertyChangeInfo
		{
			newValue = PropertyUtils.GetFinalPropertyValue(World, OwnerEntity.ID, EPropertyEnum.Health, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f, false)
		});
		AddSoundEffectExist();
	}

	private void OnHealthChange(PropertyChangeInfo propertyChangeInfo)
	{
		float newValue = propertyChangeInfo.newValue;
		if (!IsDelaying)
		{
			float finalPropertyValue = PropertyUtils.GetFinalPropertyValue(World, OwnerEntity.ID, EPropertyEnum.MaxHealth, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f, false);
			float num = newValue / finalPropertyValue * 1000f;
			int i;
			for (i = 0; i < tbConfig.HealthStageList.Count && !(num <= (float)tbConfig.HealthStageList.get_Item(i)); i++)
			{
			}
			if (i != currentHealthStage)
			{
				currentHealthStage = i;
				RefreshEffect();
			}
		}
	}

	private void RefreshEffect()
	{
		if (ObstacleItemEffectIndex != 0L)
		{
			VFXUtils.DeSpawnVFX(World, ObstacleItemEffectIndex);
			ObstacleItemEffectIndex = 0L;
		}
		int effectId = GetEffectId();
		if (effectId != 0)
		{
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.Position = transform.position.ToFloat3();
			oneObject.Rotation = transform.rotation.ToQuaternion();
			oneObject.ReceiverEntityId = OwnerEntity.ID;
			oneObject.Scale = Vector3.one.ToFloat3();
			oneObject.SpawnerEntityId = GetEffectOwnerEntityId();
			oneObject.VFXIndexId = effectId;
			oneObject.EffectTeamType = teamType;
			oneObject.Parent = transform;
			oneObject.BiasPosition = effectOffset;
			oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
			{
				Source = EVFXSpawnSource.ObstacleItem,
				HintID = tbConfig.Id
			};
			RoleEntityActor4Client entityActor = World.GetEntityActor<RoleEntityActor4Client>(World.GetEntity(lerpComp.FollowEntityId));
			if (entityActor != null)
			{
				oneObject.SocketName = "Foot";
				oneObject.BiasPosition = lerpComp.FollowOffset + effectOffset;
				ObstacleItemEffectIndex = entityActor.AttachEffectTo(oneObject);
			}
			else
			{
				ObstacleItemEffectIndex = VFXUtils.SpawnAsyncVFX(World, oneObject);
			}
		}
	}

	private int GetEffectId()
	{
		if (currentHealthStage < tbConfig.HealthStageEffectIdList.Count)
		{
			return tbConfig.HealthStageEffectIdList.get_Item(currentHealthStage);
		}
		return tbConfig.EffectIndex;
	}

	private void PlayCameraEffect()
	{
	}

	private void InitLogicCollider(int colliderType, int occlusionType)
	{
		if (ObstacleItemDataComp != null)
		{
			if (_collidersA == null)
			{
				_collidersA = new Collider[3] { colliderA, colliderSphereA, colliderMeshA };
			}
			if (_collidersB == null)
			{
				_collidersB = new Collider[3] { colliderB, colliderSphereB, colliderMeshB };
			}
			BindAllColliders();
			switch ((ETeam)TeamUtils.GetTeamGroupId(World, ObstacleItemDataComp.OwnerEntityId))
			{
			case ETeam.TeamPlayer1:
				SetupColliderSet(_collidersA, colliderType, occlusionType, "GamePlay/Layer_ObstacleItem");
				SetAllActive(_collidersB, active: false);
				break;
			case ETeam.TeamPlayer2:
				SetupColliderSet(_collidersB, colliderType, occlusionType, "GamePlay/Layer_ObstacleItemB");
				SetAllActive(_collidersA, active: false);
				break;
			default:
				SetupColliderSet(_collidersA, colliderType, occlusionType, "GamePlay/Layer_ObstacleItem");
				SetupColliderSet(_collidersB, colliderType, occlusionType, "GamePlay/Layer_ObstacleItemB");
				break;
			}
		}
	}

	private void BindAllColliders()
	{
		colliderA.gameObject.GetComponentInChildren<ColliderActorBinder>()?.BindColliderToEntityActor(this);
		colliderB.gameObject.GetComponentInChildren<ColliderActorBinder>()?.BindColliderToEntityActor(this);
		colliderSphereA.gameObject.GetComponentInChildren<ColliderActorBinder>()?.BindColliderToEntityActor(this);
		colliderSphereB.gameObject.GetComponentInChildren<ColliderActorBinder>()?.BindColliderToEntityActor(this);
		colliderMeshA.gameObject.GetComponentInChildren<ColliderActorBinder>()?.BindColliderToEntityActor(this);
		colliderMeshB.gameObject.GetComponentInChildren<ColliderActorBinder>()?.BindColliderToEntityActor(this);
	}

	private void SetAllActive(Collider[] colliders, bool active)
	{
		for (int i = 0; i < colliders.Length; i++)
		{
			colliders[i].gameObject.SetActive(active);
		}
	}

	private void SetupColliderSet(Collider[] colliders, int colliderType, int occlusionType, string layerName)
	{
		for (int i = 0; i < colliders.Length; i++)
		{
			colliders[i].gameObject.SetActive(i == colliderType);
		}
		Collider collider = colliders[colliderType];
		if (colliderType == 2 && collider is MeshCollider meshCollider)
		{
			(Mesh, Transform) tuple = LoadMeshFromPool(tbConfig.MeshPath);
			(meshCollider.sharedMesh, _) = tuple;
			meshCollider.gameObject.transform.SetLocalPositionAndRotation(tuple.Item2.position, tuple.Item2.rotation);
		}
		collider.gameObject.layer = LayerMask.NameToLayer(layerName);
		GameObject gameObject = collider.gameObject;
		gameObject.tag = occlusionType switch
		{
			0 => ObstacleItemHitTag.ObstacleItemOpaqueTag, 
			1 => ObstacleItemHitTag.ObstacleItemTransparentTag, 
			2 => ObstacleItemHitTag.ObstacleItemBulletTransparentTag, 
			_ => LogErrorAndDefault($"[ObstacleItem] Invalid OcclusionType: {occlusionType}, ID: {tbConfig.Id}"), 
		};
	}

	private string LogErrorAndDefault(string message)
	{
		Log.Error(message);
		return ObstacleItemHitTag.ObstacleItemOpaqueTag;
	}

	private (Mesh, Transform) LoadMeshFromPool(string meshPath)
	{
		if (string.IsNullOrEmpty(meshPath))
		{
			return (null, null);
		}
		PoolService poolService = World.GetService<IService>("NewPoolService") as PoolService;
		GameObject gameObject = (poolService?.GetDefault().Spawn(meshPath, null))?.GetGameObject();
		if (gameObject == null)
		{
			Log.Error("[ObstacleItem] Cannot load mesh prefab: " + meshPath);
			return (null, null);
		}
		Mesh item = gameObject.GetComponent<MeshCollider>()?.sharedMesh;
		Transform item2 = gameObject.transform;
		poolService.GetDefault().Release(gameObject);
		return (item, item2);
	}

	private void UpdateServerObstacleItemEffect()
	{
		if (ObstacleItemDataComp != null)
		{
			transform.position = lerpComp.CurrentPosition.ToVector3();
			transform.rotation = lerpComp.CurrentRotation.ToQuaternion();
		}
	}

	private void PlayObstacleItemSpawnEffect()
	{
		int spawneffectIndex = tbConfig.SpawneffectIndex;
		if (spawneffectIndex != 0)
		{
			ObstacleItemNetDataComponent component = OwnerEntity.GetComponent<ObstacleItemNetDataComponent>();
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.Position = transform.position.ToFloat3();
			oneObject.Rotation = transform.rotation.ToQuaternion();
			oneObject.ReceiverEntityId = OwnerEntity.ID;
			oneObject.Scale = Vector3.one.ToFloat3();
			oneObject.SpawnerEntityId = component.OwnerEntityId;
			oneObject.VFXTypeId = 0u;
			oneObject.VFXIndexId = spawneffectIndex;
			oneObject.Parent = transform;
			oneObject.BiasPosition = effectOffset;
			VFXUtils.SpawnAsyncVFX(World, oneObject);
		}
	}

	private void PlayObstacleItemRemoveEffect()
	{
		ObstacleItem obstacleItem = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbObstacleItem.DataMap.get_Item(ObstacleItemDataComp.ObstacleItemId);
		if (obstacleItem != null)
		{
			int despawneffectIndex = obstacleItem.DespawneffectIndex;
			ObstacleItemNetDataComponent component = OwnerEntity.GetComponent<ObstacleItemNetDataComponent>();
			if (despawneffectIndex != 0)
			{
				VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
				oneObject.Position = transform.TransformPoint(effectOffset.ToVector3()).ToFloat3();
				oneObject.Rotation = transform.rotation.ToQuaternion();
				oneObject.Scale = Vector3.one.ToFloat3();
				oneObject.SpawnerEntityId = component.OwnerEntityId;
				oneObject.VFXTypeId = 0u;
				oneObject.VFXIndexId = despawneffectIndex;
				oneObject.EffectTeamType = GetEffectTeamType();
				VFXUtils.SpawnAsyncVFX(World, oneObject);
			}
			AddSoundEffectExistOff();
			AddSoundEffectFadeout();
		}
	}

	private EEffectTeamType GetEffectTeamType()
	{
		EEffectTeamType result = EEffectTeamType.Default;
		uint effectTeamId = GetEffectTeamId();
		if (effectTeamId != 0 && TeamUtils.IsLocalTeamMate(World, effectTeamId))
		{
			result = EEffectTeamType.Friend;
		}
		else if (effectTeamId != 0)
		{
			result = EEffectTeamType.Enemy;
		}
		return result;
	}

	public void AddSoundEffectFadein()
	{
		ObstacleItem obstacleItem = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbObstacleItem.DataMap.get_Item(ObstacleItemDataComp.ObstacleItemId);
		if (obstacleItem != null && !string.IsNullOrEmpty(obstacleItem.SoundEffectFadein))
		{
			AudioUtil.PostEvent(World, OwnerEntity.ID, obstacleItem.SoundEffectFadein);
		}
	}

	public void AddSoundEffectFadeout()
	{
		ObstacleItem obstacleItem = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbObstacleItem.DataMap.get_Item(ObstacleItemDataComp.ObstacleItemId);
		if (obstacleItem != null && !string.IsNullOrEmpty(obstacleItem.SoundEffectFadeout))
		{
			AudioUtil.PostEvent(World, obstacleItem.SoundEffectFadeout, transform.position.ToFloat3());
		}
	}

	public void AddSoundEffectExist()
	{
		ObstacleItem obstacleItem = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbObstacleItem.DataMap.get_Item(ObstacleItemDataComp.ObstacleItemId);
		if (obstacleItem != null && !string.IsNullOrEmpty(obstacleItem.SoundEffectExist))
		{
			AudioUtil.PostEvent(World, OwnerEntity.ID, obstacleItem.SoundEffectExist);
		}
	}

	public void AddSoundEffectExistOff()
	{
		ObstacleItem obstacleItem = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbObstacleItem.DataMap.get_Item(ObstacleItemDataComp.ObstacleItemId);
		if (obstacleItem != null && !string.IsNullOrEmpty(obstacleItem.SoundEffectExistOff))
		{
			AudioUtil.PostEvent(World, OwnerEntity.ID, obstacleItem.SoundEffectExistOff);
		}
	}

	public void OnHit(World world, ImpactInfo impactInfo)
	{
		ObstacleItem obstacleItem = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbObstacleItem.DataMap.get_Item(ObstacleItemDataComp.ObstacleItemId);
		if (obstacleItem != null)
		{
			if (!string.IsNullOrEmpty(obstacleItem.SoundEffectHit))
			{
				AudioUtil.PostEvent(World, OwnerEntity.ID, obstacleItem.SoundEffectHit);
			}
			if (obstacleItem.AoeHitEffect != 0)
			{
				VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
				oneObject.Position = impactInfo.HitLocation + impactInfo.HitNormal * 0.2f;
				oneObject.Rotation = ObstacleItemDataComp.Rotation;
				oneObject.Scale = Vector3.one.ToFloat3();
				oneObject.SpawnerEntityId = GetEffectOwnerEntityId();
				oneObject.EffectTeamType = teamType;
				oneObject.VFXTypeId = 0u;
				oneObject.VFXIndexId = obstacleItem.AoeHitEffect;
				VFXUtils.SpawnVFX(World, oneObject);
			}
		}
	}

	public GameObject GetAkGameObj()
	{
		return akGameObj.gameObject;
	}

	public float GetHeight()
	{
		return colliderRoot.localScale.y;
	}

	public float GetRadius()
	{
		return colliderRoot.localScale.x / 2f;
	}

	public override void OnTakenDamageActor_Client(ApplyDamageInfo damageInfo)
	{
		if (ObstacleItemDataComp.FollowEntityId != 0)
		{
			SendToUI(damageInfo);
			OnTakenDamage?.Invoke(damageInfo);
		}
	}

	private void SendToUI(ApplyDamageInfo damageInfo)
	{
		if (!World.IsOBMode && PawnUtil.LocalPlayerEntity(World) != null)
		{
			Entity entity = World.GetEntity(damageInfo.CasterEntityID);
			if (entity == null || entity.HasTag(1002))
			{
				FCreateDamageTextInfo arg = CreateDamageTextInfo(damageInfo);
				arg.DamageNum = Mathf.Max(0, (int)(float)damageInfo.DamageNum.TotalDamageNum);
				arg.bPenetrateArmor = false;
				arg.IsAbsorb = true;
				Signals.Get<CreateDamageTextSignal>().Dispatch(arg, damageInfo.DamageTags);
			}
		}
	}

	public FCreateDamageTextInfo CreateDamageTextInfo(ApplyDamageInfo damageInfo, Vector3 positionOptional = default(Vector3))
	{
		FCreateDamageTextInfo result = new FCreateDamageTextInfo
		{
			worldPos = transform.position,
			bIsCritical = false,
			damageType = 0,
			HitTypeMask = 0,
			DamageCorrectCoe = damageInfo.DamageNum.DamageCorrectCoe
		};
		result.IsCritical = damageInfo.IsCritical;
		result.HasArmorPiercing = damageInfo.HasArmorPiercing;
		result.IsDamageCorrectCoeHigh = damageInfo.IsDamageCorrectCoeHigh;
		result.IsAlreadyPenetrated = damageInfo.IsAlreadyPenetrated;
		result.IsZeroDamage = damageInfo.IsZeroDamage;
		result.IsLargeDistanceAttenuation = damageInfo.IsLargeDistanceAttenuation;
		result.IsLowFinalDamageMultiplier = damageInfo.IsLowFinalDamageMultiplier;
		if (damageInfo.DamageTags != null)
		{
			if (damageInfo is ApplyPointDamageInfo applyPointDamageInfo)
			{
				result.damageType = 1;
				result.worldPos = applyPointDamageInfo.HitPos.ToVector3();
			}
			else if (damageInfo is ApplyRadialDamageInfo)
			{
				result.damageType = 2;
			}
			else if (CombatActor != null)
			{
				result.worldPos = (CombatActor.GetLogicPos() + new float3(0f, GetHeight(), 0f)).ToVector3();
			}
			return result;
		}
		return result;
	}

	public override bool SingleLineCheckDetails(World world, uint detailEntityID, float3 startTrace, float3 direction, float distance, int traceFlag, ref ImpactInfo impactInfo)
	{
		return false;
	}

	public override bool MultiLineCheckDetails(World world, uint detailEntityID, float3 startTrace, float3 direction, float distance, int traceFlag, ref List<ImpactInfo> impactList)
	{
		return false;
	}
}
