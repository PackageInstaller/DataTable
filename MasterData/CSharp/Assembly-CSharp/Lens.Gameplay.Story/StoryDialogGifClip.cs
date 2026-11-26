using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

public class StoryDialogGifClip : BaseClip, ITimelineClipAsset, IStoryEditorClip
{
	public StoryDialogGifBehaviour config = new StoryDialogGifBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryDialogGifBehaviour>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "StoryDialogGif";
	}
}
