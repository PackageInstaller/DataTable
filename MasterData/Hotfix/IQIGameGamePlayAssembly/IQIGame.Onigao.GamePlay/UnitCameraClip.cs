using System;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class UnitCameraClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public string curveConfig;

	[SerializeField]
	public bool lookTarget;

	[SerializeField]
	public int effectiveIndex;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<UnitCameraBehaviour> scriptPlayable = UnitCameraBehaviour.Create(graph, owner);
		UnitView unitViewByEntityDriver = BattleClientUtil.GetUnitViewByEntityDriver(owner.GetComponent<EntityDriver>());
		UnitCameraBehaviour behaviour = scriptPlayable.GetBehaviour();
		if (unitViewByEntityDriver != null)
		{
			behaviour.curvePath = PathConstant.GetBattleCameraCurvePath(unitViewByEntityDriver.roleName, curveConfig);
		}
		behaviour.lookTarget = lookTarget;
		behaviour.effectiveIndex = effectiveIndex;
		return scriptPlayable;
	}
}
