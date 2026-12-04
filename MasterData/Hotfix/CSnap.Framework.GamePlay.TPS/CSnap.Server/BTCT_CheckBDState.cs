using System;
using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion;
using ParadoxNotion.Design;
using ParadoxNotion.Services;

namespace CSnap.Server;

[Name("监听BD变化", 0)]
[Category("行为树/实用节点")]
public class BTCT_CheckBDState : BT_ConditionTask, ICustomEventHandler
{
	[RequiredField]
	[Name("监听BD类型", 0)]
	public EStatusEffectType Effect;

	[RequiredField]
	[Name("监听BD变化类型", 0)]
	public EStatusEffectChangeType ChangeType;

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
		m_EventName = "AICheckBD";
		return base.OnInit();
	}

	public virtual void OnCustomEvent(string eventName, IEventData data)
	{
		if (eventName.Equals(m_EventName, StringComparison.OrdinalIgnoreCase))
		{
			EventData<FBTCheckBDEventData> eventData = (EventData<FBTCheckBDEventData>)(object)data;
			if (eventData.value.ChangeType == ChangeType && eventData.value.Effect == Effect)
			{
				YieldReturn(value: true);
			}
		}
	}
}
