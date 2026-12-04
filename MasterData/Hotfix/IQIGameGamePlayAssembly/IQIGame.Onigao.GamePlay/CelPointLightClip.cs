using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

public class CelPointLightClip : PlayableAsset, ITimelineClipAsset
{
	public CelPointLightBehaviour template = new CelPointLightBehaviour();

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<CelPointLightBehaviour>.Create(graph, template);
	}
}
