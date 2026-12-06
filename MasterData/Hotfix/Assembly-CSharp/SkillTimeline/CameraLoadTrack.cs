using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace SkillTimeline;

[ExcludeFromPreset]
[DisplayName("加载相机轨道")]
[TrackColor(0.6f, 0.4f, 0.1f)]
[MenuCategory("技能系统")]
[TrackBindingType(typeof(SkillTimelineBehaviour))]
[TrackClipType(typeof(CameraLoadMarker), false)]
public class CameraLoadTrack : MarkerTrack
{
}
