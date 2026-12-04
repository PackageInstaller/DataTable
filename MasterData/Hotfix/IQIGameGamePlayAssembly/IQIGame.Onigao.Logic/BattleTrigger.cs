using System;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public class BattleTrigger : IReusableClass
{
	public int listenerId;

	public bool pendingRemove;

	public int triggerCount;

	public bool enabled;

	public Delegate mEvent { get; private set; }

	public int priority { get; private set; }

	public EBattleTriggerType eventType { get; private set; }

	public uint MaxStore => 5u;

	public void SetParam(EBattleTriggerType rEventType, Delegate rEvent, int nProprity)
	{
		eventType = rEventType;
		mEvent = rEvent;
		priority = nProprity;
		enabled = true;
		pendingRemove = false;
		triggerCount = 0;
	}

	public void OnReset()
	{
		mEvent = null;
		priority = 0;
		eventType = EBattleTriggerType.Min;
		enabled = false;
		pendingRemove = false;
		triggerCount = 0;
		listenerId = 0;
	}
}
