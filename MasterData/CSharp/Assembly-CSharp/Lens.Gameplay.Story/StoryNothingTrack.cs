using System.ComponentModel;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryNothingClip))]
[TrackColor(0.32f, 0.23f, 0.45f)]
[DisplayName("剧情编辑器/添加无用轨道")]
public class StoryNothingTrack : TrackAsset, IStoryStretchableTrack
{
	public FragStretchMode FragStretchMode => FragStretchMode.LastClip;

	public ControlStretchMode ControlStretchMode => ControlStretchMode.None;
}
