using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackClipType(typeof(DormProcessQteInputCheckClip))]
[TrackBindingType(typeof(DormProcessQteControl))]
[TrackColor(0.2f, 0.3f, 0.2f)]
[DisplayName("通用剧情编辑器【宿舍】/QTE 输入判定轨道")]
public class DormProcessQteInputCheckTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DormProcessQteInputCheckMixer> scriptPlayable = ScriptPlayable<DormProcessQteInputCheckMixer>.Create(graph, inputCount);
		foreach (TimelineClip clip in GetClips())
		{
			if (clip.asset is DormProcessQteInputCheckClip dormProcessQteInputCheckClip)
			{
				dormProcessQteInputCheckClip.startTime = clip.start;
				dormProcessQteInputCheckClip.clipDuration = clip.duration;
			}
		}
		return scriptPlayable;
	}
}
