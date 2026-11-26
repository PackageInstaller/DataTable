using System.ComponentModel;
using Lens.Gameplay.Story;
using UnityEngine.Timeline;

namespace Azur.Gameplay.Story;

[TrackClipType(typeof(StoryFirstPersonClip))]
[TrackBindingType(typeof(CharacterActor))]
[TrackColor(0.25f, 0.55f, 0.85f)]
[DisplayName("剧情编辑器/第一人称")]
public class StoryFirstPersonTrack : TrackAsset
{
}
