using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class Live2DAnimationClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public string animationName;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<Live2DAnimationBehaviour> scriptPlayable = Live2DAnimationBehaviour.Create(graph, owner);
		scriptPlayable.GetBehaviour().animationName = animationName;
		return scriptPlayable;
	}
}
