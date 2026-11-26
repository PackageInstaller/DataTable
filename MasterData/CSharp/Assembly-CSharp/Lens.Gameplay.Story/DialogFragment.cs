using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Story;

public class DialogFragment : StoryFragment
{
	public List<DialogData> listDialogData = new List<DialogData>();

	public DialogUIStyle DialogUIStyle;

	public string dialogHeroId;

	public float delayShowTime;

	private DialogData m_CurrentPlayDialog;

	private int m_CurrentIdx = -1;

	private bool m_IsCurWriterEnd;

	private float m_WriterEndTimeElapsed;

	private const float BlackScreenHoldDuration = 2f;

	private bool m_IsCurVoiceEnd = true;

	private double m_VoiceClipStart;

	private double m_VoiceClipDuration;

	private bool m_AutoSkipConditionChecked;

	public override string FragmentTypeName => "对白";

	public override StoryFragmentType FragmentType => StoryFragmentType.kDialog;

	public override void Play()
	{
		base.Play();
		if (!IsPlayAborted)
		{
			NextDialogAction();
			if (m_CurrentPlayDialog == null)
			{
				StoryManager.StoryOnSkipChanged(IsCanSkip());
			}
		}
	}

	private void NextDialogAction()
	{
		if (m_CurrentIdx != -1 || m_fragmentState == FragmentState.kTimeLineEnd || ((IsAutoSkipNext() || !(m_PlayTime < delayShowTime)) && (listDialogData.Count <= 0 || !(m_PlayTime < listDialogData.get_Item(0).StartTime))))
		{
			m_CurrentIdx++;
			if (m_CurrentIdx >= listDialogData.Count)
			{
				m_Section.Skip();
				return;
			}
			m_CurrentPlayDialog = listDialogData.get_Item(m_CurrentIdx);
			m_CurrentPlayDialog.isPlayed = true;
			UpdateUIInfo();
		}
	}

	public override void PlayNextDialog()
	{
		if (IsCanSkip())
		{
			NextDialogAction();
		}
	}

	private void UpdateUIInfo()
	{
		TDStoryText data = TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetData(m_CurrentPlayDialog.DialogID);
		if (data == null)
		{
			StoryLog.LogError($"配置表中不存在{m_CurrentPlayDialog.DialogID}的对话文本");
			return;
		}
		m_IsCurWriterEnd = false;
		m_WriterEndTimeElapsed = 0f;
		m_AutoSkipConditionChecked = false;
		RefreshCurrentVoiceClip(data);
		string text = ((DialogUIStyle == DialogUIStyle.kBlackScreen) ? string.Empty : GetSpeaker(data));
		string content = GetContent(data);
		DialogUpdateExtParams extParams = BuildDialogExtParams(DialogUIStyle);
		StoryManager.StoryDialogWindowUpdateInfo(text, content, IsCanSkip(), DialogUIStyle, 0, OnWriterEnd, extParams);
		AzurWorld.StoryMgr.CollectPlayedDialog(m_CurrentPlayDialog.DialogID, text, content, GetVoiceEventId(data));
	}

	private void OnWriterEnd()
	{
		m_IsCurWriterEnd = true;
		m_WriterEndTimeElapsed = 0f;
		TryTriggerAutoSkipCheck();
	}

	private void RefreshCurrentVoiceClip(TDStoryText textData)
	{
		m_VoiceClipStart = 0.0;
		m_VoiceClipDuration = 0.0;
		m_IsCurVoiceEnd = true;
		if (I18NManager.CurAudioLanguage == I18NConst.ELanguage.Chs)
		{
			return;
		}
		string voiceEventId = GetVoiceEventId(textData);
		if (!string.IsNullOrEmpty(voiceEventId))
		{
			string voiceEventIdBySex = StoryRuntimeHelper.GetVoiceEventIdBySex(AzurWorld.StoryMgr.IsMale, voiceEventId);
			(m_VoiceClipStart, m_VoiceClipDuration) = StoryRuntimeHelper.FindVoiceClipTime(director, voiceEventIdBySex);
			if (m_VoiceClipDuration > 0.0)
			{
				m_IsCurVoiceEnd = false;
			}
		}
	}

