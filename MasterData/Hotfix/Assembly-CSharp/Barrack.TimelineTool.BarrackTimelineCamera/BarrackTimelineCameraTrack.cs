using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace Barrack.TimelineTool.BarrackTimelineCamera;

[TrackColor(0.4f, 1f, 0.1f)]
[TrackClipType(typeof(BarrackFrameMessageMaker), false)]
[DisplayName("相机轨道")]
[MenuCategory("军营/轨道")]
[TrackBindingType(typeof(BarrackTimelineBehaviour))]
[ExcludeFromPreset]
public class BarrackTimelineCameraTrack : TrackAsset
{
}
