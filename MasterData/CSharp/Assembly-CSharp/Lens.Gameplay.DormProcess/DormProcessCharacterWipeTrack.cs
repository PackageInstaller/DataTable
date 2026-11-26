using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackClipType(typeof(DormProcessCharacterWipeClip))]
[TrackBindingType(typeof(DormProcessCharacterActor))]
[TrackColor(0.32f, 0.23f, 0.45f)]
[DisplayName("通用剧情编辑器【宿舍】/角色擦拭轨道")]
public class DormProcessCharacterWipeTrack : TrackAsset
{
	protected override void OnCreateClip(TimelineClip clip)
	{
		clip.displayName = "擦拭玩法开启片段";
	}

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return ScriptPlayable<DormProcessCharacterWipeMixer>.Create(graph, inputCount);
	}
}
