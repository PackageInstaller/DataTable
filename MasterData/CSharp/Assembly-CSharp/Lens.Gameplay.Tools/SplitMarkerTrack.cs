using System.ComponentModel;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackColor(0.8f, 0.6f, 1f)]
[TrackClipType(typeof(SplitMarkderClip))]
[DisplayName("Lens.Gameplay.Tools/切分标记轨道")]
public class SplitMarkerTrack : TrackAsset
{
}
