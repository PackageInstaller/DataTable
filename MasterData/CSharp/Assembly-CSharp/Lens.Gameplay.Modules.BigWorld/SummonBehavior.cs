using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Args;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SummonBehavior : SkillBehaviorBase
{
	private EntityHandle m_entity;

	private ConfigSummonBehaviorData m_data;

	private int m_summonUnitId;

	private ESummonedEntityType m_summonType;

	private ESummonPointType m_summonPointType;

	private ESummonPositionType m_summonPositionType;

	private ESummonInheritTargetType m_summonInheritTarget;

	private int m_summonLifeTime;

	private int m_summonCount;

	private int m_summonTotalMaxCount;

	private string m_effectPath;

	private List<Vector3> m_calSummonPoints = new List<Vector3>();

	private bool m_dieWithOwner;

	private bool m_dieWithOutBattle;

	private bool m_dieWitchChangeHero;

	private bool m_useFindPoint;

	private int m_dieOutMaxCountSkill;

	private int m_dieOutTimeSkill;

	private int m_dieWithChangeHeroSkill;

	private int m_dieWithOwnerSkill;

	private FindPointManager.FindPointResult m_result;

	private List<Vector3> m_summonPoints = new List<Vector3>(1);

	private List<MyVector3Int> m_attributeData = new List<MyVector3Int>(2);

	private Dictionary<int, AttrInfo> m_attribute = new Dictionary<int, AttrInfo>(1);

	private bool m_ground;

	private bool m_XAxisFreeze;

	private bool m_YAxisFreeze;

	private bool m_ZAxisFreeze;

	private MyVector3 m_rotOffset;

	private int m_entityId;

	private ESummonInheritType m_summonInheritType;

	private bool m_needSummonLevel;

	private int m_summonLevel;

	private float m_yOffset;

	private ESummonCountType m_summonCountType;

	private bool m_isCombo;

	private float m_capsuleHeight;

	private float m_capsuleRadius;

	private bool m_itemUseHpBar;

	private Vector3 m_itemHpBarOffset;

	private bool m_customDieEffect;

	private DeadStateArgs.EEffectStageType m_dieEffectStageType;

	private string m_dieEffectMediaPack;

	private int m_dieFadeDuration;

	private string m_dieStateName;

	private bool m_followOwnerControl;

	private int m_summonDelayTime;

	private Vector3 m_summonEffectOffset;

	private Vector3 m_summonEffectScale = Vector3.one;

	private bool isSkillBornShow;

	private Vector3 m_startPos;

	private Dictionary<int, BattlePropertyData> m_targetProperty = new Dictionary<int, BattlePropertyData>(256);

	public override string behaviorName { get; set; } = "SummonBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_data = data.ReadAs<ConfigSummonBehaviorData>();
		m_entityId = entity.entity.data.entityId;
		ConfigSummonBehaviorData data2 = m_data;
		m_summonUnitId = data2.summonUnitId;
		m_summonType = data2.summonEntityType;
		m_summonPointType = data2.summonPointType;
		m_summonPositionType = data2.summonPositionType;
		m_summonLifeTime = data2.summonLifeTime;
		m_summonCount = data2.summonCount;
		m_summonTotalMaxCount = data2.summonTotalMaxCount;
		m_dieWithOwner = data2.dieWithOwner;
		m_dieWithOutBattle = data2.dieWithOutBattle;
		m_dieWitchChangeHero = data2.dieWithChangeHero;
		m_dieOutTimeSkill = data2.dieOutTimeSkill;
		m_dieOutMaxCountSkill = data2.dieOutMaxCountSkill;
		m_dieWithChangeHeroSkill = data2.dieWithChangeHeroSkill;
		m_dieWithOwnerSkill = data2.dieWithOwnerSkill;
		m_useFindPoint = data2.useFindPoint;
		m_rotOffset = data2.rotOffset;
		m_ground = data2.ground;
		m_XAxisFreeze = data2.xAxisRotFreeze;
		m_YAxisFreeze = data2.yAxisRotFreeze;
		m_ZAxisFreeze = data2.zAxisRotFreeze;
		m_summonInheritType = data2.summonInheritType;
		m_summonInheritTarget = data2.summonInheritTargetType;
		m_summonCountType = data2.summonCountType;
		m_isCombo = data2.isCombo;
		m_capsuleHeight = data2.capsuleHeight;
		m_capsuleRadius = data2.capsuleRadius;
		m_followOwnerControl = data2.followOwnerControl;
		m_summonPoints.Clear();
		for (int i = 0; i < data2.spawnVector3s.Count; i++)
		{
			m_summonPoints.Add(data2.spawnVector3s[i]);
		}
		m_attributeData.Clear();
		for (int j = 0; j < data2.attributeData.Count; j++)
		{
			m_attributeData.Add(new MyVector3Int(data2.attributeData[j].x, data2.attributeData[j].y, data2.attributeData[j].z));
		}
		isSkillBornShow = data2.isSkillBornShow;
		m_needSummonLevel = data2.needSummonLevel;
		m_summonLevel = data2.summonLevel;
		m_yOffset = data2.yOffset;
		m_itemUseHpBar = data2.itemUseHpBar;
		m_itemHpBarOffset = data2.itemHpBarOffset;
		m_customDieEffect = data2.customDieEffect;
		m_dieEffectStageType = data2.dieEffectStageType;
		m_dieEffectMediaPack = data2.dieEffectMediaPack;
		m_dieFadeDuration = data2.dieFadeDuration;
		m_dieStateName = data2.dieStateName;
		m_summonDelayTime = data2.summonDelayTime;
		m_summonEffectOffset = data2.summonEffectOffset;
		m_summonEffectScale = ((data2.summonEffectScale == Vector3.zero) ? Vector3.one : data2.summonEffectScale);
	}

	public override void Start()
	{
		base.Start();
		m_attribute.Clear();
		GenerateAttribute();
		Vector3 summonPoint = GetSummonPoint();
		int skillID = ((ISkillBehavior)this).skillId;
		int cnt = m_summonCount;
		if (m_useFindPoint)
		{
			Vector3 colliderCenter = ((m_capsuleHeight > 0f) ? new Vector3(0f, m_capsuleHeight * 0.5f, 0f) : Vector3.up);
			float capsuleHeight = ((m_capsuleHeight > 0f) ? m_capsuleHeight : 2f);
			float capsuleRadius = ((m_capsuleRadius > 0f) ? m_capsuleRadius : 2f);
			FindPointCheckParam summonPosition = SkillUtility.GetSummonPosition(summonPoint, summonPoint, colliderCenter, capsuleHeight, capsuleRadius, EColliderDefinitionType.NormalMonster, 0.1f, 6);
			summonPosition.SetPlacePointIterationDelegate(OnPointIterationDelegate);
			summonPosition.SetCheckConnectivityInfo(summonPoint, EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall | EColliderDefinitionType.AirWall);
			if (m_ground)
			{
				summonPosition.SetCheckGroundInfo(10f);
			}
			m_result = FindPointManager.StartFindPoint(summonPosition);
			FindPointOnCompleted(m_result);
		}
		else
		{
			CheckMaxCount(skillID, ref cnt);
			EntityHandle lockTarget = GetLockTarget();
			SkillUtility.GetSummonPosition(m_entity.GetEntity<AliveEntity>().transform.rotation, summonPoint, m_summonPositionType, m_summonPoints, cnt, ref m_calSummonPoints, m_ground);
			for (int i = 0; i < m_calSummonPoints.Count; i++)
			{
				PlaySummonEffect(m_calSummonPoints.get_Item(i));
				CreateSummonEntity(m_calSummonPoints.get_Item(i), skillID, lockTarget);
			}
		}
	}

	private Vector3 OnPointIterationDelegate(FindPointCheckParam param, int iterationcount)
	{
		if (m_summonPoints.Count > iterationcount)
		{
			return GetSummonPoint() + m_entity.GetEntity<AliveEntity>().transform.rotation * m_summonPoints.get_Item(iterationcount);
		}
		int num = 60 * iterationcount;
		float x = 2f * Mathf.Sin((float)num * (MathF.PI / 180f));
		float y = 2f * Mathf.Cos((float)num * (MathF.PI / 180f));
		return Matrix4x4.TRS(GetSummonPoint(), m_entity.GetEntity<AliveEntity>().transform.rotation, Vector3.one).MultiplyPoint3x4(new Vector3(x, y, 0f));
	}

	private int GetCounterId()
	{
		int summonUnitId = ((ISkillBehavior)this).skillId;
		if (m_summonCountType == ESummonCountType.SummonId)
		{
			summonUnitId = m_summonUnitId;
		}
		else if (m_summonCountType == ESummonCountType.SummonTempData)
		{
			summonUnitId = m_summonUnitId;
		}
		return summonUnitId;
	}

	private Vector3 GetSummonPoint()
	{
		switch (m_summonPointType)
		{
		case ESummonPointType.SelfPoint:
			return m_entity.GetEntity<AliveEntity>().transform.position;
		case ESummonPointType.SelectedPoint:
			return m_entity.GetEntity<AliveEntity>().data.lockPosition;
		case ESummonPointType.SkillTargetPoint:
		{
			SkillProperty.Skill skill = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkill(((ISkillBehavior)this).skillId);
			if (skill.hasLockTarget)
			{
				return skill.lockTargetPosition;
			}
			return m_entity.GetEntity<AliveEntity>().data.lockPosition;
		}
		case ESummonPointType.MonsterGroupPoint:
			if (m_entity.GetData<AliveData>() is MonsterData { BelongGroup: not null } monsterData)
			{
				return monsterData.BelongGroup.GroupCenter;
			}
			return m_entity.GetEntity<AliveEntity>().transform.position;
		case ESummonPointType.RecordPosition:
		{
			if (m_entity.GetEntity<AliveEntity>().data.positionRecord.TryGetValue(m_data.recordPositionIndex, out var value))
			{
				return value.localPosition;
			}
			return m_entity.GetEntity<AliveEntity>().transform.position;
		}
		default:
			return Vector3.zero;
		}
	}

	private EntityHandle GetLockTarget()
	{
		EntityHandle result = null;
		if (m_summonInheritTarget == ESummonInheritTargetType.Target)
		{
			result = m_entity.GetEntity<AliveEntity>().data.lockTarget;
		}
		else if (m_summonInheritTarget == ESummonInheritTargetType.Source)
		{
			result = m_entity;
		}
		return result;
	}

	private void CheckMaxCount(int skillID, ref int cnt)
	{
		SummonProperty summonProperty = m_entity.GetEntity<AliveEntity>().data.summonProperty;
		int summonCount = summonProperty.GetSummonCount(GetCounterId(), m_summonCountType);
		if (m_summonCountType == ESummonCountType.SummonTempData)
		{
			if (cnt + summonCount >= m_summonTotalMaxCount)
			{
				cnt = Mathf.Max(m_summonTotalMaxCount - summonCount, 0);
			}
			return;
		}
		int num = cnt - (m_summonTotalMaxCount - summonCount);
		for (int i = 0; i < num; i++)
		{
			ulong andRemoveEarlyEntity = summonProperty.GetAndRemoveEarlyEntity(GetCounterId(), m_summonCountType);
			EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(andRemoveEarlyEntity);
			if (aliveEntityByUUID == null || !aliveEntityByUUID.IsValid())
			{
				Debug.LogError($"召唤物删除错误{andRemoveEarlyEntity}");
			}
			else
			{
				aliveEntityByUUID.GetData<AliveData>().summonProperty.summonAgent?.DieWithOutMaxCount();
			}
		}
	}

	private void CreateSummonEntity(Vector3 bornPos, int skillID, EntityHandle target)
	{
		if (m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkill(skillID) == null)
		{
			return;
		}
		int summonLevel = SummonPropertyCreateFactory.GetSummonLevel(m_summonInheritType, m_entity.GetEntity<AliveEntity>().data.level, skillID, needSummonLevel: true, m_entity);
		EntityManager.SummonInfo summonInfo = new EntityManager.SummonInfo
		{
			summonType = m_summonType,
			bornPos = bornPos,
			rotation = m_entity.GetEntity<AliveEntity>().transform.rotation,
			level = summonLevel,
			campType = m_entity.GetEntity<AliveEntity>().data.campType,
			summonInheritType = m_summonInheritType,
			summonCountType = m_summonCountType,
			summonUnitId = m_summonUnitId,
			skillId = skillID,
			skillTrackId = behaviorIndex,
			counterId = GetCounterId(),
			isSkillBornShow = isSkillBornShow,
			followOwnerControl = m_followOwnerControl
		};
		if (m_summonType == ESummonedEntityType.Item)
		{
			float x = (m_XAxisFreeze ? 0f : m_entity.GetEntity<AliveEntity>().transform.eulerAngles.x);
			float num = 0f;
			if (!m_YAxisFreeze)
			{
				num = m_entity.GetEntity<AliveEntity>().transform.eulerAngles.y;
				if (m_yOffset != 0f)
				{
					num += m_yOffset;
				}
			}
			float z = (m_ZAxisFreeze ? 0f : m_entity.GetEntity<AliveEntity>().transform.eulerAngles.z);
			Vector3 euler = new Vector3(x, num, z);
			summonInfo.rotation = Quaternion.Euler(euler);
		}
		if (m_summonDelayTime <= 0)
		{
			summonInfo.verifyInfo = CreateRelatedVerifyInfo();
			ServiceProxy.Instance.Get<BattleVerifyService>().LogSummonInfo(skillId, summonInfo.verifyInfo);
			SummonPropertyCreateFactory.BuildSummonBattleProperty(m_targetProperty, m_summonType, summonInfo.summonUnitId, summonLevel, m_attribute);
			EntityManager.CreateSummonEntity(summonInfo, m_entity, m_targetProperty, target);
		}
		else
		{
			Dictionary<int, BattlePropertyData> dictionary = new Dictionary<int, BattlePropertyData>();
			SummonPropertyCreateFactory.BuildSummonBattleProperty(dictionary, m_summonType, summonInfo.summonUnitId, summonLevel, m_attribute);
			summonInfo.verifyInfo = CreateRelatedVerifyInfo();
			EntityManager.DelayCreateSummonEntity(summonInfo, m_entity, dictionary, target, skillID, m_summonDelayTime);
		}
	}

	private void PlaySummonEffect(Vector3 summonPos)
	{
		if (string.IsNullOrEmpty(m_data.mediaPackName))
		{
			return;
		}
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(m_data.mediaPackName);
		if (mediaPack == null || string.IsNullOrEmpty(mediaPack.GetVfxPrefab(0)))
		{
			return;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs.id = EffectManager.GetEffectId();
		effectTransmitArgs.bindType = EEffectBindType.World;
		effectTransmitArgs.bindPoint = string.Empty;
		effectTransmitArgs.offset = summonPos + m_summonEffectOffset - entity.transform.position;
		effectTransmitArgs.euler = entity.transform.rotation.eulerAngles;
		effectTransmitArgs.rotateType = EEffectRotateType.Self;
		effectTransmitArgs.scale = ((m_summonEffectScale == Vector3.zero) ? Vector3.one : m_summonEffectScale);
		effectTransmitArgs.duration = ((mediaPack.vfxTime > 0) ? mediaPack.vfxTime : (-1));
		effectTransmitArgs.path = mediaPack.GetVfxPrefab(0);
		effectTransmitArgs.resourceId = effectTransmitArgs.path.GetHashCode();
		effectTransmitArgs.mediaPackName = m_data.mediaPackName;
		effectTransmitArgs.isFollowModelLayer = mediaPack.vfxHide;
		effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Skill, ((ISkillBehavior)this).skillId);
		entity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
	}

	private void FindPointOnCompleted(FindPointManager.FindPointResult obj)
	{
		EntityHandle lockTarget = GetLockTarget();
		CheckMaxCount(((ISkillBehavior)this).skillId, ref m_summonCount);
		Vector3 position = m_entity.GetEntity<AliveEntity>().transform.position;
		Vector3 vector = ((obj.status != FindPointManager.FindPointStatus.Succeed || IsBlockedByAirWall(position, obj.point)) ? ClampPointInsideAirWall(position, GetSummonPoint()) : obj.point);
		PlaySummonEffect(vector);
		CreateSummonEntity(vector, ((ISkillBehavior)this).skillId, lockTarget);
	}

	private bool IsBlockedByAirWall(Vector3 from, Vector3 to)
	{
		int num = LayerMask.NameToLayer("AirWall");
		if (num < 0)
		{
			return false;
		}
		Vector3 vector = to - from;
		float magnitude = vector.magnitude;
		if (magnitude < 0.01f)
		{
			return false;
		}
		return Physics.Raycast(from + Vector3.up, vector / magnitude, magnitude, 1 << num, QueryTriggerInteraction.Collide);
	}

	private Vector3 ClampPointInsideAirWall(Vector3 from, Vector3 target)
	{
		int num = LayerMask.NameToLayer("AirWall");
		if (num < 0)
		{
			return target;
		}
		Vector3 vector = target - from;
		float magnitude = vector.magnitude;
		if (magnitude < 0.01f)
		{
			return target;
		}
		if (!Physics.Raycast(from + Vector3.up, vector / magnitude, out var hitInfo, magnitude, 1 << num, QueryTriggerInteraction.Collide))
		{
			return target;
		}
		Vector3 result = from + vector / magnitude * Mathf.Max(hitInfo.distance - 0.5f, 0f);
		result.y = target.y;
		return result;
	}

	public void GenerateAttribute()
	{
		m_attribute.Clear();
		if (m_summonType == ESummonedEntityType.Item)
		{
			GenerateAllAttribute();
		}
		if (m_summonInheritType != ESummonInheritType.Attribute)
		{
			return;
		}
		for (int i = 0; i < m_attributeData.Count; i++)
		{
			int x = m_attributeData.get_Item(i).x;
			int y = m_attributeData.get_Item(i).y;
			int z = m_attributeData.get_Item(i).z;
			if (x == 1)
			{
				MyFloat myFloat = z.ToFloat() / 1000.ToFloat();
				m_attribute.set_Item(y, new AttrInfo
				{
					id = y,
					baseValue = myFloat,
					extraValue = 0f,
					percent = 0f
				});
			}
			else
			{
				float battlePropertyCurrentValue = m_entity.GetEntity<AliveEntity>().data.aliveProperty.GetBattlePropertyCurrentValue(y);
				float num = (float)z / 1000f;
				m_attribute.set_Item(y, new AttrInfo
				{
					id = y,
					baseValue = battlePropertyCurrentValue * num,
					extraValue = 0f,
					percent = 0f
				});
			}
		}
	}

	public void GenerateAllAttribute()
	{
		m_entity.GetEntity<AliveEntity>().data.aliveProperty.CollectBattleProperty(m_attribute);
	}

	public override void Update(int frame)
	{
		base.Update(frame);
	}

	public void UpdateTime(float deltaTime)
	{
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	public override void End()
	{
		base.End();
	}

	public override void OnReset()
	{
		base.OnReset();
		if (m_result.isValid)
		{
			FindPointManager.StopFindPoint(m_result);
		}
		m_entity = null;
		m_data = default;
	}
}
