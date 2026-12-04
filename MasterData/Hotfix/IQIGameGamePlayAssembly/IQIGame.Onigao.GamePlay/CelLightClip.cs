using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

public class CelLightClip : PlayableAsset, ITimelineClipAsset
{
	public Color directionalColor = Color.white;

	public float intensity;

	public float range;

	public Vector3 rotate;

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<CelLightBehaviour> scriptPlayable = ScriptPlayable<CelLightBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour().clip = this;
		return scriptPlayable;
	}
}
