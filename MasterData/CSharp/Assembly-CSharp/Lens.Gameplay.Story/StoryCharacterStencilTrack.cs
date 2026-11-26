using System.ComponentModel;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryCharacterStencilClip))]
[TrackBindingType(typeof(StoryCharacterStencil))]
[DisplayName("剧情编辑器/角色遮罩")]
public class StoryCharacterStencilTrack : TrackAsset, IStoryStretchableTrack
{
	public FragStretchMode FragStretchMode => FragStretchMode.EndAligned;

	public ControlStretchMode ControlStretchMode => ControlStretchMode.Participate;
}
