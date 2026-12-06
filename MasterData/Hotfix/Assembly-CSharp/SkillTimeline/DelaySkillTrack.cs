using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace SkillTimeline;

[TrackBindingType(typeof(SkillTimelineBehaviour))]
[ExcludeFromPreset]
[MenuCategory("技能系统")]
[DisplayName("延迟技能Marker轨道")]
public class DelaySkillTrack : MarkerTrack
{
}
