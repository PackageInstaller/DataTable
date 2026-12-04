using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class ClientCrosshairSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	private Entity weaponEntity;

	private Entity ownerEntity;

	private readonly Dictionary<int, uint> _colliderId2EntityId = new Dictionary<int, uint>(16);

	private uint _idMSCache;

	private ImpactInfo _cacheInfo;

	private World mWorld;

	private Action<RaycastCommand, RaycastHit> mRaycastCallback;

	private AimHelperDataComponent mAimHelperDataComp;

	private BaseFireLogicComponent mBaseFireLogicComponent;

	public ClientCrosshairSystem()
		: base((IMatcher)Matcher.AnyOfTags(5))
	{
		mRaycastCallback = OnRaycastHit;
	}

	public void Initialize()
	{
	}

	protected override void OnCreate()
	{
		_colliderId2EntityId.Clear();
		base.OnCreate();
	}

	protected override bool ExecuteWhenDisconnected()
	{
		_colliderId2EntityId.Clear();
		return base.ExecuteWhenDisconnected();
	}

	protected override void Execute(Entity entity)
	{
		mWorld = GetWorld();
		if (!mWorld.IsStandalone && !LevelUtils.CheckLevelState(mWorld, LevelState.Playing))
		{
			return;
		}
		mAimHelperDataComp = mWorld.GetSingletonComponent<AimHelperDataComponent>();
		if (mAimHelperDataComp != null)
		{
			mAimHelperDataComp.CrosshairHitEntityId = 0u;
		}
		Entity entity2 = mWorld.GetEntity(entity.GetComponent<PlayerCurrentRoleComponent, Game>().CurrentRoleEntityId);
		if (entity2 == null)
		{
			return;
		}
		uint currentWeaponEntityId = entity2.GetComponent<PlayerCurrentWeaponComponent, Game>().CurrentWeaponEntityId;
		weaponEntity = mWorld.GetEntity(currentWeaponEntityId);
		if (weaponEntity == null)
		{
			return;
		}
		mBaseFireLogicComponent = WeaponFireUtil.GetWeaponCurrentFireLogic(weaponEntity);
		if (mBaseFireLogicComponent != null)
		{
			if (weaponEntity == null)
			{
				mBaseFireLogicComponent.m_CrosshairHitEnemyEtc = false;
				return;
			}
			if (!CheckTickCondition())
			{
				mBaseFireLogicComponent.m_CrosshairHitEnemyEtc = false;
				return;
			}
			ownerEntity = entity2;
			float3 worldCameraPosition = CameraUtil.GetWorldCameraPosition(mWorld);
			float3 worldCameraForward = CameraUtil.GetWorldCameraForward(mWorld);
			float3 pawnAvatarPosition = PawnUtil.GetPawnAvatarPosition(mWorld, entity2);
			pawnAvatarPosition.y += PawnUtil.GetPlayerStandHeight(mWorld, entity2);
			float3 v = PawnUtil.CalculateLocalRoleCamHitPoint(worldCameraPosition, worldCameraForward, pawnAvatarPosition);
			uint weaponId = weaponEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
			float distance = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(mWorld, weaponId)?.WeaponRange ?? 200f;
			int layerMask = UnityLayersUtil.GetLayerMask(PhysicsLayerDefine.GetAttackCheckFlag(mWorld, ownerEntity));
			RaycastCommand raycastCommand = new RaycastCommand(v.ToVector3(), worldCameraForward.ToVector3(), distance, layerMask);
			_idMSCache = DSConnectionBlackBoard.GameMapId;
			mWorld.GetService<IAsyncRaycastService>("RaycastCommandService")?.RaycastAsync(raycastCommand, mRaycastCallback);
		}
	}

	private bool NeedCheckDetail(World world, Entity entity)
	{
		if (entity != null && (entity.HasTag(1001) || entity.HasTag(1017)))
		{
			return true;
		}
		return false;
	}

	private void OnRaycastHit(RaycastCommand command, RaycastHit hit)
	{
		if (mWorld == null || _idMSCache != DSConnectionBlackBoard.GameMapId)
		{
			return;
		}
		bool crosshairHitEnemyEtc = false;
		if (hit.colliderInstanceID != 0 && hit.collider != null)
		{
			uint value = 0u;
			if (mWorld.IsStandalone)
			{
				ColliderActorBinder component = hit.collider.GetComponent<ColliderActorBinder>();
				if (component != null && component.OwnerEntityActor != null && component.OwnerEntityActor.OwnerEntity != null)
				{
					value = component.OwnerEntityActor.OwnerEntity.ID;
				}
			}
			else if (!_colliderId2EntityId.TryGetValue(hit.colliderInstanceID, out value))
			{
				ColliderActorBinder component2 = hit.collider.GetComponent<ColliderActorBinder>();
				if (component2 != null && component2.OwnerEntityActor != null && component2.OwnerEntityActor.OwnerEntity != null)
				{
					value = component2.OwnerEntityActor.OwnerEntity.ID;
					_colliderId2EntityId.Add(hit.colliderInstanceID, value);
				}
			}
			Entity entity = mWorld.GetEntity(value);
			if (entity != null && entity.HasTag(36) && !entity.HasTag(17))
			{
				bool flag = TeamUtils.IsHostile(mWorld, ownerEntity.ID, value);
				crosshairHitEnemyEtc = ((!flag || !NeedCheckDetail(mWorld, entity)) ? flag : (mWorld.GetService<IPhysicsService>(EServiceType.PhysicsService).SingleLineCheckNoPhysics(mWorld, value, command.from.ToFloat3(), command.direction.ToFloat3(), command.distance, PhysicsLayerDefine.GetAttackCheckFlag(mWorld, ownerEntity), ref _cacheInfo) && TeamUtils.IsHostile(mWorld, ownerEntity.ID, value)));
			}
			if (mAimHelperDataComp != null)
			{
				mAimHelperDataComp.CrosshairHitEntityId = value;
				mAimHelperDataComp.distance = hit.distance;
				RaycastHit2HitInfo(command, hit, ref mAimHelperDataComp.CrosshairHitImpactInfo);
			}
		}
		mBaseFireLogicComponent.m_CrosshairHitEnemyEtc = crosshairHitEnemyEtc;
	}

	private void RaycastHit2HitInfo(RaycastCommand command, RaycastHit hitInfo, ref ImpactInfo impactInfo)
	{
		if (!(hitInfo.collider != null))
		{
			return;
		}
		LayerType layerType = UnityLayersUtil.LayerNameToLayerType(hitInfo.collider.gameObject.layer);
		uint num = 0u;
		ColliderActorBinder colliderActorBinder = null;
		if (layerType != LayerType.kTypeStaticActor)
		{
			colliderActorBinder = hitInfo.collider.GetComponent<ColliderActorBinder>();
			if (colliderActorBinder != null && colliderActorBinder.OwnerEntityActor != null && colliderActorBinder.OwnerEntityActor.OwnerEntity != null)
			{
				num = colliderActorBinder.OwnerEntityActor.OwnerEntity.ID;
			}
		}
		float3 hitLocation = hitInfo.point.ToFloat3();
		float distance = hitInfo.distance;
		if (0 == 0)
		{
			impactInfo.HitLocation = hitLocation;
			impactInfo.HitObjPosition = hitInfo.collider.transform.position.ToFloat3();
			impactInfo.HitNormal = hitInfo.normal.ToFloat3();
			impactInfo.RayDir = math.normalize(command.direction.ToFloat3());
			impactInfo.StartPosition = command.from.ToFloat3();
			impactInfo.ActorLayer = layerType;
			impactInfo.Distance = distance;
			impactInfo.HitGroup = EHitGroup.Default;
			impactInfo.InstanceId = hitInfo.collider.GetInstanceID();
			impactInfo.materialId = UnityPhysicsService.GetColliderPhysicalMaterialID(GetWorld(), hitInfo.collider.sharedMaterial);
			if (impactInfo.ActorLayer != LayerType.kTypeStaticActor && colliderActorBinder != null && num != 0)
			{
				impactInfo.HitEntityId = num;
			}
		}
	}

	private bool CheckTickCondition()
	{
		return true;
	}
}
