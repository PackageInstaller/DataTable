using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Cinemachine.Timeline;

[Serializable]
[TrackClipType(typeof(CinemachineShot))]
[TrackBindingType(typeof(CinemachineBrain))]
[TrackColor(0.53f, 0f, 0.08f)]
public class CinemachineTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph _1, GameObject _1, int _1)
	{
		foreach (TimelineClip clip in GetClips())
		{
			CinemachineVirtualCameraBase cinemachineVirtualCameraBase = ((CinemachineShot)clip.asset).VirtualCamera.Resolve(_1.GetResolver());
			if (cinemachineVirtualCameraBase != null)
			{
				clip.displayName = cinemachineVirtualCameraBase.Name;
			}
		}
		ScriptPlayable<CinemachineMixer> scriptPlayable = ScriptPlayable<CinemachineMixer>.Create(_1);
		scriptPlayable.SetInputCount(_1);
		return scriptPlayable;
	}
}
