using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class TimelineEventEmitter : Marker, INotification, INotificationOptionProvider
{
	public string eventName;

	public bool retroactive;

	public bool emitOnce;

	public PropertyName id => new PropertyName(eventName);

	NotificationFlags INotificationOptionProvider.flags => (NotificationFlags)((retroactive ? 2 : 0) | (emitOnce ? 4 : 0) | 1);
}
