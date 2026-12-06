using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[HideInMenu]
[CustomStyle("SignalEmitter")]
public class KeyframeEvent : Marker, INotification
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
