using System.ComponentModel;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryCustomEventClip))]
[TrackColor(0.25f, 0.4f, 0.8f)]
[DisplayName("剧情编辑器/剧情自定义事件")]
public class StoryCustomEventTrack : TrackAsset
{
}
