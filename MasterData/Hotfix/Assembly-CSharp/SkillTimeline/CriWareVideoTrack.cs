using UnityEngine;
using UnityEngine.Timeline;

namespace SkillTimeline;

[TrackBindingType(typeof(SkillTimelineBehaviour))]
[ExcludeFromPreset]
[MenuCategory("技能系统")]
[TrackClipType(typeof(CriWareVideoMarker))]
public class CriWareVideoTrack : MarkerTrack
{
}
