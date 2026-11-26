using System.ComponentModel;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.PhotoNoise;

[TrackClipType(typeof(CameraPostProcessClipBase))]
[TrackBindingType(typeof(VolumeTimelineContainer))]
[DisplayName("后处理/镜头后处理")]
public class CameraPostProcessTrack : TrackAsset, IStoryStretchableTrack
{
	public FragStretchMode FragStretchMode => FragStretchMode.EndAligned;

	public ControlStretchMode ControlStretchMode => ControlStretchMode.Participate;

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return base.CreateTrackMixer(graph, go, inputCount);
	}

	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
		VolumeTimelineContainer volumeTimelineContainer = playableDirector.GetComponent<VolumeTimelineContainer>();
		if (!volumeTimelineContainer)
		{
			volumeTimelineContainer = playableDirector.gameObject.AddComponent<VolumeTimelineContainer>();
		}
		playableDirector.SetGenericBinding(this, volumeTimelineContainer);
		foreach (TimelineClip clip in GetClips())
		{
			clip.displayName = clip.displayName;
		}
	}
}
