using System.ComponentModel;
using UnityEngine.Timeline;

namespace SkillTimeline;

[DisplayName("Buff信号轨道")]
[MenuCategory("技能系统")]
[TrackColor(0.5f, 0.4f, 0.1f)]
[TrackBindingType(typeof(SkillTimelineBehaviour))]
public class BuffMarkerTrack : MarkerTrack
{
}
