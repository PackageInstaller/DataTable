using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[DisplayName("角色贴片表情")]
public class RealStoryCharacterEmojiClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public RealStoryCharacterEmojiBehaviour behaviour = new RealStoryCharacterEmojiBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<RealStoryCharacterEmojiBehaviour>.Create(graph, behaviour);
	}

	public string GetClipType()
	{
		return "角色贴片表情";
	}
}
