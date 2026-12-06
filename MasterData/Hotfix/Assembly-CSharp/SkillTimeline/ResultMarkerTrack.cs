using UnityEngine.Timeline;

namespace SkillTimeline;

[MenuCategory("技能系统")]
[TrackColor(0.5f, 0.4f, 0.1f)]
[TrackBindingType(typeof(SkillTimelineBehaviour))]
public class ResultMarkerTrack : MarkerTrack
{
}
