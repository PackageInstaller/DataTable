using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackClipType(typeof(DormProcessBlackScreenClip))]
[TrackColor(0.5f, 0.8f, 0.35f)]
[DisplayName("通用剧情编辑器【宿舍】/动态道具")]
public class DormProcessBlackScreenTrack : TrackAsset
{
	public GameObject BlockScreenObj;

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DormProcessBlackScreenMixer> scriptPlayable = ScriptPlayable<DormProcessBlackScreenMixer>.Create(graph, inputCount);
		DormProcessBlackScreenMixer behaviour = scriptPlayable.GetBehaviour();
		if (behaviour != null)
		{
			behaviour.m_Clips = GetClips();
			behaviour.Track = this;
		}
		return scriptPlayable;
	}

	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
	}
}
