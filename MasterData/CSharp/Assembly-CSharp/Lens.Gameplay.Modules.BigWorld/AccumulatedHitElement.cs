using Azur.Core.Collection;
using Azur.Core.MMap;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class AccumulatedHitElement : BaseElement
{
	private EntityHandle m_exectorEntity;

	private ConfigArray<UObjectId> m_elementData;

	private ConfigTAccumulatedHitElementParams realConfig;

	private ulong m_sourceId;

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		realConfig = param.ReadAs<ConfigTAccumulatedHitElementParams>();
		ParseBase(realConfig, source, verifyInfo);
		ConfigTAccumulatedHitElementParams configTAccumulatedHitElementParams = realConfig;
		m_elementData = configTAccumulatedHitElementParams.autoInjectElementDataList;
		isLasting = true;
	}

	protected override void OnInitTotalTime()
	{
		totalTime = CheckIsForever(realConfig.time) / 1000.ToFloat();
	}

	public override void SetExecutor(EntityHandle attacker, EntityHandle executor, EntityHandle source = null, EntityHandle creator = null)
	{
		base.SetExecutor(attacker, executor, source, creator);
		if (executor.entity is AliveEntity aliveEntity && aliveEntity.data.isMainControl)
		{
			m_exectorEntity = executor;
			aliveEntity.handler.onCommonDamageRecordHandler.Add(OnDamageRecord);
			if (source != null)
			{
				m_exectorEntity.GetEntity<AliveEntity>().data.hitRecordProperty.RemoveHitRecord((AliveData)source.entity.data, HitRecordProperty.EClearEventType.None);
				m_sourceId = m_exectorEntity.GetEntity<AliveEntity>().data.hitRecordProperty.SetSource(source, this);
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
		return true;
	}

	private void ExecuteInjectElements()
	{
		for (int i = 0; i < m_elementData.Count; i++)
		{
			IElement element = ParseChild(m_elementData[i]);
			element.SetExecutor(p_attacker, p_executor, p_attacker);
			element.Parse(ConfigUObjectTable.GetConfigObject(m_elementData[i]), new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
			element.snapshot = snapshot;
			element.snapshotKey = snapshotKey;
			element.inheritSnapshot = true;
			p_executor.entity.Execute(element);
		}
	}

	public override void Filtered()
	{
		base.Filtered();
		m_elementData = default;
	}

	private void OnDamageRecord(DamageRecord record)
	{
		if (source != null && source.IsValid())
		{
			m_exectorEntity.GetEntity<AliveEntity>().data.hitRecordProperty.AddHitRecord((AliveData)source.entity.data, (AliveData)attacker.entity.data, record.damage);
		}
	}

	protected override void OnReset_Internal()
	{
		base.OnReset_Internal();
		if (m_exectorEntity != null && m_exectorEntity.GetEntity<AliveEntity>().data.isMainControl)
		{
			m_exectorEntity.GetEntity<AliveEntity>().handler.onCommonDamageRecordHandler.Remove(OnDamageRecord);
			m_exectorEntity.GetEntity<AliveEntity>().data.hitRecordProperty.RemoveElement(m_sourceId);
			ExecuteInjectElements();
			m_elementData = default;
		}
		m_exectorEntity = null;
		totalTime = 0f;
		m_sourceId = 0uL;
		realConfig = default;
	}
}
