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

	public void Init(Action<bool> _1)
	{
		m_actionOnPlayTalkAnim = _1;
	}

	public void Start(string _1 = null)
	{
		m_curIntervalTime = 0f;
		m_isStart = true;
		m_specificRTPCKey = _1;
		PlayTalkAnim(false, true);
	}

	public void Stop()
	{
		m_isStart = false;
	}

	public void Tick(float _1)
	{
		if (!m_isStart)
		{
			return;
		}
		m_curIntervalTime += _1;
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
			PlayTalkAnim(true, false);
			return;
		}
		AkSoundEngine.GetRTPCValue((!string.IsNullOrEmpty(m_specificRTPCKey)) ? m_specificRTPCKey : "RTPC_VoiceVolumeForLip", null, 0u, out var out_rValue, ref io_rValueType);
		if (Mathf.Clamp01((out_rValue + 48f) / 48f / Mathf.Clamp01(num)) > 0.1f)
		{
			PlayTalkAnim(true, false);
		}
		else
		{
			PlayTalkAnim(false, false);
		}
	}

	private void PlayTalkAnim(bool _1, bool _1)
	{
		if (m_isPlayingMouthAnim != _1 || _1)
		{
			m_isPlayingMouthAnim = _1;
			if (m_actionOnPlayTalkAnim != null)
			{
				m_actionOnPlayTalkAnim(_1);
			}
		}
	}
}
