using System.ComponentModel;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryShakeEyesClip))]
[TrackBindingType(typeof(CharacterActor))]
[TrackColor(0.86f, 0.86f, 0.1f)]
[DisplayName("剧情编辑器/角色眼球晃动")]
public class StoryShakeEyesTrack : TrackAsset
{
}
