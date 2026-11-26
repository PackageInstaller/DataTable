using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Obsolete]
[DisplayName("WeatherControllerClip(不要用这个,用V2)")]
public class WeatherControllerClip : PlayableAsset, ITimelineClipAsset
{
	public WeatherControllerBehaviour template = new WeatherControllerBehaviour();

	public ClipCaps clipCaps => ClipCaps.ClipIn;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<WeatherControllerBehaviour>.Create(graph, template.Clone() as WeatherControllerBehaviour);
	}
}
