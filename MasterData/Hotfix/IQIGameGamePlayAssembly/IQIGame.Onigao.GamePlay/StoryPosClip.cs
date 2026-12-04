using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class StoryPosClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	private Vector3 startPos;

	[SerializeField]
	private Vector3 endPos;

	[SerializeField]
	private AnimationCurve[] curves = new AnimationCurve[3];

	private StoryPosBehaviour behavior;

	public override double duration => 2.0;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<StoryPosBehaviour> scriptPlayable = StoryPosBehaviour.Create(graph, owner);
		behavior = scriptPlayable.GetBehaviour();
		behavior.startPos = startPos;
		behavior.endPos = endPos;
		behavior.curves = curves;
		return scriptPlayable;
	}
}
