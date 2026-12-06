using System.ComponentModel;
using UnityEngine.Timeline;

namespace SkillTimeline;

[DisplayName("动画信号轨道")]
[TrackBindingType(typeof(SkillTimelineBehaviour))]
[MenuCategory("技能系统")]
public class AnimationMarkerTrack : MarkerTrack
{
}
