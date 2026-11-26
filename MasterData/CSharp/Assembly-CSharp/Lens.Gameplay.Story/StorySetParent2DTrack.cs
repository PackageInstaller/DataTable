using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StorySetParent2DClip))]
[TrackBindingType(typeof(GameObject))]
[TrackColor(0.4f, 0.6f, 0.3f)]
[DisplayName("剧情编辑器/2D对象挂载")]
public class StorySetParent2DTrack : TrackAsset
{
}
