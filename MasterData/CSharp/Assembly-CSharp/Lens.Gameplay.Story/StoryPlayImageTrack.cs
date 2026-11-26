using System.ComponentModel;
using Lens.Framework.UI;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryPlayImageClip))]
[TrackBindingType(typeof(LImage))]
[TrackColor(0.4f, 0.6f, 0.9f)]
[DisplayName("剧情编辑器/2D图片")]
public class StoryPlayImageTrack : TrackAsset, IStoryStretchableTrack
{
	public FragStretchMode FragStretchMode => FragStretchMode.EndAligned;

	public ControlStretchMode ControlStretchMode => ControlStretchMode.Participate;
}
