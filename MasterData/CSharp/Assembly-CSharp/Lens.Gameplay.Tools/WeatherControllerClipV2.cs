using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class WeatherControllerClipV2 : PlayableAsset, ITimelineClipAsset
{
	public GameObject config;

	public WeatherControllerBehaviourV2 template = new WeatherControllerBehaviourV2();

	public ClipCaps clipCaps => ClipCaps.ClipIn | ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<WeatherControllerBehaviourV2>.Create(graph, template);
	}
}
