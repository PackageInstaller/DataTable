using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[DisplayName("Jump/JumpMarker")]
[CustomStyle("JumpMarker")]
public class JumpMarker : Marker, INotification, INotificationOptionProvider
{
	[SerializeField]
	public DestinationMarker destinationMarker;

	[SerializeField]
	public bool emitOnce;

	[SerializeField]
	public bool emitInEditor;

	public PropertyName id { get; }

	NotificationFlags INotificationOptionProvider.flags => (NotificationFlags)((emitOnce ? 4 : 0) | (emitInEditor ? 1 : 0));
}
