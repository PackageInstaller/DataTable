using GPUSkinInstancing;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(GPUSkinAnimClip))]
[TrackColor(0.8f, 0f, 0f)]
[TrackBindingType(typeof(GPUSkinInstancingPreview))]
public class GPUSkinAnimTrack : TrackAsset
{
}
