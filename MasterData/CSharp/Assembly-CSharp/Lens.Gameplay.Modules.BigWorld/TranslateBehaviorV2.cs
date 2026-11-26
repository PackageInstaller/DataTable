using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Gameplay.Modules.BigWorld;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class TranslateBehaviorV2 : SkillBehaviorBase
{
	private struct RandomPos
	{
		public Vector3 placePoint;

		public int weight;

		public int id;
	}

	private EntityHandle m_entity;

	private ConfigTranslateBehaviorV2Data m_data;

	private ConfigMyCurve m_heightCurve;

	private ConfigMyCurve m_distanceCurve;

	private ConfigMyCurve m_xDistanceCurve;

	private ConfigMyCurve m_zDistanceCurve;

	private float m_maxHeight;

	private float m_moveDistance;

	private int m_startFrame;

	private int m_restFrame;

	private MyVector3 m_targetPosition;

	private MyFloat estimateDuration = 0;

	private const int SAMPLE_COUNT = 31;

	private MyVector3 m_startPosition;

	private int lastFrame;

	private bool m_stop;

	private TranslateBehaviorV2Data.ETranslateType m_type;

	private Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement.CollidedEventHandler m_collidedEventHandler;

	private bool m_ignoreEntityCollision;

	private bool m_pierce;

	private int m_collisionType;

	private int m_entityId;

	private float m_pastTime;

	private float m_leftDistance;

	private float m_leftSpeed;

	private float m_leftTime;

	private bool m_ground;

	private bool m_toGround;

	private TranslateBehaviorV2Data.EAngleOffsetType m_angleOffsetType;

	private TranslateBehaviorV2Data.EAngleOffsetType m_posOffsetType;

	private Vector3 m_offsetPosition = Vector3.zero;

	private TranslateBehaviorV2Data.EOrientationType m_orientationType;

	private bool m_accumulatedVelocity;

	private CapsuleRaycast m_capsuleRaycast;

	private float m_capsuleOffset;

	private int m_reboundCount;

	private bool m_translateInCamera;

	private HashSet<int> randomCullIdx = new HashSet<int>();

	private static RaycastHit[] m_raycastHitBuffer = new RaycastHit[64];

	public override string behaviorName { get; set; } = "TranslateBehaviorV2";

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PreFrameUpdate;

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_startPosition = MyVector3.zero;
		m_data = data.ReadAs<ConfigTranslateBehaviorV2Data>();
		m_startFrame = m_data.startFrame;
		m_restFrame = m_data.frameCount;
		m_entity = entity;
		m_entityId = entity.entity.data.entityId;
		m_ignoreEntityCollision = m_data.ignoreEntityCollision;
		m_type = m_data.type;
		m_moveDistance = m_data.moveDistance;
		m_maxHeight = m_data.maxHeight;
		m_heightCurve = m_data.heightCurve;
		m_distanceCurve = m_data.distanceCurve;
		m_xDistanceCurve = m_data.xDistanceCurve;
		m_zDistanceCurve = m_data.zDistanceCurve;
		m_ground = m_data.maxHeight == 0f && !m_data.toGround;
		m_toGround = m_data.toGround;
		m_posOffsetType = m_data.posOffsetType;
		m_offsetPosition = m_data.offsetPosition;
		m_orientationType = m_data.orientationType;
		m_angleOffsetType = m_data.angleOffsetType;
		m_accumulatedVelocity = m_data.accumulatedVelocity;
		m_translateInCamera = m_data.translateInCamera;
	}

	private float CalculateSpace(Entity targetEntity)
	{
		if (!m_data.customSpace)
		{
			return m_data.spacing;
		}
		float num = 0.5f;
		if (targetEntity is AliveEntity aliveEntity && aliveEntity.data.unitConfig != null)
		{
			num = aliveEntity.data.unitConfig.beHitSpace;
		}
		if (m_data.addSpacingToCustomSpace)
		{
			num += m_data.spacing;
		}
		return num;
	}

	public override void Start()
	{
		base.Start();
		m_pierce = false;
		if (m_type == TranslateBehaviorV2Data.ETranslateType.FixedDistance || m_type == TranslateBehaviorV2Data.ETranslateType.FollowTarget || m_type == TranslateBehaviorV2Data.ETranslateType.AnimationRootMotion)
		{
			estimateDuration = (float)(((ISkillBehavior)this).endFrame - ((ISkillBehavior)this).startFrame) * TimeManager.fixedDeltaTime;
			m_stop = false;
			lastFrame = -1;
			m_startPosition = m_entity.GetEntity<AliveEntity>().data.transform.position;
			Vector3 forward = m_entity.GetEntity<AliveEntity>().data.transform.forward;
			forward.y = 0f;
			Vector3 vector = forward.normalized * m_moveDistance;
			m_leftDistance = m_moveDistance;
			m_leftTime = estimateDuration;
			if (m_type == TranslateBehaviorV2Data.ETranslateType.FixedDistance)
			{
				m_targetPosition = m_entity.GetEntity<AliveEntity>().data.transform.position + vector;
			}
			else if (m_type == TranslateBehaviorV2Data.ETranslateType.FollowTarget || m_type == TranslateBehaviorV2Data.ETranslateType.AnimationRootMotion)
			{
				m_targetPosition = GetTranslateTargetPosition();
			}
			m_pastTime = 0f;
			if (m_ignoreEntityCollision && !m_pierce)
			{
				m_pierce = true;
				m_entity.GetEntity<AliveEntity>().data.SetPierce(value: true);
			}
			if (m_toGround)
			{
				GetDynamicHeight();
			}
		}
		else if (m_type == TranslateBehaviorV2Data.ETranslateType.Teleportation)
		{
			bool target = GetTarget(out var target2, out var targetPos, out var targetForward);
			randomCullIdx.Clear();
			if (target)
			{
				RandomPosFindPoint(target2, targetPos);
				ServiceProxy.Instance.Get<StateUpdateService>().OnUpdate(0f);
			}
			if (m_entity.GetEntity<AliveEntity>().data.lockTarget != null && m_data.orientationType == TranslateBehaviorV2Data.EOrientationType.Target)
			{
				if (m_data.targetType == TranslateBehaviorV2Data.ETranslateTargetType.BattleFieldBornLocation || m_data.targetType == TranslateBehaviorV2Data.ETranslateTargetType.MonsterGroupConfigPos || m_data.targetType == TranslateBehaviorV2Data.ETranslateTargetType.SpawnLocation)
				{
					m_entity.GetEntity<AliveEntity>().SetRotation(Quaternion.LookRotation(targetForward));
				}
				else
				{
					Vector3 forward2 = m_entity.GetEntity<AliveEntity>().data.lockTarget.entity.transform.position - m_entity.GetEntity<AliveEntity>().data.transform.position;
					forward2.y = 0f;
					m_entity.GetEntity<AliveEntity>().SetRotation(Quaternion.LookRotation(forward2));
				}
			}
		}
		else if (m_type == TranslateBehaviorV2Data.ETranslateType.MoveTowardsPoint)
		{
			estimateDuration = (float)(((ISkillBehavior)this).endFrame - ((ISkillBehavior)this).startFrame) * TimeManager.fixedDeltaTime;
			m_stop = false;
			lastFrame = -1;
			m_startPosition = m_entity.GetEntity<AliveEntity>().data.transform.position;
			bool target3 = GetTarget(out var target4, out var targetPos2, out var _);
			m_targetPosition = targetPos2;
			if (target3)
			{
				Vector3 forward3 = GetForward(target4);
				if (m_data.followForward)
				{
					MyVector3 myVector = m_targetPosition - m_startPosition;
					myVector.y = 0;
					m_entity.GetEntity<AliveEntity>().SetRotation(Quaternion.LookRotation(myVector));
				}
				if (m_data.targetType != TranslateBehaviorV2Data.ETranslateTargetType.MonsterGroupConfigPos && m_data.targetType != TranslateBehaviorV2Data.ETranslateTargetType.SpawnLocation && m_data.targetType != TranslateBehaviorV2Data.ETranslateTargetType.BattleFieldBornLocation)
				{
					m_targetPosition = m_targetPosition.ToVector3() + Quaternion.LookRotation(forward3) * m_data.offsetPosition;
				}
			}
			m_entity.GetEntity<AliveEntity>().Translate(m_entity.GetEntity<AliveEntity>().data.transform.up / m_entity.GetEntity<AliveEntity>().deltaTimeFrame);
			if (m_ignoreEntityCollision && !m_pierce)
			{
				m_pierce = true;
				m_entity.GetEntity<AliveEntity>().data.SetPierce(value: true);
			}
		}
		else if (m_type == TranslateBehaviorV2Data.ETranslateType.MoveThroughUnit)
		{
			if (!GetTarget(out var target5, out var targetPos3, out var _))
			{
				return;
			}
			MoveThroughFindPoint(target5, targetPos3);
			if (m_entity.GetEntity<AliveEntity>().data.lockTarget != null && m_data.orientationType == TranslateBehaviorV2Data.EOrientationType.Target)
			{
				Vector3 forward4 = m_entity.GetEntity<AliveEntity>().data.lockTarget.GetEntity<AliveEntity>().transform.position - m_entity.GetEntity<AliveEntity>().data.transform.position;
				forward4.y = 0f;
				m_entity.GetEntity<AliveEntity>().SetRotation(Quaternion.LookRotation(forward4));
			}
		}
		else if (m_type == TranslateBehaviorV2Data.ETranslateType.RealTimeFollowTarget)
		{
			estimateDuration = (float)(((ISkillBehavior)this).endFrame - ((ISkillBehavior)this).startFrame) * TimeManager.fixedDeltaTime;
			m_stop = false;
			lastFrame = -1;
			m_startPosition = m_entity.GetEntity<AliveEntity>().data.transform.position;
			m_leftDistance = m_moveDistance;
			m_leftTime = estimateDuration;
			if (GetTarget(out var _, out var targetPos4, out var _))
			{
				m_targetPosition = targetPos4;
			}
			else
			{
				m_targetPosition = m_entity.GetEntity<AliveEntity>().data.transform.position + m_entity.GetEntity<AliveEntity>().data.transform.forward * m_moveDistance;
			}
			m_pastTime = 0f;
			if (m_toGround)
			{
				GetDynamicHeight();
			}
		}
		else if (m_type == TranslateBehaviorV2Data.ETranslateType.DuangDuangDuangMove)
		{
			m_restFrame = m_data.frameCount;
			float num = m_entity.GetEntity<AliveEntity>().characterMovement.height / 2f;
			m_capsuleOffset = num - m_entity.GetEntity<AliveEntity>().characterMovement.radius;
			m_capsuleRaycast = new CapsuleRaycast
			{
				point1 = m_capsuleOffset * Vector3.down,
				point2 = m_capsuleOffset * Vector3.up,
				center = m_entity.GetEntity<AliveEntity>().characterMovement.worldCenter,
				radius = m_entity.GetEntity<AliveEntity>().characterMovement.radius
			};
			m_stop = false;
			lastFrame = -1;
			MyFloat chargingValue = m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.chargingValue;
			m_leftDistance = m_data.maxDistance * chargingValue;
			m_leftSpeed = m_data.moveSpeed;
			m_reboundCount = m_data.maxReboundCount;
			if (m_ignoreEntityCollision && !m_pierce)
			{
				m_pierce = true;
				m_entity.GetEntity<AliveEntity>().data.SetPierce(value: true);
			}
		}
		if (!m_ground)
		{
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanUseGravity(canUseGravity: false);
		}
	}

	private void RandomPosFindPoint(Entity target, Vector3 targetPos)
	{
		AliveEntity aliveEntity = m_entity?.GetEntity<AliveEntity>();
		if (aliveEntity == null || aliveEntity.data == null)
		{
			return;
		}
		bool flag = RandomPosIdx(m_translateInCamera, target, targetPos, out var randomResultPoint);
		if (!flag && !m_data.ground)
		{
			aliveEntity.SafeSetPosition(targetPos);
			return;
		}
		CapsuleCollider capsuleCollider = aliveEntity.characterMovement?.collider as CapsuleCollider;
		if (capsuleCollider == null)
		{
			return;
		}
		if (flag)
		{
			FindPointCheckParam param = FindPointUtility.CreateFindPointParam(targetPos, randomResultPoint, capsuleCollider, aliveEntity.data.characterControlProperty.MinSwimmingDepth(), (EColliderDefinitionType)aliveEntity.data.collisionType);
			if (m_data.ground)
			{
				param.SetCheckGroundInfo(30f);
			}
			param.SetCheckConnectivityInfo(targetPos, EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall | EColliderDefinitionType.AirWall);
			if (m_data.heightDiff > 0f)
			{
				param.SetCheckHeightDifferenceInfo(targetPos, m_data.heightDiff);
			}
			FindPointManager.FindPointResult findPointResult = FindPointManager.StartFindPoint(param);
			if (findPointResult.status == FindPointManager.FindPointStatus.Succeed)
			{
				aliveEntity.SafeSetPosition(findPointResult.point);
			}
			else if (findPointResult.status == FindPointManager.FindPointStatus.Failed)
			{
				RandomPosFindPoint(target, targetPos);
			}
		}
		else if (m_data.ground)
		{
			FindPointCheckParam param2 = FindPointUtility.CreateFindPointParam(targetPos, randomResultPoint, capsuleCollider, aliveEntity.data.characterControlProperty.MinSwimmingDepth(), (EColliderDefinitionType)aliveEntity.data.collisionType);
			param2.SetCheckGroundInfo(30f);
			param2.SetCheckConnectivityInfo(targetPos, EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall | EColliderDefinitionType.AirWall);
			FindPointManager.FindPointResult findPointResult2 = FindPointManager.StartFindPoint(param2);
			if (findPointResult2.status == FindPointManager.FindPointStatus.Succeed)
			{
				aliveEntity.SafeSetPosition(findPointResult2.point);
			}
			else if (findPointResult2.status == FindPointManager.FindPointStatus.Failed)
			{
				aliveEntity.SafeSetPosition(target?.data?.transform?.position ?? targetPos);
			}
		}
	}

	private bool RandomPosIdx(bool inCamera, Entity target, Vector3 targetPos, out Vector3 randomResultPoint)
	{
		randomResultPoint = targetPos;
		if (m_data.randomPositions == null || m_data.randomPositions.Count == 0)
		{
			return false;
		}
		List<RandomPos> list = AzurCollectionPool<List<RandomPos>, RandomPos>.Get();
		list.Clear();
		Vector3 forward = GetForward(target);
		Camera mainCamera = CameraManager.mainCamera;
		bool result = false;
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode && m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Monster)
		{
			inCamera = false;
		}
		for (int i = 0; i < m_data.randomPositions.Count; i++)
		{
			ConfigRandomPos configRandomPos = m_data.randomPositions[i];
			Vector3 vector = targetPos + Quaternion.LookRotation(forward) * configRandomPos.offsetPos;
			if (inCamera)
			{
				if (FrustumUtility.IsPointInViewSpaceFrustum(vector, mainCamera))
				{
					list.Add(new RandomPos
					{
						placePoint = vector,
						weight = configRandomPos.weight,
						id = i
					});
				}
			}
			else
			{
				list.Add(new RandomPos
				{
					placePoint = vector,
					weight = configRandomPos.weight,
					id = i
				});
			}
		}
		if (list.Count == 0)
		{
			for (int j = 0; j < m_data.randomPositions.Count; j++)
			{
				ConfigRandomPos configRandomPos2 = m_data.randomPositions[j];
				Vector3 placePoint = targetPos + Quaternion.LookRotation(forward) * configRandomPos2.offsetPos;
				list.Add(new RandomPos
				{
					placePoint = placePoint,
					weight = configRandomPos2.weight,
					id = j
				});
			}
		}
		if (list.Count > 0)
		{
			float num = 0f;
			for (int k = 0; k < list.Count; k++)
			{
				if (!randomCullIdx.Contains(list.get_Item(k).id))
				{
					num += (float)list.get_Item(k).weight;
				}
			}
			float value = Random.value;
			float num2 = 0f;
			for (int l = 0; l < list.Count; l++)
			{
				num2 += (float)list.get_Item(l).weight;
				if (!randomCullIdx.Contains(list.get_Item(l).id) && value <= num2 / num)
				{
					randomCullIdx.Add(list.get_Item(l).id);
					randomResultPoint = list.get_Item(l).placePoint;
					result = true;
					break;
				}
			}
		}
		list.Clear();
		AzurCollectionPool<List<RandomPos>, RandomPos>.Release(list);
		return result;
	}

	private void MoveThroughFindPoint(Entity target, Vector3 targetPos)
	{
		float num = 0.5f;
		if (null != (target as AliveEntity).data.unitConfig)
		{
			num = (target as AliveEntity).data.unitConfig.beHitSpace;
		}
		num += m_moveDistance;
		if (num > m_data.maxDistance)
		{
			num = m_data.maxDistance;
		}
		Vector3[] array = new Vector3[2]
		{
			new Vector3(0f, 0f, num),
			new Vector3(0f, 0f, 0f - num)
		};
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 normalized = (targetPos - m_entity.GetEntity<AliveEntity>().transform.position).normalized;
			normalized.y = 0f;
			Vector3 placePoint = targetPos + Quaternion.LookRotation(normalized) * array[i];
			int iterationMaxCount = ((i == 0) ? 1 : 6);
			FindPointCheckParam param = FindPointUtility.CreateFindPointParam(m_entity.GetEntity<AliveEntity>().transform.position, placePoint, m_entity.GetEntity<AliveEntity>().characterMovement.collider as CapsuleCollider, m_entity.GetEntity<AliveEntity>().data.characterControlProperty.MinSwimmingDepth(), (EColliderDefinitionType)m_entity.GetEntity<AliveEntity>().data.collisionType, 0.1f, iterationMaxCount);
			if (m_data.ground)
			{
				param.SetCheckGroundInfo(10f);
			}
			param.SetCheckConnectivityInfo(targetPos, EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall | EColliderDefinitionType.AirWall);
			FindPointManager.FindPointResult findPointResult = FindPointManager.StartFindPoint(param);
			if (findPointResult.status == FindPointManager.FindPointStatus.Succeed)
			{
				m_entity.GetEntity<AliveEntity>().SafeSetPosition(findPointResult.point);
				break;
			}
		}
	}

	public bool GetTarget(out Entity target, out Vector3 targetPos, out Vector3 targetForward)
	{
		target = null;
		targetPos = Vector3.zero;
		targetForward = Vector3.forward;
		if (m_data.targetType == TranslateBehaviorV2Data.ETranslateTargetType.SkillLockTarget)
		{
			target = m_entity.entity.data.lockTarget?.GetEntity<AliveEntity>();
			if (target == null)
			{
				targetPos = m_entity.GetEntity<AliveEntity>().transform.position;
				return false;
			}
			EntityHandle player = EntityManager.GetPlayer(m_entity.GetEntity<AliveEntity>().data.playerId);
			if (!m_data.ignoreLookAt && player?.GetEntity<AliveEntity>().data.lookAtLockTarget != null)
			{
				target = player.entity.data.lookAtLockTarget.GetEntity<AliveEntity>();
				targetForward = target.data.transform.forward;
				targetPos = CameraManager.GetLookAtNode().transform.position;
				return true;
			}
			List<string> beHitPoint = (target as AliveEntity).data.unitConfig.GetBeHitPoint();
			if (beHitPoint == null || beHitPoint.Count == 0)
			{
				targetPos = target.data.transform.position;
				targetForward = target.data.transform.forward;
				return true;
			}
			Transform transform = (target as AliveEntity).model.GetTransform(beHitPoint.get_Item(0))?.transform;
			if (transform != null)
			{
				targetPos = transform.position;
				targetForward = target.data.transform.forward;
				return true;
			}
		}
		else
		{
			if (m_data.targetType == TranslateBehaviorV2Data.ETranslateTargetType.Item)
			{
				List<EntityHandle> allItems = EntityManager.GetAllItems();
				float num = float.MaxValue;
				foreach (EntityHandle item in allItems)
				{
					if (item.GetEntity<AliveEntity>().data.configId == m_data.followItemId)
					{
						float sqrMagnitude = (item.GetEntity<AliveEntity>().data.transform.position - m_entity.GetEntity<AliveEntity>().data.transform.position).sqrMagnitude;
						if (sqrMagnitude < num)
						{
							num = sqrMagnitude;
							target = item.GetEntity<AliveEntity>();
						}
					}
				}
				if (target != null)
				{
					targetPos = target.transform.position;
					targetForward = target.transform.forward;
					return true;
				}
				targetPos = m_entity.GetEntity<AliveEntity>().transform.position;
				return false;
			}
			if (m_data.targetType == TranslateBehaviorV2Data.ETranslateTargetType.Master)
			{
				if (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Pet)
				{
					target = m_entity.GetEntity<PetEntity>().data.heroEntity?.GetEntity<AliveEntity>();
					if (target != null)
					{
						targetPos = target.transform.position;
						targetForward = target.transform.forward;
						return true;
					}
					targetPos = m_entity.GetEntity<AliveEntity>().transform.position;
					targetForward = m_entity.GetEntity<AliveEntity>().transform.forward;
					return false;
				}
			}
			else if (m_data.targetType == TranslateBehaviorV2Data.ETranslateTargetType.Pet)
			{
				if (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero)
				{
					target = m_entity.GetEntity<HeroEntity>().data.petEntity?.GetEntity<AliveEntity>();
					if (target != null)
					{
						targetPos = target.transform.position;
						targetForward = target.transform.forward;
						return true;
					}
					targetPos = m_entity.GetEntity<AliveEntity>().transform.position;
					targetForward = m_entity.GetEntity<AliveEntity>().transform.forward;
					return false;
				}
			}
			else
			{
				if (m_data.targetType == TranslateBehaviorV2Data.ETranslateTargetType.Self)
				{
					target = m_entity.GetEntity<AliveEntity>();
					if (target != null)
					{
						targetPos = target.transform.position;
						targetForward = target.transform.forward;
					}
					return true;
				}
				if (m_data.targetType == TranslateBehaviorV2Data.ETranslateTargetType.MonsterGroupConfigPos)
				{
					targetPos = (m_entity.GetEntity<AliveEntity>() as MonsterEntity)?.data.BelongGroup?.GroupCenter ?? Vector3.zero;
					targetForward = ((m_entity.GetEntity<AliveEntity>() as MonsterEntity)?.data.BelongGroup?.GroupRotation * Vector3.forward) ?? (m_entity.GetEntity<AliveEntity>().data.bornRot * Vector3.forward);
					switch (m_data.posOffsetType)
					{
					case TranslateBehaviorV2Data.EAngleOffsetType.Local:
						if (targetForward.isZero())
						{
							targetPos += m_data.offsetPosition;
						}
						else
						{
							targetPos += ((m_entity.GetEntity<AliveEntity>() as MonsterEntity)?.data.BelongGroup?.GroupRotation ?? Quaternion.identity) * m_data.offsetPosition;
						}
						break;
					case TranslateBehaviorV2Data.EAngleOffsetType.World:
						targetPos += m_data.offsetPosition;
						break;
					}
					return true;
				}
				if (m_data.targetType == TranslateBehaviorV2Data.ETranslateTargetType.SpawnLocation)
				{
					targetPos = m_entity.GetEntity<AliveEntity>().data.bornPos;
					targetForward = ((m_entity.GetEntity<AliveEntity>() as MonsterEntity)?.data.BelongGroup?.GroupRotation * Vector3.forward) ?? (m_entity.GetEntity<AliveEntity>().data.bornRot * Vector3.forward);
					switch (m_data.posOffsetType)
					{
					case TranslateBehaviorV2Data.EAngleOffsetType.Local:
						if (targetForward.isZero())
						{
							targetPos += m_data.offsetPosition;
						}
						else
						{
							targetPos += ((m_entity.GetEntity<AliveEntity>() as MonsterEntity)?.data.BelongGroup?.GroupRotation ?? Quaternion.identity) * m_data.offsetPosition;
						}
						break;
					case TranslateBehaviorV2Data.EAngleOffsetType.World:
						targetPos += m_data.offsetPosition;
						break;
					}
					return true;
				}
				if (m_data.targetType == TranslateBehaviorV2Data.ETranslateTargetType.BattleFieldBornLocation)
				{
					targetPos = m_entity.GetEntity<AliveEntity>().data.battlefieldBornPosition;
					targetForward = m_entity.GetEntity<AliveEntity>().data.battlefieldBornForward;
					switch (m_data.posOffsetType)
					{
					case TranslateBehaviorV2Data.EAngleOffsetType.Local:
						if (targetForward.isZero())
						{
							targetPos += m_data.offsetPosition;
						}
						else
						{
							targetPos += Quaternion.LookRotation(targetForward) * m_data.offsetPosition;
						}
						break;
					case TranslateBehaviorV2Data.EAngleOffsetType.World:
						targetPos += m_data.offsetPosition;
						break;
					}
					return true;
				}
				TransformData value;
				if (m_data.targetType == TranslateBehaviorV2Data.ETranslateTargetType.SkillTargetPosition)
				{
					SkillProperty.Skill skill = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkill(((ISkillBehavior)this).skillId);
					if (skill.hasLockTarget)
					{
						targetPos = skill.lockTargetPosition;
						targetForward = skill.lockTargetForward;
						return true;
					}
					target = m_entity.entity.data.lockTarget?.GetEntity<AliveEntity>();
					if (target != null)
					{
						targetPos = target.transform.position;
						targetForward = target.transform.forward;
						return true;
					}
					targetPos = m_entity.GetEntity<AliveEntity>().transform.position;
					targetForward = m_entity.GetEntity<AliveEntity>().transform.forward;
				}
				else if (m_data.targetType == TranslateBehaviorV2Data.ETranslateTargetType.BlackBoardPos)
				{
					targetForward = m_entity.GetEntity<AliveEntity>().transform.forward;
					if ((bool)m_entity.GetEntity<AliveEntity>().ai)
					{
						targetPos = m_entity.GetEntity<AliveEntity>().ai.graph.blackboard.GetVariableValue<Vector3>(m_data.blackBoardName);
						return true;
					}
					targetPos = m_entity.GetEntity<AliveEntity>().transform.position;
				}
				else if (m_data.targetType == TranslateBehaviorV2Data.ETranslateTargetType.RecordPos && m_entity.GetEntity<AliveEntity>().data.positionRecord.TryGetValue(m_data.recordPosIndex, out value))
				{
					targetPos = value.localPosition;
					targetForward = value.localRotation.eulerAngles;
					return true;
				}
			}
		}
		return false;
	}

	public Vector3 GetForward(Entity targetEntity)
	{
		if (m_data.angleOffsetType == TranslateBehaviorV2Data.EAngleOffsetType.Local)
		{
			if (m_data.targetType == TranslateBehaviorV2Data.ETranslateTargetType.BattleFieldBornLocation)
			{
				return m_entity.GetEntity<AliveEntity>().data.battlefieldBornForward;
			}
			return m_entity.GetEntity<AliveEntity>().data.transform.forward;
		}
		if (m_data.angleOffsetType == TranslateBehaviorV2Data.EAngleOffsetType.Target)
		{
			if (targetEntity != null)
			{
				if (m_data.targetType == TranslateBehaviorV2Data.ETranslateTargetType.BattleFieldBornLocation)
				{
					return targetEntity.data.battlefieldBornForward;
				}
				return targetEntity.data.transform.forward;
			}
			return m_entity.GetEntity<AliveEntity>().data.transform.forward;
		}
		if (m_data.angleOffsetType == TranslateBehaviorV2Data.EAngleOffsetType.ToTarget)
		{
			if (m_data.targetType == TranslateBehaviorV2Data.ETranslateTargetType.BattleFieldBornLocation)
			{
				return (m_entity.GetEntity<AliveEntity>().data.battlefieldBornPosition - m_entity.GetEntity<AliveEntity>().data.transform.position).normalized;
			}
			if (targetEntity != null)
			{
				return (targetEntity.data.transform.position - m_entity.GetEntity<AliveEntity>().data.transform.position).normalized;
			}
			return m_entity.GetEntity<AliveEntity>().data.transform.forward;
		}
		return Vector3.forward;
	}

	public Vector3 GetTranslateTargetPosition()
	{
		Vector3 vector = m_entity.GetEntity<AliveEntity>().data.transform.forward;
		bool target = GetTarget(out var target2, out var targetPos, out var targetForward);
		if (target2 != null)
		{
			if (m_data.targetAxis == TranslateBehaviorV2Data.ETranslateTargetAxis.Forward)
			{
				vector = target2.data.transform.forward;
			}
			else if (m_data.targetAxis == TranslateBehaviorV2Data.ETranslateTargetAxis.TargetToOwn)
			{
				vector = m_entity.GetEntity<AliveEntity>().data.transform.position - targetPos;
			}
			else if (m_data.targetAxis == TranslateBehaviorV2Data.ETranslateTargetAxis.TargetToMainControl)
			{
				vector = EntityManager.ControllingEntity.GetEntity<AliveEntity>().transform.position - targetPos;
			}
			vector.Normalize();
			vector.y = 0f;
			vector = Quaternion.AngleAxis(m_data.m_angleOffset, Vector3.up) * vector;
			float num = CalculateSpace(target2);
			Vector3 vector2 = targetPos + vector * num;
			float y = vector2.y;
			vector2.y = m_entity.GetEntity<AliveEntity>().data.transform.position.y;
			vector = vector2 - m_entity.GetEntity<AliveEntity>().data.transform.position;
			if (Vector3.Distance(vector2, m_entity.GetEntity<AliveEntity>().data.transform.position) > m_data.maxDistance)
			{
				vector2 = m_entity.GetEntity<AliveEntity>().data.transform.position + vector.normalized * m_data.maxDistance;
			}
			m_leftDistance = Vector3.Distance(m_entity.GetEntity<AliveEntity>().data.transform.position, vector2);
			vector2.y = y;
			return vector2;
		}
		if (target)
		{
			if (m_data.targetAxis == TranslateBehaviorV2Data.ETranslateTargetAxis.Forward)
			{
				vector = targetForward;
			}
			else if (m_data.targetAxis == TranslateBehaviorV2Data.ETranslateTargetAxis.TargetToOwn)
			{
				vector = m_entity.GetEntity<AliveEntity>().data.transform.position - targetPos;
			}
			else if (m_data.targetAxis == TranslateBehaviorV2Data.ETranslateTargetAxis.TargetToMainControl)
			{
				vector = EntityManager.ControllingEntity.GetEntity<AliveEntity>().transform.position - targetPos;
			}
			vector.Normalize();
			vector.y = 0f;
			vector = Quaternion.AngleAxis(m_data.m_angleOffset, Vector3.up) * vector;
			Vector3 vector3 = targetPos + vector * m_data.spacing;
			vector = vector3 - m_entity.GetEntity<AliveEntity>().data.transform.position;
			vector.y = 0f;
			if (m_type != TranslateBehaviorV2Data.ETranslateType.AnimationRootMotion && Vector3.Distance(vector3, m_entity.GetEntity<AliveEntity>().data.transform.position) > m_data.maxDistance)
			{
				vector3 = m_entity.GetEntity<AliveEntity>().data.transform.position + vector.normalized * m_data.maxDistance;
			}
			m_leftDistance = Vector3.Distance(m_entity.GetEntity<AliveEntity>().data.transform.position, vector3);
			return vector3;
		}
		vector.y = 0f;
		vector = Quaternion.AngleAxis(m_data.m_angleOffset, Vector3.up) * vector;
		return m_entity.GetEntity<AliveEntity>().data.transform.position + vector.normalized * m_data.moveDistance;
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		if (!m_stop)
		{
			if (!m_ground)
			{
				m_entity.GetEntity<AliveEntity>().characterMovement?.PauseGroundConstraint(0.05f);
			}
			if (m_type == TranslateBehaviorV2Data.ETranslateType.FixedDistance || m_type == TranslateBehaviorV2Data.ETranslateType.FollowTarget || m_type == TranslateBehaviorV2Data.ETranslateType.AnimationRootMotion)
			{
				UpdateFixedDistanceAndFollowTarget(frame);
			}
			else if (m_type == TranslateBehaviorV2Data.ETranslateType.MoveTowardsPoint)
			{
				UpdateMoveTowardsPoint(frame);
			}
			else if (m_type == TranslateBehaviorV2Data.ETranslateType.RealTimeFollowTarget)
			{
				UpdateRealTimeFollowTarget(frame);
			}
			else if (m_type == TranslateBehaviorV2Data.ETranslateType.DuangDuangDuangMove)
			{
				UpdateDuangDuangDuangMove(frame);
			}
		}
	}

	private void UpdateFixedDistanceAndFollowTarget(int frame)
	{
		int num = frame - m_startFrame;
		m_pastTime = (float)num * TimeManager.fixedDeltaTime;
		Vector3 zero = Vector3.zero;
		if (m_type == TranslateBehaviorV2Data.ETranslateType.AnimationRootMotion)
		{
			m_accumulatedVelocity = false;
		}
		if (m_type == TranslateBehaviorV2Data.ETranslateType.FixedDistance)
		{
			if (m_data.followForward)
			{
				Vector3 forward = m_entity.GetEntity<AliveEntity>().data.transform.forward;
				forward.y = 0f;
				m_targetPosition = m_entity.GetEntity<AliveEntity>().data.transform.position + forward.normalized * m_leftDistance;
				Vector2 vector = Vector2.Lerp(m_entity.GetEntity<AliveEntity>().data.transform.position.ToVector2XZ(), m_targetPosition.ToVector2XZ(), TimeManager.fixedDeltaTime / m_leftTime) - m_entity.GetEntity<AliveEntity>().data.transform.position.ToVector2XZ();
				zero = new Vector3(vector.x, GetTranslateHeightDelta(frame), vector.y);
			}
			else
			{
				zero = GetTranslateDelta(frame);
			}
		}
		else
		{
			m_targetPosition.y = m_startPosition.y;
			zero = ((m_type == TranslateBehaviorV2Data.ETranslateType.AnimationRootMotion) ? GetTranslateDelta3(frame) : GetTranslateDelta(frame));
			if (GetTarget(out var target, out var targetPos, out var _) && m_data.awayFrom)
			{
				Vector3 rhs = (Vector3)m_targetPosition - m_entity.GetEntity<AliveEntity>().data.transform.position;
				rhs.y = 0f;
				float num2 = CalculateSpace(target);
				if (Vector3.Dot(m_entity.GetEntity<AliveEntity>().data.transform.forward, rhs) <= 0f || Vector2.Distance(m_entity.GetEntity<AliveEntity>().transform.position.ToVector2XZ(), targetPos.ToVector2XZ()) <= num2 + 0.3f)
				{
					m_leftDistance = 0f;
					m_accumulatedVelocity = false;
				}
			}
		}
		float y = zero.y;
		zero = Vector2.ClampMagnitude(zero.ToVector2XZ(), m_leftDistance).ToVector3XZ();
		lastFrame = frame;
		m_leftTime -= TimeManager.fixedDeltaTime;
		if (!m_stop)
		{
			m_leftDistance -= zero.ToVector2XZ().magnitude;
			if (m_type == TranslateBehaviorV2Data.ETranslateType.FixedDistance)
			{
				zero = Quaternion.AngleAxis(m_data.m_angleOffset, Vector3.up) * zero;
			}
			if (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Item)
			{
				(m_entity.entity.data as ItemData).IsOnGround = m_ground;
			}
			if (m_maxHeight != 0f)
			{
				zero.y = y;
			}
			Vector3 vector2 = zero / TimeManager.fixedDeltaTime;
			m_entity.GetEntity<AliveEntity>().data.skillProperty.translateSpeed += vector2;
			m_entity.GetEntity<AliveEntity>().data.skillProperty.accumulatedVelocity |= m_accumulatedVelocity;
			m_entity.GetEntity<AliveEntity>().data.skillProperty.hasTranslate = true;
		}
	}

	private void UpdateMoveTowardsPoint(int frame)
	{
		int num = frame - m_startFrame;
		m_pastTime = (float)num * TimeManager.fixedDeltaTime;
		Vector3 vector = GetTranslateDelta2(frame);
		lastFrame = frame;
		m_leftTime -= TimeManager.fixedDeltaTime;
		if (!m_stop)
		{
			if (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Item)
			{
				(m_entity.GetEntity<AliveEntity>().data as ItemData).IsOnGround = m_ground;
			}
			m_entity.GetEntity<AliveEntity>().data.skillProperty.translateSpeed += vector / TimeManager.fixedDeltaTime;
			m_entity.GetEntity<AliveEntity>().data.skillProperty.accumulatedVelocity |= m_accumulatedVelocity;
			m_entity.GetEntity<AliveEntity>().data.skillProperty.hasTranslate = true;
		}
	}

	private void UpdateRealTimeFollowTarget(int frame)
	{
		int num = frame - m_startFrame;
		m_pastTime = (float)num * TimeManager.fixedDeltaTime;
		Vector3 zero = Vector3.zero;
		if (GetTarget(out var target, out var targetPos, out var _))
		{
			m_targetPosition = targetPos;
			zero = GetTranslateDelta(frame);
			Vector3 vector = targetPos - m_entity.GetEntity<AliveEntity>().data.transform.position;
			vector.y = 0f;
			if (m_data.awayFrom)
			{
				float num2 = CalculateSpace(target);
				if (Vector3.Dot(m_entity.GetEntity<AliveEntity>().data.transform.forward, vector) <= 0f || Vector2.Distance(m_entity.GetEntity<AliveEntity>().transform.position.ToVector2XZ(), targetPos.ToVector2XZ()) <= num2 + 0.3f)
				{
					m_leftDistance = 0f;
					m_accumulatedVelocity = false;
				}
			}
			m_entity.GetEntity<AliveEntity>().SetRotation(Quaternion.LookRotation(vector));
		}
		else
		{
			zero = GetTranslateDelta(frame);
		}
		lastFrame = frame;
		m_leftTime -= TimeManager.fixedDeltaTime;
		if (!m_stop)
		{
			if (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Item)
			{
				(m_entity.GetEntity<AliveEntity>().data as ItemData).IsOnGround = m_ground;
			}
			Vector3 vector2 = zero / TimeManager.fixedDeltaTime;
			m_entity.GetEntity<AliveEntity>().data.skillProperty.translateSpeed += vector2;
			m_entity.GetEntity<AliveEntity>().data.skillProperty.accumulatedVelocity |= m_accumulatedVelocity;
			m_entity.GetEntity<AliveEntity>().data.skillProperty.hasTranslate = true;
		}
	}

	private void UpdateDuangDuangDuangMove(int frame)
	{
		int num = frame - m_startFrame;
		m_restFrame--;
		m_pastTime = (float)num * TimeManager.fixedDeltaTime;
		float num2 = m_leftSpeed * TimeManager.fixedDeltaTime;
		if (m_leftDistance <= 0f)
		{
			num2 = 0f;
		}
		if (m_leftDistance < num2)
		{
			num2 = m_leftDistance;
		}
		m_leftDistance -= num2;
		if (m_reboundCount == -1 || m_reboundCount > 0)
		{
			m_capsuleRaycast.center = m_entity.GetEntity<AliveEntity>().characterMovement.worldCenter;
			m_capsuleRaycast.point1 = m_entity.GetEntity<AliveEntity>().characterMovement.worldCenter + m_capsuleOffset * Vector3.down;
			m_capsuleRaycast.point2 = m_entity.GetEntity<AliveEntity>().characterMovement.worldCenter + m_capsuleOffset * Vector3.up;
			List<CollisionInfo> list = CollisionManager.CapsuleCast(m_capsuleRaycast, CollisionFilter.DEFAULT, m_entity.GetEntity<AliveEntity>().transform.forward, num2, 512);
			bool flag = false;
			Vector3 zero = Vector3.zero;
			for (int num3 = list.Count - 1; num3 >= 0; num3--)
			{
				if (list.get_Item(num3).entity.entity is AliveEntity aliveEntity)
				{
					CollisionSoundTag collisionSoundTag = aliveEntity.model.Get<CollisionSoundTag>();
					if (collisionSoundTag != null && collisionSoundTag.colliderType == EColliderDefinitionType.ReboundObstacle)
					{
						flag = true;
						Vector3 vector = Vector3.ProjectOnPlane(list.get_Item(num3).normal, Vector3.up);
						Quaternion quaternion = Quaternion.LookRotation(vector) * Quaternion.Euler(m_data.reboundFxOffsetEuler);
						zero += vector;
						MediaPackUtility.MediaPackPlay(m_data.reboundFxMediaPackName, m_entity, m_data.reboundFxDuration, EEffectBindType.World, "", EEffectRotateType.None, list.get_Item(num3).point + quaternion * m_data.reboundFxOffsetPosition - m_entity.GetEntity<AliveEntity>().transform.position, quaternion.eulerAngles, m_data.reboundFxScale);
					}
				}
			}
			if (flag)
			{
				if (zero.sqrMagnitude > 0.001f)
				{
					Vector3 normalized = Vector3.Reflect(m_entity.GetEntity<AliveEntity>().transform.forward, zero.normalized).normalized;
					m_entity.GetEntity<AliveEntity>().SetRotation(Quaternion.LookRotation(normalized));
				}
				m_leftDistance -= m_data.reboundLossMoveDistance;
				m_leftSpeed -= m_data.reboundLossSpeed;
				if (m_reboundCount > 0)
				{
					m_reboundCount--;
					TriggerRebound();
				}
			}
			m_entity.GetEntity<AliveEntity>().data.skillProperty.translateSpeed += m_entity.GetEntity<AliveEntity>().transform.forward * num2 / TimeManager.fixedDeltaTime;
			m_entity.GetEntity<AliveEntity>().data.skillProperty.accumulatedVelocity = false;
			m_entity.GetEntity<AliveEntity>().data.skillProperty.hasTranslate = true;
		}
		if (m_leftDistance <= 0f || m_leftSpeed <= 0f || (m_data.maxReboundCount > 0 && m_reboundCount <= 0) || m_restFrame <= 1)
		{
			using (SkillEventTransmitArgs skillEventTransmitArgs = ClassManager.Get<SkillEventTransmitArgs>())
			{
				skillEventTransmitArgs.type = ESkillEventType.DuangDuangDuangOver;
				skillEventTransmitArgs.inputControlType = EInputEventType.None;
				m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs);
			}
		}
	}

	private void TriggerRebound()
	{
		for (int i = 0; i < m_data.reboundElementDataList.Count; i++)
		{
			if (m_entity.entity is AliveEntity aliveEntity && aliveEntity.IsValid() && aliveEntity.data.elementProperty != null)
			{
				if (m_data.reboundElementDataList[i] == null)
				{
					MJLog.LogError("存在空元素 技能Id:{0}", skillId, ELogModule.Element);
					continue;
				}
				int originalSkillId = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetOriginalSkillId(skillId);
				IElement element = ElementRuntimeTypeMap.ParseToElement(m_data.reboundElementDataList[i]);
				element?.SetExecutor(m_entity, m_entity, m_entity);
				element?.Parse(ConfigUObjectTable.GetConfigObject(m_data.reboundElementDataList[i]), new SkillSourceStruct(originalSkillId, skillIndex), CreateRelatedVerifyInfo(refreshBattleIndex: false));
				aliveEntity.Execute(element);
			}
		}
	}

	public void UpdateTime(float deltaTime)
	{
	}

	private MyVector3 GetTranslateDelta(int frame)
	{
		MyVector3 myVector = ((lastFrame == -1) ? m_startPosition : SimulateCurveTranslate(lastFrame));
		return SimulateCurveTranslate(frame) - myVector;
	}

	private MyVector3 GetTranslateDelta2(int frame)
	{
		MyVector3 myVector = ((lastFrame == -1) ? m_startPosition : SimulateCurveTranslate2(lastFrame));
		return SimulateCurveTranslate2(frame) - myVector;
	}

	private MyVector3 GetTranslateDelta3(int frame)
	{
		MyVector3 myVector = ((lastFrame == -1) ? m_startPosition : SimulateCurveTranslate2(lastFrame));
		return SimulateCurveTranslate3(frame) - myVector;
	}

	private float GetTranslateHeightDelta(int frame)
	{
		float num = ((lastFrame == -1) ? ((float)m_heightCurve.Evaluate(0) * m_maxHeight) : SimulateHeightCurveTranslate(lastFrame));
		return SimulateHeightCurveTranslate(frame) - num;
	}

	private float SimulateHeightCurveTranslate(int frame)
	{
		MyFloat time = (float)(frame - m_startFrame) * TimeManager.fixedDeltaTime / estimateDuration;
		return m_heightCurve.Evaluate(time) * m_maxHeight;
	}

	private MyVector3 SimulateCurveTranslate(int frame)
	{
		int num = frame - m_startFrame;
		MyFloat myFloat = 0;
		MyFloat time = (float)num * TimeManager.fixedDeltaTime / estimateDuration;
		myFloat = m_heightCurve.Evaluate(time) * m_maxHeight;
		MyFloat val = m_distanceCurve.Evaluate(time);
		val = MyMath.Min(MyFloat.One, val);
		MyVector2 myVector = MyVector2.Lerp(m_startPosition.ToVector2XZ(), m_targetPosition.ToVector2XZ(), val);
		return new MyVector3(myVector.x, m_startPosition.y + myFloat, myVector.y);
	}

	private MyVector3 SimulateCurveTranslate2(int frame)
	{
		MyFloat time = (float)(frame - m_startFrame) * TimeManager.fixedDeltaTime / estimateDuration;
		MyFloat val = m_distanceCurve.Evaluate(time);
		val = MyMath.Min(MyFloat.One, val);
		MyVector2 myVector = MyVector2.Lerp(m_startPosition.ToVector2XZ(), m_targetPosition.ToVector2XZ(), val);
		return new MyVector3(myVector.x, m_startPosition.y, myVector.y);
	}

	private MyVector3 SimulateCurveTranslate3(int frame)
	{
		MyFloat time = (float)(frame - m_startFrame) * TimeManager.fixedDeltaTime / estimateDuration;
		MyFloat myFloat = m_heightCurve.Evaluate(time) * m_maxHeight;
		MyFloat myFloat2 = (m_targetPosition.x - m_startPosition.x) * MyMath.Min(MyFloat.One, m_xDistanceCurve.Evaluate(time));
		MyFloat myFloat3 = (m_targetPosition.z - m_startPosition.z) * MyMath.Min(MyFloat.One, m_zDistanceCurve.Evaluate(time));
		return new MyVector3(m_startPosition.x + myFloat2, m_startPosition.y + myFloat, m_startPosition.z + myFloat3);
	}

	private void GetDynamicHeight()
	{
		int layer = 4097;
		if (PhysicalUtility.CheckPosIsValid(m_targetPosition.ToVector3(), Vector3.down, 50f, layer, out var _hitPos))
		{
			m_maxHeight = _hitPos.y - m_startPosition.y;
		}
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	public override void End()
	{
		base.End();
		m_accumulatedVelocity = m_data.accumulatedVelocity;
		if (m_ignoreEntityCollision && m_pierce)
		{
			m_pierce = false;
			m_entity.GetEntity<AliveEntity>().data.SetPierce(value: false);
		}
		if (!m_ground)
		{
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanUseGravity(canUseGravity: true);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entity = null;
		m_data = default;
		m_heightCurve = default;
		m_distanceCurve = default;
	}
}
