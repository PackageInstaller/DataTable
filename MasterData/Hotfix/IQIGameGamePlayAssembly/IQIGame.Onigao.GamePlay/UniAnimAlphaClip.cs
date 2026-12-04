using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class UniAnimAlphaClip : PlayableAsset, ITimelineClipAsset
{
	public AnimationCurve curve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public bool resetOnPause;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<UniAnimAlphaBehaviour> scriptPlayable = ScriptPlayable<UniAnimAlphaBehaviour>.Create(graph);
		UniAnimAlphaBehaviour behaviour = scriptPlayable.GetBehaviour();
		behaviour.curve = curve;
		behaviour.resetOnPause = resetOnPause;
		return scriptPlayable;
	}
}
