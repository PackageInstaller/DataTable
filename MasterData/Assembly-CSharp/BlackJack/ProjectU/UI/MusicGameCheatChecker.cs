using System;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MusicGameCheatChecker
{
	private readonly EncryptFloat m_threshold = new EncryptFloat
	{
		Value = 2f
	};

	private EncryptFloat m_playingDuration;

	private DateTime m_tempPlayingDt;

	public MusicGameCheatChecker()
	{
		m_playingDuration = new EncryptFloat
		{
			Value = 0f
		};
	}

	public static void Log(string _1, bool _1 = false)
	{
		Debug.Log(_1 ? $"[MusicGameCheatChecker] <color=#FF3535>{_1}</color>" : $"[MusicGameCheatChecker] {_1}");
	}

	public void Start()
	{
		m_tempPlayingDt = DateTime.Now;
		m_playingDuration = new EncryptFloat
		{
			Value = 0f
		};
	}

	public void Pause()
	{
		DateTime now = DateTime.Now;
		AddRange(m_tempPlayingDt, now);
		m_tempPlayingDt = now;
	}

	public void Continue()
	{
		m_tempPlayingDt = DateTime.Now;
	}

	public void Stop()
	{
		DateTime now = DateTime.Now;
		AddRange(m_tempPlayingDt, now);
	}

	public void Reset()
	{
		m_playingDuration = new EncryptFloat
		{
			Value = 0f
		};
	}

	public void Add(float _1)
	{
		if (_1 > 0f)
		{
			m_playingDuration.Value += _1;
			Log(string.Format("AddPlayingDuration: add {0}s, m_playingDuration = {1}s", _1, m_playingDuration.Value.ToString("F4")));
		}
	}

	public void AddRange(DateTime _1, DateTime _1)
	{
		double totalSeconds = (_1 - _1).TotalSeconds;
		Add((float)totalSeconds);
	}

	public bool CheckCheating(float _1)
	{
		if (_1 <= 0f)
		{
			return false;
		}
		float num = Mathf.Abs(_1 - m_playingDuration.Value);
		bool flag = num > m_threshold.Value;
		Log(string.Format("CheckCheating: reference {0}s, playing {1}s, delta is {2}s", _1, m_playingDuration.Value.ToString("F4"), num), flag);
		return flag;
	}
}
