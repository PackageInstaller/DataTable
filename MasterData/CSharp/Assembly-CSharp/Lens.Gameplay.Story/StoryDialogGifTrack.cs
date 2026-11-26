using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryDialogGifClip))]
[TrackBindingType(typeof(GameObject))]
[TrackColor(0.5f, 0.7f, 0.8f)]
[DisplayName("剧情编辑器/StoryDialogGif")]
public class StoryDialogGifTrack : TrackAsset, IStoryStretchableTrack
{
	public FragStretchMode FragStretchMode => FragStretchMode.EndAligned;

	public ControlStretchMode ControlStretchMode => ControlStretchMode.Participate;
}
