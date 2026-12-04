using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class StoryCameraClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public string curveConfig;

	[SerializeField]
	public Vector3 startPos;

	[SerializeField]
	public Vector3 startRot;

	[SerializeField]
	public float cameraMoveTime;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<StoryCameraBehaviour> scriptPlayable = StoryCameraBehaviour.Create(graph, owner);
		StoryCameraBehaviour behaviour = scriptPlayable.GetBehaviour();
		if (Singleton<StoryManager>.Instance.context != null)
		{
			behaviour.curvePath = PathConstant.GetStoryCameraCurvePath(curveConfig);
			behaviour.startPos = startPos;
			behaviour.startRot = startRot;
			behaviour.cameraMoveTime = cameraMoveTime;
		}
		return scriptPlayable;
	}
}
