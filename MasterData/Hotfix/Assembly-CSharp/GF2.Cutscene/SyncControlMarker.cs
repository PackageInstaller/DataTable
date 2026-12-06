using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[HideInMenu]
[JDLGJJPAOKN(typeof(MarkerTrack))]
[CustomStyle("Icon-Endmarker")]
public class SyncControlMarker : Marker, INotification
{
	public string title;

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
