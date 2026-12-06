using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace Barrack.TimelineTool;

[TrackBindingType(typeof(GameObject))]
[ExcludeFromPreset]
[TrackColor(0.4f, 1f, 0.1f)]
[DisplayName("结束销毁物体轨道")]
[MenuCategory("军营/轨道")]
public class BarrackTimelineDestroyObjTrack : TrackAsset
{
}
