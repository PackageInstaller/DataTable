using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class UITransformClip : PlayableAsset, ITimelineClipAsset
{
	public Vector2 startPosition;

	public Vector2 endPosition;

	public AnimationCurve[] positionCurves = new AnimationCurve[2]
	{
		AnimationCurve.Linear(0f, 0f, 1f, 0f),
		AnimationCurve.Linear(0f, 0f, 1f, 0f)
	};

	public AnimationCurve[] scaleCurves = new AnimationCurve[3]
	{
		AnimationCurve.Linear(0f, 1f, 1f, 1f),
		AnimationCurve.Linear(0f, 1f, 1f, 1f),
		AnimationCurve.Linear(0f, 1f, 1f, 1f)
	};

	public float startRotation;

	public float endRotation;

	public AnimationCurve rotationCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public bool resetOnPause;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<UITransformBehaviour> scriptPlayable = ScriptPlayable<UITransformBehaviour>.Create(graph);
		UITransformBehaviour behaviour = scriptPlayable.GetBehaviour();
		behaviour.startPosition = startPosition;
		behaviour.endPosition = endPosition;
		behaviour.positionCurves = positionCurves;
		behaviour.scaleCurves = scaleCurves;
		behaviour.startRotation = startRotation;
		behaviour.endRotation = endRotation;
		behaviour.rotationCurve = rotationCurve;
		behaviour.resetOnPause = resetOnPause;
		return scriptPlayable;
	}
}
