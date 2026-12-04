using System;
using CustomGamePlay.MessageService;
using NodeCanvas.Framework;
using ParadoxNotion;
using ParadoxNotion.Design;
using ParadoxNotion.Services;

namespace CSnap.Core;

[Name("接受AI事件带参并设置参数", 0)]
[Category("Bot/实用节点")]
public class BTAT_CheckAIEventWithParams<T> : BT_ConditionTask, ICustomEventHandler
{
	[RequiredField]
	[Name("监听事件", 0)]
	public EAIEvent Event;

	[Name("Set Value To", 0)]
	public BBParameter<T> Value;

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
		m_EventName = Event.ToString();
		return base.OnInit();
	}

	public virtual void OnCustomEvent(string eventName, IEventData data)
	{
		if (eventName.Equals(m_EventName, StringComparison.OrdinalIgnoreCase) && (data is EventData<T> || data.valueBoxed is T))
		{
			object valueBoxed = data.valueBoxed;
			Value.value = (T)valueBoxed;
			YieldReturn(value: true);
		}
	}
}
