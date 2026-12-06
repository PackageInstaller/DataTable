using System.ComponentModel;
using SkillTimeline;
using UnityEngine;
using UnityEngine.Timeline;

namespace DefaultNamespace.Timeline.DarkSpace;

[ExcludeFromPreset]
[MenuCategory("技能系统")]
[DisplayName("暗区专用信号轨道")]
[TrackBindingType(typeof(SkillTimelineBehaviour))]
public class DzAnimEventTrack : MarkerTrack
{
}
