using System;
using System.ComponentModel;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[Serializable]
[TrackClipType(typeof(DarKovCutsceneActorClipBase))]
[MenuCategory("新暗区演出系统")]
[DisplayName("演出演员轨")]
[TrackColor(123f / 255f, 104f / 255f, 14f / 15f)]
public sealed class DarKovCutsceneActorTrack : DarKovCutsceneTrackBase
{
	public int castId = 1;

	public override string TrackKey => "Track.Actor";

	public override int CastId => castId;
}
