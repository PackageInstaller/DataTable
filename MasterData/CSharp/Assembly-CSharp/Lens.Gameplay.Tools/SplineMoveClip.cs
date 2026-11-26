using System;
using Lens.RenderPipeline.Splines;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class SplineMoveClip : PlayableAsset, ITimelineClipAsset
{
	[Header("控制曲线")]
	public ExposedReference<SplinePath> spline;

	[Header("是否控制旋转")]
	public bool controlRotation = true;

	[Header("旋转偏移(欧拉角)")]
	public Vector3 eulerOffset = Vector3.zero;

	[Header("反向")]
	public bool reverse;

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<SplineMoveBehaviour> scriptPlayable = ScriptPlayable<SplineMoveBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour().spline = spline.Resolve(graph.GetResolver());
		scriptPlayable.GetBehaviour().reverse = reverse;
		scriptPlayable.GetBehaviour().euler = eulerOffset;
		return scriptPlayable;
	}
}
