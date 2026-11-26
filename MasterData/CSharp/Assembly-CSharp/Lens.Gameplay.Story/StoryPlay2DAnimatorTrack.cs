using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryPlay2DAnimatorClip))]
[TrackBindingType(typeof(GameObject))]
[TrackColor(0.4f, 0.6f, 0.9f)]
[DisplayName("剧情编辑器/Live2D & Spine")]
public class StoryPlay2DAnimatorTrack : TrackAsset, IStoryStretchableTrack
{
	public FragStretchMode FragStretchMode => FragStretchMode.None;

	public ControlStretchMode ControlStretchMode => ControlStretchMode.Participate;
}
