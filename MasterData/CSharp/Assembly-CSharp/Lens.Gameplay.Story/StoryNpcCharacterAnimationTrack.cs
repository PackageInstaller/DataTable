using System.ComponentModel;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryNpcCharacterAnimationClip))]
[TrackBindingType(typeof(CharacterActor))]
[TrackColor(0.86f, 0.22f, 0.81f)]
[DisplayName("剧情编辑器/NPC旋转")]
public class StoryNpcCharacterAnimationTrack : TrackAsset
{
}
