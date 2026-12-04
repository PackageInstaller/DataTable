using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class BattleBubbleClip : PlayableAsset, ITimelineClipAsset
{
	public int bubbleId;

	public override double duration => 1.0;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<BattleBubbleBehaviour> scriptPlayable = ScriptPlayable<BattleBubbleBehaviour>.Create(graph);
		BattleBubbleBehaviour behaviour = scriptPlayable.GetBehaviour();
		UnitView unitViewByEntityDriver = BattleClientUtil.GetUnitViewByEntityDriver(owner.GetComponent<EntityDriver>());
		behaviour.bubbleId = bubbleId;
		behaviour.unitView = unitViewByEntityDriver;
		behaviour.duration = (float)duration;
		return scriptPlayable;
	}
}
