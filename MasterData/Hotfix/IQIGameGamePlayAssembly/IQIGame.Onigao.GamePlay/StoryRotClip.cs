using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class StoryRotClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	private float targetRot;

	[SerializeField]
	private bool rotNow;

	private StoryRotBehaviour behavior;

	public override double duration => 0.501;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<StoryRotBehaviour> scriptPlayable = StoryRotBehaviour.Create(graph, owner);
		behavior = scriptPlayable.GetBehaviour();
		behavior.targetRot = targetRot;
		behavior.rotNow = rotNow;
		return scriptPlayable;
	}
}
