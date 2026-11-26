using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.World.Proxy;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Managers.WorldScene.Plant;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(600)]
public class InjectToTargetKeyFrameBehavior : SkillBehaviorBase
{
	private struct TargetSortData
	{
		public EntityHandle target;

		public float detectDistanceSqr;

		public int enemyType;

		public float executeDistanceSqr;
	}

	private struct ElementRuntimeData
	{
		public ConfigObject config;

		public Type runtimeType;
	}

	public enum ELockType
	{
		Box,
		Sphere,
		Sector
	}

	private struct KeyFrameData
	{
		public int frame;

		public MyVector3 position;

		public MyVector3 size;

		public MyFloat angle;

		public MyVector3 vec3Param;
	}

	private List<CollisionInfo> m_collisionResults;

	private Vector3 m_collisionPosition;

	private static readonly Comparison<TargetSortData> s_compareByDetectDistance = CompareByDetectDistance;

	private static readonly Comparison<TargetSortData> s_compareByExecutePriority = CompareByExecutePriority;

	private List<EntityHandle> m_localLockTargets = new List<EntityHandle>(16);

	private List<EntityHandle> m_excuteTargets = new List<EntityHandle>(16);

	private int m_maxTargetCount;

	private int m_maxTotalCount;

	private int m_totalCount;

	private int m_firstFrame;

	private ETargetType m_targetType;

	private ELockType m_lockType;

	private List<KeyFrameData> m_keyFrameData = new List<KeyFrameData>(6);

	private List<TargetSortData> m_targetSortData = new List<TargetSortData>(16);

	private List<ElementRuntimeData> m_targetElementRuntimeData;

	private List<ElementRuntimeData> m_ownElementRuntimeData;

	private bool m_enableElementOptimization;

	private EntityHandle m_entity;

	private ConfigInjectToTargetKeyFrameBehaviorData m_data;

	private int m_entityId;

	private MyVector3 m_offset;

	private MyVector3 m_size;

	private MyFloat m_angle;

	private MyVector3 m_vec3;

	private MyFloat m_interval;

	private ECollisionLayer m_collisionLayer = ECollisionLayer.Melee;

	private EEntityElementalType m_elementalType = EEntityElementalType.All;

	private int currentFrame;

	private MyDictionary<int, MyFloat> m_entityDamagedRecord = new MyDictionary<int, MyFloat>(16);

	private Vector3 m_attackerPosition;

	private Vector3 m_attakcerForward;

	private ConfigArray<UObjectId> m_injectToTargetElementData;

	private ConfigArray<UObjectId> m_injectToOwnElementData;

	private bool m_useNewData;

	private MyFloat m_toOwnInterval = 0;

	private int m_toOwnMaxCount;

	private MyFloat m_lastInjectTime = -1;

	private Quaternion m_rot;

	private Vector3 m_startPosition;

	private CollisionFilter m_collisionFilter;

	private List<Collider> performaceColliders = new List<Collider>();

	private bool m_verticalFollowTarget;

	private float m_verticalAngleUpLimit;

	private float m_verticalAngleDownLimit;

	private Quaternion m_verticalTargetOffsetRotation;

	private int m_detectCount;

	private bool m_enableCutGrass;

	private PlantManager.PlantCutGrassOption m_cutGrassOption;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PostFrameUpdate;

