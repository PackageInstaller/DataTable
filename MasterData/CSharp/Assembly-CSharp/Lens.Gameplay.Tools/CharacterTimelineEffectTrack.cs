using UnityEngine;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(CharacterTimelineEffectClip))]
[TrackBindingType(typeof(GameObject))]
[TrackClipDuration(0.5)]
public class CharacterTimelineEffectTrack : TrackAsset
{
}
