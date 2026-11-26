using System.Collections.Generic;
using System.ComponentModel;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class ConsumePackElement : BaseElement
{
	public enum EJudgmentType
	{
		[Description("冰水暗_秘奥残响")]
		ProfoundMysteryReverberation,
		[Description("冰水暗_秘奥残响")]
		InvincibleMightReverberation,
		[Description("木土风_调谐残响")]
		CoordinateReverberation,
		[Description("冰水暗_秘奥共鸣")]
		ProfoundMysteryResonance,
		[Description("雷火光_神威共鸣")]
		InvincibleMightResonance,
		[Description("木土风_调谐共鸣")]
		CoordinateResonance
	}

	public enum EConsumeMode
	{
		[Description("优先级")]
		Priority,
		[Description("平均")]
		Average
	}

	public enum ETargetType
	{
		[Description("目标")]
		Target,
		[Description("自身")]
		Self,
		[Description("来源")]
		Source
	}

	private CollisionInfo m_collisionInfo;

	private int m_damageEffectId;

	private bool m_canConsume;

	private List<EntityHandle> m_targets = new List<EntityHandle>();

	private List<CollisionInfo> m_collisionResults;

	private ConfigArray<int> injectElementList_1;

	private ConfigArray<int> injectElementList_2;

	private ConfigArray<UObjectId> injectElementDataList_1;

	private ConfigArray<UObjectId> injectElementDataList_2;

	private int consumeLayerNum;

	private int consumeLayerMaxNum;

	private EJudgmentType judgmentType;

	private EConsumeMode consumeMode;

	private ConfigArray<int> elementArr;

	private ETargetType m_checkTarget;

	private ETargetType m_executeTarget;

	private bool m_consume;

	private bool useAttackerCacheInfo;

	private Vector3 m_attackerPosition;

	private Vector3 m_attackerForward;

	private List<CollisionInfo> performanceCollisionInfos;

	private int m_skillId_1;

	private int m_skillIndex_1;

	private int m_skillId_2;

	private int m_skillIndex_2;

	private EntityHandle checkEntity;

	private Dictionary<int, List<UObjectId>> injectElementDataDict = new Dictionary<int, List<UObjectId>>();

	private int m_consumeElementId;

	private int m_consumeCount;

	private List<int> m_consumeElementIdList = new List<int>();

	private Dictionary<int, BaseElement> m_existElementDict = new Dictionary<int, BaseElement>();

	private ConfigTConsumePackElementParams realConfig;

	public int ConsumeCount => m_consumeCount;

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		float num = BattleConfigManager.elementFormulaConfig[realConfig.baseIntParams[0]].Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		if ((float)BuffService.RandomRange(this, 0, 10000) > num * 10000f)
		{
			free = true;
			return false;
		}
		return true;
	}

	public override void RemoteExecute()
	{
		base.RemoteExecute();
		if (m_consumeCount > 0)
		{
			if (p_attacker.entity is ItemEntity itemEntity)
			{
				itemEntity.data.owner.GetEntity<AliveEntity>()?.data.skillSyncInfo.SetConsumePackElementCount(m_consumeElementId, m_consumeCount);
			}
			p_attacker.GetEntity<AliveEntity>()?.data.skillSyncInfo.SetConsumePackElementCount(m_consumeElementId, m_consumeCount);
		}
	}

	public override void CollectExecuteParams()
	{
		base.CollectExecuteParams();
		CalculateConsumeCount();
	}

	public override void Execute()
	{
		base.Execute();
		checkEntity = EntityManager.GetPlayer(p_attacker.entity.data.playerId);
		if (p_attacker.entity is ItemEntity itemEntity)
		{
			checkEntity = EntityManager.GetPlayer(itemEntity.data.owner.entity.data.playerId);
		}
		if (checkEntity == null)
		{
			return;
		}
		if (!checkEntity.GetEntity<PlayerEntity>().data.isMainControl)
		{
			if (m_consumeCount > 0)
			{
				if (p_attacker.entity is ItemEntity itemEntity2)
				{
					itemEntity2.data.owner.GetEntity<AliveEntity>()?.data.skillSyncInfo.SetConsumePackElementCount(m_consumeElementId, m_consumeCount);
				}
				p_attacker.GetEntity<AliveEntity>()?.data.skillSyncInfo.SetConsumePackElementCount(m_consumeElementId, m_consumeCount);
			}
		}
		else
		{
			DoSkill();
			DoConsume();
			DoInject();
		}
	}

	public override void SetCurrentCollisionInfo(CollisionInfo collisionInfo)
	{
		m_collisionInfo = collisionInfo;
	}

	public override CollisionInfo GetCurrentCollisionInfo()
	{
		return m_collisionInfo;
	}

	public void SetTargets(List<EntityHandle> targets, List<CollisionInfo> collisionInfos)
	{
		m_targets.Clear();
		m_targets.AddRange(targets);
		m_collisionResults = collisionInfos;
	}

	public void CalculateConsumeCount()
	{
		m_consumeCount = 0;
		checkEntity = EntityManager.GetPlayer(p_attacker.entity.data.playerId);
		if (p_attacker.entity is ItemEntity itemEntity)
		{
			checkEntity = EntityManager.GetPlayer(itemEntity.data.owner.entity.data.playerId);
		}
		if (checkEntity == null)
		{
			free = true;
			return;
		}
		m_existElementDict.Clear();
		foreach (BaseElement existElement in checkEntity.GetEntity<AliveEntity>().data.elementProperty.existElements)
		{
			if (!existElement.free)
			{
				m_existElementDict.set_Item(existElement.elementId, existElement);
			}
		}
		foreach (int item in elementArr)
		{
			if (!m_existElementDict.TryGetValue(item, out var value) || value.numberLayers < consumeLayerNum)
			{
				continue;
			}
			m_consumeElementId = value.elementId;
			m_consumeElementIdList.Clear();
			m_consumeElementIdList.Add(m_consumeElementId);
			m_consumeCount = value.numberLayers;
			if (consumeLayerMaxNum > 0)
			{
				if (value.numberLayers > consumeLayerMaxNum)
				{
					m_consumeCount = consumeLayerMaxNum;
				}
			}
			else
			{
				m_consumeCount = consumeLayerNum;
			}
			if (p_attacker.entity is ItemEntity itemEntity2)
			{
				itemEntity2.data.owner.GetEntity<AliveEntity>()?.data.skillSyncInfo.SetConsumePackElementCount(m_consumeElementId, m_consumeCount);
			}
			p_attacker.GetEntity<AliveEntity>()?.data.skillSyncInfo.SetConsumePackElementCount(m_consumeElementId, m_consumeCount);
			break;
		}
	}

	public void DoSkill()
	{
		if (ConsumeCount > 0)
		{
			if (m_skillId_2 > 0)
			{
				CastPassiveSkill(p_source, m_skillId_2, m_skillIndex_2);
			}
		}
		else if (m_skillId_1 > 0)
		{
			CastPassiveSkill(p_source, m_skillId_1, m_skillIndex_1);
		}
	}

	public void DoConsume()
	{
		if (ConsumeCount == 0 || !m_consume || !m_canConsume)
		{
			return;
		}
		ConfigObject element = SkillConfigManager.GetElement(407);
		if (element == null)
		{
			return;
		}
		CustomBattleVerifyInfo verifyInf = CreateRelatedVerifyInfo();
		ImmuneElement immuneElement = (ImmuneElement)ElementRuntimeTypeMap.ParseToElement(element);
		if (p_attacker.entity is PetEntity petEntity)
		{
			EntityHandle heroEntity = petEntity.data.heroEntity;
			if (heroEntity != null)
			{
				immuneElement.SetExecutor(heroEntity, heroEntity, heroEntity, heroEntity);
			}
		}
		else if (p_attacker.entity is MountEntity mountEntity)
		{
			EntityHandle heroEntity2 = mountEntity.data.heroEntity;
			if (heroEntity2 != null)
			{
				immuneElement.SetExecutor(heroEntity2, heroEntity2, heroEntity2, heroEntity2);
			}
		}
		else
		{
			immuneElement.SetExecutor(p_attacker, p_source, p_attacker, p_creator);
		}
		immuneElement.Parse(element, new SkillSourceStruct(skillId, skillIndex, sourceParam), verifyInf);
		immuneElement.OverrideSet(dispelExist: true, (consumeLayerMaxNum > 0) ? consumeLayerMaxNum : consumeLayerNum, TImmuneElementParams.EElementImmuneType.SpecificElement, TImmuneElementParams.EImmuneLayerType.PrioritySingleLayer, m_consumeElementIdList);
		immuneElement.isLasting = false;
		immuneElement.triggerFloatingTextType = ((judgmentType <= EJudgmentType.CoordinateReverberation) ? 1 : 2);
		checkEntity.entity.Execute(immuneElement);
		using ElementTriggerParams elementTriggerParams = ClassManager.Get<ElementTriggerParams>();
		elementTriggerParams.element = this;
		SmartTriggerManager.Trigger(ETriggerType.OnStackElementConsume, elementTriggerParams);
	}

	public void DoInject()
	{
		if (ConsumeCount > 0)
		{
			for (int i = 0; i < injectElementDataList_2.Count; i++)
			{
				InjectElement(injectElementDataList_2[i]);
			}
			if (injectElementDataDict.TryGetValue(m_consumeElementId, out var value))
			{
				for (int j = 0; j < value.Count; j++)
				{
					InjectElement(injectElementDataDict.get_Item(m_consumeElementId).get_Item(j));
				}
			}
		}
		else
		{
			for (int k = 0; k < injectElementDataList_1.Count; k++)
			{
				InjectElement(injectElementDataList_1[k]);
			}
		}
	}

	private void InjectElement(UObjectId elementParamsId)
	{
		InjectElement(ConfigUObjectTable.GetConfigObject(elementParamsId));
	}

	private void InjectElement(ConfigObject elementParams)
	{
		if (elementParams == null)
		{
			MJLog.LogError("elementParams is null");
			return;
		}
		if (m_executeTarget == ETargetType.Target)
		{
			foreach (EntityHandle target in m_targets)
			{
				CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
				{
					relatedIndex = elementVerifyInfo.battleIndex,
					skillVerifyType = SkillVerifyType.SkillVerifyTypeElem,
					source_id = (uint)elementId,
					opTime = (ulong)TimeUtility.NowMillisecond
				};
				IElement element = ElementRuntimeTypeMap.ParseToElement(elementParams);
				CollisionInfo nearestCollision = CollisionManager.GetNearestCollision(p_executor.entity.transform.position, m_collisionResults, target);
				element.SetCurrentCollisionInfo(nearestCollision);
				if (m_damageEffectId != -1 && element is DamageElement damageElement)
				{
					damageElement.SetDamageEffectId(m_damageEffectId);
					damageElement.SetPerformanceCollisionInfo(m_collisionResults);
					damageElement.SetAttackerCacheInfo(m_attackerPosition, m_attackerForward);
				}
				element.SetExecutor(p_attacker, target, p_attacker, p_creator);
				element?.Parse(elementParams, new SkillSourceStruct(skillId, skillIndex, sourceParam), verifyInfo);
				target.entity.Execute(element);
			}
			return;
		}
		CustomBattleVerifyInfo verifyInfo2 = new CustomBattleVerifyInfo
		{
			relatedIndex = elementVerifyInfo.battleIndex,
			skillVerifyType = SkillVerifyType.SkillVerifyTypeElem,
			source_id = (uint)elementId,
			opTime = (ulong)TimeUtility.NowMillisecond
		};
		IElement element2 = ElementRuntimeTypeMap.ParseToElement(elementParams);
		element2.SetCurrentCollisionInfo(m_collisionInfo);
		if (m_damageEffectId != -1 && element2 is DamageElement damageElement2)
		{
			damageElement2.SetDamageEffectId(m_damageEffectId);
			damageElement2.SetPerformanceCollisionInfo(performanceCollisionInfos);
			damageElement2.SetAttackerCacheInfo(m_attackerPosition, m_attackerForward);
		}
		if (m_executeTarget == ETargetType.Self)
		{
			element2.SetExecutor(p_attacker, p_attacker, p_attacker, p_creator);
			element2?.Parse(elementParams, new SkillSourceStruct(skillId, skillIndex, sourceParam), verifyInfo2);
			p_attacker.entity.Execute(element2);
		}
		else if (m_executeTarget == ETargetType.Source)
		{
			element2.SetExecutor(p_attacker, p_source, p_attacker, p_creator);
			element2?.Parse(elementParams, new SkillSourceStruct(skillId, skillIndex, sourceParam), verifyInfo2);
			p_source.entity.Execute(element2);
		}
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		realConfig = param.ReadAs<ConfigTConsumePackElementParams>();
		ParseBase(realConfig, source, verifyInfo);
		ConfigTConsumePackElementParams configTConsumePackElementParams = realConfig;
		isLasting = false;
		judgmentType = (EJudgmentType)configTConsumePackElementParams.judgmentType;
		consumeMode = (EConsumeMode)configTConsumePackElementParams.consumeMode;
		consumeLayerNum = configTConsumePackElementParams.consumeLayerNum;
		consumeLayerMaxNum = configTConsumePackElementParams.consumeLayerMaxNum;
		m_checkTarget = (ETargetType)configTConsumePackElementParams.checkTarget;
		m_executeTarget = (ETargetType)configTConsumePackElementParams.executeTarget;
		m_consume = configTConsumePackElementParams.consume;
		elementArr = configTConsumePackElementParams.elementArr;
		injectElementList_1 = configTConsumePackElementParams.injectElementList_1;
		injectElementDataList_1 = configTConsumePackElementParams.injectElementDataList_1;
		injectElementList_2 = configTConsumePackElementParams.injectElementList_2;
		injectElementDataList_2 = configTConsumePackElementParams.injectElementDataList_2;
		injectElementDataDict.Clear();
		foreach (ConfigelementConsumeEffects injectElementDataEffect in configTConsumePackElementParams.injectElementDataEffects)
		{
			foreach (UObjectId element in injectElementDataEffect.elements)
			{
				if (injectElementDataDict.TryGetValue(injectElementDataEffect.elementAttr, out var value))
				{
					value.Add(element);
				}
				else
				{
					value = new List<UObjectId> { element };
				}
				injectElementDataDict.set_Item(injectElementDataEffect.elementAttr, value);
			}
		}
		m_skillId_1 = configTConsumePackElementParams.skillId_1;
		m_skillIndex_1 = configTConsumePackElementParams.skillIndex_1;
		m_skillId_2 = configTConsumePackElementParams.skillId_2;
		m_skillIndex_2 = configTConsumePackElementParams.skillIndex_2;
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		ConsumePackElement obj = element as ConsumePackElement;
		obj.judgmentType = judgmentType;
		obj.consumeMode = consumeMode;
		obj.consumeLayerNum = consumeLayerNum;
		obj.elementArr = elementArr;
		obj.injectElementList_1 = injectElementList_1;
		obj.injectElementDataList_1 = injectElementDataList_1;
		obj.injectElementList_2 = injectElementList_2;
		obj.injectElementDataList_2 = injectElementDataList_2;
		obj.m_skillId_1 = m_skillId_1;
		obj.m_skillIndex_1 = m_skillIndex_1;
		obj.m_skillId_2 = m_skillId_2;
		obj.m_skillIndex_2 = m_skillIndex_2;
		obj.realConfig = realConfig;
	}

	protected override void OnReset_Internal()
	{
		_ = p_executed;
		m_damageEffectId = -1;
		checkEntity = null;
		m_consumeElementIdList.Clear();
		m_existElementDict.Clear();
		realConfig = default;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_consumeElementId = 0;
		m_consumeCount = 0;
		m_targets.Clear();
		m_collisionResults = null;
	}

	public override void CollectAttributeEntries(List<AttributeEntry> attributeEntries)
	{
		base.CollectAttributeEntries(attributeEntries);
		if (m_consumeCount > 0)
		{
			AttributeEntry attributeEntry = ProtoFactory.Get<AttributeEntry>();
			attributeEntry.key = 9;
			uint[] array = attributeEntry.RentUi32Values(2);
			array[0] = (uint)m_consumeElementId;
			array[1] = (uint)m_consumeCount;
			attributeEntries.Add(attributeEntry);
		}
	}

	public override void OverrideAttributeEntries(List<AttributeEntry> attributeEntries)
	{
		base.OverrideAttributeEntries(attributeEntries);
		foreach (AttributeEntry attributeEntry in attributeEntries)
		{
			if (attributeEntry.key == 9)
			{
				m_consumeElementId = (int)attributeEntry.ui32Values[0];
				m_consumeCount = (int)attributeEntry.ui32Values[1];
			}
		}
	}

	public void SetDamageEffectId(int id)
	{
		m_damageEffectId = id;
	}

	public void SetAttackerCacheInfo(Vector3 attackerPosition, Vector3 attackerForward)
	{
		useAttackerCacheInfo = true;
		m_attackerPosition = attackerPosition;
		m_attackerForward = attackerForward;
	}

	public void SetPerformanceCollisionInfo(List<CollisionInfo> collisionInfos)
	{
		performanceCollisionInfos = collisionInfos;
	}

	public void SetCanConsume(bool canConsume)
	{
		m_canConsume = canConsume;
	}

	private void CastPassiveSkill(EntityHandle handle, int skillId, int skillIndex)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		SkillProperty.Skill skill = entity.data.skillProperty.GetSkill(skillId);
		if (skill == null)
		{
			using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
			skillTransmitArgs.skillId = skillId;
			skillTransmitArgs.level = 1;
			entity.Transmit(ETransmitType.LoadSkill, skillTransmitArgs);
			skill = entity.data.skillProperty.GetSkill(skillId);
			if (skill == null)
			{
				return;
			}
		}
		if (skill.config.skillLogicType != 6 || !(skill is SkillProperty.PassiveSkill passiveSkill))
		{
			return;
		}
		using PassiveSkillStartTransmitArgs passiveSkillStartTransmitArgs = ClassManager.Get<PassiveSkillStartTransmitArgs>();
		passiveSkillStartTransmitArgs.skillId = passiveSkill.id;
		passiveSkillStartTransmitArgs.skillIndex = skillIndex;
		passiveSkillStartTransmitArgs.switchSkillIndex = true;
		passiveSkillStartTransmitArgs.verifyInfo = CreateRelatedVerifyInfo();
		entity.Transmit(ETransmitType.PassiveSkillStart, passiveSkillStartTransmitArgs);
	}
}
