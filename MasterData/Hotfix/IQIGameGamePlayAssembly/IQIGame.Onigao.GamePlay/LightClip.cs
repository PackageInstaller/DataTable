using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class LightClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public AnimationCurve curve;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<LightBehaviour> scriptPlayable = ScriptPlayable<LightBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour().curve = curve;
		return scriptPlayable;
	}
}
