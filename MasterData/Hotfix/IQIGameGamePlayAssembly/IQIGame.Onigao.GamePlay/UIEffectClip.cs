using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class UIEffectClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public string effectPath;

	[SerializeField]
	public bool playBySimulate = true;

	private UIEffectBehaviour behavior;

	public override double duration => 2.0;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<UIEffectBehaviour> scriptPlayable = UIEffectBehaviour.Create(graph, owner);
		behavior = scriptPlayable.GetBehaviour();
		behavior.effectPath = effectPath;
		behavior.playBySimulate = playBySimulate;
		return scriptPlayable;
	}
}
