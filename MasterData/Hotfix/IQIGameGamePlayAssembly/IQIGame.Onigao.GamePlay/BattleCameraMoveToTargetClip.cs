using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class BattleCameraMoveToTargetClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public int effectiveIndex;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<BattleCameraMoveToTargetBehaviour> scriptPlayable = BattleCameraMoveToTargetBehaviour.Create(graph, owner);
		BattleClientUtil.GetUnitViewByEntityDriver(owner.GetComponent<EntityDriver>());
		scriptPlayable.GetBehaviour().effectiveIndex = effectiveIndex;
		return scriptPlayable;
	}
}
