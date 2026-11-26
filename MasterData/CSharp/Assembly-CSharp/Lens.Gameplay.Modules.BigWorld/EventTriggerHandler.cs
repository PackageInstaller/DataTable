using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Table;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

internal class EventTriggerHandler : ITriggerHandler
{
	private TriggerElementContext m_Context;

	private ElementTriggerDataBase m_BaseTriggerData;

	private TriggerElement m_Owner;

	private BattleStateMonitor m_BattleStateMonitor;

	private Action<ConfigArray<ConfigTriggerElementEffect>, ElementTriggerDataBase> m_TriggerAction;

	private Action<ConfigArray<ConfigTriggerElementEffect>, ElementTriggerDataBase> m_SwitchOffAction;

	private Action<ElementTriggerDataBase> m_TriggerHandlerAction;

	private Func<ElementTriggerDataBase, bool> m_CanTriggerFunc;

	private Action<ElementTriggerDataBase> m_HandleTriggerEventDelegate;

	public void Initialize(TriggerElementContext context, ElementTriggerDataBase baseTriggerData, TriggerElement owner, Action<ConfigArray<ConfigTriggerElementEffect>, ElementTriggerDataBase> triggerAction, Action<ConfigArray<ConfigTriggerElementEffect>, ElementTriggerDataBase> switchOffAction, Action<ElementTriggerDataBase> triggerHandlerAction, Func<ElementTriggerDataBase, bool> canTriggerFunc)
	{
		m_Context = context;
		m_BaseTriggerData = baseTriggerData;
		m_Owner = owner;
		m_TriggerAction = triggerAction;
		m_SwitchOffAction = switchOffAction;
		m_TriggerHandlerAction = triggerHandlerAction;
		m_CanTriggerFunc = canTriggerFunc;
		if (m_BattleStateMonitor == null)
		{
			m_BattleStateMonitor = new BattleStateMonitor();
		}
	}

	public bool CanTrigger(ElementTriggerDataBase triggerData)
	{
		return m_CanTriggerFunc?.Invoke(triggerData) ?? false;
	}

	public void OnTrigger(ElementTriggerDataBase triggerData)
	{
	}

	public void HandleTriggerEvent(ElementTriggerDataBase triggerData)
	{
		using (new ProfilerScopeName("ETH.HandleTriggerEvent"))
		{
			using (new ProfilerScopeName("ETH.HTF.preChecks"))
			{
				if (m_Context.TriggerType == EElementTriggerType.TimeEvent || m_Context.TriggerParam1 != (int)triggerData.triggerEventType)
				{
					return;
				}
			}
			using (new ProfilerScopeName("ETH.HTF.canTrigger.invoke"))
			{
				if (!CanTrigger(triggerData))
				{
					m_SwitchOffAction?.Invoke(m_Context.TriggerEffectList, triggerData);
					return;
				}
			}
			using (new ProfilerScopeName("ETH.HTF.interval"))
			{
				m_Context.TriggerIntervalCount++;
				if (m_Context.TriggerIntervalCount < m_Context.TriggerIntervalTimes)
				{
					m_SwitchOffAction?.Invoke(m_Context.TriggerEffectList, triggerData);
					if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
					{
						BuffService.MultipleSyncElement(3, m_Owner);
					}
					return;
				}
				m_Context.TriggerIntervalCount = 0;
				if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
				{
					BuffService.MultipleSyncElement(3, m_Owner);
				}
				m_Context.LastTriggerTime = TimeManager.localTime;
				if (triggerData.opTimeMs != 0)
				{
					m_Context.LastTriggerOpTimeMs = triggerData.opTimeMs;
				}
			}
			using (new ProfilerScopeName("ETH.HTF.beforeTrigger"))
			{
				ProcessBeforeTrigger(triggerData);
			}
			using (new ProfilerScopeName("ETH.HTF.fire.triggerInvoke"))
			{
				m_TriggerAction?.Invoke(m_Context.TriggerEffectList, triggerData);
			}
			using (new ProfilerScopeName("ETH.HTF.fire.debugLog"))
			{
				TriggerElementDebug.TriggerDebugLog(triggerData, m_Owner, m_Context.TriggerTargetList);
			}
		}
	}

