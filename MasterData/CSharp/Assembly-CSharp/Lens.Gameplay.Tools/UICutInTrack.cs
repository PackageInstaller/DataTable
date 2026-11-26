using UnityEngine;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackBindingType(typeof(GameObject))]
[TrackClipType(typeof(UICutInClip))]
[TrackColor(0.27f, 0.82f, 0.79f)]
public class UICutInTrack : TrackAsset
{
}
