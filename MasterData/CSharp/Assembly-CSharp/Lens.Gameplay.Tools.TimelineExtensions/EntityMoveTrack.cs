using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions;

[TrackClipType(typeof(EntityMoveClipBase))]
[TrackBindingType(typeof(Transform))]
[DisplayName("Entity/Entity移动轨道")]
public class EntityMoveTrack : TrackAsset
{
}
