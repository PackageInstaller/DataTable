using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class BattlePosClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	private string curves;

	[SerializeField]
	private float distance;

	[SerializeField]
	private int effectiveIndex;

	[SerializeField]
	private bool toTargetNow;

	[SerializeField]
	private bool careRadius = true;

	public override double duration => 2.0;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<BattlePosBehaviour> scriptPlayable = BattlePosBehaviour.Create(graph, owner);
		BattlePosBehaviour behaviour = scriptPlayable.GetBehaviour();
		behaviour.curves = curves;
		behaviour.distance = distance;
		behaviour.effectiveIndex = effectiveIndex;
		behaviour.toTargetNow = toTargetNow;
		behaviour.careRadius = careRadius;
		return scriptPlayable;
	}
}
