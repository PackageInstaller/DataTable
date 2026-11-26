using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackClipType(typeof(DormProcessQteGlobalConfigClip))]
[TrackBindingType(typeof(DormProcessQteControl))]
[TrackColor(0.2f, 0.3f, 0.2f)]
[DisplayName("通用剧情编辑器【宿舍】/QTE 轨道")]
public class DormProcessQteGlobalConfigTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DormProcessQteGlobalConfigMixer> scriptPlayable = ScriptPlayable<DormProcessQteGlobalConfigMixer>.Create(graph, inputCount);
		scriptPlayable.GetBehaviour().control = go.GetComponent<DormProcessQteControl>();
		return scriptPlayable;
	}
}
