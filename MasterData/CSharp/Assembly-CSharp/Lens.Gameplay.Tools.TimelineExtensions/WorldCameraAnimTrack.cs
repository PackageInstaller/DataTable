using System.ComponentModel;
using Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions;

[TrackClipType(typeof(PlayCameraAnimClip))]
[TrackBindingType(typeof(CinemachineVirtualCamera))]
[DisplayName("关卡相机轨道/镜头动画轨道")]
public class WorldCameraAnimTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return base.CreateTrackMixer(graph, go, inputCount);
	}

	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
	}
}
