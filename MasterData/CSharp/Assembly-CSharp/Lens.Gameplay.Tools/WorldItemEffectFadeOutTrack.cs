using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(WorldItemEffectFadeOutClip))]
[TrackBindingType(typeof(GameObject))]
[TrackColor(0.9f, 0.55f, 0.25f)]
[DisplayName("大世界物件/物件特效渐出")]
public class WorldItemEffectFadeOutTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<WorldItemEffectFadeOutTrackMixer> scriptPlayable = ScriptPlayable<WorldItemEffectFadeOutTrackMixer>.Create(graph, inputCount);
		WorldItemEffectFadeOutTrackMixer behaviour = scriptPlayable.GetBehaviour();
		behaviour.track = this;
		behaviour.director = (go ? go.GetComponent<PlayableDirector>() : null);
		return scriptPlayable;
	}
}
