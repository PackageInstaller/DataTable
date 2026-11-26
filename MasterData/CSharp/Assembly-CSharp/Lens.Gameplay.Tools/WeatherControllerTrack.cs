using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(WeatherControllerClip))]
[TrackClipType(typeof(WeatherControllerClipV2))]
public class WeatherControllerTrack : TrackAsset, IStoryStretchableTrack
{
	public WeatherControllerMixer template = new WeatherControllerMixer();

	public FragStretchMode FragStretchMode => FragStretchMode.None;

	public ControlStretchMode ControlStretchMode => ControlStretchMode.Participate;

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<WeatherControllerMixer> scriptPlayable = ScriptPlayable<WeatherControllerMixer>.Create(graph, template, inputCount);
		scriptPlayable.GetBehaviour().testTrack = this;
		return scriptPlayable;
	}
}
