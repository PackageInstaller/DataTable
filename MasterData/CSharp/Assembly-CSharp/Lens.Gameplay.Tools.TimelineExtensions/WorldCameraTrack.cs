using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions;

[TrackClipType(typeof(ChangeWorldCameraClip))]
[TrackClipType(typeof(WorldCameraShakeClip))]
[TrackClipType(typeof(WorldCameraDOFClip))]
[TrackBindingType(typeof(Transform))]
[DisplayName("关卡相机轨道/播放关卡相机镜头轨道")]
public class WorldCameraTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return base.CreateTrackMixer(graph, go, inputCount);
	}

	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
	}
}
