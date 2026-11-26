using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class SummonElement : BaseElement
{
	private enum SummonPointType
	{
		Self,
		Source,
		Target,
		Creator
	}

	private int m_summonUnitId;

	private ESummonedEntityType m_summonType;

	private ESummonPropertyType m_summonPropertyType;

	private int m_summonLifeTime;

	private int m_summonCount;

	private int m_summonTotalMaxCount;

	private bool m_dieWithOwner;

	private bool m_dieWithOutBattle;

	private bool m_dieWitchChangeHero;

	private bool m_useFindPoint;

	private bool m_isCombo;

	private bool m_isGetTargetList;

	private int m_summonDieTime;

	private int m_dieWithChangeHeroSkill;

	private int m_dieWithOwnerSkill;

	private FindPointManager.FindPointResult m_result;

	private int m_dieOutMaxCountSkill;

	private int m_dieOutTimeSkill;

	private List<Vector3> m_summonPoints = new List<Vector3>(1);

	private string m_effectPath = string.Empty;

	private string m_summonEffectMediaPack = string.Empty;

	private Dictionary<int, AttrInfo> m_attribute = new Dictionary<int, AttrInfo>(1);

	private List<Vector3Int> m_attributeData = new List<Vector3Int>(1);

	private List<Vector3> m_calSummonPoints = new List<Vector3>();

	private List<Vector3> m_tempCalculatedSummonPoints = new List<Vector3>();

	private SummonPointType m_summonPointType;

	private ESummonPositionType m_summonPositionType;

	private ESummonInheritType m_summonInheritType;

	private ESummonInheritTargetType m_summonInheritTarget = ESummonInheritTargetType.Target;

	private MyVector3 m_rotOffset;

	private ESummonCountType m_summonCountType;

	private List<Vector3> m_summonPointsFromOtherPos = new List<Vector3>();

	private List<Quaternion> m_summonPointsFromOtherRot = new List<Quaternion>();

	private bool m_ground;

	private float m_capsuleHeight;

	private float m_capsuleRadius;

	private bool m_itemUseHpBar;

	private Vector3 m_itemHpBarOffset;

	private bool m_isSkillBornShow;

	private bool m_followOwnerControl;

	private bool m_useBulletRot;

	private int m_summonDelayTime;

	private Vector3 m_summonEffectOffset;

	private Vector3 m_summonEffectScale = Vector3.one;

	private Dictionary<int, BattlePropertyData> m_targetProperty = new Dictionary<int, BattlePropertyData>(256);

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		ElementFormulaData elementFormulaConfig = BattleConfigManager.elementFormulaConfig;
		if (baseIntParams[0] <= 0)
		{
			return true;
		}
		float num = elementFormulaConfig.GetId(baseIntParams[0]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		if ((float)BuffService.RandomRange(this, 0, 10000) > num * 10000f)
		{
			free = true;
			return false;
		}
		return true;
	}

	public override void Execute()
	{
		m_calSummonPoints.Clear();
		Vector3 summonPoint = GetSummonPoint(out var targetRot);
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
			return;
		}
		EntityHandle summonOwnerEntity = GetSummonOwnerEntity();
		int cnt = m_summonCount;
		if (m_summonPointsFromOtherPos.Count > 0 || m_summonPointsFromOtherPos.Count > m_summonCount)
		{
			cnt = m_summonPointsFromOtherPos.Count;
		}
		int skillID = skillId;
		CheckMaxCount(summonOwnerEntity, ref cnt);
		if (m_isGetTargetList)
		{
			if (m_summonPointsFromOtherPos.Count > 0 && cnt > 0)
			{
				ProcessSummonPositions(cnt);
			}
		}
		else
		{
			SkillUtility.GetSummonPosition(targetRot, summonPoint, m_summonPositionType, m_summonPoints, cnt, ref m_calSummonPoints);
		}
		for (int i = 0; i < m_calSummonPoints.Count; i++)
		{
			PlaySummonEffect(m_calSummonPoints.get_Item(i), targetRot);
			CreateSummonEntity(summonOwnerEntity, m_calSummonPoints.get_Item(i), skillID, GetLockTarget());
		}
	}

	private Vector3 OnPointIterationDelegate(FindPointCheckParam param, int iterationcount)
	{
		Vector3 summonPoint = GetSummonPoint(out var targetRot);
		if (m_summonPoints.Count > iterationcount)
		{
			return summonPoint + targetRot * m_summonPoints.get_Item(iterationcount);
		}
		int num = 60 * iterationcount;
		float x = 2f * Mathf.Sin((float)num * (MathF.PI / 180f));
		float y = 2f * Mathf.Cos((float)num * (MathF.PI / 180f));
		return Matrix4x4.TRS(summonPoint, targetRot, Vector3.one).MultiplyPoint3x4(new Vector3(x, y, 0f));
	}

	private Vector3 GetSummonPoint(out Quaternion targetRot)
	{
		Vector3 vector = Vector3.zero;
		targetRot = Quaternion.identity;
		if (m_summonPointType == SummonPointType.Self)
		{
			if (p_attacker != null)
			{
				vector = p_attacker.entity.transform.position;
				targetRot = p_attacker.entity.transform.rotation;
			}
		}
		else if (m_summonPointType == SummonPointType.Source)
		{
			if (p_source != null)
			{
				vector = p_source.entity.transform.position;
				targetRot = p_source.entity.transform.rotation;
			}
		}
		else if (m_summonPointType == SummonPointType.Target)
		{
			vector = p_executor.entity.transform.position;
			targetRot = p_executor.entity.transform.rotation;
		}
		else if (m_summonPointType == SummonPointType.Creator && p_creator != null)
		{
			vector = p_creator.entity.transform.position;
			targetRot = p_creator.entity.transform.rotation;
		}
		if (m_ground)
		{
			float groundHeight = PhysicalUtility.GetGroundHeight(vector);
			vector.y = groundHeight;
		}
		return vector;
	}

	private EntityHandle GetLockTarget()
	{
		EntityHandle result = null;
		if (m_summonInheritTarget == ESummonInheritTargetType.Target)
		{
			result = p_executor;
		}
		else if (m_summonInheritTarget == ESummonInheritTargetType.Source)
		{
			result = p_source;
		}
		else if (m_summonInheritTarget == ESummonInheritTargetType.Self)
		{
			result = p_attacker;
		}
		return result;
	}

	private EntityHandle GetSummonOwnerEntity()
	{
		EntityHandle entityHandle = p_attacker;
		if (m_summonPropertyType == ESummonPropertyType.ElementExecute)
		{
			entityHandle = p_executor;
		}
		else if (m_summonPropertyType == ESummonPropertyType.ElementSource)
		{
			entityHandle = p_source;
		}
		GenerateAttribute(entityHandle);
		return entityHandle;
	}

	private int GetCounterId()
	{
		int summonUnitId = skillId;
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

	private void CheckMaxCount(EntityHandle handle, ref int cnt)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		int summonCount = entity.data.summonProperty.GetSummonCount(GetCounterId(), m_summonCountType);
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
			ulong andRemoveEarlyEntity = entity.data.summonProperty.GetAndRemoveEarlyEntity(GetCounterId(), m_summonCountType);
			if (Macro.IsBattleSimulator && EntityManager.GetAliveEntityByUUID(andRemoveEarlyEntity)?.entity is AliveEntity aliveEntity)
			{
				aliveEntity.data.summonProperty.summonAgent?.DieWithOutMaxCount();
			}
		}
	}

	private void FindPointOnCompleted(FindPointManager.FindPointResult obj)
	{
		EntityHandle summonOwnerEntity = GetSummonOwnerEntity();
		int cnt = m_summonCount;
		int skillID = skillId;
		CheckMaxCount(summonOwnerEntity, ref cnt);
		if (obj.status == FindPointManager.FindPointStatus.Succeed)
		{
			PlaySummonEffect(obj.point, Quaternion.identity);
			CreateSummonEntity(summonOwnerEntity, obj.point, skillID, GetLockTarget());
		}
		else
		{
			Vector3 summonPoint = GetSummonPoint(out var targetRot);
			PlaySummonEffect(summonPoint, targetRot);
			CreateSummonEntity(summonOwnerEntity, summonPoint, ((ISkillBehavior)this).skillId, GetLockTarget());
		}
	}

	private void ProcessSummonPositions(int cnt)
	{
		m_tempCalculatedSummonPoints.Clear();
		for (int i = 0; i < cnt; i++)
		{
			SkillUtility.GetSummonPosition(m_summonPointsFromOtherRot.get_Item(i), m_summonPointsFromOtherPos.get_Item(i), m_summonPositionType, m_summonPoints, cnt, ref m_calSummonPoints, m_ground);
			m_tempCalculatedSummonPoints.Add(m_calSummonPoints.get_Item(0));
		}
		m_calSummonPoints.Clear();
		m_calSummonPoints.AddRange(m_tempCalculatedSummonPoints);
		m_tempCalculatedSummonPoints.Clear();
		ClearPosTargetData();
	}

	private void CreateSummonEntity(EntityHandle handle, Vector3 bornPos, int skillID, EntityHandle target)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		(p_source.entity as AliveEntity)?.data.skillProperty.GetSkill(skillId);
		int summonLevel = SummonPropertyCreateFactory.GetSummonLevel(m_summonInheritType, entity.data.level, skillID, needSummonLevel: true, handle);
		EntityManager.SummonInfo summonInfo = default;
		summonInfo.summonType = m_summonType;
		summonInfo.bornPos = bornPos;
		summonInfo.level = summonLevel;
		summonInfo.campType = entity.data.campType;
		summonInfo.summonInheritType = m_summonInheritType;
		summonInfo.summonCountType = m_summonCountType;
		summonInfo.summonUnitId = m_summonUnitId;
		summonInfo.skillId = skillID;
		summonInfo.counterId = GetCounterId();
		summonInfo.followOwnerControl = (summonInfo.isSkillBornShow = false);
		summonInfo.followOwnerControl = m_followOwnerControl;
		summonInfo.rotation = entity.data.transform.rotation;
		if (m_summonPointType == SummonPointType.Creator && m_useBulletRot && p_creator != null && p_creator.IsValid())
		{
			summonInfo.rotation = p_creator.entity.transform.rotation;
		}
		SummonPropertyCreateFactory.BuildSummonBattleProperty(m_targetProperty, m_summonType, summonInfo.summonUnitId, summonLevel, m_attribute);
		if (m_summonDelayTime <= 0)
		{
			summonInfo.verifyInfo = CreateRelatedVerifyInfo(refresh: true);
			summonInfo.elementId = elementId;
			EntityManager.CreateSummonEntity(summonInfo, handle, m_targetProperty, target);
		}
		else
		{
			Dictionary<int, BattlePropertyData> dictionary = new Dictionary<int, BattlePropertyData>();
			SummonPropertyCreateFactory.BuildSummonBattleProperty(dictionary, m_summonType, summonInfo.summonUnitId, summonLevel, m_attribute);
			summonInfo.verifyInfo = CreateRelatedVerifyInfo(refresh: true);
			summonInfo.elementId = elementId;
			EntityManager.DelayCreateSummonEntity(summonInfo, handle, dictionary, target, skillID, m_summonDelayTime);
		}
	}

	private void PlaySummonEffect(Vector3 summonPos, Quaternion summonRot)
	{
		AliveEntity aliveEntity = GetSummonOwnerEntity()?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		Vector3 offset = summonPos + m_summonEffectOffset - aliveEntity.transform.position;
		Vector3 scale = ((m_summonEffectScale == Vector3.zero) ? Vector3.one : m_summonEffectScale);
		TDMediaPack tDMediaPack = (string.IsNullOrEmpty(m_summonEffectMediaPack) ? default(TDMediaPack) : TDMediaPackTable.GetMediaPack(m_summonEffectMediaPack));
		if (tDMediaPack != null && !string.IsNullOrEmpty(tDMediaPack.GetVfxPrefab(0)))
		{
			using (EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>())
			{
				effectTransmitArgs.id = EffectManager.GetEffectId();
				effectTransmitArgs.bindType = EEffectBindType.World;
				effectTransmitArgs.bindPoint = string.Empty;
				effectTransmitArgs.offset = offset;
				effectTransmitArgs.euler = summonRot.eulerAngles;
				effectTransmitArgs.rotateType = EEffectRotateType.Self;
				effectTransmitArgs.scale = scale;
				effectTransmitArgs.duration = ((tDMediaPack.vfxTime > 0) ? tDMediaPack.vfxTime : (-1));
				effectTransmitArgs.path = tDMediaPack.GetVfxPrefab(0);
				effectTransmitArgs.resourceId = effectTransmitArgs.path.GetHashCode();
				effectTransmitArgs.mediaPackName = m_summonEffectMediaPack;
				effectTransmitArgs.isFollowModelLayer = tDMediaPack.vfxHide;
				effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Skill, skillId);
				aliveEntity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
				return;
			}
		}
		if (string.IsNullOrEmpty(m_effectPath))
		{
			return;
		}
		using EffectTransmitArgs effectTransmitArgs2 = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs2.id = EffectManager.GetEffectId();
		effectTransmitArgs2.bindType = EEffectBindType.World;
		effectTransmitArgs2.offset = offset;
		effectTransmitArgs2.euler = summonRot.eulerAngles;
		effectTransmitArgs2.rotateType = EEffectRotateType.Self;
		effectTransmitArgs2.scale = scale;
		effectTransmitArgs2.duration = -1;
		effectTransmitArgs2.path = m_effectPath;
		effectTransmitArgs2.resourceId = m_effectPath.GetHashCode();
		effectTransmitArgs2.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Skill, skillId);
		aliveEntity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs2);
	}

	private void GenerateAllAttribute(AliveData summonOwnerData)
	{
		summonOwnerData.aliveProperty.CollectBattleProperty(m_attribute);
	}

	private void AddPosTargetPos(Vector3 pos, Quaternion rot)
	{
		m_summonPointsFromOtherPos.Add(pos);
		m_summonPointsFromOtherRot.Add(rot);
	}

	public void SetOnePosTargetDataFromTarget(EntityHandle target)
	{
		if (m_isGetTargetList && target != null)
		{
			ClearPosTargetData();
			if (target != null && target.entity != null && target.entity.transform != null)
			{
				Vector3 position = target.entity.transform.position;
				Quaternion rotation = target.entity.transform.rotation;
				AddPosTargetPos(position, rotation);
			}
		}
	}

	public void SetPosTargetDataFromTargets(List<EntityHandle> targets)
	{
		if (!m_isGetTargetList || targets == null || targets.Count == 0)
		{
			return;
		}
		ClearPosTargetData();
		foreach (EntityHandle target in targets)
		{
			if (target != null && target.entity != null && target.entity.transform != null)
			{
				Vector3 position = target.entity.transform.position;
				Quaternion rotation = target.entity.transform.rotation;
				AddPosTargetPos(position, rotation);
			}
		}
	}

	private void ClearPosTargetData()
	{
		m_summonPointsFromOtherPos.Clear();
		m_summonPointsFromOtherRot.Clear();
	}

	public void GenerateAttribute(EntityHandle summonOwner)
	{
		AliveData aliveData = summonOwner.entity.data as AliveData;
		m_attribute.Clear();
		if (m_summonInheritType != ESummonInheritType.Attribute || aliveData == null)
		{
			return;
		}
		if (m_summonType == ESummonedEntityType.Item)
		{
			GenerateAllAttribute(aliveData);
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
				float battlePropertyCurrentValue = aliveData.aliveProperty.GetBattlePropertyCurrentValue(y);
				MyFloat myFloat2 = z.ToFloat() / 1000.ToFloat();
				m_attribute.set_Item(y, new AttrInfo
				{
					id = y,
					baseValue = battlePropertyCurrentValue * myFloat2,
					extraValue = 0f,
					percent = 0f
				});
			}
		}
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		ConfigTSummonElementParams configTSummonElementParams = param.ReadAs<ConfigTSummonElementParams>();
		ParseBase(configTSummonElementParams, source, verifyInfo);
		ConfigTSummonElementParams value = configTSummonElementParams;
		if (!(value == null))
		{
			m_summonCountType = value.summonCountType;
			m_summonLifeTime = value.summonLifeTime;
			m_summonType = value.summonType;
			m_summonPropertyType = value.summonPropertyType;
			m_dieWithOwner = value.dieWithOwner;
			m_dieWithOutBattle = value.dieWithOutBattle;
			m_dieWitchChangeHero = value.dieWithChangeHero;
			m_dieOutTimeSkill = value.dieOutTimeSkill;
			m_dieOutMaxCountSkill = value.dieOutMaxCountSkill;
			m_dieWithChangeHeroSkill = value.dieWithChangeHeroSkill;
			m_dieWithOwnerSkill = value.dieWithOwnerSkill;
			m_useFindPoint = value.useFindPoint;
			m_isCombo = value.isCombo;
			m_isGetTargetList = value.isGetTargetList;
			m_summonCount = value.summonCount;
			m_summonTotalMaxCount = value.summonTotalMaxCount;
			m_summonUnitId = value.summonUnitId;
			m_summonInheritType = value.summonInheritType;
			m_effectPath = value.effect;
			m_summonEffectMediaPack = value.summonEffectMediaPack;
			m_rotOffset = value.rotOffset;
			m_followOwnerControl = value.followOwnerControl;
			m_summonPositionType = value.summonPositionType;
			m_summonPointType = (SummonPointType)value.summonPointType;
			m_useBulletRot = value.useBulletRot;
			m_ground = value.ground;
			m_summonInheritTarget = value.summonInheritTargetType;
			m_attributeData.Clear();
			m_summonPoints.Clear();
			for (int i = 0; i < value.attributeData.Count; i++)
			{
				m_attributeData.Add(value.attributeData[i]);
			}
			for (int j = 0; j < value.summonPoints.Count; j++)
			{
				m_summonPoints.Add(value.summonPoints[j]);
			}
			m_capsuleHeight = value.capsuleHeight;
			m_capsuleRadius = value.capsuleRadius;
			m_itemUseHpBar = value.itemUseHpBar;
			m_itemHpBarOffset = value.itemHpBarOffset;
			m_isSkillBornShow = value.isSkillBornShow;
			m_summonDelayTime = value.summonDelayTime;
			m_summonEffectOffset = value.summonEffectOffset;
			m_summonEffectScale = ((value.summonEffectScale == Vector3.zero) ? Vector3.one : value.summonEffectScale);
		}
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		SummonElement summonElement = element as SummonElement;
		summonElement.m_summonLifeTime = m_summonLifeTime;
		summonElement.m_summonType = m_summonType;
		summonElement.m_dieWithOwner = m_dieWithOwner;
		summonElement.m_summonCount = m_summonCount;
		summonElement.m_summonTotalMaxCount = m_summonTotalMaxCount;
		summonElement.m_summonUnitId = m_summonUnitId;
		summonElement.m_effectPath = m_effectPath;
		summonElement.m_summonEffectMediaPack = m_summonEffectMediaPack;
		summonElement.m_rotOffset = m_rotOffset;
		summonElement.m_summonPositionType = m_summonPositionType;
		summonElement.m_summonPointType = m_summonPointType;
		summonElement.m_ground = m_ground;
		summonElement.m_summonInheritType = m_summonInheritType;
		summonElement.m_summonPoints.Clear();
		summonElement.m_attributeData.Clear();
		summonElement.m_isCombo = m_isCombo;
		summonElement.m_summonInheritTarget = m_summonInheritTarget;
		summonElement.m_useBulletRot = m_useBulletRot;
		for (int i = 0; i < m_attributeData.Count; i++)
		{
			summonElement.m_attributeData.Add(m_attributeData.get_Item(i));
		}
		for (int j = 0; j < m_summonPoints.Count; j++)
		{
			summonElement.m_summonPoints.Add(m_summonPoints.get_Item(j));
		}
		summonElement.m_capsuleHeight = m_capsuleHeight;
		summonElement.m_capsuleRadius = m_capsuleRadius;
		summonElement.m_summonPointsFromOtherPos = m_summonPointsFromOtherPos;
		summonElement.m_summonDelayTime = m_summonDelayTime;
		summonElement.m_summonEffectOffset = m_summonEffectOffset;
		summonElement.m_summonEffectScale = m_summonEffectScale;
	}

	protected override void OnReset_Internal()
	{
		if (m_result.isValid)
		{
			FindPointManager.StopFindPoint(m_result);
		}
		m_effectPath = string.Empty;
		m_summonEffectMediaPack = string.Empty;
		m_useBulletRot = false;
	}
}
