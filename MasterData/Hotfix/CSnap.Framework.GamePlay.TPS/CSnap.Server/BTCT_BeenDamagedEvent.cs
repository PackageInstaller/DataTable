using System;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay.MessageService;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion;
using ParadoxNotion.Design;
using ParadoxNotion.Services;
using UnityEngine;

namespace CSnap.Server;

[Name("受到伤害", 0)]
[Category("行为树/实用节点")]
public class BTCT_BeenDamagedEvent : BT_ConditionTask, ICustomEventHandler
{
	[Name("保存攻击者Id", 0)]
	public BBParameter<int> AttackerId;

	[Name("保存攻击者GameObject", 0)]
	public BBParameter<GameObject> AttackerGameObject;

	private string m_EventName;

	protected override void OnEnable()
	{
		router.RegisterCustomEvent(this);
	}

	protected override void OnDisable()
	{
		router.UnregisterCustomEvent(this);
	}

	protected override bool OnCheck()
	{
		return false;
	}

	protected override string OnInit()
	{
		m_EventName = AIEventUtils.GetEventString(EAIEvent.AIBeenDamaged);
		return base.OnInit();
	}

	public virtual void OnCustomEvent(string eventName, IEventData data)
	{
		if (eventName.Equals(m_EventName, StringComparison.OrdinalIgnoreCase))
		{
			EventData<uint> eventData = (EventData<uint>)(object)data;
			AttackerId.value = (int)eventData.value;
			Entity entity = Context.AttachedEntityWorld.GetEntity(eventData.value);
			if (entity != null)
			{
				EntityActor entityActor = entity.GetEntityActor<EntityActor>();
				AttackerGameObject.value = entityActor.gameObject;
			}
			YieldReturn(value: true);
		}
	}
}
