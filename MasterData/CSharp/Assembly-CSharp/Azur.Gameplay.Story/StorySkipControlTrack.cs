using System.ComponentModel;
using UnityEngine.Timeline;

namespace Azur.Gameplay.Story;

[TrackClipType(typeof(StorySkipControlClip))]
[TrackColor(0.8f, 0.22f, 0.1f)]
[DisplayName("剧情编辑器/控制剧情跳过")]
public class StorySkipControlTrack : TrackAsset
{
}
