using System;
using AK.Wwise;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class PuzzleStateSubPlayerAudio : PuzzleStateSubPlayerBase
{
	public AkTimelineEventData akTimelineEventData;

	public GameObject playGameObject;

	private AudioSourceWrap m_SourceWrap;

	public override void Start()
	{
		base.Start();
		m_SourceWrap = AudioManager.CreateSource(akTimelineEventData.eventName);
		m_SourceWrap.SetStopTransitionDuration(akTimelineEventData.stopTransitionDuration);
		if ((bool)playGameObject)
		{
			m_SourceWrap.SetAudioGameObject(playGameObject);
			if (Application.isPlaying)
			{
				m_SourceWrap.SetPositionTransform(playGameObject.transform);
			}
		}
		m_SourceWrap.Play();
	}

	public override void Stop()
	{
		base.Stop();
		if (m_SourceWrap.IsValid())
		{
			AudioManager.FreeSource(m_SourceWrap);
			m_SourceWrap = default;
		}
	}
}
