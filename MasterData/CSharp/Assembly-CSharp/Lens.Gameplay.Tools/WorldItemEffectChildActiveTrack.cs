using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(WorldItemEffectChildActiveClip))]
[TrackBindingType(typeof(GameObject))]
[TrackColor(0.4f, 0.85f, 0.55f)]
[DisplayName("大世界物件/物件特效子节点开关")]
public class WorldItemEffectChildActiveTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<WorldItemEffectChildActiveTrackMixer> scriptPlayable = ScriptPlayable<WorldItemEffectChildActiveTrackMixer>.Create(graph, inputCount);
		WorldItemEffectChildActiveTrackMixer behaviour = scriptPlayable.GetBehaviour();
		behaviour.track = this;
		behaviour.director = (go ? go.GetComponent<PlayableDirector>() : null);
		return scriptPlayable;
	}
}
