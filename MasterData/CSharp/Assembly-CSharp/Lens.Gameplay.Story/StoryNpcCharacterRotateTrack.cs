using System.ComponentModel;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryNpcCharacterRotateClip))]
[TrackBindingType(typeof(CharacterActor))]
[TrackColor(0.55f, 0.22f, 0.1f)]
[DisplayName("剧情编辑器/Npc转身")]
public class StoryNpcCharacterRotateTrack : TrackAsset
{
}
