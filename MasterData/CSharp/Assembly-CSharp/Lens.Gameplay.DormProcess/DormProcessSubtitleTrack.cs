using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackClipType(typeof(DormProcessSubtitleClip))]
[TrackColor(0.2f, 0.6f, 0.9f)]
[DisplayName("通用剧情编辑器【宿舍】/字幕")]
public class DormProcessSubtitleTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DormProcessSubtitleMixer> scriptPlayable = ScriptPlayable<DormProcessSubtitleMixer>.Create(graph, inputCount);
		scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		foreach (TimelineClip clip in GetClips())
		{
			if (clip == null || clip.asset == null)
			{
				DormProcessLog.LogError(component.name + " 字幕轨道存在空clip");
			}
		}
		return scriptPlayable;
	}
}
