using UnityEngine;
using UnityEngine.Playables;

public abstract class TimelineEventReceiver : MonoBehaviour, INotificationReceiver
{
	public virtual void OnNotify(Playable FPCBBCBABEO, INotification BOAMMIIAFCI, object LBAGFFMFJLC)
	{
		TimelineEventEmitter timelineEventEmitter = BOAMMIIAFCI as TimelineEventEmitter;
		if (timelineEventEmitter != null && !string.IsNullOrEmpty(timelineEventEmitter.eventName))
		{
			GADGPIKLDGC(timelineEventEmitter.eventName);
		}
	}

	protected abstract void GADGPIKLDGC(string DINDLIEBJGP);

	protected TimelineEventReceiver()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
