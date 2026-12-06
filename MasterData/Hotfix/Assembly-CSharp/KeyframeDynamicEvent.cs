using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[CustomStyle("SignalEmitter")]
[HideInMenu]
public class KeyframeDynamicEvent : Marker, INotification
{
	public string content;

	[CompilerGenerated]
	private readonly PropertyName ENKOHPAHDIL__BackingField;

	public PropertyName id
	{
		[CompilerGenerated]
		get
		{
			return ENKOHPAHDIL__BackingField;
		}
	}
}
