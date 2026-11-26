using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(BloomClip))]
[TrackBindingType(typeof(VolumeTimelineContainer))]
[DisplayName("后处理/Bloom")]
public class BloomTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<BloomMixer> scriptPlayable = ScriptPlayable<BloomMixer>.Create(graph, inputCount);
		BloomMixer behaviour = scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		behaviour.container = (VolumeTimelineContainer)component.GetGenericBinding(this);
		VolumeTimelineContainer volumeTimelineContainer = component.GetComponent<VolumeTimelineContainer>();
		if (!volumeTimelineContainer)
		{
			volumeTimelineContainer = component.gameObject.AddComponent<VolumeTimelineContainer>();
		}
		component.SetGenericBinding(this, volumeTimelineContainer);
		return scriptPlayable;
	}

	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
		VolumeTimelineContainer volumeTimelineContainer = playableDirector.GetComponent<VolumeTimelineContainer>();
		if (!volumeTimelineContainer)
		{
			volumeTimelineContainer = playableDirector.gameObject.AddComponent<VolumeTimelineContainer>();
		}
		playableDirector.SetGenericBinding(this, volumeTimelineContainer);
	}
}
