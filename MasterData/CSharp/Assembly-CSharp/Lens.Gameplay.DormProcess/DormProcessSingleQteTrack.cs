using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackClipType(typeof(DormProcessSingleQteClip))]
[TrackBindingType(typeof(DormProcessQteControl))]
[TrackColor(0.2f, 0.6f, 0.2f)]
[DisplayName("通用剧情编辑器【宿舍】/QTE UI轨道")]
public class DormProcessSingleQteTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DormProcessSingleQteMixer> scriptPlayable = ScriptPlayable<DormProcessSingleQteMixer>.Create(graph, inputCount);
		foreach (TimelineClip clip in GetClips())
		{
			if (clip.asset is DormProcessSingleQteClip dormProcessSingleQteClip)
			{
				dormProcessSingleQteClip.startTime = clip.start;
				dormProcessSingleQteClip.clipTime = clip.duration;
			}
		}
		return scriptPlayable;
	}
}
