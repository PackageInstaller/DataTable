using System;
using CSnap.Core;
using CustomGamePlay.MessageService;
using ParadoxNotion;
using ParadoxNotion.Design;
using ParadoxNotion.Services;

namespace CSnap.Server;

[Name("接受AI事件", 0)]
[Category("行为树/实用节点")]
public class BTCT_CheckEvent : BT_ConditionTask, ICustomEventHandler
{
	[RequiredField]
	[Name("监听事件", 0)]
	public EAIEvent Event;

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
		if (eventName.Equals(m_EventName, StringComparison.OrdinalIgnoreCase))
		{
			YieldReturn(value: true);
		}
	}
}
