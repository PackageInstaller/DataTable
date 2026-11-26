using System.ComponentModel;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryKiBoEmojiClip))]
[TrackBindingType(typeof(CharacterActor))]
[TrackColor(0.4f, 0.6f, 0.9f)]
[DisplayName("剧情编辑器/奇波贴片表情")]
public class StoryKiBoEmojiTrack : TrackAsset
{
}
