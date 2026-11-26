using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class WeatherCutinClip : PlayableAsset, ITimelineClipAsset
{
	public WeatherCutinBehaviour template = new WeatherCutinBehaviour();

	public ClipCaps clipCaps => ClipCaps.ClipIn;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<WeatherCutinBehaviour>.Create(graph, template);
	}
}