	private void ProcessBeforeTrigger(ElementTriggerDataBase triggerData)
	{
		if (triggerData.triggerEventType == EElementTriggerEventType.BeforeCountermeasuresDamage && m_BaseTriggerData.self.IsValid() && m_BaseTriggerData.self.entity.data.entityType == EEntityType.Hero)
		{
			TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(m_Owner.skillId);
			if (!(data == null))
			{
				List<int> skillTag = data.GetSkillTag();
				ProcessCountermeasuresNotice(skillTag);
			}
		}
	}

	private void ProcessCountermeasuresNotice(List<int> skillTag)
	{
		if (skillTag.Contains(20))
		{
			SendCountermeasuresNotice(ESkillTagType.CountermeasuresDodge);
		}
		else if (skillTag.Contains(18))
		{
			SendCountermeasuresNotice(ESkillTagType.CountermeasuresDefenseSkill);
		}
		else if (skillTag.Contains(19))
		{
			SendCountermeasuresNotice(ESkillTagType.CountermeasuresPerfectDefenseSkill);
		}
	}

	private void SendCountermeasuresNotice(ESkillTagType tagType)
	{
		CountermeasuresNoticeArgs countermeasuresNoticeArgs = ClassManager.Get<CountermeasuresNoticeArgs>();
		countermeasuresNoticeArgs.skillTag = (int)tagType;
		countermeasuresNoticeArgs.entityId = m_BaseTriggerData.self.entity.data.entityId;
		countermeasuresNoticeArgs.entity = m_BaseTriggerData.self;
		EntityManager.MainPlayer.entity?.DispatchUIEvent(EUIEventType.Countermeasures, countermeasuresNoticeArgs);
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_Context.TriggerType == EElementTriggerType.TriggerEvent)
		{
			UpdateBattleStatePoll();
		}
	}

	private void UpdateBattleStatePoll()
	{
		if (!TriggerElementConfig.IsBattleStatePollTrigger(m_Context) || m_Context.TriggerTargetList.Count == 0)
		{
			return;
		}
		if (!m_BattleStateMonitor.IsInitialized)
		{
			m_BattleStateMonitor.Initialize(m_Context.TriggerTargetList);
			return;
		}
		EElementTriggerEventType triggerParam = (EElementTriggerEventType)m_Context.TriggerParam1;
		foreach (int item in m_BattleStateMonitor.CheckEdgeTriggers(m_Context.TriggerTargetList, triggerParam))
		{
			EntityHandle entityHandle = m_Context.TriggerTargetList.get_Item(item);
			using ElementTriggerDataBase obj = SkillUtility.GetElementTriggerData<ElementTriggerDataBase>(entityHandle, entityHandle, null, triggerParam);
			m_TriggerHandlerAction?.Invoke(obj);
		}
	}

	public void OnReset()
	{
		m_Context.TriggerIntervalCount = 0;
		m_Context.LastTriggerTime = -1;
		m_Context.LastTriggerOpTimeMs = 0uL;
		m_BattleStateMonitor.Reset();
	}

	public void RegisterToTargets()
	{
		if (m_Context.TriggerType == EElementTriggerType.TriggerEvent && !TriggerElementConfig.IsBattleStatePollTrigger(m_Context))
		{
			if (m_HandleTriggerEventDelegate == null)
			{
				m_HandleTriggerEventDelegate = HandleTriggerEvent;
			}
			for (int i = 0; i < m_Context.TriggerTargetList.Count; i++)
			{
				m_Context.TriggerTargetList.get_Item(i).GetEntity<AliveEntity>()?.handler.elementTriggerHandler.RegisterElementTriggerHandler(m_HandleTriggerEventDelegate);
			}
		}
	}

	public void UnregisterFromTargets()
	{
		if (m_Context.TriggerType != EElementTriggerType.TriggerEvent || TriggerElementConfig.IsBattleStatePollTrigger(m_Context))
		{
			return;
		}
		for (int i = 0; i < m_Context.TriggerTargetList.Count; i++)
		{
			AliveEntity entity = m_Context.TriggerTargetList.get_Item(i).GetEntity<AliveEntity>();
			if (entity != null && entity.handler != null)
			{
				entity.handler.elementTriggerHandler.RemoveElementTriggerHandle(m_HandleTriggerEventDelegate ?? new Action<ElementTriggerDataBase>(HandleTriggerEvent));
			}
		}
	}

	public void ResetBattleMonitor()
	{
		m_BattleStateMonitor?.Reset();
	}
}
