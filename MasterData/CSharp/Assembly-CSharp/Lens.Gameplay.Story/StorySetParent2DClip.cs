using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

public class StorySetParent2DClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip, IStoryStretchableTrack
{
	public StorySetParent2DBehaviour config = new StorySetParent2DBehaviour();

	public FragStretchMode FragStretchMode => FragStretchMode.EndAligned;

	public ControlStretchMode ControlStretchMode => ControlStretchMode.Participate;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StorySetParent2DBehaviour>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "2D对象挂载";
	}
}
