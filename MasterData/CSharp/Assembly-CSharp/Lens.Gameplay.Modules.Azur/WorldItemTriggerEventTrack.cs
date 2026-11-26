using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Modules.Azur;

[TrackClipType(typeof(WorldItemTriggerEventClip))]
[TrackBindingType(typeof(GameObject))]
[TrackColor(1f, 0.3f, 0.3f)]
[DisplayName("大世界物件/触发事件")]
public class WorldItemTriggerEventTrack : TrackAsset
{
	public override UnityEngine.Playables.Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<WorldItemTriggerEventTrackMixer> scriptPlayable = ScriptPlayable<WorldItemTriggerEventTrackMixer>.Create(graph, inputCount);
		scriptPlayable.GetBehaviour().track = this;
		return scriptPlayable;
	}
}
