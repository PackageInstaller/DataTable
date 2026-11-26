using System.ComponentModel;
using Lens.Framework.Core;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(MotionBlurClip))]
[TrackClipType(typeof(MotionBlurClipV2))]
[TrackBindingType(typeof(MotionBlurRenderFeature))]
[TrackClipDuration(0.1)]
[DisplayName("Lens.Gameplay.Tools/Radial Blur Track")]
public class MotionBlurTrack : TrackAsset
{
	private static MotionBlurManager m_MotionBlurManager;

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		m_MotionBlurManager?.Dispose();
		m_MotionBlurManager = Singleton<MotionBlurManager>.GetInstance();
		ScriptPlayable<MotionBlurMixer> scriptPlayable = ScriptPlayable<MotionBlurMixer>.Create(graph, inputCount);
		MotionBlurMixer behaviour = scriptPlayable.GetBehaviour();
		if (behaviour != null)
		{
			behaviour.m_Director = go.GetComponent<PlayableDirector>();
			behaviour.m_Clips = GetClips();
			behaviour.m_MotionBlurRenderFeature = (MotionBlurRenderFeature)behaviour.m_Director.GetGenericBinding(this);
			behaviour.CheckClipVersion();
		}
		return scriptPlayable;
	}

	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
	}
}
[TrackClipType(typeof(MotionblurClip))]
[TrackBindingType(typeof(VolumeTimelineContainer))]
[DisplayName("后处理/Motionblur")]
public class MotionblurTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<MotionblurMixer> scriptPlayable = ScriptPlayable<MotionblurMixer>.Create(graph, inputCount);
		MotionblurMixer behaviour = scriptPlayable.GetBehaviour();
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
