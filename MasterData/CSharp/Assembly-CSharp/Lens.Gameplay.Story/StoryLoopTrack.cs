using System.ComponentModel;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryLoopClip))]
[TrackColor(0.86f, 0.86f, 0.8f)]
[DisplayName("剧情编辑器/添加Loop轨道")]
public class StoryLoopTrack : TrackAsset
{
}
