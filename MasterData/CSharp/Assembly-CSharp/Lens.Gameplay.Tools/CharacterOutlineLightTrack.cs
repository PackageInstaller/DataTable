using UnityEngine;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(CharacterOutlineLightClip))]
[TrackBindingType(typeof(Material))]
[TrackClipDuration(0.5)]
public class CharacterOutlineLightTrack : TrackAsset
{
}
