using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Modules.Azur;

[TrackClipType(typeof(WorldItemCollisionWindowClip))]
[TrackColor(0.95f, 0.25f, 0.1f)]
[DisplayName("大世界物件/碰撞生效窗口")]
public class WorldItemCollisionWindowTrack : TrackAsset
{
	public override UnityEngine.Playables.Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<WorldItemCollisionWindowTrackMixer> scriptPlayable = ScriptPlayable<WorldItemCollisionWindowTrackMixer>.Create(graph, inputCount);
		scriptPlayable.GetBehaviour().owner = go;
		return scriptPlayable;
	}
}
