using UnityEngine.Timeline;

namespace SkillTimeline;

[TrackBindingType(typeof(SkillTimelineBehaviour))]
[TrackColor(0.5f, 0.4f, 0.1f)]
[MenuCategory("技能系统")]
public class LocationMarkerTrack : MarkerTrack
{
}
