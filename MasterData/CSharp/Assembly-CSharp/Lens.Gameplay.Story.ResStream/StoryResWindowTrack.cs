using System.ComponentModel;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story.ResStream;

[TrackClipType(typeof(StoryResWindowClip))]
[TrackColor(0.16f, 0.55f, 0.75f)]
[DisplayName("剧情编辑器/资源窗口")]
public class StoryResWindowTrack : TrackAsset
{
}
