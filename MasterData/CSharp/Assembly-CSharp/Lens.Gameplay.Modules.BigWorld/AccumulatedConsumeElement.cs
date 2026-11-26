using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.World.Tools;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class AccumulatedConsumeElement : BaseElement
{
	private int m_time;

	private EEntityElementalType m_filterElementTypes = EEntityElementalType.None;

	private bool m_recordByElementType;

	private EEntityType allowEntityType;

	private new EElementClearType clearType;

	private Dictionary<ulong, IElement> m_monitoredElements = new Dictionary<ulong, IElement>();

	private int amountCount;

	private EntityHandle recoderPlayerEntity;

	private List<TAccumulatedConsumeElementParams.EConsumeEClearType> m_consumeEClearTypes;

	private IElement childElement;

	private List<EntityHandle> targetList = new List<EntityHandle>(4);

	private TAccumulatedConsumeElementParams.EAccumulatedCountType countType;

	private bool isConsumeCount;

	private EElementTriggerConditionType countConditionType;

	private ConfigArray<ConfigAccumulatedConsumeCondition> countConditionList;

	private int consumeCount;

	private EElementTriggerConditionType conditionWithCount;

	private EElementTriggerConditionType effectConditionType;

	private ConfigArray<ConfigAccumulatedConsumeCondition> effectConditionList;

	private ConfigArray<ConfigConsumeElementEffect> effectList;

	private ElementTriggerDataBase baseTriggerData = new ElementTriggerDataBase();

	private int inheritEffectCount;

	private ConfigTAccumulatedConsumeElementParams realConfig;

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		realConfig = param.ReadAs<ConfigTAccumulatedConsumeElementParams>();
		ParseBase(realConfig, source, verifyInfo);
		ConfigTAccumulatedConsumeElementParams configTAccumulatedConsumeElementParams = realConfig;
		m_time = configTAccumulatedConsumeElementParams.time;
		if (m_time == -1)
		{
			forever = true;
		}
		countType = configTAccumulatedConsumeElementParams.countType;
		m_filterElementTypes = configTAccumulatedConsumeElementParams.recorderDamageElementalType;
		m_recordByElementType = configTAccumulatedConsumeElementParams.recordByElementType;
		allowEntityType = configTAccumulatedConsumeElementParams.allowEntityType;
		m_consumeEClearTypes = configTAccumulatedConsumeElementParams.clearTypes.AsList();
		amountCount = 0;
		isLasting = true;
		countConditionType = configTAccumulatedConsumeElementParams.countConditionType;
		countConditionList = configTAccumulatedConsumeElementParams.countConditionList;
		consumeCount = configTAccumulatedConsumeElementParams.consumeCount;
		conditionWithCount = configTAccumulatedConsumeElementParams.conditionWithCount;
		effectConditionType = configTAccumulatedConsumeElementParams.effectConditionType;
		effectConditionList = configTAccumulatedConsumeElementParams.effectConditionList;
		effectList = configTAccumulatedConsumeElementParams.effectList;
	}

	protected override void OnInitTotalTime()
	{
		totalTime = (float)realConfig.time / 1000f;
	}

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		float num = BattleConfigManager.elementFormulaConfig.GetId(realConfig.baseIntParams[0]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		if ((float)BuffService.RandomRange(this, 0, 10000) > num * 10000f)
		{
			free = true;
			return false;
		}
		if (p_executor.entity.data.entityType == EEntityType.Player)
		{
			recoderPlayerEntity = p_executor;
		}
		else if (p_executor.entity.data.entityType == EEntityType.Hero)
		{
			recoderPlayerEntity = p_executor.GetEntity<HeroEntity>()?.GetPlayer();
		}
		if (recoderPlayerEntity != null)
		{
			RegisterListeners();
			ConsumeRecordProperty recorderConsumeRecordProperty = GetRecorderConsumeRecordProperty();
			recorderConsumeRecordProperty?.RefreshConsumeRecord(amountCount, uniqueId, m_consumeEClearTypes);
			isConsumeCount = effectList.Count > 0;
			if (isConsumeCount)
			{
				baseTriggerData.source = p_attacker;
				baseTriggerData.target = p_executor;
				baseTriggerData.self = p_executor;
				recorderConsumeRecordProperty?.AddEffectRecord(uniqueId, m_consumeEClearTypes);
				if (inheritEffectCount != 0)
				{
					recorderConsumeRecordProperty?.RefreshEffectRecord(uniqueId, inheritEffectCount);
					inheritEffectCount = 0;
				}
			}
		}
		return true;
	}

	public override void Combine(IElement element)
	{
		base.Combine(element);
	}

	public void ResetAmountCount()
	{
		amountCount = 0;
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		AccumulatedConsumeElement obj = element as AccumulatedConsumeElement;
		obj.m_consumeEClearTypes = m_consumeEClearTypes.Clone();
		obj.amountCount = obj.amountCount;
		obj.recoderPlayerEntity = recoderPlayerEntity;
		obj.m_filterElementTypes = m_filterElementTypes;
		obj.m_recordByElementType = m_recordByElementType;
		obj.allowEntityType = allowEntityType;
		obj.isConsumeCount = isConsumeCount;
		obj.countConditionType = countConditionType;
		obj.countConditionList = countConditionList;
		obj.consumeCount = consumeCount;
		obj.conditionWithCount = conditionWithCount;
		obj.effectConditionType = effectConditionType;
		obj.effectConditionList = effectConditionList;
		obj.effectList = effectList;
		obj.inheritEffectCount = GetRecorderConsumeRecordProperty()?.GetEffectRecordCount(uniqueId) ?? 0;
		obj.realConfig = realConfig;
	}

	private ConsumeRecordProperty GetRecorderConsumeRecordProperty()
	{
		return recoderPlayerEntity?.GetEntity<PlayerEntity>()?.data?.consumeRecordProperty;
	}

	private void OnStackPointPreChange(StackElement e, int changePoint, int realChangePoint)
	{
		if (countType != TAccumulatedConsumeElementParams.EAccumulatedCountType.Add || changePoint <= 0)
		{
			return;
		}
		if (p_executor.entity.data.entityType == EEntityType.Hero)
		{
			EntityHandle controllingEntity = recoderPlayerEntity.GetEntity<PlayerEntity>().data.controllingEntity;
			if (p_executor != controllingEntity)
			{
				return;
			}
		}
		bool flag = ((uint)m_filterElementTypes & (uint)(1 << (int)e.elementalType)) != 0;
		if ((!m_recordByElementType || flag) && isConsumeCount && CheckCondition(countConditionType, countConditionList, baseTriggerData))
		{
			ConsumeRecordProperty recorderConsumeRecordProperty = GetRecorderConsumeRecordProperty();
			recorderConsumeRecordProperty.RefreshEffectRecord(uniqueId, changePoint);
			int effectRecordCount = recorderConsumeRecordProperty.GetEffectRecordCount(uniqueId);
			while (consumeCount > 0 && effectRecordCount >= consumeCount && CheckCondition(effectConditionType, effectConditionList, baseTriggerData))
			{
				Trigger(baseTriggerData);
				recorderConsumeRecordProperty.RefreshEffectRecord(uniqueId, -consumeCount);
				effectRecordCount = recorderConsumeRecordProperty.GetEffectRecordCount(uniqueId);
			}
		}
	}

	private void OnStackPointConsumed(StackElement stackElement, int oldPoint, int newPoint)
	{
		if (!m_monitoredElements.ContainsKey(stackElement.uniqueId) || countType != TAccumulatedConsumeElementParams.EAccumulatedCountType.Consume)
		{
			return;
		}
		int num = oldPoint - newPoint;
		if (num <= 0)
		{
			return;
		}
		if (p_executor.entity.data.entityType == EEntityType.Hero)
		{
			EntityHandle controllingEntity = recoderPlayerEntity.GetEntity<PlayerEntity>().data.controllingEntity;
			if (p_executor != controllingEntity)
			{
				return;
			}
		}
		bool flag = ((uint)m_filterElementTypes & (uint)(1 << (int)stackElement.elementalType)) != 0;
		if (m_recordByElementType && !flag)
		{
			return;
		}
		ConsumeRecordProperty recorderConsumeRecordProperty = GetRecorderConsumeRecordProperty();
		amountCount += num;
		recorderConsumeRecordProperty.RefreshConsumeRecord(amountCount, uniqueId, m_consumeEClearTypes);
		if (isConsumeCount && CheckCondition(countConditionType, countConditionList, baseTriggerData))
		{
			recorderConsumeRecordProperty.RefreshEffectRecord(uniqueId, num);
			int effectRecordCount = recorderConsumeRecordProperty.GetEffectRecordCount(uniqueId);
			while (consumeCount > 0 && effectRecordCount >= consumeCount && CheckCondition(effectConditionType, effectConditionList, baseTriggerData))
			{
				Trigger(baseTriggerData);
				recorderConsumeRecordProperty.RefreshEffectRecord(uniqueId, -consumeCount);
				effectRecordCount = recorderConsumeRecordProperty.GetEffectRecordCount(uniqueId);
			}
		}
	}

	private void RegisterListeners()
	{
		PlayerEntity entity = recoderPlayerEntity.GetEntity<PlayerEntity>();
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.PlayerStackElementLayerAdd, OnPlayerStackElementLayerAdd);
		if (countType == TAccumulatedConsumeElementParams.EAccumulatedCountType.Add)
		{
			return;
		}
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.PlayerStackElementRemove, OnPlayerStackElementRemove);
		foreach (BaseElement existElement in entity.data.elementProperty.existElements)
		{
			if (existElement is StackElement stackElement)
			{
				stackElement.OnStackPointBurst.Add(OnStackPointConsumed);
				m_monitoredElements.set_Item(stackElement.uniqueId, (IElement)stackElement);
			}
		}
	}

	private void UnregisterElementListeners()
	{
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.PlayerStackElementLayerAdd, OnPlayerStackElementLayerAdd);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.PlayerStackElementRemove, OnPlayerStackElementRemove);
		foreach (IElement value in m_monitoredElements.Values)
		{
			if (value is StackElement stackElement)
			{
				stackElement.OnStackPointBurst.Remove(OnStackPointConsumed);
			}
		}
		m_monitoredElements.Clear();
	}

	private void OnPlayerStackElementLayerAdd(BaseTriggerParams baseParams)
	{
		if (!(baseParams is ElementTriggerParams { element: StackElement element, deltaLayer: >0 } elementTriggerParams))
		{
			return;
		}
		PlayerEntity playerEntity = recoderPlayerEntity?.GetEntity<PlayerEntity>();
		if (playerEntity != null && elementTriggerParams.entity != null && elementTriggerParams.entity.GetEntity<PlayerEntity>() == playerEntity)
		{
			if (countType == TAccumulatedConsumeElementParams.EAccumulatedCountType.Add)
			{
				OnStackPointPreChange(element, elementTriggerParams.deltaLayer, elementTriggerParams.deltaLayer);
				return;
			}
			element.OnStackPointBurst.Add(OnStackPointConsumed);
			m_monitoredElements.set_Item(element.uniqueId, (IElement)element);
		}
	}

	private void OnPlayerStackElementRemove(BaseTriggerParams baseParams)
	{
		if (baseParams is ElementTriggerParams { element: StackElement element })
		{
			element.OnStackPointBurst.Remove(OnStackPointConsumed);
			m_monitoredElements.Remove(element.uniqueId);
		}
	}

	private bool CheckTriggerCondition(ConfigAccumulatedConsumeCondition condition, ElementTriggerDataBase triggerData)
	{
		bool result = false;
		EAccumulatedConsumeConditionType conditionParam = (EAccumulatedConsumeConditionType)condition.conditionParam1;
		HeroEntity entity = EntityManager.ControllingEntity.GetEntity<HeroEntity>();
		switch (conditionParam)
		{
		case EAccumulatedConsumeConditionType.CheckSelfElementId:
			foreach (BaseElement existElement in triggerData.self.GetEntity<AliveEntity>().data.elementProperty.existElements)
			{
				if (existElement.elementId == condition.conditionParam2)
				{
					result = true;
					break;
				}
			}
			break;
		case EAccumulatedConsumeConditionType.SelfEntityId:
			result = triggerData.self.GetEntity<AliveEntity>().data.entityId == condition.conditionParam2;
			break;
		case EAccumulatedConsumeConditionType.CheckControlElementId:
			if (entity == null)
			{
				result = false;
				break;
			}
			foreach (BaseElement existElement2 in entity.data.elementProperty.existElements)
			{
				if (existElement2.elementId == condition.conditionParam2)
				{
					result = true;
					break;
				}
			}
			break;
		case EAccumulatedConsumeConditionType.ControlEntityId:
			result = entity != null && entity.data.entityId == condition.conditionParam2;
			break;
		}
		return result;
	}

	private bool CheckCondition(EElementTriggerConditionType condType, ConfigArray<ConfigAccumulatedConsumeCondition> condList, ElementTriggerDataBase triggerData)
	{
		AliveData self = triggerData.self?.GetEntity<AliveEntity>()?.data ?? p_attackerData;
		AliveData target = triggerData.target?.GetEntity<AliveEntity>()?.data ?? p_executeData;
		AliveData aliveData = triggerData.source?.GetEntity<AliveEntity>()?.data ?? p_sourceData;
		foreach (ConfigAccumulatedConsumeCondition item in condList)
		{
			bool flag = false;
			if (item.conditionParam1 >= 5000)
			{
				if (BattleConfigManager.elementFormulaConfig.GetId(item.conditionParam2).Calculate(this, functionParams, self, target, aliveData) > 0f)
				{
					flag = true;
				}
			}
			else
			{
				flag = CheckTriggerCondition(item, triggerData);
			}
			if (condType == EElementTriggerConditionType.AND && !flag)
			{
				return false;
			}
			if ((condType == EElementTriggerConditionType.OR) & flag)
			{
				return true;
			}
			if (condType == EElementTriggerConditionType.ORNOT && !flag)
			{
				return true;
			}
			if ((condType == EElementTriggerConditionType.ANDNOT) & flag)
			{
				return false;
			}
		}
		if (condType != EElementTriggerConditionType.AND && condType != EElementTriggerConditionType.ANDNOT)
		{
			return condList.Count == 0;
		}
		return true;
	}

	private void Trigger(ElementTriggerDataBase triggerData)
	{
		for (int i = 0; i < effectList.Count; i++)
		{
			ConfigConsumeElementEffect effect = effectList[i];
			TriggerElementGetTarget.GetTriggerTarget(triggerData, baseTriggerData, (int)effect.targetType, effect.param2, onlyCheck: false, targetList);
			foreach (EntityHandle target in targetList)
			{
				TriggerEffect(effect, target, i, triggerData);
			}
		}
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			BuffService.MultipleSyncElement(3, this);
		}
	}

	private void TriggerEffect(ConfigConsumeElementEffect effect, EntityHandle handle, int effectIndex, ElementTriggerDataBase triggerData)
	{
		using (new ProfilerScopeName("TriggerElement TriggerEffect"))
		{
			AliveEntity entity = handle.GetEntity<AliveEntity>();
			if (entity == null || !entity.isAlive)
			{
				return;
			}
			if (effect.effectType == TAccumulatedConsumeElementParams.EConsumeEffectType.CastSkill)
			{
				int num = (effect.bParam3 ? (entity.data.configId * 100 + effect.param1) : effect.param1);
				SkillProperty.Skill skill = entity.data.skillProperty.GetSkill(num);
				SkillSyncInfo skillSyncInfo = entity.data.skillSyncInfo;
				Vector2 vector = Vector2.zero;
				if (effect.bParam2)
				{
					TriggerElementGetTarget.GetTriggerTarget(triggerData, baseTriggerData, effect.param4, effect.param5, onlyCheck: true, targetList);
					vector = (targetList.get_Item(0).entity.transform.position - entity.transform.position).normalized.ToVector2XZ();
					entity.data.SetLockTarget(targetList.get_Item(0));
				}
				if (skill == null)
				{
					using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
					skillTransmitArgs.skillId = num;
					skillTransmitArgs.slot = 0;
					skillTransmitArgs.level = 1;
					entity.Transmit(ETransmitType.LoadSkill, skillTransmitArgs);
					skill = entity.data.skillProperty.GetSkill(num);
					if (skill == null)
					{
						return;
					}
				}
				if (skill.config.skillLogicType != 6)
				{
					ESkillSlotType curSkillSlot = (ESkillSlotType)entity.data.skillSyncInfo.curSkillSlot;
					if (entity.data.skillSyncInfo.curSkillSlot != -1 && effect.considerInterrupt && !effect.canInterruptSkillSlotTypes.Contains(curSkillSlot))
					{
						return;
					}
					if (skillSyncInfo.skillState == ESkillStateType.None)
					{
						using SkillTransmitArgs skillTransmitArgs2 = ClassManager.Get<SkillTransmitArgs>();
						skillTransmitArgs2.skillId = skill.id;
						skillTransmitArgs2.index = effect.param3;
						skillTransmitArgs2.costHint = true;
						skillTransmitArgs2.direction = (effect.bParam2 ? vector : LockUtility.GetSkillLockDirection(skill.config, handle));
						skillTransmitArgs2.slot = entity.data.skillProperty.GetSlotBySkillID(skill.id);
						entity.Transmit(ETransmitType.SkillStart, skillTransmitArgs2);
					}
					else
					{
						using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
						skillStopTransmitArgs.nextSkillId = skill.id;
						skillStopTransmitArgs.nextSkillIndex = effect.param3;
						skillStopTransmitArgs.costHint = effect.bParam1;
						skillStopTransmitArgs.lockSkillCast = true;
						if (effect.bParam2)
						{
							skillStopTransmitArgs.nextSkillDirection = vector;
						}
						entity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
					}
					using ElementTriggerParams elementTriggerParams = ClassManager.Get<ElementTriggerParams>();
					elementTriggerParams.entity = GetSource();
					elementTriggerParams.element = this;
					SmartTriggerManager.Trigger(ETriggerType.OnTriggerElementTrigger, elementTriggerParams);
				}
				else
				{
					if (skill is SkillProperty.PassiveSkill passiveSkill)
					{
						using PassiveSkillStartTransmitArgs passiveSkillStartTransmitArgs = ClassManager.Get<PassiveSkillStartTransmitArgs>();
						passiveSkillStartTransmitArgs.skillId = passiveSkill.id;
						passiveSkillStartTransmitArgs.skillIndex = effect.param3;
						passiveSkillStartTransmitArgs.switchSkillIndex = true;
						passiveSkillStartTransmitArgs.verifyInfo = CreateRelatedVerifyInfo();
						entity.Transmit(ETransmitType.PassiveSkillStart, passiveSkillStartTransmitArgs);
					}
					using ElementTriggerParams elementTriggerParams2 = ClassManager.Get<ElementTriggerParams>();
					elementTriggerParams2.entity = GetSource();
					elementTriggerParams2.element = this;
					SmartTriggerManager.Trigger(ETriggerType.OnTriggerElementTrigger, elementTriggerParams2);
				}
				if (triggerData.triggerEventType == EElementTriggerEventType.BeforeCountermeasuresDamage)
				{
					BulletEntity bulletEntity = triggerData.creator?.GetEntity<BulletEntity>();
					if (bulletEntity != null && bulletEntity.IsValid() && bulletEntity.data.canBeRebound)
					{
						ServiceProxy.Instance.Get<BulletService>().SendReboundBulletSkill(new BulletService.ReboundSkillInfo
						{
							reboundBulletPosition = bulletEntity.data.curPos,
							bulletId = (int)bulletEntity.data.bulletConfig.bulletId,
							bulletEntityId = bulletEntity.data.entityId,
							bulletUid = bulletEntity.data.UUID,
							bulletOwnerEntityId = bulletEntity.data.ownerEntityId,
							bulletOwnerUid = bulletEntity.data.ownerUid,
							reboundBulletSkillId = bulletEntity.data.reboundSkillId,
							reboundBulletSubSkillId = bulletEntity.data.reboundSubSkillId,
							reboundSkillId = num,
							reboundSubSkillId = effect.param3,
							castEntityId = entity.data.entityId,
							castUid = entity.data.UUID
						});
					}
				}
			}
			else
			{
				if (effect.effectType != TAccumulatedConsumeElementParams.EConsumeEffectType.InjectElement)
				{
					return;
				}
				ConfigObject targetElement = effect.targetElement;
				if (targetElement == null || p_source == null || !p_source.IsValid())
				{
					return;
				}
				CustomBattleVerifyInfo verifyInfo = CreateRelatedVerifyInfo();
				IElement element = ElementRuntimeTypeMap.ParseToElement(targetElement);
				element.snapshot = snapshot;
				element.snapshotKey = snapshotKey;
				element.inheritSnapshot = true;
				element.parentUniqueId = uniqueId;
				element.SetExecutor(p_attacker, handle, p_source);
				element?.Parse(targetElement, new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), verifyInfo);
				element.isFromStackElement = isFromStackElement;
				if (entity.isAlive)
				{
					entity.Execute(element);
					using ElementTriggerParams elementTriggerParams3 = ClassManager.Get<ElementTriggerParams>();
					elementTriggerParams3.entity = GetSource();
					elementTriggerParams3.element = this;
					SmartTriggerManager.Trigger(ETriggerType.OnTriggerElementTrigger, elementTriggerParams3);
					return;
				}
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		ResetElement();
	}

	private void ResetElement()
	{
		GetRecorderConsumeRecordProperty()?.RemoveConsumeRecord(uniqueId);
		UnregisterElementListeners();
		recoderPlayerEntity = null;
		m_time = 0;
		m_filterElementTypes = EEntityElementalType.None;
		m_recordByElementType = false;
		m_monitoredElements.Clear();
		if (childElement != null)
		{
			childElement.free = true;
			childElement = null;
		}
		isConsumeCount = false;
		countConditionType = EElementTriggerConditionType.AND;
		consumeCount = 0;
		conditionWithCount = EElementTriggerConditionType.AND;
		effectConditionType = EElementTriggerConditionType.AND;
		realConfig = default;
	}

	protected override void OnReset_Internal()
	{
		base.OnReset_Internal();
		ResetElement();
	}
}
