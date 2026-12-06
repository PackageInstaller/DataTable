using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;

namespace IWanna;

[Serializable]
public class IWannaActorTriggerEvent
{
	[SerializedField]
	public BMPBEDMIFDM actorEvent = BMPBEDMIFDM.OnCollisionWithPlayer;

	[SerializedField]
	public uint TriggerId;

	[SerializedField]
	public uint TimerID;

	[SerializedField]
	public BBIJOFNPKHE Input = BBIJOFNPKHE.Jump;

	[SerializedField]
	public List<TriggerMono> triggers = new List<TriggerMono>();

	[JDIMOFDFJIA]
	public IWannaActorBase BindActor;

	private void PABLHKPILNP()
	{
	}

	public void JBAHFMFMGJE(BBIJOFNPKHE PAPJDGEPNMB)
	{
		if (BindActor.INHBBENLKAH() && actorEvent == BMPBEDMIFDM.OnPlayerInput && Input == PAPJDGEPNMB)
		{
			OONLIDDDICP();
		}
	}

	public void OONLIDDDICP()
	{
		foreach (TriggerMono trigger in triggers)
		{
			if (trigger.trigger is IWannaActorEventTrigger wannaActorEventTrigger)
			{
				wannaActorEventTrigger.HNLPAAFIMMH(BindActor);
			}
		}
	}

	public void IAHKCEKLMBA()
	{
		if (BindActor.INHBBENLKAH() && actorEvent == BMPBEDMIFDM.OnTriggerEvent)
		{
			OONLIDDDICP();
		}
	}

	public void IKGLGKIKIBH()
	{
		if (BindActor.INHBBENLKAH() && actorEvent == BMPBEDMIFDM.OnTimerIDEvent)
		{
			OONLIDDDICP();
		}
	}
}
