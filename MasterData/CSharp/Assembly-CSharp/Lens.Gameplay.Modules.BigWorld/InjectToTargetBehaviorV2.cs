using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.World.Proxy;
using Azur.GlobalDefine;
using Lengs.Gameplay.Modules.BigWorld;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Managers.WorldScene.Plant;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class InjectToTargetBehaviorV2 : SkillBehaviorBase
{
	private sealed class DetectTargetDistanceComparer : IComparer<EntityHandle>
	{
		public Vector3 targetPosition;

		public int Compare(EntityHandle a, EntityHandle b)
		{
			float sqrMagnitude = (a.entity.data.transform.position - targetPosition).sqrMagnitude;
			float sqrMagnitude2 = (b.entity.data.transform.position - targetPosition).sqrMagnitude;
			return sqrMagnitude.CompareTo(sqrMagnitude2);
		}
	}

	private sealed class TargetPriorityComparer : IComparer<EntityHandle>
	{
		public EntityHandle currentLockTarget;

		public Vector3 attackerPosition;

		public int Compare(EntityHandle a, EntityHandle b)
		{
			if (!a.IsValid() || !b.IsValid() || !(a.entity.data is MonsterData monsterData) || !(b.entity.data is MonsterData monsterData2))
			{
				return 0;
			}
			int num = ((monsterData.config != null) ? monsterData.config.enemyType : 9);
			int value = ((monsterData2.config != null) ? monsterData2.config.enemyType : 9);
			int num2 = num.CompareTo(value) * 2;
			if (num2 == 0)
			{
				float num3 = ((currentLockTarget == a) ? 0f : (a.entity.data.transform.position - attackerPosition).sqrMagnitude);
				float value2 = ((currentLockTarget == b) ? 0f : (b.entity.data.transform.position - attackerPosition).sqrMagnitude);
				num2 = num3.CompareTo(value2);
			}
			return num2;
		}
	}

	private EntityHandle m_entity;

	private ConfigInjectToTargetBehaviorV2Data m_data;

	private ETargetType m_targetType;

	private InjectToTargetBehaviorV2Data.ELockType m_lockType;

	private ConfigArray<ConfigKeyFrameData_InjectToTargetBehaviorV2Data> m_keyFrameData;

	private Vector3 m_size;

	private int m_maxTargetCount;

	private List<EntityHandle> m_localLockTargets = new List<EntityHandle>(16);

	private static readonly DetectTargetDistanceComparer s_detectTargetDistanceComparer = new DetectTargetDistanceComparer();

	private static readonly TargetPriorityComparer s_targetPriorityComparer = new TargetPriorityComparer();

	private List<CollisionInfo> m_collisionResults;

	private List<EntityHandle> m_excuteTargets = new List<EntityHandle>(16);

	private ConfigArray<int> m_injectToTargetElements;

	private ConfigArray<int> m_injectToOwnElements;

	private ConfigArray<UObjectId> m_injectToTargetElementDatas;

	private ConfigArray<UObjectId> m_injectToOwnElementDatas;

	private float m_toOwnInterval;

	private int m_toOwnMaxCount;

	private float m_lastInjectTime = -1f;

	private float m_interval;

	private Dictionary<int, float> m_entityDamagedRecord = new Dictionary<int, float>(16);

	private EElementInjectType m_injectType;

	private InjectToTargetBehaviorV2Data.EInjectDirectlyTargetType m_injectDirectlyTargetType;

	private EEntityElementalType m_elementalType = EEntityElementalType.All;

	private string m_bindTransformName;

	private Vector3 offset;

	private Vector3 m_vec3;

	private Transform bindTransform;

	private bool m_unFollow;

	private int currentFrame;

	private Vector3 m_attackerPosition;

	private Vector3 m_attackerForward;

	private CollisionFilter m_collisionFilter;

	private List<Collider> m_performanceColliders = new List<Collider>();

	private InjectToTargetBehaviorV2Data.EPositionType m_positionType;

	private Vector3 m_noTargetOffset;

	private bool m_toGround;

	private float m_onGroundMaxHeight;

	private float m_onGroundMinHeight;

	private float m_ringAngle;

	private EntityHandle consumeEntityHandle;

	private bool m_verticalFollowTarget;

	private float m_verticalAngleUpLimit;

	private float m_verticalAngleDownLimit;

	private Quaternion m_verticalTargetOffsetRotation;

	private int m_detectCount;

	private bool m_useRaycast;

	private Vector3 m_raycastLaunchOffset;

	private Quaternion m_raycastLaunchRotation;

	private ELayerBit m_raycastLayerMask;

	private RaycastHit[] m_raycastHitBuffer = new RaycastHit[50];

	private float m_cachedKiboScale = 1f;

	private bool m_hasCachedKiboScale;

	private bool m_enableCutGrass;

	private PlantManager.PlantCutGrassOption m_cutGrassOption;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PostFrameUpdate;

	public override string behaviorName { get; set; } = "InjectToTargetBehaviorV2";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_data = data.ReadAs<ConfigInjectToTargetBehaviorV2Data>();
		m_toOwnMaxCount = m_data.toOwnMaxCount;
		m_maxTargetCount = m_data.maxTargetCount;
		m_toOwnInterval = (float)m_data.toOwnInterval / 1000f;
		m_interval = (float)m_data.interval / 1000f;
		m_injectType = m_data.injectType;
		m_elementalType = m_data.elementalType;
		if (m_elementalType == 0)
		{
			m_elementalType = EEntityElementalType.All;
		}
		m_injectDirectlyTargetType = m_data.injectDirectlyTargetType;
		m_bindTransformName = m_data.bindTransformName;
		offset = m_data.offset;
		m_size = m_data.size;
		if (SkillUtility.IsKiboNestCoopScaleChange(skillId, out var scale, m_entity))
		{
			offset *= scale;
			m_size *= scale;
			m_cachedKiboScale = scale;
			m_hasCachedKiboScale = true;
		}
		m_vec3 = m_data.euler;
		m_keyFrameData = m_data.keyFrameDatas;
		m_targetType = m_data.targetType;
		m_injectToTargetElements = m_data.elementIds;
		m_injectToOwnElements = m_data.toOwnElements;
		m_injectToTargetElementDatas = m_data.elementIdDatas;
		m_injectToOwnElementDatas = m_data.toOwnElementDatas;
		m_lockType = m_data.lockType;
		m_positionType = m_data.positionType;
		m_unFollow = m_data.unFollow || m_positionType != InjectToTargetBehaviorV2Data.EPositionType.Self;
		m_noTargetOffset = m_data.noTargetOffset;
		m_toGround = m_data.toGround;
		m_onGroundMaxHeight = m_data.onGroundMaxHeight;
		m_onGroundMinHeight = m_data.onGroundMinHeight;
		m_ringAngle = m_data.ringAngle;
		m_verticalFollowTarget = m_data.verticalFollowTarget;
		m_verticalAngleUpLimit = m_data.verticalAngleUpLimit;
		m_verticalAngleDownLimit = m_data.verticalAngleDownLimit;
		m_verticalTargetOffsetRotation = Quaternion.identity;
		m_detectCount = 0;
		m_useRaycast = m_data.useRaycast;
		m_raycastLaunchOffset = m_data.raycastLaunchOffset;
		m_raycastLaunchRotation = Quaternion.Euler(m_data.raycastLaunchEuler.x, m_data.raycastLaunchEuler.y, m_data.raycastLaunchEuler.z);
		m_raycastLayerMask = m_data.raycastLayerMask;
		m_enableCutGrass = m_data.enableCutGrass;
		m_cutGrassOption = new PlantManager.PlantCutGrassOption
		{
			maxNum = m_data.cutGrassMaxNum,
			maxRatio = m_data.cutGrassMaxRatio
		};
		EWorldType eWorldType = (Macro.IsBattleSimulator ? EWorldType.World : AzurWorld.proxyCenter.curWorldType);
		if (KiboDuelAPI.IsInKiBoDuel())
		{
			eWorldType = EWorldType.KiboDuel;
		}
		if (AzurWorld.KiboDuelArenaMgr.IsInKiBoDuel())
		{
			eWorldType = EWorldType.KiboDuel;
		}
		if (AzurWorld.NestCoopKiboDuelMgr.IsInKiBoDuel())
		{
			eWorldType = EWorldType.KiboDuel;
		}
		int num = 1 << (int)eWorldType;
		foreach (ConfigDetectCountStruct detectCountStruct in m_data.detectCountStructs)
		{
			if (((uint)detectCountStruct.worldType & (uint)num) != 0)
			{
				m_detectCount = detectCountStruct.count;
				break;
			}
		}
	}

	public override void Start()
	{
		base.Start();
		m_collisionFilter = new CollisionFilter
		{
			typeFilter = 2305843043256233294L,
			campMask = LockUtility.GetTargetCampType(m_entity.entity.data.campType, m_targetType)
		};
		if (m_injectType == EElementInjectType.InjectDirectly)
		{
			DirectInject();
		}
		UpdateVerticalTargetOffsetRotation();
		m_attackerPosition = GetPosition(isStart: true);
		m_attackerForward = GetForward(isStart: true);
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		if (m_injectType == EElementInjectType.InjectDirectly || m_entity.GetEntity<AliveEntity>().data.controlProperty.underFrozen || AzurWorld.playerMgr.myPlayerData.reviveStatus != EPlayerReviveStatus.None)
		{
			return;
		}
		currentFrame = frame;
		LockUtility.GetTargetCampType(m_entity.GetEntity<AliveEntity>().data.campType, m_targetType);
		Vector3 vector = Vector3.zero;
		Quaternion quaternion = Quaternion.identity;
		if (m_injectType == EElementInjectType.InjectOnce)
		{
			quaternion = m_verticalTargetOffsetRotation * Quaternion.LookRotation(GetForward(isStart: false));
			vector = m_attackerPosition;
		}
		else if (m_injectType == EElementInjectType.ContinuousInject)
		{
			int frame2 = frame - ((ISkillBehavior)this).startFrame;
			GetCurrentKeyFrameData(frame2, out var position, out var size, out var vec, out var angle);
			offset = position;
			m_size = size;
			m_vec3 = vec;
			m_ringAngle = angle;
			if (m_hasCachedKiboScale)
			{
				offset *= m_cachedKiboScale;
				m_size *= m_cachedKiboScale;
			}
			quaternion = m_verticalTargetOffsetRotation * Quaternion.LookRotation(GetForward(isStart: false));
			vector = GetPosition(isStart: false);
		}
		else if (m_injectType == EElementInjectType.InjectByTransform)
		{
			if (bindTransform == null)
			{
				bindTransform = m_entity.GetEntity<AliveEntity>().model.GetTransform(m_bindTransformName);
			}
			if (bindTransform != null)
			{
				vector = bindTransform.position;
				quaternion = m_verticalTargetOffsetRotation * bindTransform.rotation;
			}
		}
		Vector3 vector2 = vector + quaternion * offset;
		if (bindTransform == null && m_toGround)
		{
			if (KiboDuelAPI.IsInKiBoDuel() && KiboDuelAPI.GetSimpleTerrainHeight(vector2, out var height))
			{
				vector2.y = height + offset.y;
			}
			else
			{
				Vector3 relativePosition = vector2;
				relativePosition.y += m_onGroundMaxHeight;
				WorldSceneManager.GetPositionHeight(relativePosition, out height, out var waterDepth);
				if (height > float.MinValue)
				{
					Vector3 position2 = m_entity.GetEntity<AliveEntity>().data.transform.position;
					float num = ((height + waterDepth > float.MinValue) ? waterDepth : (0f - position2.y));
					if ((m_onGroundMinHeight == 0f || !(num < m_onGroundMinHeight)) && (m_onGroundMaxHeight == 0f || !(num > m_onGroundMaxHeight)))
					{
						if (waterDepth > 0f)
						{
							vector2.y = height + waterDepth + offset.y;
						}
						else
						{
							vector2.y = height + offset.y;
						}
					}
				}
			}
		}
		m_performanceColliders.Clear();
		Vector3 vector3 = Vector3.zero;
		Vector3 forward = Vector3.forward;
		Vector3 vector4 = Vector3.forward;
		float num2 = m_size.z;
		if (m_useRaycast)
		{
			RelativeTransform transform = m_entity.GetEntity<AliveEntity>().transform;
			vector3 = transform.position;
			Vector3 forward2 = transform.forward;
			Quaternion quaternion2 = m_verticalTargetOffsetRotation * (m_raycastLaunchRotation * Quaternion.Euler(m_vec3));
			vector3 += quaternion2 * m_raycastLaunchOffset;
			forward = quaternion2 * forward2;
			vector4 = m_verticalTargetOffsetRotation * (Quaternion.Euler(m_vec3) * forward2);
			int num3 = Physics.RaycastNonAlloc(vector3, forward, m_raycastHitBuffer, m_size.z, (int)m_raycastLayerMask);
			if (num3 > 0)
			{
				float num4 = m_size.z;
				for (int i = 0; i < num3; i++)
				{
					float distance = m_raycastHitBuffer[i].distance;
					if (distance < num4)
					{
						num4 = distance;
					}
				}
				num2 = num4;
			}
		}
		if (m_lockType == InjectToTargetBehaviorV2Data.ELockType.Box)
		{
			Vector3 center = vector2;
			Quaternion quaternion3 = quaternion * Quaternion.Euler(m_vec3);
			Vector3 size2 = m_size;
			if (m_useRaycast)
			{
				size2.z = num2;
				center = vector3 + Quaternion.Euler(m_vec3) * vector4 * (num2 / 2f);
			}
			m_collisionResults = CollisionManager.BoxOverlap(new BoxRaycast
			{
				center = center,
				halfExtents = size2 / 2f,
				rot = quaternion3
			}, m_collisionFilter, ignoreRepeat: false, drawDebug: true, onlyCheckCharacter: false, m_performanceColliders);
			for (int j = 0; j < m_collisionResults.Count; j++)
			{
				EntityHandle entity = m_collisionResults.get_Item(j).entity;
				if (entity != null && entity.IsValid())
				{
					m_localLockTargets.Add(entity);
				}
			}
			if (m_enableCutGrass)
			{
				SkillUtility.CutGrass(vector3, center, size2 / 2f, quaternion3, m_cutGrassOption);
			}
		}
		else if (m_lockType == InjectToTargetBehaviorV2Data.ELockType.Sphere)
		{
			m_collisionResults = CollisionManager.SphereOverlap(new SphereRaycast
			{
				center = vector2,
				radius = m_size.x
			}, m_collisionFilter, ignoreRepeat: false, drawDebug: true, onlyCheckCharacter: false, m_performanceColliders);
			for (int k = 0; k < m_collisionResults.Count; k++)
			{
				EntityHandle entity2 = m_collisionResults.get_Item(k).entity;
				if (entity2 != null && entity2.IsValid())
				{
					m_localLockTargets.Add(entity2);
				}
			}
			if (m_enableCutGrass)
			{
				SkillUtility.CutGrass(vector3, vector2, m_size.x, m_cutGrassOption);
			}
		}
		else if (m_lockType == InjectToTargetBehaviorV2Data.ELockType.Capsule)
		{
			m_collisionResults = CollisionManager.CapsuleOverlap(new CapsuleRaycast
			{
				point1 = vector2 + quaternion * new Vector3(0f, m_size.y / 2f - m_size.x, 0f),
				point2 = vector2 - quaternion * new Vector3(0f, m_size.y / 2f - m_size.x, 0f),
				radius = m_size.x,
				center = vector2
			}, m_collisionFilter, m_performanceColliders);
			for (int l = 0; l < m_collisionResults.Count; l++)
			{
				EntityHandle entity3 = m_collisionResults.get_Item(l).entity;
				if (entity3 != null && entity3.IsValid())
				{
					m_localLockTargets.Add(entity3);
				}
			}
			if (m_enableCutGrass)
			{
				SkillUtility.CutGrass(vector3, vector2, m_size.x, m_cutGrassOption);
			}
		}
		else if (m_lockType == InjectToTargetBehaviorV2Data.ELockType.Sector)
		{
			m_collisionResults = CollisionManager.SectorOverlap(new SectorRaycastInfo
			{
				radius = m_size.x,
				dir = (Quaternion.Euler(0f, m_vec3.y, 0f) * quaternion * Vector3.forward).normalized,
				topPos = vector2 + quaternion * new Vector3(0f, m_size.y / 2f - m_size.x, 0f),
				botPos = vector2 - quaternion * new Vector3(0f, m_size.y / 2f - m_size.x, 0f),
				angle = m_size.z,
				rot = Quaternion.Euler(0f, m_vec3.y, 0f) * quaternion
			}, m_collisionFilter, m_performanceColliders);
			for (int m = 0; m < m_collisionResults.Count; m++)
			{
				EntityHandle entity4 = m_collisionResults.get_Item(m).entity;
				if (entity4 != null && entity4.IsValid())
				{
					m_localLockTargets.Add(m_collisionResults.get_Item(m).entity);
				}
			}
			if (m_enableCutGrass)
			{
				SkillUtility.CutGrass(vector3, vector2, m_size.x, (Quaternion.Euler(0f, m_vec3.y, 0f) * quaternion * Vector3.forward).normalized, m_size.z, m_cutGrassOption);
			}
		}
		else if (m_lockType == InjectToTargetBehaviorV2Data.ELockType.Ring)
		{
			m_collisionResults = CollisionUtility.CheckRingCollision(m_collisionFilter, new RingRaycast
			{
				topPos = vector2 - quaternion * new Vector3(0f, m_size.y / 2f, 0f),
				botPos = vector2 + quaternion * new Vector3(0f, m_size.y / 2f, 0f),
				radius = m_size.x,
				innerRadius = m_size.z,
				rot = quaternion
			}, m_ringAngle, null);
			for (int n = 0; n < m_collisionResults.Count; n++)
			{
				EntityHandle entity5 = m_collisionResults.get_Item(n).entity;
				if (entity5 != null && entity5.IsValid())
				{
					m_localLockTargets.Add(m_collisionResults.get_Item(n).entity);
				}
			}
			if (m_enableCutGrass)
			{
				SkillUtility.CutGrass(vector3, vector2, m_size.x, m_cutGrassOption);
			}
		}
		try
		{
			InjectToTargets();
		}
		catch (NullReferenceException ex)
		{
			m_localLockTargets.Clear();
			MJLog.LogError("InjectToTargetBehaviorV2 Error. {0}", ex.StackTrace, ELogModule.Entity);
		}
	}

	public void UpdateTime(float deltaTime)
	{
	}

	private void UpdateVerticalTargetOffsetRotation()
	{
		m_verticalTargetOffsetRotation = Quaternion.identity;
		if (!m_verticalFollowTarget)
		{
			return;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		EntityHandle lockTarget = entity.data.lockTarget;
		if (lockTarget == null)
		{
			return;
		}
		RelativeTransform transform = entity.transform;
		Vector3 forward = transform.forward;
		Vector3 vector = lockTarget.entity.transform.position - transform.position;
		Vector3 vector2 = new Vector3(forward.x, 0f, forward.z);
		Vector3 vector3 = new Vector3(vector.x, 0f, vector.z);
		if (vector2.sqrMagnitude <= Mathf.Epsilon || vector3.sqrMagnitude <= Mathf.Epsilon || Vector3.Dot(vector2.normalized, vector3.normalized) <= 0f)
		{
			return;
		}
		float num = Mathf.Clamp(Mathf.Atan2(vector.y, vector3.magnitude) * 57.29578f, 0f - Mathf.Abs(m_verticalAngleDownLimit), Mathf.Abs(m_verticalAngleUpLimit));
		if (!(Mathf.Abs(num) <= Mathf.Epsilon))
		{
			Vector3 right = transform.right;
			if (!(right.sqrMagnitude <= Mathf.Epsilon))
			{
				m_verticalTargetOffsetRotation = Quaternion.AngleAxis(0f - num, right.normalized);
			}
		}
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	private void DirectInject()
	{
		if (m_injectDirectlyTargetType == InjectToTargetBehaviorV2Data.EInjectDirectlyTargetType.SkillCaster)
		{
			InjectToTarget(m_injectToTargetElementDatas, isToOwner: false, m_entity);
		}
		else if (m_injectDirectlyTargetType == InjectToTargetBehaviorV2Data.EInjectDirectlyTargetType.NearestValidTarget)
		{
			LockUtility.GetTargetCampType(m_entity.GetEntity<AliveEntity>().data.campType, m_targetType);
			List<CollisionInfo> list = CollisionManager.SphereOverlap(new SphereRaycast
			{
				center = m_entity.GetEntity<AliveEntity>().transform.worldPosition + Vector3.up * 10f,
				radius = 60f
			}, m_collisionFilter, ignoreRepeat: false, drawDebug: false, onlyCheckCharacter: true);
			for (int i = 0; i < list.Count; i++)
			{
				EntityHandle entity = list.get_Item(i).entity;
				if (entity != null && entity.IsValid())
				{
					m_localLockTargets.Add(list.get_Item(i).entity);
				}
			}
			if (m_localLockTargets.Count <= 0)
			{
				return;
			}
			float num = float.MaxValue;
			EntityHandle entityHandle = null;
			for (int j = 0; j < m_localLockTargets.Count; j++)
			{
				EntityHandle entityHandle2 = m_localLockTargets.get_Item(j);
				float num2 = Vector3.Distance(m_entity.GetEntity<AliveEntity>().transform.worldPosition, entityHandle2.entity.transform.worldPosition);
				if (num2 < num)
				{
					num = num2;
					entityHandle = entityHandle2;
				}
			}
			if (entityHandle != null)
			{
				InjectToTarget(m_injectToTargetElementDatas, isToOwner: false, entityHandle);
			}
		}
		else if (m_injectDirectlyTargetType == InjectToTargetBehaviorV2Data.EInjectDirectlyTargetType.SkillLockTarget)
		{
			EntityHandle lockTarget = m_entity.GetEntity<AliveEntity>().data.lockTarget;
			if (lockTarget != null)
			{
				InjectToTarget(m_injectToTargetElementDatas, isToOwner: false, lockTarget);
			}
		}
		else if (m_injectDirectlyTargetType == InjectToTargetBehaviorV2Data.EInjectDirectlyTargetType.Owner && m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Pet)
		{
			PetData petData = m_entity.GetEntity<AliveEntity>().data as PetData;
			if (petData.heroEntity != null)
			{
				InjectToTarget(m_injectToTargetElementDatas, isToOwner: false, petData.heroEntity);
			}
		}
	}

	private void InjectToTarget(ConfigArray<UObjectId> elementDatas, bool isToOwner, EntityHandle entity = null)
	{
		EntityHandle owner = m_entity.GetEntity<AliveEntity>().data.GetOwner();
		EntityHandle entityHandle = ((owner != null && owner.IsValid()) ? owner : m_entity);
		if (!entityHandle.IsValid() || entityHandle.entity.transform == null)
		{
			return;
		}
		EntityHandle attacker = entityHandle;
		if (m_data.useSelfSource)
		{
			attacker = m_entity;
		}
		if (entity == null)
		{
			entity = entityHandle;
		}
		HeroReboundBehaviorData.ReboundType customReboundType = HeroReboundBehaviorData.ReboundType.None;
		for (int i = 0; i < elementDatas.Count; i++)
		{
			IConfigTDamageElementParams realConfig;
			using ConfigInterfaceHandle configInterfaceHandle = ConfigUObjectTable.GetConfigObject(elementDatas[i]).ReadAsInterface<IConfigTDamageElementParams>(out realConfig);
			if (configInterfaceHandle.isValid && realConfig.useCountermeasures)
			{
				customReboundType = realConfig.reboundType;
				break;
			}
		}
		if (m_data.preventRemote && entity?.entity is AliveEntity aliveEntity && !aliveEntity.data.isMainControl)
		{
			return;
		}
		CollisionInfo nearestCollision = CollisionManager.GetNearestCollision(m_entity.entity.transform.position, m_collisionResults, entity);
		List<CollisionInfo> performanceCollisionInfos = CollisionManager.GetPerformanceCollisionInfos(m_performanceColliders, entity, m_attackerPosition);
		ulong customReboundId = ServiceProxy.Instance.Get<SkillService>().GetCustomReboundId();
		for (int j = 0; j < elementDatas.Count; j++)
		{
			UObjectId uObjectId = elementDatas[j];
			if (uObjectId == null)
			{
				continue;
			}
			IConfigTDamageElementParams realConfig2;
			using (ConfigInterfaceHandle configInterfaceHandle2 = ConfigUObjectTable.GetConfigObject(uObjectId).ReadAsInterface<IConfigTDamageElementParams>(out realConfig2))
			{
				if (configInterfaceHandle2.isValid && configInterfaceHandle2.TryAs<ConfigTDamageElementParams>().useOneBreak)
				{
					EntityHandle lockTarget = m_entity.GetEntity<AliveEntity>().data.lockTarget;
					if (lockTarget == null || lockTarget != entity)
					{
						continue;
					}
				}
			}
			int originalSkillId = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetOriginalSkillId(((ISkillBehavior)this).skillId);
			IElement element = ElementRuntimeTypeMap.ParseToElement(uObjectId);
			element.SetExecutor(attacker, entity, entityHandle);
			element?.Parse(ConfigUObjectTable.GetConfigObject(uObjectId), new SkillSourceStruct(originalSkillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeSkillIndex, m_data.behaviorIndex)), CreateRelatedVerifyInfo(refreshBattleIndex: false));
			element.SetCustomReboundId(customReboundId);
			element.SetCustomReboundType((uint)customReboundType);
			if (element is DamageElement damageElement)
			{
				damageElement.SetDamageEffectId(m_data.damageEffectId);
				damageElement.SetPerformanceCollisionInfo(performanceCollisionInfos);
				damageElement.SetAttackerCacheInfo(m_attackerPosition, m_attackerForward);
			}
			else if (element is ConsumePackElement consumePackElement)
			{
				consumePackElement.SetDamageEffectId(m_data.damageEffectId);
				consumePackElement.SetPerformanceCollisionInfo(performanceCollisionInfos);
				consumePackElement.SetAttackerCacheInfo(m_attackerPosition, m_attackerForward);
				if (m_excuteTargets.Count > 0)
				{
					EntityHandle entityHandle2 = entity;
					List<EntityHandle> excuteTargets = m_excuteTargets;
					consumePackElement.SetCanConsume(entityHandle2 == excuteTargets.get_Item(excuteTargets.Count - 1));
				}
				if (isToOwner)
				{
					consumePackElement.SetCanConsume(canConsume: true);
					consumePackElement.SetTargets(m_excuteTargets, m_collisionResults);
				}
			}
			else if (element is LinkElement linkElement)
			{
				linkElement.SetCollisionTargets(m_excuteTargets);
			}
			element.SetCurrentCollisionInfo(nearestCollision);
			entity.entity.Execute(element);
		}
	}

	private void InjectToTargets()
	{
		if (m_detectCount > 0)
		{
			s_detectTargetDistanceComparer.targetPosition = subSkillPlayer.detectTargetPosition;
			m_localLockTargets.Sort(s_detectTargetDistanceComparer);
			for (int num = m_localLockTargets.Count - 1; num >= m_detectCount; num--)
			{
				m_localLockTargets.RemoveAt(num);
			}
		}
		if (m_localLockTargets.Count > 1)
		{
			s_targetPriorityComparer.currentLockTarget = m_entity.GetEntity<AliveEntity>().data.lockTarget;
			s_targetPriorityComparer.attackerPosition = m_attackerPosition;
			m_localLockTargets.Sort(s_targetPriorityComparer);
		}
		if (m_localLockTargets.Count > 0)
		{
			int num2 = 0;
			m_excuteTargets.Clear();
			for (int i = 0; i < m_localLockTargets.Count; i++)
			{
				if (m_localLockTargets.get_Item(i) == null || !m_localLockTargets.get_Item(i).entity.IsValid())
				{
					continue;
				}
				AliveEntity aliveEntity = m_localLockTargets.get_Item(i).entity as AliveEntity;
				if (m_maxTargetCount > 0 && num2 >= m_maxTargetCount)
				{
					break;
				}
				if (aliveEntity.data.entityType != EEntityType.Player && !aliveEntity.data.elementProperty.HasTargetElementType(m_elementalType))
				{
					continue;
				}
				if (!m_entityDamagedRecord.ContainsKey(aliveEntity.data.entityId))
				{
					m_entityDamagedRecord.Add(aliveEntity.data.entityId, 0f);
				}
				else
				{
					if (m_entityDamagedRecord.get_Item(aliveEntity.data.entityId) < m_interval)
					{
						m_entityDamagedRecord.get_Item(aliveEntity.data.entityId) += TimeManager.fixedDeltaTime;
						continue;
					}
					m_entityDamagedRecord.get_Item(aliveEntity.data.entityId) -= m_interval;
				}
				num2++;
				(m_entity.entity.data as AliveData).skillSyncInfo.AddLockTarget(m_localLockTargets.get_Item(i).entity, ((ISkillBehavior)this).skillId);
				m_excuteTargets.Add(m_localLockTargets.get_Item(i));
			}
			SkillTargetRecord skillTargetRecord = m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.skillTargetRecodMap.get_Item(((ISkillBehavior)this).skillId);
			skillTargetRecord.currentFrameHitTargetCount = m_excuteTargets.Count;
			if (m_targetType == ETargetType.Enemy)
			{
				skillTargetRecord.hitEnemyTargetTotalCount += m_excuteTargets.Count;
			}
			else if (m_targetType == ETargetType.Ally)
			{
				skillTargetRecord.hitFriendTargetsTotalCount += m_excuteTargets.Count;
			}
			else
			{
				for (int j = 0; j < m_excuteTargets.Count; j++)
				{
					if (m_excuteTargets.get_Item(j).entity.data.campType == ECampType.Monster)
					{
						skillTargetRecord.hitEnemyTargetTotalCount++;
					}
					else
					{
						skillTargetRecord.hitFriendTargetsTotalCount++;
					}
				}
			}
			for (int num3 = m_excuteTargets.Count - 1; num3 >= 0; num3--)
			{
				EEntityType? eEntityType = m_excuteTargets.get_Item(num3)?.entity?.data.entityType;
				if (eEntityType.HasValue && eEntityType == EEntityType.Monster)
				{
					consumeEntityHandle = m_excuteTargets.get_Item(num3);
					break;
				}
			}
			foreach (EntityHandle excuteTarget in m_excuteTargets)
			{
				InjectToTarget(m_injectToTargetElementDatas, isToOwner: false, excuteTarget);
			}
			if ((float)currentFrame * TimeManager.fixedDeltaTime - m_lastInjectTime >= m_toOwnInterval || m_lastInjectTime < 0f)
			{
				m_lastInjectTime = (float)currentFrame * TimeManager.fixedDeltaTime;
				int toOwnMaxCount = m_toOwnMaxCount;
				for (int k = 0; k < toOwnMaxCount; k++)
				{
					InjectToTarget(m_injectToOwnElementDatas, isToOwner: true);
				}
			}
			skillTargetRecord.currentFrameHitTargetCount = 0;
			m_entity.GetEntity<AliveEntity>().InjectClear();
		}
		m_localLockTargets.Clear();
	}

	private void GetCurrentKeyFrameData(int frame, out MyVector3 position, out MyVector3 size, out MyVector3 vec3, out MyFloat angle)
	{
		if (m_keyFrameData.Count == 1)
		{
			position = m_keyFrameData[0].position;
			size = m_keyFrameData[0].size;
			vec3 = m_keyFrameData[0].vecParam;
			angle = m_keyFrameData[0].angle;
			return;
		}
		int num = 0;
		for (int i = 0; i < m_keyFrameData.Count - 1; i++)
		{
			num = i;
			if (frame >= m_keyFrameData[i].frame && frame < m_keyFrameData[i + 1].frame)
			{
				break;
			}
		}
		if (frame >= m_keyFrameData[m_keyFrameData.Count - 1].frame)
		{
			ConfigKeyFrameData_InjectToTargetBehaviorV2Data configKeyFrameData_InjectToTargetBehaviorV2Data = m_keyFrameData[m_keyFrameData.Count - 1];
			position = configKeyFrameData_InjectToTargetBehaviorV2Data.position;
			size = configKeyFrameData_InjectToTargetBehaviorV2Data.size;
			vec3 = configKeyFrameData_InjectToTargetBehaviorV2Data.vecParam;
			angle = configKeyFrameData_InjectToTargetBehaviorV2Data.angle;
		}
		else
		{
			int frame2 = m_keyFrameData[num].frame;
			int frame3 = m_keyFrameData[num + 1].frame;
			float num2 = (frame - frame2).ToFloat() / (frame3 - frame2).ToFloat();
			position = MyVector3.Lerp(m_keyFrameData[num].position, m_keyFrameData[num + 1].position, num2);
			size = MyVector3.Lerp(m_keyFrameData[num].size, m_keyFrameData[num + 1].size, num2);
			vec3 = MyVector3.Lerp(m_keyFrameData[num].vecParam, m_keyFrameData[num + 1].vecParam, num2);
			angle = MyMath.Lerp(m_keyFrameData[num].angle, m_keyFrameData[num + 1].angle, num2);
		}
	}

	public MyVector3 GetCurrentPosition(int frame)
	{
		if (m_keyFrameData.Count == 1)
		{
			return m_keyFrameData[0].position;
		}
		int num = 0;
		for (int i = 0; i < m_keyFrameData.Count - 1; i++)
		{
			num = i;
			if (frame >= m_keyFrameData[i].frame && frame < m_keyFrameData[i + 1].frame)
			{
				break;
			}
		}
		if (frame >= m_keyFrameData[m_keyFrameData.Count - 1].frame)
		{
			return m_keyFrameData[m_keyFrameData.Count - 1].position;
		}
		int frame2 = m_keyFrameData[num].frame;
		int frame3 = m_keyFrameData[num + 1].frame;
		MyVector3 position = m_keyFrameData[num].position;
		MyVector3 position2 = m_keyFrameData[num + 1].position;
		return MyVector3.Lerp(position, position2, (frame - frame2).ToFloat() / (frame3 - frame2).ToFloat());
	}

	public MyVector3 GetCurrentVec3(int frame)
	{
		if (m_keyFrameData.Count == 1)
		{
			return m_keyFrameData[0].vecParam;
		}
		int num = 0;
		for (int i = 0; i < m_keyFrameData.Count - 1; i++)
		{
			num = i;
			if (frame >= m_keyFrameData[i].frame && frame < m_keyFrameData[i + 1].frame)
			{
				break;
			}
		}
		if (frame >= m_keyFrameData[m_keyFrameData.Count - 1].frame)
		{
			return m_keyFrameData[m_keyFrameData.Count - 1].vecParam;
		}
		int frame2 = m_keyFrameData[num].frame;
		int frame3 = m_keyFrameData[num + 1].frame;
		MyVector3 vecParam = m_keyFrameData[num].vecParam;
		MyVector3 vecParam2 = m_keyFrameData[num + 1].vecParam;
		return MyVector3.Lerp(vecParam, vecParam2, (frame - frame2).ToFloat() / (frame3 - frame2).ToFloat());
	}

	public MyVector3 GetCurrentSize(int frame)
	{
		if (m_keyFrameData.Count == 1)
		{
			return m_keyFrameData[0].size;
		}
		int num = 0;
		for (int i = 0; i < m_keyFrameData.Count - 1; i++)
		{
			num = i;
			if (frame >= m_keyFrameData[i].frame && frame < m_keyFrameData[i + 1].frame)
			{
				break;
			}
		}
		if (frame >= m_keyFrameData[m_keyFrameData.Count - 1].frame)
		{
			return m_keyFrameData[m_keyFrameData.Count - 1].size;
		}
		int frame2 = m_keyFrameData[num].frame;
		int frame3 = m_keyFrameData[num + 1].frame;
		MyVector3 size = m_keyFrameData[num].size;
		MyVector3 size2 = m_keyFrameData[num + 1].size;
		return MyVector3.Lerp(size, size2, (frame - frame2).ToFloat() / (frame3 - frame2).ToFloat());
	}

	public MyFloat GetCurrentAngle(int frame)
	{
		if (m_keyFrameData.Count == 1)
		{
			return m_keyFrameData[0].angle;
		}
		int num = 0;
		for (int i = 0; i < m_keyFrameData.Count - 1; i++)
		{
			num = i;
			if (frame >= m_keyFrameData[i].frame && frame < m_keyFrameData[i + 1].frame)
			{
				break;
			}
		}
		if (frame >= m_keyFrameData[m_keyFrameData.Count - 1].frame)
		{
			return m_keyFrameData[m_keyFrameData.Count - 1].angle;
		}
		int frame2 = m_keyFrameData[num].frame;
		int frame3 = m_keyFrameData[num + 1].frame;
		float angle = m_keyFrameData[num].angle;
		return MyMath.Lerp(value2: m_keyFrameData[num + 1].angle, value1: angle, amount: (frame - frame2).ToFloat() / (frame3 - frame2).ToFloat());
	}

	private Vector3 GetPosition(bool isStart)
	{
		if (!isStart && m_unFollow)
		{
			return m_attackerPosition;
		}
		Vector3 result = m_entity.GetEntity<AliveEntity>().transform.position + m_entity.GetEntity<AliveEntity>().transform.rotation * m_noTargetOffset;
		if (m_positionType == InjectToTargetBehaviorV2Data.EPositionType.SkillLockTarget)
		{
			if (m_entity.GetEntity<AliveEntity>().data.lockTarget != null)
			{
				result = m_entity.GetEntity<AliveEntity>().data.lockTarget.entity.transform.position;
			}
		}
		else if (m_positionType == InjectToTargetBehaviorV2Data.EPositionType.SkillTargetPosition)
		{
			SkillProperty.Skill skill = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkill(((ISkillBehavior)this).skillId);
			if (skill.hasLockTarget)
			{
				result = skill.lockTargetPosition;
			}
		}
		else if (m_positionType == InjectToTargetBehaviorV2Data.EPositionType.SkillLockTargetBeHitPoint)
		{
			if (EntityManager.GetPlayer(m_entity.GetEntity<AliveEntity>().data.playerId)?.GetEntity<AliveEntity>().data.lookAtLockTarget != null)
			{
				result = CameraManager.GetLookAtNode().transform.position;
			}
			else
			{
				EntityHandle lockTarget = m_entity.GetEntity<AliveEntity>().data.lockTarget;
				if (lockTarget != null)
				{
					List<string> beHitPoint = lockTarget.GetEntity<AliveEntity>().data.unitConfig.GetBeHitPoint();
					result = ((beHitPoint != null && beHitPoint.Count != 0) ? (lockTarget.GetEntity<AliveEntity>().model.GetTransform(beHitPoint.get_Item(0))?.transform).position : lockTarget.GetEntity<AliveEntity>().model.GetTransform("HitPoint").position);
				}
			}
		}
		else if (m_positionType == InjectToTargetBehaviorV2Data.EPositionType.Self)
		{
			result = m_entity.GetEntity<AliveEntity>().transform.position;
		}
		else if (m_positionType == InjectToTargetBehaviorV2Data.EPositionType.CombineBreakTarget)
		{
			HeroData data = m_entity.GetData<HeroData>();
			if (data != null && data.combineBreakTarget != null)
			{
				result = data.combineBreakTarget.entity.transform.position;
			}
		}
		return result;
	}

	public Vector3 GetForward(bool isStart)
	{
		if (!isStart && m_unFollow)
		{
			return m_attackerForward;
		}
		if (m_positionType == InjectToTargetBehaviorV2Data.EPositionType.SkillTargetPosition)
		{
			SkillProperty.Skill skill = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkill(((ISkillBehavior)this).skillId);
			if (skill.hasLockTarget)
			{
				return skill.lockTargetForward;
			}
		}
		return m_entity.GetEntity<AliveEntity>().data.transform.forward;
	}

	public override void End()
	{
		base.End();
		m_lastInjectTime = -1f;
		m_entityDamagedRecord.Clear();
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entity = null;
		m_data = default;
		m_injectToTargetElements = default;
		m_injectToOwnElements = default;
		m_injectToTargetElementDatas = default;
		m_injectToOwnElementDatas = default;
		consumeEntityHandle = null;
		m_detectCount = 0;
		m_useRaycast = false;
		m_raycastLaunchOffset = Vector3.zero;
		m_raycastLaunchRotation = Quaternion.identity;
		m_raycastLayerMask = ELayerBit.All;
		m_verticalFollowTarget = false;
		m_verticalAngleUpLimit = 0f;
		m_verticalAngleDownLimit = 0f;
		m_verticalTargetOffsetRotation = Quaternion.identity;
		m_cachedKiboScale = 1f;
		m_hasCachedKiboScale = false;
		m_enableCutGrass = false;
		m_cutGrassOption = default;
	}
}
