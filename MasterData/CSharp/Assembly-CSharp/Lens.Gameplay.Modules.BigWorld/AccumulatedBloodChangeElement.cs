using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class AccumulatedBloodChangeElement : BaseElement
{
	private EntityHandle m_exectorEntity;

	private ConfigArray<UObjectId> m_elementData;

	private ulong m_sourceId;

	private TAccumulatedBloodChangeElementParams.ETriggerType m_triggerType;

	private int m_timeInterval;

	private int m_thresholdFormulaId;

	private TAccumulatedBloodChangeElementParams.InjectTargetType m_injectTargetType;

	private TAccumulatedBloodChangeElementParams.EAccumulateCamp m_accumulateCamp;

	private int m_protectDuration;

	private float m_accumulatedTime;

	private float m_protectAccumulatedTime;

	private ConfigTAccumulatedBloodChangeElementParams m_bloodChangeConfig;

	private List<EntityHandle> m_injectTargets = new List<EntityHandle>();

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		m_bloodChangeConfig = param.ReadAs<ConfigTAccumulatedBloodChangeElementParams>();
		ParseBase(m_bloodChangeConfig, source, verifyInfo);
		ConfigTAccumulatedBloodChangeElementParams bloodChangeConfig = m_bloodChangeConfig;
		m_elementData = bloodChangeConfig.autoInjectElementDataList;
		isLasting = true;
		m_thresholdFormulaId = bloodChangeConfig.thresholdFormulaId;
		m_triggerType = bloodChangeConfig.triggerType;
		m_timeInterval = bloodChangeConfig.timeInterval;
		m_injectTargetType = bloodChangeConfig.injectTargetType;
		m_accumulatedTime = 0f;
		m_protectDuration = bloodChangeConfig.protectDuration;
		m_protectAccumulatedTime = m_protectDuration;
	}

	protected override void OnInitTotalTime()
	{
		totalTime = CheckIsForever(m_bloodChangeConfig.time) / 1000.ToFloat();
	}

	private bool CheckIsInProtect()
	{
		if (m_protectDuration > 0)
		{
			float num = (float)m_protectDuration * 0.001f;
			if (m_protectAccumulatedTime < num)
			{
				return true;
			}
		}
		return false;
	}

	public override void SetExecutor(EntityHandle attacker, EntityHandle executor, EntityHandle source = null, EntityHandle creator = null)
	{
		base.SetExecutor(attacker, executor, source, creator);
		if (executor.entity is AliveEntity aliveEntity && aliveEntity.data.isMainControl)
		{
			m_exectorEntity = executor;
			aliveEntity.handler.onCommonDamageRecordHandler.Add(OnHpChange);
		}
	}

	private void OnHpChange(DamageRecord obj)
	{
		AliveData aliveData = obj.attacker?.GetData<AliveData>();
		if (aliveData == null || obj.RealDamage == 0f)
		{
			return;
		}
		ECampType campType = m_exectorEntity.GetData<AliveData>().campType;
		if ((m_accumulateCamp != TAccumulatedBloodChangeElementParams.EAccumulateCamp.Enemy || aliveData.campType != campType) && (m_accumulateCamp != TAccumulatedBloodChangeElementParams.EAccumulateCamp.Self || aliveData.campType == campType) && !CheckIsInProtect())
		{
			m_exectorEntity.GetEntity<AliveEntity>().data.bloodDecayRecordProperty.AddBloodDecay(elementConfigId, obj.RealDamage);
			if (DPSRecordManager.outputConsole)
			{
				string text = ((m_exectorEntity.IsValid() && m_exectorEntity.GetEntity<AliveEntity>().data.transform != null) ? m_exectorEntity.GetEntity<AliveEntity>().data.transform.name : "Unknown");
				string text2 = ((aliveData.transform != null) ? aliveData.transform.name : "Unknown");
				int num = (m_exectorEntity.IsValid() ? m_exectorEntity.GetEntity<AliveEntity>().data.entityId : 0);
				_ = "[AddBloodDecay] Entity: " + text + "(ID:" + num + "), ElementId: " + elementConfigId + ", AddDamage: " + obj.damage + ", Attacker: " + text2 + " , NowCount =" + m_exectorEntity.GetEntity<AliveEntity>().data.bloodDecayRecordProperty.GetBloodDecayCount(elementConfigId);
			}
			if (m_triggerType == TAccumulatedBloodChangeElementParams.ETriggerType.Threshold)
			{
				CheckThresholdAndTrigger();
			}
		}
	}

	private void CheckThresholdAndTrigger()
	{
		float num = BattleConfigManager.elementFormulaConfig.GetId(m_thresholdFormulaId).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		if (m_exectorEntity.GetEntity<AliveEntity>().data.bloodDecayRecordProperty.GetBloodDecayCount(elementConfigId) >= num)
		{
			ExecuteInjectElements();
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (CheckIsInProtect())
		{
			if (m_protectDuration > 0)
			{
				m_protectAccumulatedTime += deltaTime;
			}
		}
		else if (m_triggerType == TAccumulatedBloodChangeElementParams.ETriggerType.TimeInterval && m_timeInterval > 0)
		{
			m_accumulatedTime += deltaTime;
			float num = (float)m_timeInterval * 0.001f;
			if (m_accumulatedTime >= num)
			{
				m_accumulatedTime = 0f;
				ExecuteInjectElements();
			}
		}
	}

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		float num = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[0]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		if ((float)BuffService.RandomRange(this, 0, 10000) > num * 10000f)
		{
			free = true;
			return false;
		}
		if (m_exectorEntity != null && m_exectorEntity.IsValid())
		{
			AliveData data = m_exectorEntity.GetEntity<AliveEntity>().data;
			if (data != null && data.bloodDecayRecordProperty != null)
			{
				if (DPSRecordManager.outputConsole)
				{
					float bloodDecayCount = data.bloodDecayRecordProperty.GetBloodDecayCount(elementConfigId);
					string text = ((m_exectorEntity.IsValid() && m_exectorEntity.GetEntity<AliveEntity>().data.transform != null) ? m_exectorEntity.GetEntity<AliveEntity>().data.transform.name : "Unknown");
					int num2 = (m_exectorEntity.IsValid() ? m_exectorEntity.GetEntity<AliveEntity>().data.entityId : 0);
					_ = "[InitBloodDecay(Reset)] Entity: " + text + "(ID:" + num2 + "), ElementId: " + elementConfigId + ", Reset OldValue： " + bloodDecayCount;
				}
				data.bloodDecayRecordProperty.AddOrUpdateBloodDecayRecord(this);
			}
		}
		return true;
	}

	private void ExecuteInjectElements()
	{
		if (CheckIsInProtect())
		{
			return;
		}
		InsertInjectTargets();
		foreach (EntityHandle injectTarget in m_injectTargets)
		{
			for (int i = 0; i < m_elementData.Count; i++)
			{
				IElement element = ParseChild(m_elementData[i]);
				element.SetExecutor(p_attacker, injectTarget, p_source);
				element.Parse(ConfigUObjectTable.GetConfigObject(m_elementData[i]), new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
				element.snapshot = snapshot;
				element.snapshotKey = snapshotKey;
				element.inheritSnapshot = true;
				injectTarget.entity.Execute(element);
			}
		}
		if (m_protectDuration > 0)
		{
			m_protectAccumulatedTime = 0f;
		}
	}

	private void InsertInjectTargets()
	{
		m_injectTargets.Clear();
		ECampType campType = executor.entity.data.campType;
		switch (m_injectTargetType)
		{
		case TAccumulatedBloodChangeElementParams.InjectTargetType.Self:
			if (m_exectorEntity.IsValid())
			{
				m_injectTargets.Add(m_exectorEntity);
			}
			break;
		case TAccumulatedBloodChangeElementParams.InjectTargetType.ControllingHero:
			if (EntityManager.ControllingEntity.IsValid())
			{
				m_injectTargets.Add(EntityManager.ControllingEntity);
			}
			break;
		case TAccumulatedBloodChangeElementParams.InjectTargetType.AllHero:
		{
			foreach (EntityHandle allHero in EntityManager.GetAllHeroes())
			{
				AliveEntity entity3 = allHero.GetEntity<AliveEntity>();
				if (entity3.isAlive && entity3.data.isMainControl)
				{
					m_injectTargets.Add(allHero);
				}
			}
			break;
		}
		case TAccumulatedBloodChangeElementParams.InjectTargetType.AllyHero:
		{
			foreach (EntityHandle allHero2 in EntityManager.GetAllHeroes())
			{
				if (allHero2.GetEntity<AliveEntity>().isAlive)
				{
					m_injectTargets.Add(allHero2);
				}
			}
			break;
		}
		case TAccumulatedBloodChangeElementParams.InjectTargetType.AllPet:
		{
			foreach (EntityHandle allPet in EntityManager.GetAllPets())
			{
				AliveEntity entity = allPet.GetEntity<AliveEntity>();
				if (entity.isAlive && entity.data.isMainControl)
				{
					m_injectTargets.Add(allPet);
				}
			}
			List<EntityHandle> list = new List<EntityHandle>();
			switch (campType)
			{
			case ECampType.Blue:
				EntityManager.GetKiBoList(ECampTypeFilter.Blue, list);
				break;
			case ECampType.Red:
				EntityManager.GetKiBoList(ECampTypeFilter.Red, list);
				break;
			}
			{
				foreach (EntityHandle item in list)
				{
					AliveEntity entity2 = item.GetEntity<AliveEntity>();
					if (entity2.isAlive && entity2.data.isMainControl)
					{
						m_injectTargets.Add(item);
					}
				}
				break;
			}
		}
		case TAccumulatedBloodChangeElementParams.InjectTargetType.Player:
			switch (campType)
			{
			case ECampType.Blue:
			{
				KiBoFieldEntity kiBoFieldEntity2 = BattleManager.kiBoFieldEntity?.GetEntity<KiBoFieldEntity>();
				if (kiBoFieldEntity2 != null && kiBoFieldEntity2.IsValid())
				{
					m_injectTargets.Add(kiBoFieldEntity2.data.bluePlayer);
				}
				break;
			}
			case ECampType.Red:
			{
				KiBoFieldEntity kiBoFieldEntity = BattleManager.kiBoFieldEntity?.GetEntity<KiBoFieldEntity>();
				if (kiBoFieldEntity != null && kiBoFieldEntity.IsValid())
				{
					m_injectTargets.Add(kiBoFieldEntity.data.redPlayer);
				}
				break;
			}
			default:
				m_injectTargets.Add(EntityManager.MainPlayer);
				break;
			}
			break;
		case TAccumulatedBloodChangeElementParams.InjectTargetType.AllEnemies:
		{
			ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(executor.entity.data.campType, ETargetType.Enemy);
			{
				foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
				{
					if (allEntity?.entity is AliveEntity aliveEntity && ((uint)targetCampType & (uint)(1 << (int)aliveEntity.data.campType)) != 0 && aliveEntity.data.transform.gameObject.activeInHierarchy)
					{
						m_injectTargets.Add(allEntity);
					}
				}
				break;
			}
		}
		}
	}

	public override void Filtered()
	{
		base.Filtered();
		m_elementData = default;
	}

	protected override void OnReset_Internal()
	{
		base.OnReset_Internal();
		if (m_exectorEntity != null && m_exectorEntity.GetEntity<AliveEntity>().data.isMainControl)
		{
			m_exectorEntity.GetEntity<AliveEntity>().handler.onCommonDamageRecordHandler.Remove(OnHpChange);
			BloodDecayRecordProperty bloodDecayRecordProperty = m_exectorEntity?.GetEntity<AliveEntity>()?.data.bloodDecayRecordProperty;
			if (bloodDecayRecordProperty != null)
			{
				ulong elementUniqueIdById = bloodDecayRecordProperty.GetElementUniqueIdById(elementConfigId);
				if (uniqueId == elementUniqueIdById)
				{
					m_exectorEntity.GetEntity<AliveEntity>().data.bloodDecayRecordProperty.RemoveBloodDecayRecord(elementId);
				}
			}
			m_elementData = default;
		}
		m_exectorEntity = null;
		totalTime = 0f;
		m_sourceId = 0uL;
		m_accumulatedTime = 0f;
		m_protectDuration = 0;
		m_protectAccumulatedTime = 0f;
	}
}
