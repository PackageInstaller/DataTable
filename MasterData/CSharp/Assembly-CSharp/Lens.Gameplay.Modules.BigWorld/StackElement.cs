using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(80)]
public class StackElement : BaseElement
{
	public EventListHandler<StackElement, int, int> OnStackPointBurst = new EventListHandler<StackElement, int, int>();

	public EventListHandler<StackElement, int, int> OnStackPointPreChange = new EventListHandler<StackElement, int, int>();

	private ConfigArray<ConfigStackElementLayerInfo> m_layerInfoList;

	private int m_buffEffectId;

	private int m_currentLayer;

	private bool m_buffEffectDieWithElement = true;

	private bool m_hasBuffEffect;

	private float m_buffEffectStartDuration;

	private float m_buffEffectDuration;

	private EffectPool.EffectHandleRef m_buffEffectHandleRef;

	private ConfigStackElementLayerInfo m_currentStackLayerInfo;

	private List<ulong> m_childElements = new List<ulong>(4);

	private MyFloat m_currentInterval = 0;

	private float m_stackLayers;

	private EDamageElementalType m_elementalType;

	private bool m_hasAdditionalHit;

	private float m_additionalHitInterval;

	private float m_additionalHitRefreshTime;

	private bool m_canTrigger;

	private ulong lastId;

	private ConfigArray<UObjectId> m_additionalHitElementDataList;

	private List<EntityHandle> m_additionalHitedEntities = new List<EntityHandle>();

	private bool m_isReverberation;

	private ConfigTStackElementParams m_stackConfig;

	private int m_stackPoint;

	private bool m_consumeFree;

	private EntityHandle m_trigger;

	public EDamageElementalType elementalType => m_elementalType;

	public int stackPoint
	{
		get
		{
			return m_stackPoint;
		}
		private set
		{
			m_stackPoint = value;
		}
	}

