using UnityEngine;

namespace CSnap.Client;

public class VoicePlayData
{
	public enum VoicePlayStartResult
	{
		Success,
		Retry,
		Abort
	}

	private const int MaxPlayAttempts = 3;

	private const int RetryBudgetMs = 1000;

	private const int InitialRetryDelayMs = 100;

	private const int MaxRetryDelayMs = 400;

	private int m_playAttempts;

	private int m_currentRetryDelayMs;

	private long m_nextRetryTimestampMs;

	private long m_retryDeadlineMs;

	public uint playingId;

	public bool isPlaying;

	public bool isFinish;

	public bool wasInterrupted;

	public GameObject akGobj;

	public uint OwnerEntityId;

	public bool UseThirdPersonEvent;

	internal VoiceEventDescriptor Descriptor;

	internal bool HasDescriptor;

	internal InGameRoleVoiceDataManager.VoiceCooldownSnapshot CooldownSnapshot;

	internal bool HasCooldownSnapshot;

	public VoiceData voiceData { get; set; }

	public string eventName
	{
		get
		{
			if (UseThirdPersonEvent && voiceData?.cfg != null)
			{
				string voice3P = voiceData.cfg.Voice3P;
				if (!string.IsNullOrEmpty(voice3P))
				{
					return voice3P;
				}
			}
			return voiceData?.cfg?.Voice ?? string.Empty;
		}
	}

	internal long NextRetryTimestampMs => m_nextRetryTimestampMs;

	public void OnRelease()
	{
		if (playingId != 0)
		{
			AudioManager.Instance.StopPlayingID(playingId);
			playingId = 0u;
		}
		isPlaying = false;
		isFinish = false;
		wasInterrupted = false;
		akGobj = null;
		voiceData = null;
		OwnerEntityId = 0u;
		UseThirdPersonEvent = false;
		Descriptor = default;
		HasDescriptor = false;
		CooldownSnapshot = default;
		HasCooldownSnapshot = false;
		m_playAttempts = 0;
		m_currentRetryDelayMs = 0;
		m_nextRetryTimestampMs = 0L;
		m_retryDeadlineMs = 0L;
	}

	public VoicePlayStartResult TryPlay(long nowMs)
	{
		if (voiceData == null || voiceData.cfg == null)
		{
			isPlaying = false;
			isFinish = true;
			wasInterrupted = false;
			playingId = 0u;
			return VoicePlayStartResult.Abort;
		}
		if (akGobj == null)
		{
			isPlaying = false;
			isFinish = true;
			wasInterrupted = false;
			playingId = 0u;
			return VoicePlayStartResult.Abort;
		}
		string value = eventName;
		if (string.IsNullOrEmpty(value))
		{
			isPlaying = false;
			isFinish = true;
			wasInterrupted = false;
			playingId = 0u;
			return VoicePlayStartResult.Abort;
		}
		m_playAttempts++;
		playingId = AudioManager.Instance.PostEvent(value, OnFinish, akGobj);
		if (playingId == 0)
		{
			if (m_retryDeadlineMs == 0L)
			{
				m_retryDeadlineMs = nowMs + 1000;
				m_currentRetryDelayMs = 100;
			}
			if (nowMs >= m_retryDeadlineMs || m_playAttempts >= 3)
			{
				isPlaying = false;
				isFinish = true;
				wasInterrupted = false;
				m_nextRetryTimestampMs = 0L;
				m_retryDeadlineMs = 0L;
				m_currentRetryDelayMs = 0;
				return VoicePlayStartResult.Abort;
			}
			m_nextRetryTimestampMs = nowMs + m_currentRetryDelayMs;
			m_currentRetryDelayMs = Mathf.Min(m_currentRetryDelayMs * 2, 400);
			isPlaying = false;
			isFinish = false;
			wasInterrupted = false;
			playingId = 0u;
			return VoicePlayStartResult.Retry;
		}
		isPlaying = true;
		isFinish = false;
		wasInterrupted = false;
		voiceData.Play();
		m_playAttempts = 0;
		m_currentRetryDelayMs = 0;
		m_nextRetryTimestampMs = 0L;
		m_retryDeadlineMs = 0L;
		return VoicePlayStartResult.Success;
	}

	public void Stop()
	{
		if (playingId != 0)
		{
			AudioManager.Instance.StopPlayingID(playingId);
			playingId = 0u;
		}
		wasInterrupted = true;
		isPlaying = false;
		isFinish = true;
		m_playAttempts = 0;
		m_currentRetryDelayMs = 0;
		m_nextRetryTimestampMs = 0L;
		m_retryDeadlineMs = 0L;
	}

	public void OnFinish()
	{
		isPlaying = false;
		isFinish = true;
		playingId = 0u;
		m_playAttempts = 0;
		m_currentRetryDelayMs = 0;
		m_nextRetryTimestampMs = 0L;
		m_retryDeadlineMs = 0L;
	}

	public bool ShouldDelayRetry(long nowMs)
	{
		if (m_nextRetryTimestampMs != 0L)
		{
			return nowMs < m_nextRetryTimestampMs;
		}
		return false;
	}
}
