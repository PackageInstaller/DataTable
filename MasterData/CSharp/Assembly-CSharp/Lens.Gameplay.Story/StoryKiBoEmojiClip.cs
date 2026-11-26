using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[DisplayName("奇波贴片表情")]
public class StoryKiBoEmojiClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StoryKiBoEmojiBehaviour config = new StoryKiBoEmojiBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryKiBoEmojiBehaviour>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "奇波贴片表情";
	}
}
