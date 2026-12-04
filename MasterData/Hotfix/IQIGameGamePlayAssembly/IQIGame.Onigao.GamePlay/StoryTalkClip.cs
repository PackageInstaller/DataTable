using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class StoryTalkClip : PlayableAsset, ITimelineClipAsset
{
	public enum EStoryTalkType
	{
		CenterContents,
		LightDialog
	}

	[SerializeField]
	private int contentsIndex;

	[SerializeField]
	private EStoryTalkType talkType;

	private StoryTalkBehaviour behavior;

	public override double duration => 1.0;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<StoryTalkBehaviour> scriptPlayable = StoryTalkBehaviour.Create(graph, owner);
		behavior = scriptPlayable.GetBehaviour();
		behavior.contentsIndex = contentsIndex;
		behavior.talkType = talkType;
		return scriptPlayable;
	}
}
