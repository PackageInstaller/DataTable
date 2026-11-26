using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Gameplay.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using UnityEngine.Pool;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(100)]
public class TriggerElement : BaseElement
{
	private readonly TriggerElementContext m_Context = TriggerElementContext.Create();

	private readonly ElementTriggerDataBase baseTriggerData = new ElementTriggerDataBase();

	private readonly TimeTriggerHandler m_TimeTriggerHandler = new TimeTriggerHandler();

	private readonly EventTriggerHandler m_EventTriggerHandler = new EventTriggerHandler();

	private readonly TriggerTargetHelper _mTargetHelper = new TriggerTargetHelper();

	private readonly TriggerCounter m_TriggerCounter = new TriggerCounter();

	private bool m_isDynamicTarget;

	private ConfigTTriggerElementParams realConfig;

	private Action<ConfigArray<ConfigTriggerElementEffect>, ElementTriggerDataBase> m_TriggerActionDelegate;

	private Action<ConfigArray<ConfigTriggerElementEffect>, ElementTriggerDataBase> m_SwitchOffActionDelegate;

	private Action<ElementTriggerDataBase> m_TriggerHandlerActionDelegate;

	private Func<bool> m_CanNormalTriggerDelegate;

	private Func<ElementTriggerDataBase, bool> m_CanTriggerConditionDelegate;

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (TriggerElementConfig.IsTimeTrigger(m_Context))
		{
			m_TimeTriggerHandler.SetDuration(duration);
			m_TimeTriggerHandler.OnUpdate(deltaTime);
		}
		else if (TriggerElementConfig.IsEventTrigger(m_Context))
		{
			m_EventTriggerHandler.OnUpdate(deltaTime);
		}
		m_Context.SwitchElementMap.Cleanup();
	}

	public bool IsCounterTrigger()
	{
		if (m_Context.TriggerType == EElementTriggerType.TriggerEvent)
		{
			return m_Context.TriggerParam1 == 31;
		}
		return false;
	}

	private bool IsBattleStatePollTrigger()
	{
		if (m_Context.TriggerType != EElementTriggerType.TriggerEvent)
		{
			return false;
		}
		EElementTriggerEventType triggerParam = (EElementTriggerEventType)m_Context.TriggerParam1;
		if (triggerParam != EElementTriggerEventType.EnterBattle)
		{
			return triggerParam == EElementTriggerEventType.LeaveBattle;
		}
		return true;
	}

	public override bool BeforeExecute()
	{
		if (WorldAdapter.GetPlayerIsUnbelievable() && p_attacker.entity?.data.campType != p_executor.entity.data.campType)
		{
			return false;
		}
		base.BeforeExecute();
		m_Context.LastTriggerTime = -1111;
		m_Context.LastTriggerOpTimeMs = 0uL;
		m_Context.CurrentTriggerFrequency = 0;
		baseTriggerData.source = p_attacker;
		baseTriggerData.target = p_executor;
		baseTriggerData.self = p_executor;
		ElementFormulaData elementFormulaConfig = BattleConfigManager.elementFormulaConfig;
		_mTargetHelper.GetTriggerCheckTarget(m_Context.TriggerTargetList, m_Context.TriggerTargetParam1, m_Context.TriggerTargetParam2, baseTriggerData, baseTriggerData, m_Context.TriggerTargetType);
		if (TriggerElementConfig.IsEventTrigger(m_Context))
		{
			m_isDynamicTarget = CheckIsDynamicTarget();
			if (m_Context.TriggerTargetList.Count == 0 && !m_isDynamicTarget)
			{
				free = true;
				return false;
			}
		}
		float num = elementFormulaConfig.GetId(baseIntParams[0]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		if ((float)BuffService.RandomRange(this, 0, 10000) > num * 10000f)
		{
			free = true;
			return false;
		}
		return true;
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		realConfig = param.ReadAs<ConfigTTriggerElementParams>();
		ParseBase(realConfig, source, verifyInfo);
		ConfigTTriggerElementParams triggerParams = realConfig;
		m_Context.TriggerIntervalCount = 0;
		m_Context.CurrentTriggerFrequency = 0;
		m_Context.Count = 0;
		isLasting = true;
		m_Context.TimeExeFirstFrame = triggerParams.timeExeFirstFrame && triggerParams.triggerType == EElementTriggerType.TimeEvent;
		TriggerElementConfig.Parse(triggerParams, m_Context);
		m_TriggerCounter.Initialize(m_Context.CfgTriggerFrequency, m_Context.CfgTriggerCounter, m_Context.TriggerType);
		InitializeHandlers();
	}

	protected override void OnInitTotalTime()
	{
		totalTime = CheckIsForever(realConfig.duration) / 1000.ToFloat();
	}

	public override void Combine(IElement element)
	{
		base.Combine(element);
		TriggerElement triggerElement = element as TriggerElement;
		free = false;
		if (element.endTime > endTime)
		{
			totalTime = duration + element.totalTime;
		}
		numberLayers = MyMath.Min(numberLayers + 1, combineNumber);
		baseTriggerData.source = p_attacker;
		baseTriggerData.target = p_executor;
		baseTriggerData.self = p_executor;
		base.Execute();
		for (int i = 0; i < triggerElement.m_Context.ChildElementList.Count; i++)
		{
			m_Context.ChildElementList.Add(triggerElement.m_Context.ChildElementList.get_Item(i));
		}
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		TriggerElement obj = element as TriggerElement;
		obj.totalTime = totalTime;
		obj.m_Context.Interval = m_Context.Interval;
		obj.m_Context.TriggerType = m_Context.TriggerType;
		obj.m_Context.TriggerParam1 = m_Context.TriggerParam1;
		obj.m_Context.TriggerParam2 = m_Context.TriggerParam2;
		obj.m_Context.TriggerTargetType = m_Context.TriggerTargetType;
		obj.m_Context.ZeroTriggerTargetType = m_Context.ZeroTriggerTargetType;
		obj.m_Context.FinishTriggerTargetType = m_Context.FinishTriggerTargetType;
		obj.m_Context.CfgTriggerCounter = m_Context.CfgTriggerCounter;
		obj.m_Context.TriggerIntervalCount = m_Context.TriggerIntervalCount;
		obj.m_Context.TriggerIntervalTimes = m_Context.TriggerIntervalTimes;
		obj.m_Context.TriggerConditionType = m_Context.TriggerConditionType;
		obj.m_Context.ZeroTriggerConditionType = m_Context.ZeroTriggerConditionType;
		obj.m_Context.FinishTriggerConditionType = m_Context.FinishTriggerConditionType;
		obj.m_Context.DeleteChildElementWhenFree = m_Context.DeleteChildElementWhenFree;
		obj.m_Context.CurrentTriggerFrequency = m_Context.CurrentTriggerFrequency;
		obj.m_Context.CfgTriggerFrequency = m_Context.CfgTriggerFrequency;
		obj.m_Context.TriggerInterval = m_Context.TriggerInterval;
		obj.m_Context.LastTriggerTime = m_Context.LastTriggerTime;
		obj.m_Context.LastTriggerOpTimeMs = m_Context.LastTriggerOpTimeMs;
		obj.m_Context.TriggerTargetParam1 = m_Context.TriggerTargetParam1;
		obj.m_Context.TriggerTargetParam2 = m_Context.TriggerTargetParam2;
		obj.m_Context.ZeroTriggerTargetParam1 = m_Context.ZeroTriggerTargetParam1;
		obj.m_Context.ZeroTriggerTargetParam2 = m_Context.ZeroTriggerTargetParam2;
		obj.m_Context.FinishTriggerTargetParam1 = m_Context.FinishTriggerTargetParam1;
		obj.m_Context.FinishTriggerTargetParam2 = m_Context.FinishTriggerTargetParam2;
		obj.m_Context.StackTriggerType = m_Context.StackTriggerType;
		obj.m_Context.TimeExeFirstFrame = m_Context.TimeExeFirstFrame;
		obj.m_Context.BattlePollInitialized = false;
		obj.m_Context.LastInBattleStates.Clear();
		obj.m_EventTriggerHandler.ResetBattleMonitor();
		obj.m_Context.FinishEffectList = m_Context.FinishEffectList;
		obj.m_Context.ZeroEffectList = m_Context.ZeroEffectList;
		obj.m_Context.TriggerEffectList = m_Context.TriggerEffectList;
		obj.m_Context.TriggerConditionList = m_Context.TriggerConditionList;
		obj.m_Context.ZeroTriggerConditionList = m_Context.ZeroTriggerConditionList;
		obj.m_Context.FinishTriggerConditionList = m_Context.FinishTriggerConditionList;
		obj.m_TriggerCounter.Initialize(m_Context.CfgTriggerFrequency, m_Context.CfgTriggerCounter, m_Context.TriggerType);
		obj.m_TriggerCounter.SetCount(m_TriggerCounter.CurrentCount);
		obj.InitializeHandlers();
	}

	public override void Execute()
	{
		m_EventTriggerHandler.RegisterToTargets();
		if (m_isDynamicTarget)
		{
			RegisterDynamicTargetListeners();
		}
		base.Execute();
		if (m_Context.ZeroEffectList != null && m_Context.ZeroEffectList.Count > 0 && !m_Context.TimeExeFirstFrame)
		{
			_mTargetHelper.GetTriggerCheckTarget(m_Context.ZeroTriggerTargetList, m_Context.ZeroTriggerTargetParam1, m_Context.ZeroTriggerTargetParam2, baseTriggerData, baseTriggerData, m_Context.ZeroTriggerTargetType);
			if (CanZeroTrigger())
			{
				Trigger(m_Context.ZeroEffectList, baseTriggerData, countToCounter: false);
			}
		}
	}

	protected override void OnReset_Internal()
	{
		if (p_executed)
		{
			if (m_Context.DeleteChildElementWhenFree)
			{
				foreach (var (num, executorID, executorUUID) in m_Context.ChildElementList)
				{
					AliveElementSystem.FreeChildElementByUniqueID(num, executorID, executorUUID);
				}
				m_Context.SwitchElementMap.FreeAll();
			}
			m_EventTriggerHandler.UnregisterFromTargets();
			if (m_isDynamicTarget)
			{
				UnregisterDynamicTargetListeners();
			}
			if (m_Context.FinishEffectList != null && m_Context.FinishEffectList.Count > 0)
			{
				_mTargetHelper.GetTriggerCheckTarget(m_Context.FinishTriggerTargetList, m_Context.FinishTriggerTargetParam1, m_Context.FinishTriggerTargetParam2, baseTriggerData, baseTriggerData, m_Context.FinishTriggerTargetType);
				if (CanFinishTrigger())
				{
					Trigger(m_Context.FinishEffectList, baseTriggerData, countToCounter: false);
				}
			}
		}
		ResetTriggerState();
	}

	protected override void OnRemoteReset_Internal()
	{
		ResetTriggerState();
	}

	protected override void OnSwitchToLocal()
	{
		base.OnSwitchToLocal();
		m_EventTriggerHandler.RegisterToTargets();
		if (m_isDynamicTarget)
		{
			RegisterDynamicTargetListeners();
		}
	}

	protected override void OnSwitchToRemote()
	{
		base.OnSwitchToRemote();
		m_EventTriggerHandler.UnregisterFromTargets();
		if (m_isDynamicTarget)
		{
			UnregisterDynamicTargetListeners();
		}
	}

	public override void CollectAttributeEntries(List<AttributeEntry> attributeEntries)
	{
		base.CollectAttributeEntries(attributeEntries);
		AttributeEntry attributeEntry = ProtoFactory.Get<AttributeEntry>();
		attributeEntry.key = 4;
		ulong[] array = attributeEntry.RentUi64DicValues(m_Context.TriggerTargetList.Count);
		for (int i = 0; i < m_Context.TriggerTargetList.Count; i++)
		{
			AliveEntity entity = m_Context.TriggerTargetList.get_Item(i).GetEntity<AliveEntity>();
			if (entity != null)
			{
				array[i] = entity.data.UUID;
			}
			else
			{
				array[i] = 0uL;
			}
		}
		attributeEntries.Add(attributeEntry);
		AttributeEntry attributeEntry2 = ProtoFactory.Get<AttributeEntry>();
		attributeEntry2.key = 5;
		uint[] array2 = attributeEntry2.RentUi32Values(4);
		array2[0] = (uint)m_Context.Count;
		array2[1] = (uint)m_TriggerCounter.CurrentCount;
		array2[2] = (uint)m_Context.TriggerIntervalCount;
		array2[3] = (uint)m_Context.CurrentTriggerFrequency;
		attributeEntries.Add(attributeEntry2);
	}

	public override void OverrideAttributeEntries(List<AttributeEntry> attributeEntries)
	{
		base.OverrideAttributeEntries(attributeEntries);
		foreach (AttributeEntry attributeEntry in attributeEntries)
		{
			if (attributeEntry.key == 4)
			{
				m_Context.TriggerTargetList.Clear();
				if (attributeEntry.ui64DicValues == null)
				{
					continue;
				}
				ulong[] ui64DicValues = attributeEntry.ui64DicValues;
				for (int i = 0; i < ui64DicValues.Length; i++)
				{
					EntityHandle aliveEntityByUUIDFast = EntityManager.GetAliveEntityByUUIDFast(ui64DicValues[i]);
					if (aliveEntityByUUIDFast != null)
					{
						m_Context.TriggerTargetList.Add(aliveEntityByUUIDFast);
					}
				}
			}
			else if (attributeEntry.key == 5)
			{
				m_Context.Count = (int)attributeEntry.ui32Values[0];
				m_TriggerCounter.SetCount((int)attributeEntry.ui32Values[1]);
				m_Context.TriggerIntervalCount = (int)attributeEntry.ui32Values[2];
				m_Context.CurrentTriggerFrequency = (int)attributeEntry.ui32Values[3];
			}
		}
	}

	public override void SetChildElement(IElement element)
	{
		base.SetChildElement(element);
		if (!element.free && element.isLasting && m_Context.DeleteChildElementWhenFree && element.executor?.entity?.data is AliveData aliveData && !m_Context.ChildElementList.Exists(((ulong uniqueId, int executorEntityId, ulong executorUUID) child) => child.uniqueId == element.uniqueId))
		{
			m_Context.ChildElementList.Add((element.uniqueId, aliveData.entityId, aliveData.UUID));
		}
	}

	private void ResetTriggerState()
	{
		m_Context.Reset();
		m_TriggerCounter.Reset();
		m_EventTriggerHandler.ResetBattleMonitor();
		totalTime = 0f;
		m_isDynamicTarget = false;
	}

	private void InitializeHandlers()
	{
		if (m_TriggerActionDelegate == null)
		{
			m_TriggerActionDelegate = Trigger;
		}
		if (m_SwitchOffActionDelegate == null)
		{
			m_SwitchOffActionDelegate = SwitchOffTrigger;
		}
		if (m_TriggerHandlerActionDelegate == null)
		{
			m_TriggerHandlerActionDelegate = TriggerEventElementHandler;
		}
		if (m_CanNormalTriggerDelegate == null)
		{
			m_CanNormalTriggerDelegate = CanNormalTrigger;
		}
		if (m_CanTriggerConditionDelegate == null)
		{
			m_CanTriggerConditionDelegate = CanTriggerCondition;
		}
		m_TimeTriggerHandler.Initialize(m_Context, baseTriggerData, this, m_TriggerActionDelegate, m_CanNormalTriggerDelegate);
		m_EventTriggerHandler.Initialize(m_Context, baseTriggerData, this, m_TriggerActionDelegate, m_SwitchOffActionDelegate, m_TriggerHandlerActionDelegate, m_CanTriggerConditionDelegate);
	}

	private void TriggerEventElementHandler(ElementTriggerDataBase triggerData)
	{
		m_EventTriggerHandler.HandleTriggerEvent(triggerData);
	}

	private bool CanTriggerCondition(ElementTriggerDataBase triggerData)
	{
		bool flag;
		using (new ProfilerScopeName("TE.CTC.check1.counter"))
		{
			flag = m_TriggerCounter.CanTrigger();
		}
		if (!flag)
		{
			return false;
		}
		bool flag2;
		using (new ProfilerScopeName("TE.CTC.check2.paramType"))
		{
			flag2 = m_Context.TriggerParam1 != (int)triggerData.triggerEventType;
		}
		if (flag2)
		{
			return false;
		}
		using (new ProfilerScopeName("TE.CTC.check3.localTime"))
		{
			float num = m_Context.LastTriggerTime;
			bool flag3;
			if (triggerData.opTimeMs != 0)
			{
				ulong lastTriggerOpTimeMs = m_Context.LastTriggerOpTimeMs;
				flag3 = lastTriggerOpTimeMs == 0L || ((triggerData.opTimeMs >= lastTriggerOpTimeMs) ? (((triggerData.opTimeMs >= lastTriggerOpTimeMs) ? (triggerData.opTimeMs - lastTriggerOpTimeMs) : 0) >= (ulong)MathF.Round((float)m_Context.TriggerInterval * 1000f)) : (TimeManager.localTime - num >= m_Context.TriggerInterval));
			}
			else
			{
				flag3 = TimeManager.localTime - num >= m_Context.TriggerInterval;
			}
			if (!flag3)
			{
				return false;
			}
		}
		return CheckCondition(TTriggerElementParams.TriggerConditionType.Trigger, triggerData);
	}

	private bool CanNormalTrigger()
	{
		return CheckCondition(TTriggerElementParams.TriggerConditionType.Time, baseTriggerData);
	}

	private bool CanZeroTrigger()
	{
		return CheckCondition(TTriggerElementParams.TriggerConditionType.Zero, baseTriggerData);
	}

	private bool CanFinishTrigger()
	{
		return CheckCondition(TTriggerElementParams.TriggerConditionType.Finish, baseTriggerData);
	}

	private bool CheckCondition(TTriggerElementParams.TriggerConditionType conditionType, ElementTriggerDataBase triggerData)
	{
		using (new ProfilerScopeName("TriggerElement CheckCondition"))
		{
			ConfigArray<ConfigTriggerElementCondition> conditionList = default;
			EElementTriggerConditionType triggerConditionType = EElementTriggerConditionType.AND;
			using (new ProfilerScopeName("TE.CheckCondition.ctxCfg"))
			{
				switch (conditionType)
				{
				case TTriggerElementParams.TriggerConditionType.Trigger:
				case TTriggerElementParams.TriggerConditionType.Time:
					conditionList = m_Context.TriggerConditionList;
					triggerConditionType = m_Context.TriggerConditionType;
					break;
				case TTriggerElementParams.TriggerConditionType.Zero:
					conditionList = m_Context.ZeroTriggerConditionList;
					triggerConditionType = m_Context.ZeroTriggerConditionType;
					break;
				case TTriggerElementParams.TriggerConditionType.Finish:
					conditionList = m_Context.FinishTriggerConditionList;
					triggerConditionType = m_Context.FinishTriggerConditionType;
					break;
				}
			}
			AliveData selfData;
			AliveData targetData;
			AliveData sourceData;
			using (new ProfilerScopeName("TE.CheckCondition.dataLookup"))
			{
				selfData = triggerData.self?.GetEntity<AliveEntity>()?.data ?? p_attackerData;
				targetData = triggerData.target?.GetEntity<AliveEntity>()?.data ?? p_executeData;
				sourceData = triggerData.source?.GetEntity<AliveEntity>()?.data ?? p_sourceData;
			}
			using (new ProfilerScopeName("TE.CheckCondition.evalCall"))
			{
				return ConditionEvaluator.Evaluate(conditionType, triggerConditionType, conditionList, triggerData, selfData, targetData, sourceData, m_Context.TriggerTargetList, this, functionParams);
			}
		}
	}

	private void SwitchOffTrigger(ConfigArray<ConfigTriggerElementEffect> effectList, ElementTriggerDataBase triggerData)
	{
		if (triggerData.target == null)
		{
			triggerData.target = p_executor;
		}
		for (int i = 0; i < effectList.Count; i++)
		{
			ConfigTriggerElementEffect configTriggerElementEffect = effectList[i];
			_mTargetHelper.GetTriggerTarget(triggerData, baseTriggerData, (int)configTriggerElementEffect.targetType, configTriggerElementEffect.param2, onlyCheck: true, m_Context.TargetList);
			if (m_Context.TargetList.Count > 0 && configTriggerElementEffect.effectType == TTriggerElementParams.ETriggerEffectType.CastSkill && m_Context.SwitchElementMap.ContainsKey(i))
			{
				m_Context.SwitchElementMap.Get(i).free = true;
				m_Context.SwitchElementMap.Remove(i);
			}
		}
	}

	private void Trigger(ConfigArray<ConfigTriggerElementEffect> effectList, ElementTriggerDataBase triggerData)
	{
		Trigger(effectList, triggerData, countToCounter: true);
	}

	private void Trigger(ConfigArray<ConfigTriggerElementEffect> effectList, ElementTriggerDataBase triggerData, bool countToCounter)
	{
		using (new ProfilerScopeName("TriggerElement Trigger"))
		{
			using (new ProfilerScopeName("TE.Trigger.inner"))
			{
				using (new ProfilerScopeName("TE.Trigger.inner.counter"))
				{
					if (countToCounter)
					{
						m_TriggerCounter.Increment();
						if (m_TriggerCounter.IsMaxReached())
						{
							free = true;
						}
					}
				}
				if (triggerData.target == null)
				{
					triggerData.target = p_executor;
				}
				for (int i = 0; i < effectList.Count; i++)
				{
					ConfigTriggerElementEffect effect;
					using (new ProfilerScopeName("TE.Trigger.inner.effectCfg"))
					{
						effect = effectList[i];
					}
					using (new ProfilerScopeName("TE.Trigger.getTargets"))
					{
						_mTargetHelper.GetTriggerTarget(triggerData, baseTriggerData, (int)effect.targetType, effect.param2, onlyCheck: false, m_Context.TargetList);
					}
					List<EntityHandle> list;
					using (new ProfilerScopeName("TE.Trigger.inner.tempList"))
					{
						list = CollectionPool<List<EntityHandle>, EntityHandle>.Get();
						list.AddRange(m_Context.TargetList);
					}
					foreach (EntityHandle item in list)
					{
						IEffectExecutor effectExecutor;
						using (new ProfilerScopeName("TE.Trigger.inner.getExecutor"))
						{
							effectExecutor = EffectExecutorFactory.GetExecutor(effect.effectType);
						}
						using (new ProfilerScopeName("TE.Trigger.executorExecute"))
						{
							effectExecutor?.Execute(effect, item, i, triggerData, baseTriggerData, m_Context, this);
						}
					}
					CollectionPool<List<EntityHandle>, EntityHandle>.Release(list);
				}
				using (new ProfilerScopeName("TE.Trigger.sync"))
				{
					if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
					{
						BuffService.MultipleSyncElement(3, this);
					}
				}
			}
		}
	}

	private bool CheckIsDynamicTarget()
	{
		if (!TriggerElementGetTarget.IsPlayerCampTarget(m_Context.TriggerTargetType))
		{
			return false;
		}
		if (!tags.Contains(1000) && !tags.Contains(1001) && !tags.Contains(1002))
		{
			return tags.Contains(1004);
		}
		return true;
	}

	private void RegisterDynamicTargetListeners()
	{
		switch ((EElementTriggerTargetType)m_Context.TriggerTargetType)
		{
		case EElementTriggerTargetType.SelfPet:
		case EElementTriggerTargetType.Pet:
		case EElementTriggerTargetType.ControllingPet:
		case EElementTriggerTargetType.AllPet:
		case EElementTriggerTargetType.BackfieldPets:
			EventManager.AddEvent(EEventType.TriggerElementPetAdd, OnDynamicTargetUpdate);
			EventManager.AddEvent(EEventType.TriggerElementPetRemove, OnDynamicTargetUpdate);
			EventManager.AddEvent(EEventType.TriggerElementHeroEnter, OnDynamicTargetUpdate);
			EventManager.AddEvent(EEventType.TriggerElementHeroLeave, OnDynamicTargetUpdate);
			break;
		case EElementTriggerTargetType.ControllingHero:
		case EElementTriggerTargetType.AllHero:
		case EElementTriggerTargetType.BackfieldHeroes:
		case EElementTriggerTargetType.AllyHero:
			EventManager.AddEvent(EEventType.TriggerElementHeroEnter, OnDynamicTargetUpdate);
			EventManager.AddEvent(EEventType.TriggerElementHeroLeave, OnDynamicTargetUpdate);
			break;
		default:
			EventManager.AddEvent(EEventType.TriggerElementPetAdd, OnDynamicTargetUpdate);
			EventManager.AddEvent(EEventType.TriggerElementPetRemove, OnDynamicTargetUpdate);
			EventManager.AddEvent(EEventType.TriggerElementHeroEnter, OnDynamicTargetUpdate);
			EventManager.AddEvent(EEventType.TriggerElementHeroLeave, OnDynamicTargetUpdate);
			break;
		}
	}

	private void UnregisterDynamicTargetListeners()
	{
		EventManager.RemoveEvent(EEventType.TriggerElementPetAdd, OnDynamicTargetUpdate);
		EventManager.RemoveEvent(EEventType.TriggerElementPetRemove, OnDynamicTargetUpdate);
		EventManager.RemoveEvent(EEventType.TriggerElementHeroEnter, OnDynamicTargetUpdate);
		EventManager.RemoveEvent(EEventType.TriggerElementHeroLeave, OnDynamicTargetUpdate);
	}

	private void OnDynamicTargetUpdate(EEventType eventType, BaseEventArgs args)
	{
		if (!free && p_executed)
		{
			m_EventTriggerHandler.UnregisterFromTargets();
			_mTargetHelper.GetTriggerCheckTarget(m_Context.TriggerTargetList, m_Context.TriggerTargetParam1, m_Context.TriggerTargetParam2, baseTriggerData, baseTriggerData, m_Context.TriggerTargetType);
			m_EventTriggerHandler.RegisterToTargets();
		}
	}
}
