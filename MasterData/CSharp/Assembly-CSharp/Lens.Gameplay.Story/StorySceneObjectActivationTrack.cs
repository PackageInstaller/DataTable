using System.ComponentModel;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StorySceneObjectActivationClip))]
[TrackColor(0.8f, 0.4f, 0.8f)]
[DisplayName("剧情编辑器/大世界物件隐藏")]
public class StorySceneObjectActivationTrack : TrackAsset
{
}
