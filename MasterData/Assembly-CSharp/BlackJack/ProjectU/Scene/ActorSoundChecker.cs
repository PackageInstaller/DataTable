using System;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class ActorSoundChecker
{
	private const float m_settingVolumeThreshold = 0.2f;

	private const float m_openMouthThreshold = 0.1f;

	private const float m_tickInterval = 0.1f;

	private float m_curIntervalTime;

	private bool m_isStart;

	private bool m_isPlayingMouthAnim;

	private string m_specificRTPCKey;

	private Action<bool> m_actionOnPlayTalkAnim;

	public void Init(Action<bool> p1)
	{
		m_actionOnPlayTalkAnim = p1;
	}

	public void Start(string p1 = null)
	{
		m_curIntervalTime = 0f;
		m_isStart = true;
		m_specificRTPCKey = p1;
		PlayTalkAnim(p1: false, p2: true);
	}

	public void Stop()
	{
		m_isStart = false;
	}

	public void Tick(float p1)
	{
		if (!m_isStart)
		{
			return;
		}
		m_curIntervalTime += p1;
		if (m_curIntervalTime < 0.1f)
		{
			return;
		}
		m_curIntervalTime = 0f;
		int io_rValueType = 1;
		float num = 1f;
		if (LocalConfig.Instance != null)
		{
			num = LocalConfig.Instance.Data.VoiceVolume;
		}
		if (num < 0.2f)
		{
			PlayTalkAnim(p1: true, p2: false);
			return;
		}
		AkSoundEngine.GetRTPCValue((!string.IsNullOrEmpty(m_specificRTPCKey)) ? m_specificRTPCKey : "RTPC_VoiceVolumeForLip", null, 0u, out var out_rValue, ref io_rValueType);
		if (Mathf.Clamp01((out_rValue + 48f) / 48f / Mathf.Clamp01(num)) > 0.1f)
		{
			PlayTalkAnim(p1: true, p2: false);
		}
		else
		{
			PlayTalkAnim(p1: false, p2: false);
		}
	}

	private void PlayTalkAnim(bool p1, bool p2)
	{
		if (m_isPlayingMouthAnim != p1 || p2)
		{
			m_isPlayingMouthAnim = p1;
			if (m_actionOnPlayTalkAnim != null)
			{
				m_actionOnPlayTalkAnim(p1);
			}
		}
	}
}
