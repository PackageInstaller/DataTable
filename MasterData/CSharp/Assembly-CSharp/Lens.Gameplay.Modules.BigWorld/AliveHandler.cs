using System;
using System.Collections.Generic;
using Gameplay.Modules.Service.BigWorld.AttributeService;
using Gameplay.Utility;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveHandler : BaseHandler
{
	public ElementTriggerHandler elementTriggerHandler = new ElementTriggerHandler();

	public EventListHandler<bool> onColliderActiveChangeHandler = new EventListHandler<bool>();

	public EventListHandler<bool, int> onShowActiveChangeHandler = new EventListHandler<bool, int>();

	public EventListHandler<bool> onLogicActiveChangeHandler = new EventListHandler<bool>();

	public EventListHandler onEffecyHideDataChange = new EventListHandler();

	public EventListHandler<EntityHandle, EntityHandle> onDealDamageHandler = new EventListHandler<EntityHandle, EntityHandle>();

	public EventListHandler<EntityHandle> onDeadHandler = new EventListHandler<EntityHandle>();

	public EventListHandler<DamageRecord> onCommonDamageRecordHandler = new EventListHandler<DamageRecord>();

	public EventListHandler<DamageRecord> onUncommonDamageRecordHandler = new EventListHandler<DamageRecord>();

	public EventListHandler<AliveData, AliveData, List<int>> onElementEffectType = new EventListHandler<AliveData, AliveData, List<int>>();

	public EventListHandler<EntityHandle, EntityHandle, int> onExecuteStackElement = new EventListHandler<EntityHandle, EntityHandle, int>();

	public EventListHandler<EntityHandle> OnDodgeElementHandler = new EventListHandler<EntityHandle>();

	public EventListHandler<EntityHandle> onWeakPointChangeHandler = new EventListHandler<EntityHandle>();

	public EventListHandler onWeakLastDamageChangeTimeHandler = new EventListHandler();

	public EventListHandler<bool> onWeakStateChangeHandler = new EventListHandler<bool>();

	public EventListHandler<int> onLevalChangeHandler = new EventListHandler<int>();

	public readonly CustomEventHandler customEventHandler = new CustomEventHandler();

	public EventListHandler<int, float> fadeHandler = new EventListHandler<int, float>();

	public EventListHandler<SkillProperty.Skill> onCastSkill = new EventListHandler<SkillProperty.Skill>();

	public EventListHandler JumpedHandler = new EventListHandler();

	public EventListHandler<EMoveState> autoMoveHandler = new EventListHandler<EMoveState>();

	public EventListHandler hitCollectionStepChangeHandler = new EventListHandler();

	public EventListHandler collectionCompleteHandler = new EventListHandler();

	public EventListHandler<Vector3, Vector2> refreshPlayerMoveAxis = new EventListHandler<Vector3, Vector2>();

	public SkillEventHandler skillEventHandler = new SkillEventHandler();

	public SkillSyncEventHandler SkillSyncEventHandler = new SkillSyncEventHandler();

	public ElementEventHandler elementEventHandler = new ElementEventHandler();

	public EventListHandler eggTakeUpHandler = new EventListHandler();

	public EventListHandler eggDestroyHandler = new EventListHandler();

	public EventListHandler eggTakeUpEndHandler = new EventListHandler();

	[BlackList]
	public EventListHandler beforeAttackHandler = new EventListHandler();

	public EventListHandler<EntityHandle> startCalculateDamageHandler = new EventListHandler<EntityHandle>();

	public EventListHandler<EntityHandle> endCalculateDamageHandler = new EventListHandler<EntityHandle>();

	public EventListHandler<int> hudRegisterHandler = new EventListHandler<int>();

	public EventListHandler<int> hudUnregisterHandler = new EventListHandler<int>();

	public EventListHandler<int> railMoveCompletedHandler = new EventListHandler<int>();

	public EventListHandler<int, int, int> railMoveChangeControlHandler = new EventListHandler<int, int, int>();

	public EventListHandler onOperaReplayEndHandler = new EventListHandler();

	private EventListHandler<int, EntryInfo> attributeCacheUpdateHandler = new EventListHandler<int, EntryInfo>();

	public void AddOnLogicActiveChangeHandler(Action<bool> _action)
	{
		onLogicActiveChangeHandler.Add(_action);
	}

	public void RemoveOnLogicActiveChangeHandler(Action<bool> _action)
	{
		onLogicActiveChangeHandler.Remove(_action);
	}

	public void AddOnShowActiveChangeHandler(Action<bool, int> _action)
	{
		onShowActiveChangeHandler.Add(_action);
	}

	public void RemoveOnShowActiveChangeHandler(Action<bool, int> _action)
	{
		onShowActiveChangeHandler.Remove(_action);
	}

	public void AddOnColliderActiveChangeHandler(Action<bool> _action)
	{
		onColliderActiveChangeHandler.Add(_action);
	}

	public void RemoveOnColliderActiveChangeHandler(Action<bool> _action)
	{
		onColliderActiveChangeHandler.Remove(_action);
	}

	public void AddEffectDataChangeHandler(Action _action)
	{
		onEffecyHideDataChange.Add(_action);
	}

	public void RemoveEffectDataChangeHandler(Action _action)
	{
		onEffecyHideDataChange.Remove(_action);
	}

	public void AddOnHudRegisterHandler(Action<int> action)
	{
		hudRegisterHandler.Add(action);
	}

	public void RemoveOnHudRegisterHandler(Action<int> action)
	{
		hudRegisterHandler.Remove(action);
	}

	public void AddOnHudUnregisterHandler(Action<int> action)
	{
		hudUnregisterHandler.Add(action);
	}

	public void RemoveOnHudUnregisterHandler(Action<int> action)
	{
		hudUnregisterHandler.Remove(action);
	}

	public void InvokeTriggerEventElementHandler(ElementTriggerDataBase triggerData)
	{
		using (new ProfilerScopeName("AliveHandler.InvokeTriggerEventElementHandler"))
		{
			elementTriggerHandler.BroadElementTriggerEvent(triggerData);
		}
	}

	public void AddOnRailMoveCompletedHandler(Action<int> action)
	{
		railMoveCompletedHandler.Add(action);
	}

	public void RemoveOnRailMoveCompletedHandler(Action<int> action)
	{
		railMoveCompletedHandler.Remove(action);
	}

	public void AddOnRailMoveChangeControlHandler(Action<int, int, int> action)
	{
		railMoveChangeControlHandler.Add(action);
	}

	public void RemoveOnRailMoveChangeControlHandler(Action<int, int, int> action)
	{
		railMoveChangeControlHandler.Remove(action);
	}

	public void AddOnOperaReplayEndHandler(Action action)
	{
		onOperaReplayEndHandler.Add(action);
	}

	public void RemoveOnOperaReplayEndHandler(Action action)
	{
		onOperaReplayEndHandler.Remove(action);
	}

	public override void OnReset()
	{
		onColliderActiveChangeHandler.Clear();
		onShowActiveChangeHandler.Clear();
		attributeCacheUpdateHandler.Clear();
		onLogicActiveChangeHandler.Clear();
		onEffecyHideDataChange.Clear();
		onDealDamageHandler.Clear();
		onCommonDamageRecordHandler.Clear();
		fadeHandler.Clear();
		onCastSkill.Clear();
		JumpedHandler.Clear();
		hitCollectionStepChangeHandler.Clear();
		collectionCompleteHandler.Clear();
		refreshPlayerMoveAxis.Clear();
		customEventHandler.OnReset();
		autoMoveHandler.Clear();
		onLevalChangeHandler.Clear();
		onElementEffectType.Clear();
		onExecuteStackElement.Clear();
		eggTakeUpHandler.Clear();
		eggDestroyHandler.Clear();
		eggTakeUpEndHandler.Clear();
		onDeadHandler.Clear();
		skillEventHandler.Clear();
		beforeAttackHandler.Clear();
		elementTriggerHandler.Clear();
		SkillSyncEventHandler.Clear();
		elementEventHandler.Clear();
		hudRegisterHandler.Clear();
		hudUnregisterHandler.Clear();
		startCalculateDamageHandler.Clear();
		endCalculateDamageHandler.Clear();
		railMoveChangeControlHandler.Clear();
		railMoveCompletedHandler.Clear();
		onOperaReplayEndHandler.Clear();
		onWeakStateChangeHandler.Clear();
		if (Macro.SKILL_OPT_VALUE)
		{
			onUncommonDamageRecordHandler.Clear();
			OnDodgeElementHandler.Clear();
			onWeakPointChangeHandler.Clear();
			onWeakLastDamageChangeTimeHandler.Clear();
		}
		base.OnReset();
	}

	public void AddCustomListenerWithIntParam(int eventId, Action<int> handler)
	{
		customEventHandler.AddListenerWithParam(eventId, handler);
	}

	public void AddAttributeCacheUpdateHandler(Action<int, EntryInfo> _action)
	{
		attributeCacheUpdateHandler.Add(_action);
	}

	public void RemoveAttributeCacheUpdateHandler(Action<int, EntryInfo> _action)
	{
		attributeCacheUpdateHandler.Remove(_action);
	}

	public void InvokeAttributeCacheUpdateHandler(int key, EntryInfo info)
	{
		attributeCacheUpdateHandler?.Invoke(key, info);
	}
}
