using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace BlackJack.ProjectU.Test;

public class CameraShakeClip : PlayableAsset, ITimelineClipAsset
{
	[Header("描述")]
	public string m_desc;

	[Header("强度")]
	public float m_strength;

	[Header("震动幅度")]
	public int m_vibrato;

	public ClipCaps clipCaps => ClipCaps.Looping;

	public override Playable CreatePlayable(PlayableGraph _1, GameObject _1)
	{
		CameraShakeBehaviour cameraShakeBehaviour = new CameraShakeBehaviour();
		cameraShakeBehaviour.m_desc = m_desc;
		cameraShakeBehaviour.m_duration = 100f;
		cameraShakeBehaviour.m_strength = m_strength;
		cameraShakeBehaviour.m_vibrato = m_vibrato;
		return ScriptPlayable<CameraShakeBehaviour>.Create(_1, cameraShakeBehaviour);
	}
}
