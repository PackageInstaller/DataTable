using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Core;

namespace Lens.Gameplay.Modules.BigWorld;

public class SmartTriggerManager : Singleton<SmartTriggerManager>
{
	private readonly Dictionary<int, EventListHandler<BaseTriggerParams>> eventTriggers = new Dictionary<int, EventListHandler<BaseTriggerParams>>(100);

	private List<BaseElement> m_exitFreeList = new List<BaseElement>(4);

	public override void Ctor()
	{
		base.Ctor();
		EventAdapter<ETriggerType>.CreateInstance();
	}

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
	}

	public override void EnterGame()
	{
		base.EnterGame();
		InitTriggerType();
		InitTriggerAction();
	}

	public override void ExitGame()
	{
		base.ExitGame();
		eventTriggers.Clear();
		m_exitFreeList.Clear();
	}

	public static void RegistEventTrigger(ETriggerType type, EventListHandler<BaseTriggerParams> handler)
	{
		Singleton<SmartTriggerManager>.p_instance.eventTriggers.Add((int)type, handler);
	}

	public static void RegisterEventTrigger(ETriggerType type, Action<BaseTriggerParams> handler)
	{
		using (new ProfilerScopeName("STM.RegisterEventTrigger"))
		{
			if (Singleton<SmartTriggerManager>.p_instance != null)
			{
				if (!Singleton<SmartTriggerManager>.p_instance.eventTriggers.ContainsKey((int)type))
				{
					Singleton<SmartTriggerManager>.p_instance.eventTriggers.Add((int)type, new EventListHandler<BaseTriggerParams>());
				}
				Singleton<SmartTriggerManager>.p_instance.eventTriggers.get_Item((int)type).Add(handler);
			}
		}
	}

	public static void Trigger(ETriggerType type, BaseTriggerParams triggerParams)
	{
		if (Singleton<SmartTriggerManager>.p_instance.eventTriggers.ContainsKey((int)type))
		{
			Singleton<SmartTriggerManager>.p_instance.eventTriggers.get_Item((int)type).Invoke(triggerParams);
		}
	}

	public static void UnregisterEventTrigger(ETriggerType type, Action<BaseTriggerParams> handler)
	{
		if (Singleton<SmartTriggerManager>.p_instance != null)
		{
			if (Singleton<SmartTriggerManager>.p_instance.eventTriggers.ContainsKey((int)type))
			{
				Singleton<SmartTriggerManager>.p_instance.eventTriggers.get_Item((int)type).Remove(handler);
			}
		}
	}

	private void InitTriggerType()
	{
		eventTriggers.Add(1, new EventListHandler<BaseTriggerParams>());
		eventTriggers.Add(2, new EventListHandler<BaseTriggerParams>());
	}

	private void InitTriggerAction()
	{
		eventTriggers.get_Item(1).Add(ElementClear);
		eventTriggers.get_Item(2).Add(ElementClearWithEntity);
	}

	private void ElementClearWithEntity(BaseTriggerParams args)
	{
		EntityExitBattleTriggerParams entityExitBattleTriggerParams = args as EntityExitBattleTriggerParams;
		BuffElementClear(entityExitBattleTriggerParams.entity);
	}

	private void ElementClear(BaseTriggerParams args)
	{
		foreach (EntityHandle allHero in EntityManager.GetAllHeroes())
		{
			BuffElementClear(allHero);
			BuffElementClear(allHero.GetEntity<HeroEntity>().data.petEntity);
		}
	}

	private void BuffElementClear(EntityHandle aliveEntity)
	{
		if (aliveEntity == null || aliveEntity.GetEntity<AliveEntity>() == null)
		{
			return;
		}
		List<BaseElement> existElements = aliveEntity.GetEntity<AliveEntity>().data.elementProperty.existElements;
		for (int i = 0; i < existElements.Count; i++)
		{
			BaseElement baseElement = existElements.get_Item(i);
			if (baseElement.exitBattleClear || baseElement.clearType.HasFlag(EElementClearType.ExitBattleClear))
			{
				m_exitFreeList.Add(baseElement);
			}
		}
		foreach (BaseElement exitFree in m_exitFreeList)
		{
			using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
			filterElementTransmitArgs.uniqueId = exitFree.uniqueId;
			aliveEntity.entity.Transmit(ETransmitType.FreeElement, filterElementTransmitArgs);
		}
		m_exitFreeList.Clear();
	}
}
