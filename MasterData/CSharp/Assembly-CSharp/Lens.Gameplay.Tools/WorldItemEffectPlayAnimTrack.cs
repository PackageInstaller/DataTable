using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(WorldItemEffectPlayAnimClip))]
[TrackBindingType(typeof(GameObject))]
[TrackColor(0.5f, 0.5f, 1f)]
[DisplayName("大世界物件/物件特效播放动画")]
public class WorldItemEffectPlayAnimTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<WorldItemEffectPlayAnimTrackMixer> scriptPlayable = ScriptPlayable<WorldItemEffectPlayAnimTrackMixer>.Create(graph, inputCount);
		scriptPlayable.GetBehaviour().track = this;
		return scriptPlayable;
	}
}
