using System.ComponentModel;
using Azur.Gameplay.Table;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackClipType(typeof(DormProcessCharacterAddWetnessClip))]
[TrackBindingType(typeof(DormProcessCharacterActor))]
[TrackColor(0.5f, 0.8f, 0.35f)]
[DisplayName("通用剧情编辑器【宿舍】/增加角色湿度轨道")]
public class DormProcessCharacterAddWetnessTrack : TrackAsset
{
	protected override void OnCreateClip(TimelineClip clip)
	{
		base.OnCreateClip(clip);
		clip.duration = 2.0;
		clip.displayName = TDWordsTable.Get("dorm_process_add_wetness");
	}

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return ScriptPlayable<DormProcessCharacterAddWetnessMixer>.Create(graph, inputCount);
	}
}