	private void CheckVoiceEnd()
	{
		if (!m_IsCurVoiceEnd && !(m_VoiceClipDuration <= 0.0))
		{
			double num = ((I18NManager.CurAudioLanguage != I18NConst.ELanguage.Chs) ? 0.5 : 0.0);
			if ((double)m_PlayTime >= m_VoiceClipStart + m_VoiceClipDuration + num)
			{
				m_IsCurVoiceEnd = true;
				TryTriggerAutoSkipCheck();
			}
		}
	}

	private void TryTriggerAutoSkipCheck()
	{
		if (!m_AutoSkipConditionChecked && IsReadyToAutoSkip())
		{
			m_AutoSkipConditionChecked = true;
			StoryManager.StoryCheckAuto();
		}
	}

	public override void OnUpdate(float delta)
	{
		base.OnUpdate(delta);
		if (m_CurrentIdx == -1 && m_PlayTime < delayShowTime && m_fragmentState != FragmentState.kTimeLineEnd)
		{
			return;
		}
		CheckVoiceEnd();
		if (m_IsCurWriterEnd)
		{
			m_WriterEndTimeElapsed += delta;
			TryTriggerAutoSkipCheck();
		}
		if (!IsAutoSkipNext() && m_CurrentIdx == -1)
		{
			if ((m_PlayTime >= delayShowTime && m_fragmentState != FragmentState.kDone) || m_fragmentState == FragmentState.kTimeLineEnd)
			{
				NextDialogAction();
			}
		}
		else
		{
			if (m_fragmentState != FragmentState.kPlaying || (IsCanSkip() && !IsAutoSkipNext()))
			{
				return;
			}
			if (m_CurrentIdx + 1 >= 0 && m_CurrentIdx + 1 < listDialogData.Size())
			{
				DialogData dialogData = listDialogData.get_Item(m_CurrentIdx + 1);
				if (m_IsCurVoiceEnd && (m_PlayTime > dialogData.StartTime || (double)MathF.Abs(m_PlayTime - dialogData.StartTime) < 1E-06))
				{
					m_CurrentPlayDialog = dialogData;
					m_CurrentPlayDialog.isPlayed = true;
					m_CurrentIdx++;
					UpdateUIInfo();
				}
				else if (m_CurrentPlayDialog != null && m_CurrentPlayDialog.EndTime > 0f && (m_PlayTime > m_CurrentPlayDialog.EndTime || (double)MathF.Abs(m_PlayTime - m_CurrentPlayDialog.EndTime) < 1E-06))
				{
					StoryManager.StoryCloseUIWindow();
					m_CurrentPlayDialog = null;
				}
			}
			else if (m_CurrentPlayDialog != null && m_CurrentPlayDialog.isPlayed && m_CurrentPlayDialog.EndTime > m_CurrentPlayDialog.StartTime && m_CurrentPlayDialog.EndTime > 0f && m_PlayTime > m_CurrentPlayDialog.EndTime)
			{
				StoryManager.StoryCloseUIWindow();
				m_CurrentPlayDialog = null;
			}
		}
	}

	public override void OnStop()
	{
		base.OnStop();
		m_CurrentIdx = -1;
		foreach (DialogData listDialogDatum in listDialogData)
		{
			listDialogDatum.isPlayed = false;
		}
		m_IsCurVoiceEnd = true;
		m_VoiceClipStart = 0.0;
		m_VoiceClipDuration = 0.0;
		m_AutoSkipConditionChecked = false;
	}

	private bool IsBlackScreenHoldElapsed()
	{
		if (DialogUIStyle == DialogUIStyle.kBlackScreen)
		{
			return m_WriterEndTimeElapsed >= 2f;
		}
		return true;
	}

	public override bool IsFragmentEnd()
	{
		if (base.IsFragmentEnd())
		{
			return IsBlackScreenHoldElapsed();
		}
		return false;
	}

	public override bool IsReadyToAutoSkip()
	{
		bool flag = IsFragmentEnd();
		if (ShouldApplyFixedDurationMarker() && (double)m_PlayTime < m_FixedDurationMarkerTime && !flag)
		{
			return false;
		}
		if (!IsBlackScreenHoldElapsed())
		{
			return false;
		}
		if (I18NManager.CurAudioLanguage == I18NConst.ELanguage.Chs)
		{
			return m_IsCurWriterEnd & flag;
		}
		if (m_IsCurWriterEnd)
		{
			return (m_VoiceClipDuration > 0.0 && m_IsCurVoiceEnd) | flag;
		}
		return false;
	}
}