	public override string behaviorName { get; set; } = "InjectToTargetKeyFrameBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_data = data.ReadAs<ConfigInjectToTargetKeyFrameBehaviorData>();
		m_entityId = entity.entity.data.entityId;
		m_elementalType = m_data.elementalType;
		m_verticalFollowTarget = m_data.verticalFollowTarget;
		m_verticalAngleUpLimit = m_data.verticalAngleUpLimit;
		m_verticalAngleDownLimit = m_data.verticalAngleDownLimit;
		m_verticalTargetOffsetRotation = Quaternion.identity;
		if (m_elementalType == 0)
		{
			m_elementalType = EEntityElementalType.All;
		}
		m_lockType = (ELockType)m_data.customInts[0];
		m_targetType = (ETargetType)m_data.customInts[1];
		m_maxTotalCount = m_data.maxTotalCount;
		m_maxTargetCount = m_data.customInts[2];
		m_interval = m_data.customInts[3].ToFloat() / 1000.ToFloat();
		int count = m_data.customFloats.Count;
		m_keyFrameData.Clear();
		for (int i = 0; i < count; i++)
		{
			m_keyFrameData.Add(new KeyFrameData
			{
				frame = m_data.customInts[4 + i],
				angle = m_data.customFloats[i],
				position = m_data.customVector3s[i],
				size = m_data.customVector3s[i + count],
				vec3Param = ((m_data.customVector3s.Count > count * 2) ? m_data.customVector3s[i + count * 2] : MyVector3.zero)
			});
		}
		if (m_data.customInts.Count > 4 + count)
		{
			m_collisionLayer = (ECollisionLayer)m_data.customInts[4 + count];
		}
		else
		{
			m_collisionLayer = ECollisionLayer.Physical | ECollisionLayer.Melee;
		}
		currentFrame = 0;
		m_firstFrame = m_keyFrameData.get_Item(0).frame;
		_ = m_data.elementList.Count;
		if (m_data.customInts.Count > 5 + count)
		{
			_ = m_data.customInts[5 + count];
			m_toOwnInterval = m_data.customInts[6 + count] / 1000.ToFloat();
			m_toOwnMaxCount = m_data.customInts[7 + count];
		}
		if (m_data.elementBaseDatas.Count > 0 || m_data.toOwnElementBaseDatas.Count > 0)
		{
			m_useNewData = true;
			m_injectToTargetElementData = m_data.elementBaseDatas;
			m_injectToOwnElementData = m_data.toOwnElementBaseDatas;
		}
		UpdateElementOptimizationState();
		m_detectCount = 0;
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
		m_enableCutGrass = m_data.enableCutGrass;
		m_cutGrassOption = new PlantManager.PlantCutGrassOption
		{
			maxNum = m_data.cutGrassMaxNum,
			maxRatio = m_data.cutGrassMaxRatio
		};
	}

	private void CacheElementRuntimeData(ConfigArray<UObjectId> elementData, ref List<ElementRuntimeData> runtimeData)
	{
		if (runtimeData == null)
		{
			runtimeData = new List<ElementRuntimeData>(4);
		}
		runtimeData.Clear();
		if (elementData == null)
		{
			return;
		}
		for (int i = 0; i < elementData.Count; i++)
		{
			UObjectId uObjectId = elementData[i];
			if (uObjectId == null)
			{
				runtimeData.Add(default);
				continue;
			}
			ConfigObject configObject = ConfigUObjectTable.GetConfigObject(uObjectId);
			Type runtimeType = ((configObject == null) ? null : ElementRuntimeTypeMap.GetElementRuntimeType(configObject.runtimeType));
			runtimeData.Add(new ElementRuntimeData
			{
				config = configObject,
				runtimeType = runtimeType
			});
		}
	}

	private void UpdateElementOptimizationState()
	{
		bool oPEN_INJECT_TO_TARGET_KEYFRAME_ELEMENT_OPTIMIZATION = Macro.OPEN_INJECT_TO_TARGET_KEYFRAME_ELEMENT_OPTIMIZATION;
		if (oPEN_INJECT_TO_TARGET_KEYFRAME_ELEMENT_OPTIMIZATION != m_enableElementOptimization || (oPEN_INJECT_TO_TARGET_KEYFRAME_ELEMENT_OPTIMIZATION && (m_targetElementRuntimeData == null || m_ownElementRuntimeData == null)))
		{
			m_enableElementOptimization = oPEN_INJECT_TO_TARGET_KEYFRAME_ELEMENT_OPTIMIZATION;
			if (oPEN_INJECT_TO_TARGET_KEYFRAME_ELEMENT_OPTIMIZATION)
			{
				CacheElementRuntimeData(m_injectToTargetElementData, ref m_targetElementRuntimeData);
				CacheElementRuntimeData(m_injectToOwnElementData, ref m_ownElementRuntimeData);
			}
			else
			{
				m_targetElementRuntimeData?.Clear();
				m_ownElementRuntimeData?.Clear();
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
		m_entityDamagedRecord.Clear();
		m_lastInjectTime = -1;
		m_totalCount = 0;
		m_attackerPosition = m_entity.entity.transform.position;
		UpdateVerticalTargetOffsetRotation();
		m_attakcerForward = m_entity.entity.transform.forward;
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		frame -= ((ISkillBehavior)this).startFrame;
		currentFrame = frame;
		if (frame >= 0 && frame >= m_firstFrame && AzurWorld.playerMgr.myPlayerData.reviveStatus == EPlayerReviveStatus.None)
		{
			m_offset = GetCurrentPosition(frame);
			m_size = GetCurrentSize(frame);
			if (SkillUtility.IsKiboNestCoopScaleChange(skillId, out var scale, m_entity))
			{
				m_offset *= (MyFloat)scale;
				m_size *= (MyFloat)scale;
			}
			m_angle = GetCurrentAngle(frame);
			m_vec3 = GetCurrentVec3(frame);
			m_rot = m_verticalTargetOffsetRotation * (m_entity.entity.data.transform.rotation * Quaternion.Euler(new Vector3(0f, m_angle, 0f)));
			m_startPosition = m_entity.entity.data.transform.position;
			GetLockTargets();
			InjectToTargets();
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

	private void InjectToTargets()
	{
		UpdateElementOptimizationState();
		using (new ProfilerScopeName("InjectToTargetKeyFrameBehavior::InjectToTargets 5.3"))
		{
			if (Macro.OPEN_INJECT_TO_TARGET_KEYFRAME_SORT_OPTIMIZATION)
			{
				SortLockTargetsOptimized();
			}
			else
			{
				SortLockTargetsOriginal();
			}
		}
		using (new ProfilerScopeName("InjectToTargetKeyFrameBehavior::InjectToTargets 5.1"))
		{
			if (m_localLockTargets.Count > 0)
			{
				int num = 0;
				m_excuteTargets.Clear();
				for (int i = 0; i < m_localLockTargets.Count; i++)
				{
					AliveEntity aliveEntity = m_localLockTargets.get_Item(i).entity as AliveEntity;
					if ((m_maxTotalCount > 0 && m_totalCount >= m_maxTotalCount) || (num >= m_maxTargetCount && m_maxTargetCount > 0))
					{
						break;
					}
					if ((aliveEntity.data.entityType != EEntityType.Player && !aliveEntity.data.elementProperty.HasTargetElementType(m_elementalType)) || aliveEntity == null || aliveEntity.data == null)
					{
						continue;
					}
					if (!m_entityDamagedRecord.ContainsKey(aliveEntity.data.entityId))
					{
						m_entityDamagedRecord.Add(aliveEntity.data.entityId, 0);
					}
					else
					{
						if (m_entityDamagedRecord[aliveEntity.data.entityId] < m_interval)
						{
							m_entityDamagedRecord[aliveEntity.data.entityId] += (MyFloat)TimeManager.fixedDeltaTime;
							continue;
						}
						m_entityDamagedRecord[aliveEntity.data.entityId] -= m_interval;
					}
					num++;
					m_totalCount++;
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
				EntityHandle entityHandle = m_entity;
				if (m_entity.entity is IndependentEntity independentEntity && independentEntity.data.owner != null)
				{
					entityHandle = independentEntity.data.owner;
				}
				EntityHandle source = entityHandle;
				if (entityHandle.entity is ItemEntity itemEntity && itemEntity.data.owner != null)
				{
					source = itemEntity.data.owner;
				}
				HeroReboundBehaviorData.ReboundType reboundType = HeroReboundBehaviorData.ReboundType.None;
				for (int k = 0; k < m_injectToTargetElementData.Count; k++)
				{
					IConfigTDamageElementParams realConfig;
					using (m_injectToTargetElementData[k].ReadAsInterface<IConfigTDamageElementParams>(out realConfig))
					{
						if (realConfig != null && realConfig.isValidConfig && realConfig.useCountermeasures)
						{
							reboundType = realConfig.reboundType;
							break;
						}
					}
				}
				using TempElementInjectTranmitArgs args = ClassManager.Get<TempElementInjectTranmitArgs>();
				int consumeIndex = 0;
				for (int num2 = m_excuteTargets.Count - 1; num2 >= 0; num2--)
				{
					EEntityType? eEntityType = m_excuteTargets.get_Item(num2)?.entity?.data.entityType;
					if (eEntityType.HasValue && eEntityType == EEntityType.Monster)
					{
						consumeIndex = num2;
						break;
					}
				}
				ulong customReboundId = ServiceProxy.Instance.Get<SkillService>().GetCustomReboundId();
				int originalSkillId = 0;
				ulong sourceParam = 0uL;
				CustomBattleVerifyInfo verifyInfo = default;
				if (m_enableElementOptimization)
				{
					originalSkillId = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetOriginalSkillId(((ISkillBehavior)this).skillId);
					sourceParam = BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeSkillIndex, m_data.behaviorIndex);
					verifyInfo = CreateRelatedVerifyInfo(refreshBattleIndex: false);
				}
				if (m_enableElementOptimization)
				{
					InjectToTargetElementsOptimized(entityHandle, source, reboundType, customReboundId, consumeIndex, args, originalSkillId, sourceParam, ref verifyInfo);
				}
				else
				{
					InjectToTargetElementsOriginal(entityHandle, source, reboundType, customReboundId, consumeIndex, args);
				}
				if ((float)currentFrame * TimeManager.fixedDeltaTime - m_lastInjectTime >= m_toOwnInterval || m_lastInjectTime < 0)
				{
					m_lastInjectTime = (float)currentFrame * TimeManager.fixedDeltaTime;
					if (m_useNewData)
					{
						int injectToOwnCount = Mathf.Min(m_toOwnMaxCount, m_excuteTargets.Count);
						if (m_enableElementOptimization)
						{
							InjectToOwnElementsOptimized(entityHandle, source, injectToOwnCount, originalSkillId, sourceParam, ref verifyInfo);
						}
						else
						{
							InjectToOwnElementsOriginal(entityHandle, source, injectToOwnCount);
						}
					}
				}
				skillTargetRecord.currentFrameHitTargetCount = 0;
				entityHandle.entity.InjectClear();
			}
		}
		m_localLockTargets.Clear();
	}

	private void InjectToTargetElementsOriginal(EntityHandle useEntity, EntityHandle source, HeroReboundBehaviorData.ReboundType reboundType, ulong customReboundId, int consumeIndex, TempElementInjectTranmitArgs args)
	{
		for (int i = 0; i < m_excuteTargets.Count; i++)
		{
			EntityHandle entityHandle = m_excuteTargets.get_Item(i);
			if (!useEntity.IsValid() || useEntity.entity.transform == null)
			{
				continue;
			}
			for (int j = 0; j < m_injectToTargetElementData.Count; j++)
			{
				UObjectId uObjectId = m_injectToTargetElementData[j];
				if (!(uObjectId == null))
				{
					ConfigObject configObject;
					Type elementRuntimeType;
					using (new ProfilerScopeName("InjectToTargetKeyFrameBehavior::ElementType OPT"))
					{
						configObject = ConfigUObjectTable.GetConfigObject(uObjectId);
						elementRuntimeType = ElementRuntimeTypeMap.GetElementRuntimeType(configObject.runtimeType);
					}
					IElement element = ClassManager.Get(elementRuntimeType) as IElement;
					element.SetCustomReboundId(customReboundId);
					element.SetCustomReboundType((uint)reboundType);
					element.SetExecutor(useEntity, entityHandle, source);
					int originalSkillId;
					ulong value;
					CustomBattleVerifyInfo verifyInfo;
					using (new ProfilerScopeName("InjectToTargetKeyFrameBehavior::CreateRelatedVerifyInfo OPT"))
					{
						originalSkillId = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetOriginalSkillId(((ISkillBehavior)this).skillId);
						value = BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeSkillIndex, m_data.behaviorIndex);
						verifyInfo = CreateRelatedVerifyInfo(refreshBattleIndex: false);
					}
					element.Parse(configObject, new SkillSourceStruct(originalSkillId, skillIndex, value), verifyInfo);
					args.element = element;
					SetTargetElementCustomFloat(element);
					List<CollisionInfo> performanceCollisionInfos;
					CollisionInfo nearestCollision;
					using (new ProfilerScopeName("InjectToTargetKeyFrameBehavior::CollisionManager OPT"))
					{
						performanceCollisionInfos = CollisionManager.GetPerformanceCollisionInfos(performaceColliders, entityHandle, m_attackerPosition);
						nearestCollision = CollisionManager.GetNearestCollision(m_entity.entity.transform.position, m_collisionResults, entityHandle);
					}
					ExecuteTargetElement(element, entityHandle, i, consumeIndex, performanceCollisionInfos, nearestCollision);
				}
			}
		}
	}

	private void InjectToTargetElementsOptimized(EntityHandle useEntity, EntityHandle source, HeroReboundBehaviorData.ReboundType reboundType, ulong customReboundId, int consumeIndex, TempElementInjectTranmitArgs args, int originalSkillId, ulong sourceParam, ref CustomBattleVerifyInfo verifyInfo)
	{
		for (int i = 0; i < m_excuteTargets.Count; i++)
		{
			EntityHandle entityHandle = m_excuteTargets.get_Item(i);
			if (!useEntity.IsValid() || useEntity.entity.transform == null)
			{
				continue;
			}
			List<CollisionInfo> performanceCollisionInfos;
			CollisionInfo nearestCollision;
			using (new ProfilerScopeName("InjectToTargetKeyFrameBehavior::CollisionManager OPT"))
			{
				performanceCollisionInfos = CollisionManager.GetPerformanceCollisionInfos(performaceColliders, entityHandle, m_attackerPosition);
				nearestCollision = CollisionManager.GetNearestCollision(m_entity.entity.transform.position, m_collisionResults, entityHandle);
			}
			for (int j = 0; j < m_targetElementRuntimeData.Count; j++)
			{
				ConfigObject config;
				Type runtimeType;
				using (new ProfilerScopeName("InjectToTargetKeyFrameBehavior::ElementType OPT"))
				{
					ElementRuntimeData elementRuntimeData = m_targetElementRuntimeData.get_Item(j);
					if (elementRuntimeData.config == null || elementRuntimeData.runtimeType == null)
					{
						continue;
					}
					config = elementRuntimeData.config;
					runtimeType = elementRuntimeData.runtimeType;
					goto IL_00f6;
				}
				IL_00f6:
				IElement element = ClassManager.Get(runtimeType) as IElement;
				element.SetCustomReboundId(customReboundId);
				element.SetCustomReboundType((uint)reboundType);
				element.SetExecutor(useEntity, entityHandle, source);
				using (new ProfilerScopeName("InjectToTargetKeyFrameBehavior::CreateRelatedVerifyInfo OPT"))
				{
					verifyInfo.opTime = (ulong)TimeUtility.NowMillisecond;
				}
				element.Parse(config, new SkillSourceStruct(originalSkillId, skillIndex, sourceParam), verifyInfo);
				args.element = element;
				SetTargetElementCustomFloat(element);
				ExecuteTargetElement(element, entityHandle, i, consumeIndex, performanceCollisionInfos, nearestCollision);
			}
		}
	}

	private void SetTargetElementCustomFloat(IElement element)
	{
		if (!(element.config == null) && element.elementType == EElementType.DamageElement)
		{
			if (element.customFloatParams.Count > 0)
			{
				element.customFloatParams.set_Item(0, m_vec3.y);
			}
			else
			{
				element.customFloatParams.Add(m_vec3.y);
			}
		}
	}

	private void ExecuteTargetElement(IElement element, EntityHandle executeTarget, int targetIndex, int consumeIndex, List<CollisionInfo> performanceCollision, CollisionInfo nearestCollision)
	{
		if (element is DamageElement damageElement)
		{
			damageElement.SetDamageEffectId(m_data.damageEffectId);
			damageElement.SetPerformanceCollisionInfo(performanceCollision);
			damageElement.SetAttackerCacheInfo(m_attackerPosition, m_attakcerForward);
		}
		else if (element is ConsumePackElement consumePackElement)
		{
			consumePackElement.SetDamageEffectId(m_data.damageEffectId);
			consumePackElement.SetPerformanceCollisionInfo(performanceCollision);
			consumePackElement.SetAttackerCacheInfo(m_attackerPosition, m_attakcerForward);
			consumePackElement.SetCanConsume(targetIndex == consumeIndex);
		}
		element.SetCurrentCollisionInfo(nearestCollision);
		executeTarget.entity.Execute(element);
	}

	private void InjectToOwnElementsOriginal(EntityHandle useEntity, EntityHandle source, int injectToOwnCount)
	{
		for (int i = 0; i < injectToOwnCount; i++)
		{
			for (int j = 0; j < m_injectToOwnElementData.Count; j++)
			{
				IElement element = ElementRuntimeTypeMap.ParseToElement(m_injectToOwnElementData[j]);
				if (useEntity.IsValid() && useEntity.entity.transform != null)
				{
					ConfigureOwnElement(element);
					element.SetExecutor(useEntity, useEntity, source);
					int originalSkillId = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetOriginalSkillId(((ISkillBehavior)this).skillId);
					ulong value = BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeSkillIndex, m_data.behaviorIndex);
					element?.Parse(ConfigUObjectTable.GetConfigObject(m_injectToOwnElementData[j]), new SkillSourceStruct(originalSkillId, skillIndex, value), CreateRelatedVerifyInfo(refreshBattleIndex: false));
					useEntity.entity.Execute(element);
				}
			}
		}
	}

	private void InjectToOwnElementsOptimized(EntityHandle useEntity, EntityHandle source, int injectToOwnCount, int originalSkillId, ulong sourceParam, ref CustomBattleVerifyInfo verifyInfo)
	{
		for (int i = 0; i < injectToOwnCount; i++)
		{
			for (int j = 0; j < m_ownElementRuntimeData.Count; j++)
			{
				ElementRuntimeData elementRuntimeData = m_ownElementRuntimeData.get_Item(j);
				if (!(elementRuntimeData.config == null) && !(elementRuntimeData.runtimeType == null))
				{
					IElement element = ClassManager.Get(elementRuntimeData.runtimeType) as IElement;
					if (useEntity.IsValid() && useEntity.entity.transform != null)
					{
						ConfigureOwnElement(element);
						element.SetExecutor(useEntity, useEntity, source);
						verifyInfo.opTime = (ulong)TimeUtility.NowMillisecond;
						element?.Parse(elementRuntimeData.config, new SkillSourceStruct(originalSkillId, skillIndex, sourceParam), verifyInfo);
						useEntity.entity.Execute(element);
					}
				}
			}
		}
	}

	private void ConfigureOwnElement(IElement element)
	{
		if (element is DamageElement damageElement)
		{
			damageElement.SetDamageEffectId(m_data.damageEffectId);
			damageElement.SetAttackerCacheInfo(m_attackerPosition, m_attakcerForward);
		}
		else if (element is ConsumePackElement consumePackElement)
		{
			consumePackElement.SetDamageEffectId(m_data.damageEffectId);
			consumePackElement.SetAttackerCacheInfo(m_attackerPosition, m_attakcerForward);
			consumePackElement.SetTargets(m_excuteTargets, m_collisionResults);
			consumePackElement.SetCanConsume(canConsume: true);
		}
		else if (element is SummonElement summonElement)
		{
			summonElement.SetPosTargetDataFromTargets(m_excuteTargets);
		}
		if (element is LinkElement linkElement)
		{
			linkElement.SetCollisionTargets(m_excuteTargets);
		}
	}

	private void SortLockTargetsOriginal()
	{
		if (m_detectCount > 0)
		{
			Vector3 targetPosition = subSkillPlayer.detectTargetPosition;
			m_localLockTargets.Sort((EntityHandle a, EntityHandle b) =>
			{
				float sqrMagnitude = (a.entity.data.transform.position - targetPosition).sqrMagnitude;
				float sqrMagnitude2 = (b.entity.data.transform.position - targetPosition).sqrMagnitude;
				return sqrMagnitude.CompareTo(sqrMagnitude2);
			});
			for (int num = m_localLockTargets.Count - 1; num >= m_detectCount; num--)
			{
				m_localLockTargets.RemoveAt(num);
			}
		}
		if (m_localLockTargets.Count <= 1)
		{
			return;
		}
		m_localLockTargets.Sort((EntityHandle a, EntityHandle b) =>
		{
			int num2 = 0;
			int num3 = (a?.entity?.data as MonsterData)?.config.enemyType ?? 9;
			int value = (b?.entity?.data as MonsterData)?.config.enemyType ?? 9;
			num2 += num3.CompareTo(value) * 2;
			if (num2 == 0)
			{
				float num4 = ((m_entity.entity.data.lockTarget == a) ? 0f : (a.entity.data.transform.position - m_attackerPosition).sqrMagnitude);
				float value2 = ((m_entity.entity.data.lockTarget == b) ? 0f : (b.entity.data.transform.position - m_attackerPosition).sqrMagnitude);
				num2 += num4.CompareTo(value2);
			}
			return num2;
		});
	}

	private void SortLockTargetsOptimized()
	{
		int count = m_localLockTargets.Count;
		if (count > 1)
		{
			bool flag = m_detectCount > 0 && count > m_detectCount;
			Vector3 vector = (flag ? subSkillPlayer.detectTargetPosition : Vector3.zero);
			EntityHandle lockTarget = m_entity.entity.data.lockTarget;
			m_targetSortData.Clear();
			for (int i = 0; i < count; i++)
			{
				EntityHandle entityHandle = m_localLockTargets.get_Item(i);
				BaseData data = entityHandle.entity.data;
				Vector3 position = data.transform.position;
				m_targetSortData.Add(new TargetSortData
				{
					target = entityHandle,
					detectDistanceSqr = (flag ? (position - vector).sqrMagnitude : 0f),
					enemyType = ((data as MonsterData)?.config.enemyType ?? 9),
					executeDistanceSqr = ((lockTarget == entityHandle) ? 0f : (position - m_attackerPosition).sqrMagnitude)
				});
			}
			if (flag)
			{
				m_targetSortData.Sort(s_compareByDetectDistance);
				m_targetSortData.RemoveRange(m_detectCount, count - m_detectCount);
			}
			m_targetSortData.Sort(s_compareByExecutePriority);
			m_localLockTargets.Clear();
			for (int j = 0; j < m_targetSortData.Count; j++)
			{
				m_localLockTargets.Add(m_targetSortData.get_Item(j).target);
			}
			m_targetSortData.Clear();
		}
	}

	private static int CompareByDetectDistance(TargetSortData a, TargetSortData b)
	{
		return a.detectDistanceSqr.CompareTo(b.detectDistanceSqr);
	}

	private static int CompareByExecutePriority(TargetSortData a, TargetSortData b)
	{
		int num = a.enemyType.CompareTo(b.enemyType);
		if (num == 0)
		{
			return a.executeDistanceSqr.CompareTo(b.executeDistanceSqr);
		}
		return num;
	}

	private void GetLockTargets()
	{
		performaceColliders.Clear();
		if (m_lockType == ELockType.Box)
		{
			Vector3 center = m_startPosition + m_rot * m_offset;
			MyVector3 myVector = m_size / 2;
			Quaternion quaternion = m_rot * Quaternion.Euler(new Vector3(0f, m_vec3.x, 0f));
			m_collisionResults = CollisionManager.BoxOverlap(new BoxRaycast
			{
				center = center,
				halfExtents = myVector,
				rot = quaternion
			}, m_collisionFilter, ignoreRepeat: false, drawDebug: true, onlyCheckCharacter: false, performaceColliders);
			for (int i = 0; i < m_collisionResults.Count; i++)
			{
				m_localLockTargets.Add(m_collisionResults.get_Item(i).entity);
			}
			if (m_enableCutGrass)
			{
				SkillUtility.CutGrass(m_startPosition, center, myVector, quaternion, m_cutGrassOption);
			}
		}
		else if (m_lockType == ELockType.Sphere)
		{
			Vector3 center2 = m_startPosition + m_rot * m_offset;
			m_collisionResults = CollisionManager.SphereOverlap(new SphereRaycast
			{
				center = center2,
				radius = m_size.x
			}, m_collisionFilter, ignoreRepeat: false, drawDebug: true, onlyCheckCharacter: false, performaceColliders);
			for (int j = 0; j < m_collisionResults.Count; j++)
			{
				m_localLockTargets.Add(m_collisionResults.get_Item(j).entity);
			}
			if (m_enableCutGrass)
			{
				SkillUtility.CutGrass(m_startPosition, center2, m_size.x, m_cutGrassOption);
			}
		}
		else if (m_lockType == ELockType.Sector)
		{
			Vector3 vector = m_startPosition + m_rot * m_offset;
			Vector3 normalized = (m_rot * Vector3.forward).normalized;
			m_collisionResults = CollisionManager.SectorOverlap(new SectorRaycastInfo
			{
				radius = m_size.x,
				dir = normalized,
				topPos = vector + m_rot * new Vector3(0f, m_size.y / 2 - m_size.x, 0f),
				botPos = vector - m_rot * new Vector3(0f, m_size.y / 2 - m_size.x, 0f),
				angle = m_size.z,
				rot = m_rot * Quaternion.Euler(new Vector3(0f, m_vec3.x, 0f))
			}, m_collisionFilter, null);
			for (int k = 0; k < m_collisionResults.Count; k++)
			{
				m_localLockTargets.Add(m_collisionResults.get_Item(k).entity);
			}
			if (m_enableCutGrass)
			{
				SkillUtility.CutGrass(m_startPosition, vector, m_size.x, normalized, m_size.z, m_cutGrassOption);
			}
		}
	}

	public MyVector3 GetCurrentPosition(int frame)
	{
		if (m_keyFrameData.Count == 1)
		{
			return m_keyFrameData.get_Item(0).position;
		}
		int num = 0;
		for (int i = 0; i < m_keyFrameData.Count - 1; i++)
		{
			num = i;
			if (frame >= m_keyFrameData.get_Item(i).frame && frame < m_keyFrameData.get_Item(i + 1).frame)
			{
				break;
			}
		}
		if (frame >= m_keyFrameData.get_Item(m_keyFrameData.Count - 1).frame)
		{
			return m_keyFrameData.get_Item(m_keyFrameData.Count - 1).position;
		}
		int frame2 = m_keyFrameData.get_Item(num).frame;
		int frame3 = m_keyFrameData.get_Item(num + 1).frame;
		MyVector3 position = m_keyFrameData.get_Item(num).position;
		MyVector3 position2 = m_keyFrameData.get_Item(num + 1).position;
		return MyVector3.Lerp(position, position2, (frame - frame2).ToFloat() / (frame3 - frame2).ToFloat());
	}

	public MyVector3 GetCurrentVec3(int frame)
	{
		if (m_keyFrameData.Count == 1)
		{
			return m_keyFrameData.get_Item(0).vec3Param;
		}
		int num = 0;
		for (int i = 0; i < m_keyFrameData.Count - 1; i++)
		{
			num = i;
			if (frame >= m_keyFrameData.get_Item(i).frame && frame < m_keyFrameData.get_Item(i + 1).frame)
			{
				break;
			}
		}
		if (frame >= m_keyFrameData.get_Item(m_keyFrameData.Count - 1).frame)
		{
			return m_keyFrameData.get_Item(m_keyFrameData.Count - 1).vec3Param;
		}
		int frame2 = m_keyFrameData.get_Item(num).frame;
		int frame3 = m_keyFrameData.get_Item(num + 1).frame;
		MyVector3 vec3Param = m_keyFrameData.get_Item(num).vec3Param;
		MyVector3 vec3Param2 = m_keyFrameData.get_Item(num + 1).vec3Param;
		return MyVector3.Lerp(vec3Param, vec3Param2, (frame - frame2).ToFloat() / (frame3 - frame2).ToFloat());
	}

	public MyVector3 GetCurrentSize(int frame)
	{
		if (m_keyFrameData.Count == 1)
		{
			return m_keyFrameData.get_Item(0).size;
		}
		int num = 0;
		for (int i = 0; i < m_keyFrameData.Count - 1; i++)
		{
			num = i;
			if (frame >= m_keyFrameData.get_Item(i).frame && frame < m_keyFrameData.get_Item(i + 1).frame)
			{
				break;
			}
		}
		if (frame >= m_keyFrameData.get_Item(m_keyFrameData.Count - 1).frame)
		{
			return m_keyFrameData.get_Item(m_keyFrameData.Count - 1).size;
		}
		int frame2 = m_keyFrameData.get_Item(num).frame;
		int frame3 = m_keyFrameData.get_Item(num + 1).frame;
		MyVector3 size = m_keyFrameData.get_Item(num).size;
		MyVector3 size2 = m_keyFrameData.get_Item(num + 1).size;
		return MyVector3.Lerp(size, size2, (frame - frame2).ToFloat() / (frame3 - frame2).ToFloat());
	}

	public MyFloat GetCurrentAngle(int frame)
	{
		if (m_keyFrameData.Count == 1)
		{
			return m_keyFrameData.get_Item(0).angle;
		}
		int num = 0;
		for (int i = 0; i < m_keyFrameData.Count - 1; i++)
		{
			num = i;
			if (frame >= m_keyFrameData.get_Item(i).frame && frame < m_keyFrameData.get_Item(i + 1).frame)
			{
				break;
			}
		}
		if (frame >= m_keyFrameData.get_Item(m_keyFrameData.Count - 1).frame)
		{
			return m_keyFrameData.get_Item(m_keyFrameData.Count - 1).angle;
		}
		int frame2 = m_keyFrameData.get_Item(num).frame;
		int frame3 = m_keyFrameData.get_Item(num + 1).frame;
		MyFloat angle = m_keyFrameData.get_Item(num).angle;
		MyFloat angle2 = m_keyFrameData.get_Item(num + 1).angle;
		return MyMath.Lerp(angle, angle2, (frame - frame2).ToFloat() / (frame3 - frame2).ToFloat());
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entity = null;
		m_data = default;
		m_injectToTargetElementData = default;
		m_injectToOwnElementData = default;
		m_detectCount = 0;
		m_verticalFollowTarget = false;
		m_verticalAngleUpLimit = 0f;
		m_verticalAngleDownLimit = 0f;
		m_verticalTargetOffsetRotation = Quaternion.identity;
		m_enableCutGrass = false;
		m_cutGrassOption = default;
		m_targetSortData.Clear();
		m_targetElementRuntimeData?.Clear();
		m_ownElementRuntimeData?.Clear();
		m_enableElementOptimization = false;
	}
}