	public override int numberLayers
	{
		get
		{
			return m_numberLayers;
		}
		set
		{
			m_numberLayers = value;
			if (!free && executor != null)
			{
				BuffService.MultipleSyncElement(3, this);
			}
			if (isRemote)
			{
				OnStackElementLayerChange();
			}
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (free)
		{
			return;
		}
		if (p_executor.entity is PlayerEntity)
		{
			m_currentInterval += (MyFloat)deltaTime;
			if (m_currentInterval >= m_currentStackLayerInfo.layerDisperseTime)
			{
				int num = ((m_currentStackLayerInfo.layerDisperse >= numberLayers) ? (-1) : m_currentStackLayerInfo.layerDisperse);
				if (num <= 0)
				{
					DecreaseNaturalLayer(numberLayers);
					free = true;
					OnStackElementLayerChange(isDisperse: true, isFree: true);
				}
				else
				{
					DisperseLayer(num);
					m_currentInterval = 0;
				}
			}
		}
		if (p_executor.entity is PlayerEntity && m_hasAdditionalHit)
		{
			m_additionalHitInterval += deltaTime;
			if (m_additionalHitInterval >= m_additionalHitRefreshTime)
			{
				m_canTrigger = true;
				m_additionalHitInterval = 0f;
			}
		}
	}

	public override bool BeforeExecute()
	{
		if (WorldAdapter.GetPlayerIsUnbelievable() && p_attacker.entity?.data.campType != p_executor.entity.data.campType)
		{
			return false;
		}
		base.BeforeExecute();
		float num = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[0]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		if ((float)BuffService.RandomRange(this, 0, 10000) > num * 10000f)
		{
			free = true;
			return false;
		}
		return true;
	}

	public override void Execute()
	{
		_ = numberLayers;
		using (new ProfilerScopeName("SE.Execute.base"))
		{
			base.Execute();
		}
		using (new ProfilerScopeName("SE.Execute.buffEffect"))
		{
			ExecuteBuffEffect(numberLayers);
		}
		using (new ProfilerScopeName("SE.Execute.stackElement"))
		{
			ExecuteStackElement();
		}
		using (new ProfilerScopeName("SE.Execute.layerChange"))
		{
			OnStackElementLayerChange(isDisperse: false, isFree: false, isInitial: true);
		}
		using (ElementTriggerParams elementTriggerParams = ClassManager.Get<ElementTriggerParams>())
		{
			elementTriggerParams.entity = p_executor;
			elementTriggerParams.element = this;
			SmartTriggerManager.Trigger(ETriggerType.OnStackElementLayerAdd, elementTriggerParams);
		}
		if (p_executor.entity is PlayerEntity && numberLayers > 0)
		{
			using ElementTriggerParams elementTriggerParams2 = ClassManager.Get<ElementTriggerParams>();
			elementTriggerParams2.entity = p_executor;
			elementTriggerParams2.element = this;
			elementTriggerParams2.deltaLayer = numberLayers;
			SmartTriggerManager.Trigger(ETriggerType.PlayerStackElementLayerAdd, elementTriggerParams2);
		}
		if (p_executor.entity is PlayerEntity playerEntity && m_hasAdditionalHit)
		{
			m_canTrigger = true;
			for (int i = 0; i < playerEntity.data.childEntities.Count; i++)
			{
				playerEntity.data.childEntities.get_Item(i).GetEntity<AliveEntity>()?.handler.elementTriggerHandler.RegisterElementTriggerHandler(TriggerEventElementHandler);
			}
		}
	}

	public void OnStackElementLayerChange(bool isDisperse = false, bool isFree = false, bool isInitial = false)
	{
		int num = stackPoint;
		if (!((numberLayers != stackPoint) | isFree))
		{
			return;
		}
		stackPoint = numberLayers;
		if (isDisperse)
		{
			if (isFree)
			{
				stackPoint = 0;
			}
			ElementMonitorManager.NotifyStackPointChange(p_executor.entity.data.entityId, this, num, stackPoint, isBurst: false);
			return;
		}
		if (!isInitial && p_executed)
		{
			ElementMonitorManager.NotifyStackPointChange(p_executor.entity.data.entityId, this, num, stackPoint, stackPoint < num);
		}
		if (num > stackPoint && elementalType != EDamageElementalType.None && p_executor == EntityManager.MainPlayer)
		{
			int layer = num - stackPoint;
			DamageTextManager.OnExecuteStackElement(p_executor, p_attacker, elementalType, 0, layer);
		}
		OnStackPointBurst.Invoke(this, num, stackPoint);
	}

	private void ExecuteStackElement()
	{
		if (numberLayers < 99 || p_executeData.entityId == EntityManager.ControllingEntity.entity.data.entityId || p_executeData.entityType == EEntityType.Pet)
		{
			return;
		}
		AliveData aliveData = p_sourceData;
		if (aliveData == null || aliveData.entityType != EEntityType.Hero)
		{
			AliveData aliveData2 = p_sourceData;
			if (aliveData2 == null || aliveData2.entityType != EEntityType.Pet)
			{
				return;
			}
		}
		AliveData aliveData3 = p_sourceData;
		if (aliveData3 != null && aliveData3.isMainControl)
		{
			AliveEntity aliveEntity = p_executor.entity as AliveEntity;
			if (p_executeData.entityType != EEntityType.Hero && aliveEntity != null && aliveEntity.data.aliveState == EEntityAliveState.Alive)
			{
				int element = TDBaseTable<TDBattleDamagetextTable, TDBattleDamagetext, int>.GetData(elementConfigId).element;
				aliveEntity.handler.onExecuteStackElement.Invoke(p_source, p_executor, element);
				ElementMonitorManager.NotifyStackExecute(p_executor.entity.data.entityId, this);
			}
		}
	}

	public void ExecuteBuffEffect(int layer)
	{
		int num = 0;
		for (int num2 = m_layerInfoList.Count - 1; num2 >= 0; num2--)
		{
			if (layer >= m_layerInfoList[num2].layerCnt)
			{
				m_currentStackLayerInfo = m_layerInfoList[num2];
				num = m_currentStackLayerInfo.layerCnt;
				break;
			}
		}
		if (m_currentLayer == num)
		{
			return;
		}
		RemoveBuffEffect();
		if (num < m_currentLayer)
		{
			foreach (ulong childElement in m_childElements)
			{
				AliveElementSystem.FreeElementByUniqueID(childElement, p_executor.entity.data.entityId, m_currentLayer - num);
			}
		}
		if (num > m_currentLayer)
		{
			for (int i = 0; i < m_currentStackLayerInfo.elementDataList.Count; i++)
			{
				UObjectId uid = m_currentStackLayerInfo.elementDataList[i];
				IElement element = ParseChild(uid);
				if (element != null)
				{
					element.parentUniqueId = uniqueId;
					element.SetExecutor(p_executor, p_executor, m_trigger ?? p_source);
					element.Parse(ConfigUObjectTable.GetConfigObject(uid), new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
					m_childElements.Add(element.uniqueId);
					element.isFromStackElement = true;
					element.SetLayer(num - m_currentLayer);
					p_executor.entity.Execute(element);
				}
			}
		}
		m_currentLayer = num;
		m_currentInterval = 0;
		if (!m_currentStackLayerInfo.hasEffect)
		{
			return;
		}
		ConfigElementEffect effect = m_currentStackLayerInfo.effect;
		if (!effect.IsCurrentUnitEffect(p_attackerData))
		{
			return;
		}
		string path = effect.GetPath();
		if (string.IsNullOrEmpty(path))
		{
			return;
		}
		m_buffEffectId = EffectManager.GetEffectId();
		using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs.id = m_buffEffectId;
		effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Element, 0, elementId);
		effectTransmitArgs.bindType = (EEffectBindType)effect.effectBindType;
		effectTransmitArgs.path = path;
		effectTransmitArgs.resourceId = path.GetHashCode();
		effectTransmitArgs.bindPoint = effect.bindPoint;
		effectTransmitArgs.offset = effect.offset;
		effectTransmitArgs.euler = effect.euler;
		effectTransmitArgs.duration = -1;
		effectTransmitArgs.delayFrame = 0;
		effectTransmitArgs.delayFrame = p_executeData.currentFreezeFrameCount;
		effectTransmitArgs.freezeRotX = effect.freezeRotX;
		effectTransmitArgs.freezeRotY = effect.freezeRotY;
		effectTransmitArgs.freezeRotZ = effect.freezeRotZ;
		effectTransmitArgs.mediaPackName = effect.mediaPackName;
		if (!string.IsNullOrEmpty(effect.audioPackName))
		{
			effectTransmitArgs.overrideAudio = true;
			effectTransmitArgs.audioPackName = effect.audioPackName;
		}
		effectTransmitArgs.rotateType = effect.rotateType;
		effectTransmitArgs.isHitEffect = false;
		m_buffEffectDieWithElement = effect.overrideDuration == -1 || effect.overrideDuration == 0;
		m_buffEffectStartDuration = duration;
		m_buffEffectDuration = (m_buffEffectDieWithElement ? 0f : ((float)effect.overrideDuration / 1000f));
		p_executor.entity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
		m_buffEffectHandleRef = effectTransmitArgs.effectHandleRef;
		m_hasBuffEffect = true;
	}

	private void RemoveBuffEffect()
	{
		if (!m_hasBuffEffect)
		{
			return;
		}
		using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs.id = m_buffEffectId;
		p_executor.entity.Transmit(ETransmitType.RemoveEffect, effectTransmitArgs);
		m_hasBuffEffect = false;
		m_buffEffectHandleRef = default;
	}

	public override void Update(float deltaTime, float timeScale)
	{
		base.Update(deltaTime, timeScale);
		if (!free && m_hasBuffEffect && m_buffEffectDuration > 0f && duration - m_buffEffectStartDuration >= m_buffEffectDuration)
		{
			RemoveBuffEffect();
		}
	}

	private void TriggerEventElementHandler(ElementTriggerDataBase triggerData)
	{
		if (p_executor.entity is PlayerEntity && triggerData.triggerEventType == EElementTriggerEventType.AfterDamage)
		{
			if (m_canTrigger)
			{
				m_canTrigger = false;
				m_additionalHitedEntities.Clear();
				lastId = triggerData.sourceParam;
				InjectAdditionHitElement(triggerData);
				m_additionalHitedEntities.Add(triggerData.target);
			}
			if (!m_additionalHitedEntities.Contains(triggerData.target) && !m_canTrigger && lastId == triggerData.sourceParam)
			{
				m_additionalHitedEntities.Add(triggerData.target);
				InjectAdditionHitElement(triggerData);
			}
		}
	}

	private void InjectAdditionHitElement(ElementTriggerDataBase triggerData)
	{
		for (int i = 0; i < m_additionalHitElementDataList.Count; i++)
		{
			UObjectId uid = m_additionalHitElementDataList[i];
			IElement element = ParseChild(uid);
			if (element != null)
			{
				element.SetExecutor(triggerData.self, triggerData.target, triggerData.source);
				element.Parse(ConfigUObjectTable.GetConfigObject(uid), new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
				triggerData.target.entity.Execute(element);
			}
		}
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		m_stackConfig = param.ReadAs<ConfigTStackElementParams>();
		ParseBase(m_stackConfig, source, verifyInfo);
		ConfigTStackElementParams stackConfig = m_stackConfig;
		isLasting = true;
		m_isReverberation = tags.Contains(42);
		m_elementalType = EDamageElementalType.None;
		inheritType = stackConfig.inheritType;
		for (int i = 1; i <= 9; i++)
		{
			if (tags.Contains(30 + i))
			{
				m_elementalType = (EDamageElementalType)i;
				break;
			}
		}
		m_hasAdditionalHit = stackConfig.hasAdditionalHit;
		m_additionalHitRefreshTime = stackConfig.additionalHitRefreshTime;
		m_layerInfoList = stackConfig.layerInfoList;
		m_additionalHitElementDataList = stackConfig.additionalHitElementDataList;
	}

	protected override void OnInitTotalTime()
	{
		float num = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[1]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		totalTime = CheckIsForever(num);
	}

	private void DecreaseNaturalLayer(int count)
	{
		if (isTeamElement)
		{
			HandleTeamElementLayer(0, count, canRecover: false);
		}
		else
		{
			HandleDecreaseLayer(count, canRecover: false);
		}
	}

	private void DisperseLayer(int count)
	{
		DecreaseNaturalLayer(count);
		if (p_executed)
		{
			ExecuteTeamElement();
			OnStackElementLayerChange(isDisperse: true);
		}
	}

	protected override void OnLayerDecreased(int layersBefore, bool canRecover)
	{
		if (layersBefore > 0 && numberLayers == 0)
		{
			m_consumeFree = canRecover;
		}
	}

	public override void DecreaseLayer(int count, bool checkTeam)
	{
		base.DecreaseLayer(count, checkTeam);
		if (!p_executed)
		{
			return;
		}
		ExecuteTeamElement();
		OnStackElementLayerChange();
		using ElementTriggerParams elementTriggerParams = ClassManager.Get<ElementTriggerParams>();
		elementTriggerParams.entity = p_executor;
		elementTriggerParams.element = this;
		SmartTriggerManager.Trigger(ETriggerType.OnStackElementLayerMinus, elementTriggerParams);
	}

	private void ExecuteTeamElement()
	{
		if (numberLayers < 0 || (!(p_executor.entity is PlayerEntity) && !isTeamElement))
		{
			return;
		}
		List<EntityHandle> allLocalHeroesPooled = EntityManager.GetAllLocalHeroesPooled();
		foreach (EntityHandle item in allLocalHeroesPooled)
		{
			List<BaseElement> list = AzurCollectionPool<List<BaseElement>, BaseElement>.Get();
			list.AddRange(item.GetEntity<HeroEntity>().data.elementProperty.existElements);
			foreach (BaseElement item2 in list)
			{
				if (item2 is StackElement stackElement && item2.fromPlayerUniqueId == uniqueId)
				{
					stackElement.ExecuteBuffEffect(numberLayers);
				}
			}
			AzurCollectionPool<List<BaseElement>, BaseElement>.Release(list);
		}
		AzurCollectionPool<List<EntityHandle>, EntityHandle>.Release(allLocalHeroesPooled);
		ExecuteBuffEffect(numberLayers);
	}

	public override void Combine(IElement element)
	{
		base.Combine(element);
		m_trigger = element.source;
		if (element.endTime > endTime)
		{
			totalTime = duration + element.totalTime;
		}
		int num = element.numberLayers;
		if (m_isReverberation)
		{
			AliveData aliveData = p_executeData;
			AliveData aliveData2 = p_sourceData;
			float num2 = 1f;
			if (aliveData != null && aliveData2 != null)
			{
				num2 = ((m_elementalType == EDamageElementalType.None) ? (1f - aliveData.aliveProperty.GetBattlePropertyCurrentValue(147) + aliveData2.aliveProperty.GetBattlePropertyCurrentValue(157)) : (1f - aliveData.aliveProperty.GetBattlePropertyCurrentValue((int)(137 + m_elementalType)) - aliveData.aliveProperty.GetBattlePropertyCurrentValue(147) + aliveData2.aliveProperty.GetBattlePropertyCurrentValue((int)(147 + m_elementalType)) + aliveData2.aliveProperty.GetBattlePropertyCurrentValue(157)));
			}
			float num3 = (float)num * num2;
			num = Mathf.FloorToInt(num3);
			m_stackLayers += num3 - (float)num;
			if (m_stackLayers >= 1f)
			{
				int num4 = Mathf.FloorToInt(m_stackLayers);
				num += num4;
				m_stackLayers -= num4;
			}
		}
		int num5 = numberLayers + num;
		HandleSetLayer(numberLayers + num);
		m_currentInterval = 0;
		if (m_consumeFree && numberLayers > 0)
		{
			free = false;
			m_consumeFree = false;
		}
		if (num > 0)
		{
			OnStackElementLayerChange();
			ExecuteStackElement();
			using (ElementTriggerParams elementTriggerParams = ClassManager.Get<ElementTriggerParams>())
			{
				elementTriggerParams.entity = p_executor;
				elementTriggerParams.element = this;
				SmartTriggerManager.Trigger(ETriggerType.OnStackElementLayerAdd, elementTriggerParams);
			}
			if (p_executor.entity is PlayerEntity)
			{
				using ElementTriggerParams elementTriggerParams2 = ClassManager.Get<ElementTriggerParams>();
				elementTriggerParams2.entity = p_executor;
				elementTriggerParams2.element = this;
				elementTriggerParams2.deltaLayer = num;
				SmartTriggerManager.Trigger(ETriggerType.PlayerStackElementLayerAdd, elementTriggerParams2);
			}
			OnStackPointPreChange.Invoke(this, num, num5 - numberLayers);
		}
		ExecuteBuffEffect(numberLayers);
		m_trigger = null;
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		StackElement obj = element as StackElement;
		obj.m_stackLayers = m_stackLayers;
		obj.m_isReverberation = m_isReverberation;
		obj.m_elementalType = m_elementalType;
		obj.inheritType = inheritType;
		obj.m_hasAdditionalHit = m_hasAdditionalHit;
		obj.m_additionalHitRefreshTime = m_additionalHitRefreshTime;
		obj.m_layerInfoList = m_layerInfoList;
		obj.m_additionalHitElementDataList = m_additionalHitElementDataList;
	}

	public override void SetChildElement(IElement element)
	{
		if (!element.free && !m_childElements.Contains(element.uniqueId))
		{
			m_childElements.Add(element.uniqueId);
		}
	}

	public override void CollectAttributeEntries(List<AttributeEntry> attributeEntries)
	{
		base.CollectAttributeEntries(attributeEntries);
		AttributeEntry attributeEntry = ProtoFactory.Get<AttributeEntry>();
		attributeEntry.key = 1;
		attributeEntry.i32Value = m_buffEffectId;
		attributeEntries.Add(attributeEntry);
	}

	public override void OverrideAttributeEntries(List<AttributeEntry> attributeEntries)
	{
		base.OverrideAttributeEntries(attributeEntries);
		foreach (AttributeEntry attributeEntry in attributeEntries)
		{
			if (attributeEntry.key == 1)
			{
				m_buffEffectId = attributeEntry.i32Value;
			}
		}
	}

	protected override void OnReset_Internal()
	{
		if (p_executor != null && p_executor.IsValid() && p_executor.entity is PlayerEntity)
		{
			using ElementTriggerParams elementTriggerParams = ClassManager.Get<ElementTriggerParams>();
			elementTriggerParams.entity = p_executor;
			elementTriggerParams.element = this;
			SmartTriggerManager.Trigger(ETriggerType.PlayerStackElementRemove, elementTriggerParams);
		}
		if (m_stackPoint > 0)
		{
			ElementMonitorManager.NotifyStackPointChange(p_executor.entity.data.entityId, this, m_stackPoint, 0, isBurst: false);
		}
		m_stackPoint = 0;
		m_consumeFree = false;
		if (p_executed)
		{
			foreach (ulong childElement in m_childElements)
			{
				AliveElementSystem.FreeElementByUniqueID(childElement, p_executor.entity.data.entityId);
			}
			if (m_hasBuffEffect)
			{
				if (m_buffEffectDieWithElement)
				{
					RemoveBuffEffect();
				}
				else
				{
					int freeTime = (int)((m_buffEffectDuration - (duration - m_buffEffectStartDuration)) * 1000f);
					EffectManager.FreeEffectHandleRef(m_buffEffectHandleRef, freeTime);
				}
			}
		}
		if (p_executor.entity is PlayerEntity playerEntity && m_hasAdditionalHit)
		{
			for (int i = 0; i < playerEntity.data.childEntities.Count; i++)
			{
				playerEntity.data.childEntities.get_Item(i).GetEntity<AliveEntity>()?.handler.elementTriggerHandler.RemoveElementTriggerHandle(TriggerEventElementHandler);
			}
		}
		m_buffEffectDieWithElement = false;
		m_isReverberation = false;
		m_stackLayers = 0f;
		m_hasBuffEffect = false;
		m_buffEffectStartDuration = 0f;
		m_buffEffectDuration = 0f;
		m_buffEffectHandleRef = default;
		m_childElements.Clear();
		m_currentLayer = 0;
		m_trigger = null;
		m_hasAdditionalHit = false;
		m_additionalHitRefreshTime = 0f;
		m_additionalHitedEntities.Clear();
	}

	protected override void OnRemoteReset_Internal()
	{
		base.OnRemoteReset_Internal();
		if (p_executed && m_hasBuffEffect)
		{
			if (m_buffEffectDieWithElement)
			{
				RemoveBuffEffect();
			}
			else
			{
				int freeTime = (int)((m_buffEffectDuration - (duration - m_buffEffectStartDuration)) * 1000f);
				EffectManager.FreeEffectHandleRef(m_buffEffectHandleRef, freeTime);
			}
		}
		m_buffEffectDieWithElement = false;
		m_hasBuffEffect = false;
		m_buffEffectStartDuration = 0f;
		m_buffEffectDuration = 0f;
		m_buffEffectHandleRef = default;
	}
}
