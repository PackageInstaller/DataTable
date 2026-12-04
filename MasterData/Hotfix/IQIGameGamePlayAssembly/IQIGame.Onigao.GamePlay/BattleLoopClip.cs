using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class BattleLoopClip : PlayableAsset, ITimelineClipAsset
{
	public override double duration => 1.0;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<BattleLoopBehaviour> scriptPlayable = ScriptPlayable<BattleLoopBehaviour>.Create(graph);
		BattleLoopBehaviour behaviour = scriptPlayable.GetBehaviour();
		UnitView unitViewByEntityDriver = BattleClientUtil.GetUnitViewByEntityDriver(owner.GetComponent<EntityDriver>());
		if (unitViewByEntityDriver != null)
		{
			behaviour.timelineComp = unitViewByEntityDriver.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent);
		}
		return scriptPlayable;
	}
}
