using System.ComponentModel;
using UnityEngine.Timeline;

namespace GF.DarKov.ECS;

[DisplayName("DarKov时间线长度限制轨道")]
[MenuCategory("鸭科夫技能系统")]
[TrackClipType(typeof(DarKovTimelineLengthAsset))]
public class DarKovTimelineLimitTrack : DarKovBaseTrackAsset
{
}
