using UnityEngine;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackBindingType(typeof(Transform))]
[TrackClipType(typeof(DoShakeClip))]
[TrackClipDuration(0.1)]
public class DoShakeTrack : TrackAsset
{
}
