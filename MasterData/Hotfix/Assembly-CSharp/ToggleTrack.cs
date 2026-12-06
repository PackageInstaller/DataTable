using System.ComponentModel;
using GF2.Cutscene;
using UnityEngine.Timeline;

[TrackClipType(typeof(ToggleTrackMarker))]
[TrackBindingType(typeof(CutsceneInstance))]
[MenuCategory("SLG演出系统")]
[DisplayName("禁用开启轨道")]
public class ToggleTrack : TrackAsset
{
}
