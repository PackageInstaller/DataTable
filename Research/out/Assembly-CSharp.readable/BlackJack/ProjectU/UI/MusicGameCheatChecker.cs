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

	public static void Log(string p1, bool p2 = false)
	{
		Debug.Log(p2 ? $"[MusicGameCheatChecker] <color=#FF3535>{p1}</color>" : $"[MusicGameCheatChecker] {p1}");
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

	public void Add(float p1)
	{
		if (p1 > 0f)
		{
			m_playingDuration.Value += p1;
			Log(string.Format("AddPlayingDuration: add {0}s, m_playingDuration = {1}s", p1, m_playingDuration.Value.ToString("F4")));
		}
	}

	public void AddRange(DateTime p1, DateTime p2)
	{
		double totalSeconds = (p2 - p1).TotalSeconds;
		Add((float)totalSeconds);
	}

	public bool CheckCheating(float p1)
	{
		if (p1 <= 0f)
		{
			return false;
		}
		float num = Mathf.Abs(p1 - m_playingDuration.Value);
		bool flag = num > m_threshold.Value;
		Log(string.Format("CheckCheating: reference {0}s, playing {1}s, delta is {2}s", p1, m_playingDuration.Value.ToString("F4"), num), flag);
		return flag;
	}
}
