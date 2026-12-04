using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class BattleVolumeClip : PlayableAsset, ITimelineClipAsset
{
	public override double duration => 1.0;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<BattleVolumeBehaviour> scriptPlayable = ScriptPlayable<BattleVolumeBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour();
		return scriptPlayable;
	}
}
