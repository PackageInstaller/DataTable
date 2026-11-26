using System;
using System.Collections.Generic;
using AK.Wwise;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Story.NpcDialog;
using UnityEngine;

namespace Lens.Gameplay.Story;

public class FreedomDialog : IClass
{
	private enum EPlayStatus
	{
		None,
		Init,
		Playing,
		End
	}

	private FreedomDialogData m_DialogData;

	private AudioSourceWrap m_SourceWrap;

	private float m_FreeDialogGapTime = 2f;

	private float m_FreedDialogInterval = 0.5f;

	private Action<bool> m_PlayCallback;

	private EPlayStatus m_PlayStatus;

	private int m_PlayTimerId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Play(FreedomDialogData data, Action<bool> endCallback)
	{
		m_PlayStatus = EPlayStatus.Init;
		m_DialogData = data;
		m_PlayCallback = endCallback;
		AzurWorld.Instance.worldTimer.Stop(m_PlayTimerId);
		Start();
		float freedomDialogPlayTime = GetFreedomDialogPlayTime();
		m_PlayTimerId = AzurWorld.Instance.worldTimer.Once((float d) =>
		{
			if (m_PlayStatus != EPlayStatus.End)
			{
				m_PlayStatus = EPlayStatus.End;
				m_PlayCallback?.Invoke(obj: true);
			}
		}, freedomDialogPlayTime);
	}

	private void Start()
	{
		m_PlayStatus = EPlayStatus.Playing;
		ShowUI(m_DialogData.uiStyle, m_DialogData.dialogContent, m_DialogData.speakerName, m_DialogData.heroId, m_DialogData.heroEmotionId);
		PlaySound(m_DialogData.soundEventName, m_DialogData.voiceNpcType, m_DialogData.voiceNpcId);
	}

	public void Stop()
	{
		m_PlayStatus = EPlayStatus.None;
		StopSound();
		m_PlayCallback = null;
		m_DialogData = default;
		AzurWorld.Instance.worldTimer.Stop(m_PlayTimerId);
		m_PlayTimerId = 0;
	}

	private float GetFreedomDialogPlayTime()
	{
		float num = m_FreeDialogGapTime;
		if (!string.IsNullOrEmpty(m_DialogData.soundEventName))
		{
			float soundTime = GetSoundTime(GetRealSoundEventName(m_DialogData.soundEventName));
			if (soundTime > 0f)
			{
				num = soundTime;
			}
		}
		return num + m_FreedDialogInterval;
	}

	private float GetSoundTime(string soundEventName)
	{
		if (string.IsNullOrEmpty(soundEventName))
		{
			return 0f;
		}
		return AudioManager.GetAudioLengthByPlayEventName(soundEventName);
	}

	private void PlaySound(string soundEventName, EVoiceNpcType voiceNpcType, List<int> voiceNpcId)
	{
		if (!string.IsNullOrEmpty(soundEventName))
		{
			soundEventName = GetRealSoundEventName(soundEventName);
			if (voiceNpcType == EVoiceNpcType.WorldNpc || voiceNpcType == EVoiceNpcType.TaskNpc)
			{
				GameObject voiceNpcGameObject = StoryRuntimeHelper.GetVoiceNpcGameObject(voiceNpcType, voiceNpcId);
				m_SourceWrap = AudioManager.Play(soundEventName, voiceNpcGameObject);
			}
			else
			{
				m_SourceWrap = AudioManager.Play(soundEventName);
			}
		}
	}

	private void StopSound()
	{
		if (m_SourceWrap.IsValid())
		{
			m_SourceWrap.Stop();
			AudioManager.FreeSource(m_SourceWrap);
		}
	}

	private void ShowUI(DialogUIStyle uiStyle, string dialogContent, string speakerName, int heroId, string heroEmotionId)
	{
		if (!string.IsNullOrEmpty(dialogContent))
		{
			string realDialogContent = StoryRuntimeHelper.GetRealDialogContent(dialogContent, speakerName);
			FreedomDialogRuntimeHelper.StoryOpenBranchWindow(StoryRuntimeHelper.GetRealSpeakerName(speakerName), realDialogContent, canSkip: false, uiStyle, int.Parse(StoryRuntimeHelper.GetRealHeroId(heroId.ToString(), out var _)), null, heroEmotionId);
		}
	}

	private string GetRealSoundEventName(string soundEventName)
	{
		if (string.IsNullOrEmpty(soundEventName))
		{
			return soundEventName;
		}
		bool changed;
		return StoryRuntimeHelper.GetRealHeroPath(soundEventName, AzurWorld.StoryMgr.IsMale, out changed);
	}

	public void OnReset()
	{
		Stop();
	}
}
