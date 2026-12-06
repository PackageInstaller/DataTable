using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace SkillTimeline;

[DisplayName("音频轨道")]
[MenuCategory("技能系统")]
[TrackBindingType(typeof(SkillTimelineBehaviour))]
[TrackClipType(typeof(AudioMarker), false)]
[ExcludeFromPreset]
[TrackColor(0.4f, 1f, 0.1f)]
public class AudioTrack : MarkerTrack
{
}
