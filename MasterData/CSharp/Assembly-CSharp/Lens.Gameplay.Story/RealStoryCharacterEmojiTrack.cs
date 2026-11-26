using System.ComponentModel;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(RealStoryCharacterEmojiClip))]
[TrackBindingType(typeof(StoryCharacterAnimationControl))]
[TrackColor(0.2f, 0.9f, 0.4f)]
[DisplayName("剧情编辑器/角色贴片表情")]
public class RealStoryCharacterEmojiTrack : TrackAsset
{
}
