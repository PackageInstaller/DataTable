using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryMouthAvatarClip))]
[TrackBindingType(typeof(Animator))]
[TrackColor(0.6f, 0.22f, 1f)]
[DisplayName("剧情编辑器/角色口型(Avatar)")]
public class StoryMouthAvatarTrack : AvatarAnimationTrack
{
}
