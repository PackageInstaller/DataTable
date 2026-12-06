using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[JDLGJJPAOKN(typeof(ToggleTrack))]
[HideInMenu]
public class ToggleTrackMarker : Marker, INotification
{
	public bool EnableTrack = true;

	public string TargetTrackName;

	public int StopActorId;

	public PropertyName id
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}
}
