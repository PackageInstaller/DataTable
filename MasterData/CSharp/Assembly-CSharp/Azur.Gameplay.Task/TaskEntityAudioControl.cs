using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Task;

public class TaskEntityAudioControl : TaskEntityBase
{
	private bool m_IsPlay;

	private bool m_IsBlocking;

	private List<string> m_AudioEventNames;

	private List<AudioSourceWrap> m_ActiveAudioSources = new List<AudioSourceWrap>();

	private int m_FinishedCount;

	public override void Creat()
	{
		base.Creat();
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Execute()
	{
		base.Execute();
		TaskAudioControlData contentData = GetContentData<TaskAudioControlData>();
		if (contentData == null)
		{
			MJLog.LogError("[TaskExec][Action][AudioControl] 数据为空，无法执行音频控制");
			StepOver();
			Complate();
			return;
		}
		m_IsPlay = contentData.isPlay;
		m_IsBlocking = contentData.isBlocking;
		m_AudioEventNames = contentData.audioEventNames;
		if (m_AudioEventNames == null || m_AudioEventNames.Count == 0)
		{
			StepOver();
			Complate();
			return;
		}
		_ = m_IsPlay;
		if (m_IsPlay)
		{
			PlayAudioEvents();
		}
		else
		{
			StopAudioEvents();
		}
		if (!m_IsBlocking || !m_IsPlay)
		{
			StepOver();
			Complate();
		}
	}

	private void PlayAudioEvents()
	{
		m_FinishedCount = 0;
		for (int i = 0; i < m_AudioEventNames.Count; i++)
		{
			string text = m_AudioEventNames.get_Item(i);
			if (!string.IsNullOrEmpty(text))
			{
				EventCallback endCallback = null;
				if (m_IsBlocking)
				{
					endCallback = OnSingleAudioFinished;
				}
				AudioSourceWrap item = GameAudioManager.PlaySound(text, null, endCallback);
				m_ActiveAudioSources.Add(item);
			}
		}
		if (m_IsBlocking && m_FinishedCount >= GetValidEventCount())
		{
			OnAllAudioFinished();
		}
	}

	private void StopAudioEvents()
	{
		StopAllActiveSources();
	}

	private void StopAllActiveSources()
	{
		for (int i = 0; i < m_ActiveAudioSources.Count; i++)
		{
			GameAudioManager.StopSound(m_ActiveAudioSources.get_Item(i));
		}
		m_ActiveAudioSources.Clear();
	}

	private int GetValidEventCount()
	{
		int num = 0;
		for (int i = 0; i < m_AudioEventNames.Count; i++)
		{
			if (!string.IsNullOrEmpty(m_AudioEventNames.get_Item(i)))
			{
				num++;
			}
		}
		return num;
	}

	private void OnSingleAudioFinished()
	{
		m_FinishedCount++;
		if (m_FinishedCount >= GetValidEventCount())
		{
			OnAllAudioFinished();
		}
	}

	private void OnAllAudioFinished()
	{
		StepOver();
		Complate();
	}

	public override void Complate()
	{
		base.Complate();
	}

	public override void Delete()
	{
		StopAllActiveSources();
		m_AudioEventNames = null;
		base.Delete();
	}
}
