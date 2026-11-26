using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(MoveClip))]
[TrackBindingType(typeof(GameObject))]
[DisplayName("Lens.Gameplay.Tools/Obsolete/Move Track")]
public class MoveTrack : TrackAsset
{
}
