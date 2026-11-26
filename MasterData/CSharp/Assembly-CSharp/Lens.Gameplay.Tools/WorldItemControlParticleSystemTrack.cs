using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(WorldItemControlParticleSystemClip))]
[TrackBindingType(typeof(GameObject))]
[TrackColor(0.5f, 0.75f, 1f)]
[DisplayName("大世界物件/物件特效粒子管理")]
public class WorldItemControlParticleSystemTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<WorldItemControlParticleSystemTrackMixer> scriptPlayable = ScriptPlayable<WorldItemControlParticleSystemTrackMixer>.Create(graph, inputCount);
		scriptPlayable.GetBehaviour().track = this;
		return scriptPlayable;
	}
}
